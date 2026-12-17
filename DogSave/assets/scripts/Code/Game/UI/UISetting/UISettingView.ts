import { UIGMView } from "./UIGMView";
import { Button, Label, Node, sys, Tween, tween, UITransform, Vec3 } from "cc";
import { UIFit } from "../../../Module/UI/UIFit";
import { IOnCreate } from "../../../Module/UI/IOnCreate";
import { IOnDisable } from "../../../Module/UI/IOnDisable";
import { IOnEnable } from "../../../Module/UI/IOnEnable";
import { PopupAnim } from "../../../Module/UI/PopupAnim";
import { UIManager } from "../../../Module/UI/UIManager";
import { UIBaseView, UIView } from "../../../Module/UI/UIBaseView";
import { SoundManager } from "../../../Module/Resource/SoundManager";
import { CacheManager } from "../../../Module/Player/CacheManager";
import { CacheKeys } from "../../../Module/Const/CacheKeys";
import { Log } from "../../../../Mono/Module/Log/Log";
import { UIToast } from "../UICommon/UIToast";
import { LangType } from "../../../Module/Const/LangType";
import { I18NKey } from "../../../Module/Const/I18NKey";
import { I18NManager } from "../../../Module/I18N/I18NManager";
import { I18nLabelBinder } from "../../../Module/I18N/I18nLabelBinder";
import { GAME_VERSION } from "../../GameVersion";

// ---------------------------------------------------------------------------
// 设置界面
// ---------------------------------------------------------------------------
// 版式来自 `04_settings.png`（1080x1920），预制体由 `uisetting_src/gen_prefab.py` 生成，
// 结构校验 + 离线渲染见 `uisetting_src/preview_prefab.py`。
//
// 和结算界面（UIGameResultView）的**结构差别**，动手改之前先看一眼：
//   结算界面是"弹窗" —— 根下两个同名 bg（全屏遮罩 + 小底板），靠 win_node/fail_node 让
//   PopupAnim 认出底板；本界面是**整屏页**，根下只有 `mask`（整屏底色）和 `panel`（内容容器），
//   两个名字正好命中 PopupAnim 的默认判据（dimNames / panelNames），所以不用传 dim/panel。
//
// ⚠️ 名字不能改：把 `mask` 改成 `bg` 的话，PopupAnim 的"名字判据"会先命中它，
//   于是**整屏底色被当成底板**去缩放 —— 底图会从 0.72 倍长出来，内容反而不动。
//
// ⚠️ 时序约束和结算界面一样：`UIBaseContainer.setActive(true)` 是
//   onEnable() -> afterOnEnable() -> node.active = true，也就是 **onEnable 跑完节点才 active**。
//   起始姿态必须在 onCreate 里就摆好，否则会先闪一帧成品画面再跳回 0.72 倍。
//
// 设置项行为：
//   音乐 / 音效 -> SoundManager（音量本身就是 0..10，已经在 CacheManager 里持久化）
//   震动 / 提示 -> CacheManager 的 Vibrate / Hint（**没有**消费方，见 writeToggle 的注释）
//   语言（仅英文时）/ 保存进度 / 联系我们 -> 点击只弹提示
//   隐私政策 / 服务条款 -> 打开对应网页
export type SettingRowId =
    "music" | "sound" | "vibrate" | "hint" |
    "lang" | "save" | "contact" | "privacy" | "terms";

interface RowDef
{
    id: SettingRowId;
    /** 预制体里的节点名，改预制体要同步改这里 */
    nodeName: string;
    /** true = 行尾是开关（点一下切状态）；false = 行尾是箭头（点一下进二级页） */
    isToggle: boolean;
    url?: string;
}

const ROWS: RowDef[] = [
    { id: "music",   nodeName: "row_music",   isToggle: true },
    { id: "sound",   nodeName: "row_sound",   isToggle: true },
    { id: "vibrate", nodeName: "row_vibrate", isToggle: true },
    { id: "hint",    nodeName: "row_hint",    isToggle: true },
    { id: "lang",    nodeName: "row_lang",    isToggle: false },
    { id: "save",    nodeName: "row_save",    isToggle: false },
    { id: "contact", nodeName: "row_contact", isToggle: false },
    { id: "privacy", nodeName: "row_privacy", isToggle: false, url: "https://superdaoti.com/privacy" },
    { id: "terms",   nodeName: "row_terms",   isToggle: false, url: "https://superdaoti.com/terms" },
];

/** 旋钮在"开"状态下的局部 x，必须和 gen_prefab.py 的 KNOB_ON_X 一致 */
const KNOB_ON_X: number = 52;
/** 旋钮滑动时长（秒）。比 PopupAnim 的按钮弹出快，开关要跟手 */
const KNOB_SLIDE: number = 0.14;

class ToggleView
{
    public trackOn: Node = null;
    public trackOff: Node = null;
    public knob: Node = null;
    /** 旋钮设计态 y/z，滑动只改 x */
    public knobY: number = 0;
    public knobZ: number = 0;
}

class RowView
{
    public def: RowDef = null;
    public node: Node = null;
    public button: Button = null;
    public toggle: ToggleView = null;
    /** 挂在 Button 上的回调，onDisable 要用同一个引用摘掉 */
    public handler: () => void = null;
}

@UIView("UISettingView")
export class UISettingView extends UIBaseView implements IOnCreate, IOnEnable, IOnDisable
{
    public static readonly PrefabPath: string = "ui/uisetting/prefabs/uiSettingView";

    /** 三个内容面板的节点名（预制体里的直接子节点，见 uiSettingView.prefab 的 panel） */
    private static readonly BLOCK_NAMES: string[] = ["panel_music", "panel_system", "panel_legal"];

    /**
     * 预制体里摆好的面板姿态（位置 + 缩放），只记第一次 —— 节点会被对象池复用，
     * 第二次借出来的姿态可能是上一次动态排版写过的，不能再当"预制体值"。
     */
    private static _prefabPose: Map<string, { x: number; y: number; sx: number; sy: number }> = null;

    private _pop: PopupAnim = null;

    /** 收起动画只允许触发一次：双击不能让 closeSelf() 跑两遍 */
    private _closing: boolean = false;

    private _backButton: Button = null;
    private _rows: RowView[] = null;

    /** 标题 + 9 行文字的静态文案绑定（预制体是 gen_prefab.py 生成的，不能塞 I18NText 组件） */
    private _i18n: I18nLabelBinder = null;

    /** 底部版本号（预制体节点，随 version.json / Tools/version.py bump 变化） */
    private _versionLabel: Label = null;

    public getConstructor()
    {
        return UISettingView;
    }

    public onCreate()
    {
        this._pop = new PopupAnim(this.node, {
            // 返回钮和 9 行都晚底板一拍弹出来，顺便在弹出那 0.42 秒里被禁掉（见 PopupAnim 的注释）
            extraTargets: () => this.popTargets(),
        });
        this._pop.resolve();

        // 首次打开时 onEnable 先于 onLayout，绑定手势前必须拿到版本号节点。
        this._versionLabel = this.node.getChildByPath("panel/versionLabel")?.getComponent(Label);
        this._rows = this.resolveRows();

        // 先记下预制体摆好的面板位置/缩放，再进任何布局 —— 有面板隐藏时 onLayout 会严格按它摆回去
        this.capturePrefabPose();

        // 行文字是左对齐、锚点在左边（x=0），所以加宽只往右长，不会把文字推离图标。
        // 540 = 从文字左边缘到右侧箭头左边缘的可用宽度（行宽 926，图标右边缘 -260，箭头左边缘 341）。
        this._i18n = new I18nLabelBinder(this.node, [
            { path: "panel/title/Text",                        key: I18NKey.Setting_Title },
            { path: "panel/panel_music/row_music/Text",        key: I18NKey.Setting_Music,    maxWidth: 600 },
            { path: "panel/panel_music/row_sound/Text",        key: I18NKey.Setting_Sound,    maxWidth: 600 },
            { path: "panel/panel_music/row_vibrate/Text",      key: I18NKey.Setting_Vibrate,  maxWidth: 600 },
            { path: "panel/panel_music/row_hint/Text",         key: I18NKey.Setting_Hint,     maxWidth: 600 },
            { path: "panel/panel_system/row_lang/Text",        key: I18NKey.Setting_Language, maxWidth: 600 },
            { path: "panel/panel_system/row_save/Text",        key: I18NKey.Setting_Save,     maxWidth: 600 },
            { path: "panel/panel_system/row_contact/Text",     key: I18NKey.Setting_Contact,  maxWidth: 600 },
            { path: "panel/panel_legal/row_privacy/Text",      key: I18NKey.Setting_Privacy,  maxWidth: 600 },
            { path: "panel/panel_legal/row_terms/Text",        key: I18NKey.Setting_Terms,    maxWidth: 600 },
        ]);

        // 赶在第一次渲染之前把起始姿态摆好，见文件头的时序约束
        this._pop.applyStartPose();
    }

    public onLayout(): void
    {
        UIFit.fitBg(this.node, "mask");
        const panel = this.node.getChildByName("panel");
        const area = UIFit.header(this.node, panel.getChildByName("btn_back"), panel.getChildByName("title"));
        this.layoutVersionLabel(area);

        // 有面板在预制体里被隐藏时（比如 panel_system._active = false），
        // **不再按三块的总高度重排**，而是把显示中的面板严格摆回预制体里的位置/缩放。
        // 重排会把 panel_music 顶到标题下面、panel_legal 压到底部，中间还留出隐藏面板那一格，和预制体对不上。
        const nodes: Node[] = [];
        for (const name of UISettingView.BLOCK_NAMES)
        {
            const node = panel.getChildByName(name);
            if (node != null) nodes.push(node);
        }
        const shown: Node[] = [];
        for (const node of nodes)
        {
            if (node.active) shown.push(node);
        }
        if (shown.length < nodes.length)
        {
            this.restorePrefabPose(shown);
            return;
        }

        const blocks: UITransform[] = [];
        for (const node of shown)
        {
            const ut = node.getComponent(UITransform);
            if (ut != null) blocks.push(ut);
        }
        if (blocks.length === 0) return;

        const top = area.headerY - 74;
        const available = top - area.bottom;
        const total = blocks.reduce((sum, item) => sum + item.height, 0);
        const width = Math.max(...blocks.map(item => item.width));
        const scale = Math.min(1.05, (area.right - area.left) / width, Math.max(1, available - 100) / total);
        const space = available - total * scale;
        let y = top - space * 0.23;
        for (const block of blocks)
        {
            const height = block.height * scale;
            block.node.setScale(scale, scale, 1);
            block.node.setPosition((area.left + area.right) / 2, y - height / 2);
            y -= height + space * 0.2;
        }
    }

    /**
     * 底部正中间的版本号：节点在预制体里（panel/versionLabel，Label + Baloo2 字体，锚点在中心）。
     * 这里只按 UIFit.layout 的水平中心 / 底部保留区上沿重新定位（各比例屏、刘海安全区都贴底部居中且不被 Banner 盖住），
     * 并把文案刷成 GameVersion.ts 里的版本号（由 Tools/version.py 根据 version.json 生成）。
     */
    private layoutVersionLabel(area: { left: number; right: number; bottom: number }): void
    {
        if (!this._versionLabel) return;
        this._versionLabel.string = `v${GAME_VERSION}`;
        this._versionLabel.node.setPosition((area.left + area.right) / 2, area.bottom);
    }

    /** 第一次 onCreate 时（节点刚从预制体/对象池借出、还没被任何布局动过）记下三块面板的预制体姿态 */
    private capturePrefabPose(): void
    {
        if (UISettingView._prefabPose != null) return;
        const panel = this.node != null ? this.node.getChildByName("panel") : null;
        if (panel == null) return;

        const pose = new Map<string, { x: number; y: number; sx: number; sy: number }>();
        for (const name of UISettingView.BLOCK_NAMES)
        {
            const node = panel.getChildByName(name);
            if (node == null) continue;
            pose.set(name, { x: node.position.x, y: node.position.y, sx: node.scale.x, sy: node.scale.y });
        }
        UISettingView._prefabPose = pose;
    }

    /** 把显示中的面板摆回预制体里的位置和缩放（对象池复用节点也能保证和预制体一致） */
    private restorePrefabPose(nodes: Node[]): void
    {
        const pose = UISettingView._prefabPose;
        if (pose == null) return;

        // 预制体的坐标是按 1080x1920 画布摆的（画布中心即 y=0）。
        // 瘦长屏（高/宽 > 1920/1080）时页面分辨率高度会大于 1920，屏幕比画布多出来的高度
        // 一半在顶、一半在底；把面板整组往下挪"多出来的那一半"，保持和预制体一致的顶距。
        // 16:9 及更宽的屏 offset = 0，坐标和预制体完全一致。
        const height = UIManager.instance != null && UIManager.instance.resolution != null
            ? UIManager.instance.resolution.y : 1920;
        const extraTop = Math.max(0, height - 1920) / 2;

        for (const node of nodes)
        {
            const home = pose.get(node.name);
            if (home == null) continue;
            node.setScale(home.sx, home.sy, node.scale.z);
            node.setPosition(home.x, home.y + extraTop, node.position.z);
        }
    }

    // APK 快速点击三次后，第四次按住三秒。编辑器预览单击打开。
    private taps = 0;
    private releasedAt = 0;
    private pressedAt = 0;
    private holdTimer: ReturnType<typeof setTimeout> = null;

    private resetGM(): void {
        clearTimeout(this.holdTimer);
        this.taps = this.pressedAt = 0;
    }

    private openGM(): void {
        if (!this._closing && this.node.activeInHierarchy && UIGMView.allowed())
            UIManager.instance.openBox(UIGMView, UIGMView.PrefabPath);
    }

    private gmDown(): void {
        // const now = Date.now();
        // const gap = now - this.releasedAt;
        // if (this.pressedAt || gap > 400) this.resetGM();
        // this.pressedAt = now;
        // if (this.taps === 3) {
        //     this.holdTimer = setTimeout(() => {
                this.resetGM()
                this.openGM();
        //     }, 3000);
        // }
    }

    private gmUp(): void {
        // const now = Date.now();
        // if (!this.pressedAt || this.taps === 3 || now - this.pressedAt > 400) return this.resetGM();
        // this.pressedAt = 0;
        // this.releasedAt = now;
        // this.taps++;
    }

    public onEnable()
    {
        this._closing = false;

        // 先把开关摆到存档里的状态，再播动画 —— 反过来的话会先看到全"开"再跳回去
        this._i18n?.enable();
        this.refreshAll();

        const ver = this._versionLabel?.node;
        if (ver && UIGMView.editorPreview) {
            ver.on(Node.EventType.TOUCH_END, this.openGM, this);
        } else if (ver && UIGMView.allowed()) {
            ver.on(Node.EventType.TOUCH_START, this.gmDown, this);
            ver.on(Node.EventType.TOUCH_END, this.gmUp, this);
            ver.on(Node.EventType.TOUCH_CANCEL, this.resetGM, this);
        }
        this.bindButtons();
        this._pop.playShow();
    }

    public onDisable()
    {
        this._pop.stop();
        this.resetGM();
        this._versionLabel?.node.targetOff(this);
        this.unbindButtons();
        this._i18n?.disable();
        this._pop.resetPose();
    }

    // -----------------------------------------------------------------------
    // 关闭
    // -----------------------------------------------------------------------

    /**
     * 收起动画 + 关掉自己。
     *
     * 覆盖 `closeSelf()` 而不是另开一个方法，是为了让**所有**关闭路径都带上动画：
     * 返回钮、`onInputKeyBack()`（安卓返回键，基类实现会调 closeSelf）、
     * 以及外面 `UIManager.closeWindow(UISettingView)`。
     */
    public async closeSelf(): Promise<void>
    {
        if (this._closing) return;
        this._closing = true;

        // 节点已经被停用时不要再等动画（tween 不会跑，等下去就永远关不掉）
        if (this._pop != null && this.node != null && this.node.activeInHierarchy)
        {
            await this._pop.playHideAsync();
        }
        return super.closeSelf();
    }

    // -----------------------------------------------------------------------
    // 按钮
    // -----------------------------------------------------------------------

    /**
     * 挂按钮回调。
     *
     * ⚠️ 用"已解析出来的节点 + getComponent(Button)"，**不用**
     *   `this.addComponent<UIButton>(UIButton, "panel/row_music")` ——
     *   按路径解析走 getChildByPath，它按名字逐级找，而这里 9 个行节点的父节点都叫
     *   `panel_music` / `panel_system` / `panel_legal` 三个不同名字，路径要写得很长；
     *   一旦预制体改了层级，路径就静默失效（Log.error 之后按钮点不动）。
     *   直接拿 onCreate 里已经解析好的节点更稳。
     */
    private bindButtons()
    {
        this.unbindButtons();

        const backNode = this.node != null ? this.node.getChildByPath("panel/btn_back") : null;
        this._backButton = backNode != null ? backNode.getComponent(Button) : null;
        if (this._backButton != null)
        {
            this._backButton.node.on(Button.EventType.CLICK, this.onClickBack, this);
        }

        const rows = this.rowViews();
        for (let i = 0; i < rows.length; i++)
        {
            const row = rows[i];
            if (row.button == null) continue;
            if (row.handler == null) row.handler = () => this.onClickRow(row);
            row.button.node.on(Button.EventType.CLICK, row.handler, this);
        }
    }

    private unbindButtons()
    {
        if (this._backButton != null)
        {
            this._backButton.node.off(Button.EventType.CLICK, this.onClickBack, this);
        }
        this._backButton = null;

        const rows = this.rowViews();
        for (let i = 0; i < rows.length; i++)
        {
            const row = rows[i];
            if (row.button == null || row.handler == null) continue;
            row.button.node.off(Button.EventType.CLICK, row.handler, this);
        }
    }

    private onClickBack()
    {
        if (SoundManager.instance != null) 
            SoundManager.instance.playSound(SoundManager.SFX_CLICK);
        this.closeSelf();
    }

    private onClickRow(row: RowView)
    {
        if (SoundManager.instance != null) 
            SoundManager.instance.playSound(SoundManager.SFX_CLICK);
        if (row.def.isToggle)
        {
            const next = !this.readToggle(row.def.id);
            this.writeToggle(row.def.id, next);
            this.applyToggle(row, next, true);
            return;
        }

        if (row.def.url)
        {
            sys.openURL(row.def.url);
            return;
        }

        // 仅英文模式下点击语言行显示“敬请期待”，关闭后恢复中英切换。
        if (row.def.id === "lang")
        {
            if (I18NManager.ENGLISH_ONLY)
            {
                UIToast.showToast(I18NManager.instance.t(I18NKey.Setting_Toast_ComingSoon));
                return;
            }
            this.toggleLanguage();
            return;
        }

        Log.warning("[UISettingView] 行 " + row.def.id + " 还没有对应界面");
        UIToast.showToast(I18NManager.instance.t(I18NKey.Setting_Toast_ComingSoon));
    }

    /**
     * 中/英互切。
     *
     * ⚠️ 切完不用手动刷这 10 个 Label —— `I18nLabelBinder` 订阅了语言变更事件，
     *    `switchLanguage` 会在文案表加载完成后广播，绑定的 Label 自己会重设。
     *    这里只负责弹提示（提示本身要用**切换后**的语言）。
     */
    private async toggleLanguage(): Promise<void>
    {
        const mgr = I18NManager.instance;
        if (mgr == null) return;

        const next = mgr.otherLangType;
        await mgr.switchLanguage(next);

        const langName = next === LangType.Chinese ? "中文" : "English";
        UIToast.showToast(mgr.tf(I18NKey.Setting_Lang_Switched, langName));
    }

    // -----------------------------------------------------------------------
    // 开关状态
    // -----------------------------------------------------------------------

    /** 读存档。读不到就按"开"处理 —— 默认静音比默认有声音更让人意外 */
    private readToggle(id: SettingRowId): boolean
    {
        switch (id)
        {
            case "music":
            {
                const sm = SoundManager.instance;
                return sm != null ? sm.MusicVolume > 0 : true;
            }
            case "sound":
            {
                const sm = SoundManager.instance;
                return sm != null ? sm.SoundVolume > 0 : true;
            }
            case "vibrate":
                return this.readFlag(CacheKeys.Vibrate);
            case "hint":
                return this.readFlag(CacheKeys.Hint);
            default:
                return true;
        }
    }

    private writeToggle(id: SettingRowId, on: boolean)
    {
        switch (id)
        {
            case "music":
            {
                // 音量是 0..10 的整数，SoundManager 自己会写 CacheKeys.MusicVolume
                const sm = SoundManager.instance;
                if (sm != null) sm.setMusicVolume(on ? SoundManager.DEFAULTVALUE : 0);
                break;
            }
            case "sound":
            {
                const sm = SoundManager.instance;
                if (sm != null) sm.setSoundVolume(on ? SoundManager.DEFAULTVALUE : 0);
                break;
            }
            case "vibrate":
                // ⚠️ 震动/提示在工程里**没有任何消费方**（没有震动 API，也没有提示功能）。
                //    这里只把玩家意愿存下来，别的地方要用了直接读这两个 key；
                //    在此之前，开关"能记住"但"不产生行为"。
                this.writeFlag(CacheKeys.Vibrate, on);
                break;
            case "hint":
                this.writeFlag(CacheKeys.Hint, on);
                break;
        }
    }

    private readFlag(key: string): boolean
    {
        const cm = CacheManager.instance;
        return cm != null ? cm.getInt(key, 1) !== 0 : true;
    }

    private writeFlag(key: string, on: boolean)
    {
        const cm = CacheManager.instance;
        if (cm != null) cm.setInt(key, on ? 1 : 0);
    }

    /** 把所有开关摆到存档状态（不带动画）。onEnable 里调 */
    private refreshAll()
    {
        const rows = this.rowViews();
        for (let i = 0; i < rows.length; i++)
        {
            const row = rows[i];
            if (!row.def.isToggle) continue;
            this.applyToggle(row, this.readToggle(row.def.id), false);
        }
    }

    /**
     * 摆开关的视觉状态。
     *
     * 轨道是**两个叠在同一位置的节点**（track_on / track_off），靠 active 切换，
     * 不是运行时换 spriteFrame —— 换图要按 uuid 加载，uuid 一旦被重新导入就变。
     */
    private applyToggle(row: RowView, on: boolean, animate: boolean)
    {
        const t = row.toggle;
        if (t == null) return;

        if (t.trackOn != null) t.trackOn.active = on;
        if (t.trackOff != null) t.trackOff.active = !on;
        if (t.knob == null) return;

        const targetX = on ? KNOB_ON_X : -KNOB_ON_X;

        // 先停旧 tween 再摆位置：顺序反了的话上一轮还在跑的 tween 会覆盖掉刚摆好的姿态
        Tween.stopAllByTarget(t.knob);

        if (!animate)
        {
            t.knob.setPosition(targetX, t.knobY, t.knobZ);
            return;
        }

        tween(t.knob)
            .to(KNOB_SLIDE, { position: new Vec3(targetX, t.knobY, t.knobZ) }, { easing: "quadOut" })
            .start();
    }

    // -----------------------------------------------------------------------
    // 节点取用
    // -----------------------------------------------------------------------

    /** 懒解析。预制体结构变了要在这里同步改（节点名见 gen_prefab.py 的 ROWS） */
    private rowViews(): RowView[]
    {
        if (this._rows == null) this._rows = this.resolveRows();
        return this._rows;
    }

    private resolveRows(): RowView[]
    {
        const result: RowView[] = [];
        if (this.node == null) return result;

        const panel = this.node.getChildByPath("panel");
        if (panel == null)
        {
            Log.error("[UISettingView] 预制体里找不到 panel 节点");
            return result;
        }

        for (let i = 0; i < ROWS.length; i++)
        {
            const def = ROWS[i];
            const node = this.findRowNode(panel, def.nodeName);
            if (node == null)
            {
                Log.error("[UISettingView] 预制体里找不到行节点 " + def.nodeName);
                continue;
            }

            const row = new RowView();
            row.def = def;
            row.node = node;
            row.button = node.getComponent(Button);

            if (def.isToggle)
            {
                const toggleNode = node.getChildByName("toggle");
                if (toggleNode != null)
                {
                    const t = new ToggleView();
                    t.trackOn = toggleNode.getChildByName("track_on");
                    t.trackOff = toggleNode.getChildByName("track_off");
                    t.knob = toggleNode.getChildByName("knob");
                    if (t.knob != null)
                    {
                        t.knobY = t.knob.position.y;
                        t.knobZ = t.knob.position.z;
                    }
                    row.toggle = t;
                }
            }

            result.push(row);
        }
        return result;
    }

    /**
     * 行节点在三个面板之一里，面板名不确定时就遍历一层。
     * 直接 `panel.getChildByName(name)` 找不到 —— 行不是 panel 的直接子节点。
     */
    private findRowNode(panel: Node, name: string): Node
    {
        const children = panel.children;
        for (let i = 0; i < children.length; i++)
        {
            const found = children[i].getChildByName(name);
            if (found != null) return found;
        }
        return null;
    }

    /** 晚一拍弹出、动画期间禁用的节点：返回钮 + 当前显示的面板里的行 */
    private popTargets(): Node[]
    {
        const result: Node[] = [];
        if (this._backButton != null) result.push(this._backButton.node);

        const rows = this.rowViews();
        for (let i = 0; i < rows.length; i++)
        {
            const node = rows[i].node;
            // 隐藏面板（panel_system）里的行不参与弹出动画：它们本来就不显示，
            // 拉进来只会往隐藏节点上写缩放、还白白参与"动画期间禁用按钮"。
            // 注意不能用 node.activeInHierarchy —— playShow 是在 onEnable 里调的，
            // 那时页面根节点自己还没 active，整棵树都会判成不可见。
            if (node != null && this.isShown(node)) result.push(node);
        }
        return result;
    }

    /** 节点自身及到本页面根节点之间的所有祖先都处于激活状态（不检查根节点自己） */
    private isShown(node: Node): boolean
    {
        let cur: Node = node;
        while (cur != null && cur !== this.node)
        {
            if (!cur.active) return false;
            cur = cur.parent;
        }
        return true;
    }
}
