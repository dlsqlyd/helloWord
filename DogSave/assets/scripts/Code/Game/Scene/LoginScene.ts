import { find, Label, profiler } from "cc";
import { HTML5 } from "cc/env";
import { GameObjectPoolManager } from "../../Module/Resource/GameObjectPoolManager";
import { IScene } from "../../Module/Scene/IScene";
import { UILayerNames } from "../../Module/UI/UILayerNames";
import { UIManager } from "../../Module/UI/UIManager";
import { UILoadingView } from "../UI/UILoading/UILoadingView";
import { UIMainView } from "../UI/UIMain/UIMainView";
import { UIGameMainView } from "../UI/UIGameMain/UIGameMainView";
import { UIGateView } from "../UI/UIGate/UIGateView";
import { DogNode, DogMoveAudio } from "../UI/UIGameMain/DogNode";
import { UISettingView } from "../UI/UISetting/UISettingView";
import { UICalendarView } from "../UI/UICalendar/UICalendarView";
import { UIPuzzleView } from "../UI/UIPuzzle/UIPuzzleView";
import { UIGameResultView } from "../UI/UIGameMain/UIGameResultView";
import { I18NManager } from "../../Module/I18N/I18NManager";
import { LangType } from "../../Module/Const/LangType";
import { GameDataManager, BattleMode } from "../GameDataManager";
import { CacheManager } from "../../Module/Player/CacheManager";
import { CacheKeys } from "../../Module/Const/CacheKeys";
import { RatePopup } from "../UI/UIGameMain/RatePopup";

export class LoginScene implements IScene
{
    private win: UILoadingView;
    private homeReady: Promise<void> | null = null;
    private dontDestroyWindow: Array<new()=>void> = [UILoadingView];

    public getName(): string
    {
        return "login";
    }

    public getScenePath()
    {
        return "scenes/loginScene/login";
    }

    /**
     * 获取各阶段进度比例
     */
    public getProgressPercent(): [cleanup:number,loadScene:number,prepare:number]{
        const cleanup = 0.2;
        const loadScene = 0.65;
        const prepare = 0.15;
        return[cleanup, loadScene, prepare]
    }
    
    public getDontDestroyWindow(): Array<new()=>void>{
        return this.dontDestroyWindow;
    }
    /**
     * 场景切换中不释放，切换完毕后释放的资源列表
     */
    public getScenesChangeIgnoreClean():string[]{
        return [UILoadingView.PrefabPath]
    }
    /**
     * 创建：初始化一些需要全局保存的状态
     */
    public async onCreate(): Promise<void>{}

    /**
     * 加载前的初始化
     */
    public async onEnter(): Promise<void>{
        this.win = UIManager.instance.getView<UILoadingView>(UILoadingView, 1);
        if (this.win == null)
        {
            this.win = await UIManager.instance.openWindow<UILoadingView>(UILoadingView,UILoadingView.PrefabPath,null,null,null,null,UILayerNames.TipLayer);
        }
        this.win.setProgress(0);
    }

    public onAfterCleanup(): void {
        DogMoveAudio.preload();
        this.homeReady = null;
        const preview = /[?&]ui=([^&#]+)/.exec((globalThis as any).location?.search || "");
        if (preview && preview[1] !== "gate") return;
        // 两个窗口都只创建停用的实例，打开时对象池会复用未完成的请求。
        const pool = GameObjectPoolManager.instance;
        this.homeReady = pool.preLoadGameObjectAsync(UIGateView.PrefabPath, 1)
            .then(() => this.waitForHomeFont())
            .catch(err => console.warn("[LoginScene] Home preload failed", err));
        void pool.preLoadGameObjectAsync(UIGameMainView.PrefabPath, 1)
            .catch(err => console.warn("[LoginScene] Level preload failed", err));
    }

    // Web 端 Cocos 在字体请求超时后仍会交付预制体。已有预制体不代表可以用原字体绘字。
    private async waitForHomeFont(): Promise<void> {
        if (!HTML5 || typeof document === "undefined" || !document.fonts?.load) return;
        const name = "Baloo2-ExtraBold";
        const font = `40px "${name}_LABEL"`; // Cocos 3.8 的 Web 字体名
        if (document.fonts.check(font)) return;

        // 优先在首页第一次排版前等到字体，慢网下也不无限阻塞进入游戏。
        let timeout: ReturnType<typeof setTimeout>;
        const ready = document.fonts.load(font);
        try {
            const loaded = await Promise.race([
                ready,
                new Promise<null>(resolve => { timeout = setTimeout(() => resolve(null), 1500); }),
            ]);
            if (loaded === null) {
                // 字体晚到时，已经绘制的 Label 不会自动刷新，玩家也可能已进入活动。
                void ready.then(faces => {
                    if (!faces.length) return;
                    const labels = find("Global/UI")?.getComponentsInChildren(Label) || [];
                    for (const label of labels) {
                        if (label.enabledInHierarchy && label.font?.name === name)
                            label.markForUpdateRenderData();
                    }
                }).catch(err => console.warn("[LoginScene] Late font load failed", err));
            }
        } finally {
            clearTimeout(timeout);
        }
    }

    /**
     * 设置进度
     * @param value 
     */
    public async setProgress(value: number): Promise<void>{
        this.win?.setProgress(value);
    }
    /**
     * 场景加载结束：后续资源准备（预加载等）
     * @param float 
     * @param progressStart 
     * @param float 
     * @param progressEnd 
     */
    public async onPrepare(progressStart: number,progressEnd: number): Promise<void>{
        // ⚠️ 静态狗脸必须在这里预热完。`DogNode._forceColorNow()` 要求**同步**拿到本色狗脸，
        //    而它依赖 `DogNode._dogfaceCache`；在 `GameMainObj.start()` 里再预热已经来不及
        //    —— 铺盘面和预热在同一个同步 tick，实测第一关会打出几十条「同步换色失败」。
        //    `onPrepare` 是场景管理器**会 await** 的预加载钩子，在这里 await 掉，
        //    进游戏时缓存就是满的。
        await Promise.all([DogNode.PrewarmDogfaces(), this.homeReady]);
    }

    /**
     * 场景加载完毕
     */
    public async onComplete(): Promise<void>{}
    
    /**
     * 离开场景：清理场景资源
     */
    public async onLeave(): Promise<void>{}

    /**
     * 转场景结束
     */
    public async onSwitchSceneEnd(): Promise<void>{
        // await UIManager.instance.openWindow(UIMainView,UIMainView.PrefabPath);
        // await UIManager.instance.openWindow(UIGameMainView,UIGameMainView.PrefabPath);
        // ⚠️ 这里不能用 `new URLSearchParams(...)`：原生运行时（JSB）里没有 URLSearchParams，
        //    而适配层又让 `globalThis.location` 存在，于是真机/模拟器上会直接抛
        //    "ReferenceError: URLSearchParams is not defined"，onSwitchSceneEnd 中断，
        //    首页永远打不开（卡在加载页）。改用正则解析，Web 与原生通用。
        const search: string = ((globalThis as any).location && (globalThis as any).location.search) || "";
        const getQuery = (key: string): string | null => {
            const m = new RegExp("[?&]" + key + "=([^&#]*)").exec(search);
            return m ? decodeURIComponent(m[1]) : null;
        };
        const dbg = getQuery("ui");
        const dbgLang = getQuery("lang");
        if (dbg) { try { profiler.hideStats(); } catch (e) { console.warn("[dbg] hideStats failed", e); } }
        if (dbgLang === "en") { try { await I18NManager.instance.switchLanguage(LangType.English); } catch (e) { console.warn("[dbg] switchLanguage en failed", e); } }
        else if (dbgLang === "zh") { try { await I18NManager.instance.switchLanguage(LangType.Chinese); } catch (e) { console.warn("[dbg] switchLanguage zh failed", e); } }
        if (dbg === "splash") { return; }
        if (dbg && dbg !== "gate") {
            if (dbg === "setting") await UIManager.instance.openWindow(UISettingView, UISettingView.PrefabPath);
            else if (dbg === "daily") await UIManager.instance.openWindow(UICalendarView, UICalendarView.PrefabPath);
            else if (dbg === "puzzle") {
                // 调试预览：设计稿是 3/16（第一行前两格 + 第二行第一格已解锁）
                try { CacheManager.instance.setString(CacheKeys.PuzzleUnlocked, "0,1,4"); } catch (e) { console.warn("[dbg] set puzzle cache failed", e); }
                await UIManager.instance.openWindow(UIPuzzleView, UIPuzzleView.PrefabPath);
            }
            else if (dbg === "game") {
                // 调试预览：设计稿是 Level 6，先把关卡数据加载好并固定到第 6 关
                try { CacheManager.instance.setInt("FightLevelId", 6); } catch (e) { console.warn("[dbg] set level failed", e); }
                try { await GameDataManager.instance.SetGameMode(BattleMode.Main); } catch (e) { console.warn("[dbg] SetGameMode failed", e); }
                // 调试预览：设计稿 08 是 3 行货架、倒计时 75s，狗的只数/颜色照设计稿示意摆。
                // 只在 ?ui=game 这条调试分支里改，不动关卡表。
                // 行序见 GameMainObj.start()：chairs[2,3]=最上排、chairs[0,1]=中间、chairs[4,5]=最下；
                // 左椅 dogs[0] 在最外端，右椅（镜像）dogs[0] 也在最外端。
                try {
                    const cfg: any = GameDataManager.instance.curLevelConfig;
                    if (cfg != null) {
                        const G = 4, P = 2, B = 3; // DogColor
                        cfg.chairs = [
                            { dogs: [B, G, G, 0, 0, 0] },   // 中排左：蓝 绿 绿
                            { dogs: [B, B, G, 0, 0, 0] },   // 中排右：蓝 蓝 绿
                            { dogs: [G, P, G, G, 0, 0] },   // 上排左：绿 粉 绿 绿
                            { dogs: [B, P, B, 0, 0, 0] },   // 上排右：蓝 粉 蓝
                            { dogs: [P, P, B, P, P, 0] },   // 下排左：粉 粉 蓝 粉 粉
                            { dogs: [0, 0, 0, 0, 0, 0] },   // 下排右：空
                        ];
                        cfg.time = 80;
                    }
                } catch (e) { console.warn("[dbg] override chairs failed", e); }
                await UIManager.instance.openWindow(UIGameMainView, UIGameMainView.PrefabPath);
            }
            else if (dbg === "puzzlewin") {
                // 调试预览：复现「大门 → 拼图 → 结算」这条栈，用来验证结算页的
                // MAIN MENU 会退回到拼图界面（而不是被大门盖住）。只在带 ?ui=puzzlewin 的
                // Web 预览里走到，原生包没有 location.search，永不命中。
                try { CacheManager.instance.setString(CacheKeys.PuzzleUnlocked, "0,1,4"); } catch (e) { console.warn("[dbg] set puzzle cache failed", e); }
                await UIManager.instance.openWindow(UIGateView, UIGateView.PrefabPath);
                await UIManager.instance.openWindow(UIPuzzleView, UIPuzzleView.PrefabPath);
                const p: any = { isWin: true, level: 6 };
                const view: any = await UIManager.instance.openBox(UIGameResultView, UIGameResultView.PrefabPath, p);
                try { if (view != null && view.applyConfetti != null) view.applyConfetti(false); } catch (e) { console.warn("[dbg] confetti off failed", e); }
            }
            else if (dbg === "win" || dbg === "fail" || dbg === "rate") {
                const p: any = { isWin: dbg !== "fail", level: 6 };
                // 调试预览：设计稿上的关卡牌是 "Level 6"，这里把当前关卡号对齐过去
                try { GameDataManager.instance.curFightLevelId = 6; } catch (e) { console.warn("[dbg] set level failed", e); }
                const view: any = await UIManager.instance.openBox(UIGameResultView, UIGameResultView.PrefabPath, p);
                // 调试预览：设计稿是静态图，没有礼花，关掉才能做像素级对照
                try { if (view != null && view.applyConfetti != null) view.applyConfetti(false); } catch (e) { console.warn("[dbg] confetti off failed", e); }
                // 调试预览：?ui=rate 在结算界面上叠一层「引导评价」弹窗
                if (dbg === "rate" && view != null && view.node != null)
                {
                    try {
                        await RatePopup.show(view.node, true, dbgLang === "zh" ? LangType.Chinese : LangType.English);
                    } catch (e) { console.warn("[dbg] rate popup failed", e); }
                }
            } else {
                await UIManager.instance.openWindow(UIGateView, UIGateView.PrefabPath);
            }
        } else {
            if (dbg === "gate") {
                // 调试预览：把首页数据对齐设计稿（Level 6 / 拼图 3/16）
                try { CacheManager.instance.setString(CacheKeys.PuzzleUnlocked, "0,1,4"); } catch (e) { console.warn("[dbg] set puzzle cache failed", e); }
                try { CacheManager.instance.setInt("FightLevelId", 6); } catch (e) { console.warn("[dbg] set level failed", e); }
            }
            await UIManager.instance.openWindow(UIGateView, UIGateView.PrefabPath);
        }
        await UIManager.instance.destroyWindow<UILoadingView>(UILoadingView);
        this.win = null;
    }
}
