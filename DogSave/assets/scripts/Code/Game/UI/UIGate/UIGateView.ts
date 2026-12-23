import { hardTag } from "../../FeedbackView";
import { LevelFeedback } from "../../LevelFeedback";
import { LevelRules } from "../../LevelRules";
import { UIToast } from "../UICommon/UIToast";
import { Button, Label, Node, Sprite, UITransform } from "cc";
import { UIFit } from "../../../Module/UI/UIFit";
import { IOnCreate } from "../../../Module/UI/IOnCreate";
import { IOnDisable } from "../../../Module/UI/IOnDisable";
import { IOnEnable } from "../../../Module/UI/IOnEnable";
import { UIBaseView, UIView } from "../../../Module/UI/UIBaseView";
import { UIManager } from "../../../Module/UI/UIManager";
import { BattleMode, GameDataManager } from "../../GameDataManager";
import { UISettingView } from "../UISetting/UISettingView";
import { UICalendarView } from "../UICalendar/UICalendarView";
import { UIGameMainView } from "../UIGameMain/UIGameMainView";
import { UIPuzzlePara, UIPuzzleView } from "../UIPuzzle/UIPuzzleView";
import { PuzzleProgress } from "../UIPuzzle/PuzzleProgress";
import { I18NKey } from "../../../Module/Const/I18NKey";
import { I18NManager } from "../../../Module/I18N/I18NManager";
import { I18nLabelBinder } from "../../../Module/I18N/I18nLabelBinder";
import { SoundManager } from "../../../Module/Resource/SoundManager";

// ---------------------------------------------------------------------------
// 大门界面（Home / Gate）
// ---------------------------------------------------------------------------
// 版式来自效果图（1080x1920），预制体由 `uigate_src/gen_prefab.py` 生成，
// 结构校验 + 离线渲染见 `uigate_src/preview_prefab.py`，量测口径见 `uigate_src/build_assets.py` 文件头。
//
// ## 和结算界面 / 设置界面的结构差别（动手改之前先看这段）
//
//   结算界面：**弹窗**，根下两个同名 bg（整屏遮罩 + 小底板），靠 win_node/fail_node 让
//             PopupAnim 认出底板。
//   设置界面：整屏页，根下 `mask` + `panel`，两个名字正好命中 PopupAnim 的默认判据。
//   本界面：  **整屏页**，根下 `bg` + `content` —— 而且这里**故意不挂 PopupAnim**。
//
//   ⚠️ 名字是 `bg` 而不是 `mask`：一旦以后给本界面加 PopupAnim，它的"名字判据"会先命中
//      `bg`（dimNames 里就有 bg），于是**整屏底色被当成底板**去缩放，内容反而不动。
//      真要加弹出动画，先把 `bg` 改名（例如 `dim`），再传 dim/panel 显式指定。
//
// ## 哪些按钮是真接通的
//
//   齿轮         -> 设置界面（UISettingView，真接通）
//   开始游戏     -> 关卡界面（UIGameMainView，真接通；不关大门，关卡关掉后回到这里）
//   每日挑战     -> 日历界面（UICalendarView）
//   拼图活动     -> 拼图界面（UIPuzzleView），进度与关卡共用存档。
export class GateProgress
{
    public done: number = 0;
    /** 碎片总数，和拼图界面一致（4x4） */
    public total: number = PuzzleProgress.TOTAL;
}

@UIView("UIGateView")
export class UIGateView extends UIBaseView implements IOnCreate, IOnEnable, IOnDisable
{
    public static readonly PrefabPath: string = "ui/uigate/prefabs/uiGateView";

    /** 预制体里的节点路径。改预制体要同步改这里（路径错了会静默失效，只留一条 Log） */
    private static readonly PATH_LEVEL: string = "content/btn_play/Text";
    private static readonly PATH_PROGRESS: string = "content/card_puzzle/pill_prog/Text";

    private static readonly PATH_BTN_GEAR: string = "content/gear";
    private static readonly PATH_BTN_START: string = "content/card_daily/btn_start";
    private static readonly PATH_BTN_JOIN: string = "content/card_puzzle/btn_join";
    private static readonly PATH_BTN_PLAY: string = "content/btn_play";

    private _levelLabel: Label = null;
    private _progressLabel: Label = null;

    /**
     * 静态文案（卡片标题 / 按钮字）走这里绑定。
     * 预制体是 `uigate_src/gen_prefab.py` 生成的，不能往里塞 I18NText 组件（会被重跑冲掉），
     * 所以改成按路径绑。
     */
    private _i18n: I18nLabelBinder = null;

    private _progress: GateProgress = new GateProgress();

    /** `setPuzzleProgress()` 被调过之后置 true：refreshProgress() 就不再从缓存覆盖 */
    private _progressOverride: boolean = false;

    /** 按钮 + 各自的回调。onDisable 要用同一份引用摘监听，所以存起来而不是现场 new */
    private _buttons: Button[] = null;
    private _handlers: (() => void)[] = null;

    /** 「开始游戏」要开一次关卡界面。双击不能开两个，用一个标志挡住 */
    private _openingGame: boolean = false;

    public getConstructor()
    {
        return UIGateView;
    }

    public onCreate()
    {
        this._levelLabel = this.findLabel(UIGateView.PATH_LEVEL);
        this._progressLabel = this.findLabel(UIGateView.PATH_PROGRESS);

        // maxWidth 是按卡片/胶囊的可用宽度给的（英文比中文宽 1.5~2 倍，见 I18nTextBinding 注释）
        this._i18n = new I18nLabelBinder(this.node, [
            { path: "content/card_daily/Text",              key: I18NKey.Gate_Card_Daily,   maxWidth: 420 },
            { path: "content/card_daily/pill_today/Text",   key: I18NKey.Gate_Pill_Today,   maxWidth: 250 },
            { path: "content/card_daily/btn_start/Text",    key: I18NKey.Gate_Btn_Start,    maxWidth: 330 },
            { path: "content/card_puzzle/Text",             key: I18NKey.Gate_Card_Puzzle,  maxWidth: 420 },
            { path: "content/card_puzzle/btn_join/Text",    key: I18NKey.Gate_Btn_Start,    maxWidth: 330 },
        ], () => this.refreshLevel());

        this._buttons = [
            this.findButton(UIGateView.PATH_BTN_GEAR),
            this.findButton(UIGateView.PATH_BTN_START),
            this.findButton(UIGateView.PATH_BTN_JOIN),
            this.findButton(UIGateView.PATH_BTN_PLAY),
        ];
        this._handlers = [
            () => this.onClickGear(),
            () => this.onClickDaily(),
            () => this.onClickPuzzle(),
            () => this.onClickPlay(),
        ];
    }

    public onEnable()
    {
        this._openingGame = false;

        // 先刷数据再挂按钮：反过来的话，刷新期间玩家点一下会读到上一关的关卡号
        this._i18n?.enable();
        this.refreshLevel();
        this.refreshProgress();

        this.bindButtons();
    }

    public onDisable()
    {
        this.unbindButtons();
        this._i18n?.disable();
        this._openingGame = false;
    }

    public onLayout(): void
    {
        UIFit.fitBg(this.node, "bg");
        const { left, right, headerY, playY } = UIFit.layout(this.node);
        const gear = this.findNode(UIGateView.PATH_BTN_GEAR);
        const daily = this.findNode("content/card_daily");
        const puzzle = this.findNode("content/card_puzzle");
        const play = this.findNode(UIGateView.PATH_BTN_PLAY);
        const gearSize = gear.getComponent(UITransform);
        gear.setPosition(right - gearSize.width / 2, headerY);

        // 广告与手势区之外再留出触控间隔，不额外绘制广告底板。
        const playHeight = play.getComponent(UITransform).height;
        play.setPosition((left + right) / 2, playY);

        // 两张活动卡共用一条水平线，空白按约 1:2 分配，让活动略偏上。
        const headerBottom = headerY - gearSize.height / 2;
        const playTop = playY + playHeight / 2;
        const cardHeight = daily.getComponent(UITransform).height;
        const gap = Math.max(0, headerBottom - playTop - cardHeight);
        const cardY = headerBottom - gap * 0.35 - cardHeight / 2;
        daily.setPosition(daily.position.x, cardY);
        puzzle.setPosition(puzzle.position.x, cardY);

        // 爪印跟随活动卡和关卡按钮间的留白，避免贴到按钮边缘。
        const pawRight = this.findNode("deco_paw_1");
        const pawLeft = this.findNode("deco_paw_2");
        pawRight.setPosition(pawRight.position.x, playTop + gap * 0.46);
        pawLeft.setPosition(pawLeft.position.x, playTop + gap * 0.19);
    }

    // -----------------------------------------------------------------------
    // 对外
    // -----------------------------------------------------------------------

    /** 首页开始按钮显示主线存档，避免把活动关卡号带回首页。 */
    public refreshLevel(): void
    {
        const cleared = GameDataManager.instance.mainClearedLevel;
        this.setCardLocked("card_daily", cleared < LevelRules.DAILY_AFTER);
        this.setCardLocked("card_puzzle", cleared < LevelRules.PUZZLE_AFTER);
        if (this._levelLabel == null) return;
        const level = Math.max(1, GameDataManager.instance.mainLevel);
        const data = GameDataManager.instance;
        const play = this.findNode(UIGateView.PATH_BTN_PLAY);
        data.LoadLevelConfig().then(() => {
            if (!play?.isValid || level !== data.mainLevel) return;
            const difficulty = data.GetLevelCfgById(level)?.difficulty;
            hardTag(play, LevelFeedback.isHard(level, difficulty, "Main"));
        });
        const title = I18NManager.instance?.tf(I18NKey.Game_Level_Format, level);
        this._levelLabel.string = title && title !== String(I18NKey.Game_Level_Format)
            ? title.toUpperCase()
            : `LEVEL ${level}`;
    }

    /**
     * 手动指定拼图进度（调试 / 以后有别的数据源时用）。
     * 调过之后 `refreshProgress()` 不再覆盖它 —— 见 `_progressOverride`。
     */
    public setPuzzleProgress(done: number, total: number): void
    {
        this._progressOverride = true;
        this._progress.done = Math.max(0, Math.floor(done));
        this._progress.total = Math.max(0, Math.floor(total));
        this.refreshProgress();
    }

    /**
     * 刷新拼图进度。
     *
     * 数据源是 `CacheKeys.PuzzleUnlocked`（过关时由 `GameDataManager.UnlockPuzzlePiece()` 写）。
     * 原先这里是两个写死的数（0/9），而拼图是 4x4=16 片 —— 两屏对不上，
     * 现在统一读同一个来源，总数取 `PuzzleProgress.TOTAL`。
     */
    public refreshProgress(): void
    {
        if (this._progressLabel == null) return;
        if (!this._progressOverride && GameDataManager.instance != null)
        {
            this._progress.done = GameDataManager.instance.GetPuzzleUnlockedCount();
            this._progress.total = PuzzleProgress.TOTAL;
        }
        this._progressLabel.string = `${this._progress.done}/${this._progress.total}`;
    }

    // -----------------------------------------------------------------------
    // 按钮
    // -----------------------------------------------------------------------

    private bindButtons()
    {
        this.unbindButtons();
        for (let i = 0; i < this._buttons.length; i++)
        {
            const btn = this._buttons[i];
            if (btn == null) continue;
            btn.node.on(Button.EventType.CLICK, this._handlers[i], this);
        }
    }

    private unbindButtons()
    {
        if (this._buttons == null) return;
        for (let i = 0; i < this._buttons.length; i++)
        {
            const btn = this._buttons[i];
            if (btn == null) continue;
            btn.node.off(Button.EventType.CLICK, this._handlers[i], this);
        }
    }

    private openingSettings = false;

    private async onClickGear(): Promise<void>
    {
        const ui = UIManager.instance;
        if (this._openingGame || this.openingSettings || ui.isWindowActive(UIGameMainView, 1) ||
            ui.isWindowActive(UISettingView, 1)) return;

        const entry = UIGameMainView.entryVersion;
        this.openingSettings = true;
        try {
            SoundManager.instance?.playSound(SoundManager.SFX_CLICK);
            const settings = await ui.openWindow(UISettingView, UISettingView.PrefabPath);
            if (settings && (this._openingGame || ui.isWindowActive(UIGameMainView, 1) ||
                entry !== UIGameMainView.entryVersion)) {
                await ui.closeWindow(UISettingView);
            }
        } finally {
            this.openingSettings = false;
        }
    }

    private setCardLocked(name: string, locked: boolean): void
    {
        const card = this.findNode("content/" + name);
        const badge = card.getChildByName("lockBadge");
        badge.active = locked;
        for (const sprite of card.getComponentsInChildren(Sprite))
            if (sprite.node !== badge) sprite.grayscale = locked;
    }

    private isLocked(level: number, key: I18NKey, name: string): boolean
    {
        if (GameDataManager.instance.mainClearedLevel >= level) return false;
        const text = I18NManager.instance?.t(key) || "通过第{0}关后解锁" + name;
        UIToast.showToast(text.replace("{0}", String(level)));
        return true;
    }

    private onClickDaily(): void
    {
        if (this._openingGame) return;
        if (SoundManager.instance != null) 
            SoundManager.instance.playSound(SoundManager.SFX_CLICK);
        if (this.isLocked(LevelRules.DAILY_AFTER, I18NKey.Gate_DailyLocked, "每日挑战")) return;
        UIManager.instance.openWindow(UICalendarView, UICalendarView.PrefabPath);
    }

    private onClickPuzzle(): void
    {
        if (this._openingGame) return;
        if (SoundManager.instance != null) 
            SoundManager.instance.playSound(SoundManager.SFX_CLICK);
        if (this.isLocked(LevelRules.PUZZLE_AFTER, I18NKey.Gate_PuzzleLocked, "拼图")) return;
        // 真打开拼图界面。刚解锁的那片带过去弹一下 —— ConsumeLastUnlockedPiece()
        // 会顺手把提示位清掉，所以同一片只高亮一次（来回开关不会一直闪）。
        const para = new UIPuzzlePara();
        para.highlight = GameDataManager.instance != null
            ? GameDataManager.instance.ConsumeLastUnlockedPiece()
            : -1;
        UIManager.instance.openWindow(UIPuzzleView, UIPuzzleView.PrefabPath, para);
    }

    private async onClickPlay(): Promise<void>
    {
        if (this._openingGame) return;
        SoundManager.instance?.playSound(SoundManager.SFX_CLICK);
        this._openingGame = true;
        // 快速进入时不闪字，慢网下给出明确反馈。
        const feedback = setTimeout(() => {
            if (this._openingGame && this._levelLabel?.isValid) this._levelLabel.string = "LOADING...";
        }, 120);
        try
        {
            // ⚠️ 不关大门：关卡界面关掉之后要能回到这里。
            //    如果以后关卡界面改成"关掉即退出到登录"，这里要跟着改。
            await GameDataManager.instance.SetGameMode(BattleMode.Main);
            const view = await UIManager.instance.openWindow(UIGameMainView, UIGameMainView.PrefabPath);
            if (view) GameDataManager.instance.OnResultButton(false);
        }
        finally
        {
            clearTimeout(feedback);
            this._openingGame = false;
            if (this._levelLabel?.isValid) this.refreshLevel();
        }
    }

    // -----------------------------------------------------------------------
    // 解析
    // -----------------------------------------------------------------------

    /**
     * 按路径取节点。
     *
     * ⚠️ 这里**不用** `addComponent<UIText>(UIText, "path")` 那一套：
     *    路径解析失败时它只打一条 Log，然后返回 null，界面看起来就是"文字永远是效果图里那个值"。
     *    自己取 + 显式判空，至少能在改预制体时立刻发现。
     */
    private findNode(path: string): Node
    {
        if (this.node == null) return null;
        const n = this.node.getChildByPath(path);
        if (n == null)
        {
            console.warn(`[UIGateView] 找不到节点: ${path}（预制体改过层级？）`);
        }
        return n;
    }

    private findLabel(path: string): Label
    {
        const n = this.findNode(path);
        return n != null ? n.getComponent(Label) : null;
    }

    private findButton(path: string): Button
    {
        const n = this.findNode(path);
        return n != null ? n.getComponent(Button) : null;
    }
}
