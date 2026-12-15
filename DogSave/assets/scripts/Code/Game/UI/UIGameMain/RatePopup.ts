import {
    Button,
    Label,
    Node,
    Prefab,
    UIOpacity,
    UITransform,
    instantiate,
    native,
    sys,
    tween,
    v3,
} from "cc";
import { CacheManager } from "../../../Module/Player/CacheManager";
import { I18NKey } from "../../../Module/Const/I18NKey";
import { LangType } from "../../../Module/Const/LangType";
import { I18NManager } from "../../../Module/I18N/I18NManager";
import { ResourceManager } from "../../../Module/Resource/ResourceManager";
import { UIFit } from "../../../Module/UI/UIFit";

/**
 * 引导评价弹窗（第 4 关过关后，叠在结算界面上出现）。
 *
 * 界面本体是预制体 `assets/assetsPackage/ui/uiresult/prefabs/uiRatePopup.prefab`
 * —— 在编辑器里可以直接打开调布局、改配色、换图。这个类只做四件事：
 *   1) 加载 + 实例化，挂到结算界面根节点下面；
 *   2) 按当前语言刷新标题和两个按钮的文案；
 *   3) 播入场 / 收起动画；
 *   4) 按钮回调 —— 五星走 Google Play 评价接口，1-4 星和关闭钮都只是收起。
 *
 * 层级：挂着的位置是**结算界面的根节点**，同层里后添加的盖在上面，
 * 结算界面 setActive(false) 时它跟着一起消失，不会留个孤儿遮罩挡住主界面。
 */
export class RatePopup
{
    /** 只弹一次用的缓存键。玩家重复打第 4 关不该每次都弹评价 */
    private static readonly KEY_SHOWN: string = "RatePopupShown";

    /**
     * prefab 路径。前半段决定 bundle：`ui/uiresult/...` → bundle `ui_uiresult`
     * （规则见 ResourceManager.getBundleAndAssetName），后面是 bundle 内的相对路径。
     */
    private static readonly PREFAB_PATH: string = "ui/uiresult/prefabs/uiRatePopup";

    private static _root: Node = null;

    /** 本期是否已经展示过（不管是点了按钮还是点了关闭） */
    public static get hasShown(): boolean
    {
        return CacheManager.instance.getInt(RatePopup.KEY_SHOWN, 0) > 0;
    }

    /**
     * 弹出评价引导。
     *
     * @param parent 挂到哪个节点下（传结算界面的根节点）
     * @param force  仅预览，不读取或写入正式游戏的弹窗次数
     * @param language  预览时可以单独指定弹窗语言
     */
    public static async show(parent: Node, force = false, language = I18NManager.instance?.curLangType): Promise<void>
    {
        if (parent == null || !parent.isValid) return;
        if (!force && RatePopup.hasShown) return;
        if (RatePopup._root != null && RatePopup._root.isValid) return;

        const prefab = await ResourceManager.instance.loadAsync(Prefab, RatePopup.PREFAB_PATH);
        if (prefab == null)
        {
            console.warn("[RatePopup] prefab 加载失败:", RatePopup.PREFAB_PATH);
            return;
        }

        if (!force) CacheManager.instance.setInt(RatePopup.KEY_SHOWN, 1);

        const root = instantiate(prefab);
        root.name = "RatePopup";
        root.layer = parent.layer;
        parent.addChild(root);
        root.setPosition(0, 0, 0);

        RatePopup._root = root;
        RatePopup.onLayout(parent);
        RatePopup.bindButtons(root);
        RatePopup.applyI18N(root, language);
        RatePopup.playShow(root);
    }

    /** 异步打开和结算页尺寸变化时共用。动画单独控制 card 的缩放。 */
    public static onLayout(parent: Node): void
    {
        const root = RatePopup._root;
        if (!root?.isValid || root.parent !== parent) return;

        const area = UIFit.layout(parent);
        const sx = parent.scale.x;
        // 连同突出卡片上沿的徽章一起居中，为入场回弹留出空间。
        const card = root.getChildByName("card");
        const panel = card.getComponent(UITransform);
        const medal = card.getChildByName("medal");
        const top = Math.max(panel.height / 2, medal.position.y + medal.getComponent(UITransform).height / 2);
        const height = top + panel.height / 2;
        const scale = Math.min(1, (area.right - area.left) * sx / (panel.width * 1.06),
            area.height / (height * 1.06));
        root.setScale(scale / sx, scale, 1);
        card.setPosition((area.left + area.right) * sx / (2 * scale),
            area.centerY / scale - (top - panel.height / 2) / 2, 0);

        // 遮罩和拦截点击的区域跟随整屏背景，避免长屏两端露出底层按钮。
        const screen = parent.getChildByName("bg").getComponent(UITransform);
        root.getComponent(UITransform).setContentSize(screen.width / scale, screen.height / scale);
        root.getChildByName("bg").getComponent(UITransform).setContentSize(screen.width / scale, screen.height / scale);
    }

    // -----------------------------------------------------------------------
    // 绑定
    // -----------------------------------------------------------------------

    private static child(root: Node, path: string): Node
    {
        let cur: Node = root;
        const parts = path.split("/");
        for (let i = 0; i < parts.length; i++)
        {
            if (cur == null) return null;
            cur = cur.getChildByName(parts[i]);
        }
        return cur;
    }

    private static bindButtons(root: Node): void
    {
        // 五星：唤起 Google Play 的系统评价浮层，然后收起自己
        const btn5 = RatePopup.child(root, "card/btn_5star");
        if (btn5 != null) btn5.on(Button.EventType.CLICK, () => {
            RatePopup.requestPlayReview();
            RatePopup.close();
        });

        // 1-4 星：不引去商店，直接收起（把不满留在游戏内）
        const btnLow = RatePopup.child(root, "card/btn_low");
        if (btnLow != null) btnLow.on(Button.EventType.CLICK, () => RatePopup.close());

        // 右上角关闭钮：那个圆形叉号是画在 card 底图上的，点击区是这个小节点
        const btnClose = RatePopup.child(root, "card/btn_close");
        if (btnClose != null) btnClose.on(Button.EventType.CLICK, () => RatePopup.close());
    }

    // -----------------------------------------------------------------------
    // 文案
    // -----------------------------------------------------------------------

    private static applyI18N(root: Node, language: LangType): void
    {
        const set = (path: string, key: I18NKey, chinese: string, english: string) => {
            const label = root.getChildByPath("card/" + path)?.getComponent(Label);
            if (!label) return;
            if (language === LangType.Chinese) {
                // 预制体的英文字体不含中文字形。
                label.useSystemFont = true;
                label.isBold = true;
                label.string = chinese;
            } else {
                label.string = RatePopup.text(key, english);
            }
        };
        set("title", I18NKey.Rate_Title, "请评价我们！", "Please Rate Us!");
        set("btn_low/txt", I18NKey.Rate_Btn_Star14, "1-4 星", "1-4 stars");
        set("btn_5star/txt", I18NKey.Rate_Btn_Star5, "5 星", "5 stars");
    }

    /** 取文案；表里还没这一条时退回默认值，不至于弹个空标签 */
    private static text(key: I18NKey, fallback: string): string
    {
        if (I18NManager.instance == null) return fallback;
        const s = I18NManager.instance.t(key);
        return (s == null || s.length === 0 || s === String(key)) ? fallback : s;
    }

    // -----------------------------------------------------------------------
    // 动画
    // -----------------------------------------------------------------------

    /** 入场：和 PopupAnim 的"过冲再回落"同一套手感（先冲到 1.06 再坐回 1） */
    private static playShow(root: Node): void
    {
        const card = root.getChildByName("card");
        if (card == null) return;

        const opacity = card.getComponent(UIOpacity);
        if (opacity != null)
        {
            opacity.opacity = 0;
            tween(opacity).to(0.12, { opacity: 255 }).start();
        }

        card.setScale(v3(0.72, 0.72, 1));
        tween(card)
            .to(0.16, { scale: v3(1.06, 1.06, 1) }, { easing: "quadOut" })
            .to(0.12, { scale: v3(1, 1, 1) }, { easing: "sineInOut" })
            .start();
    }

    public static close(): void
    {
        const root = RatePopup._root;
        RatePopup._root = null;
        if (root == null || !root.isValid) return;

        const card = root.getChildByName("card");
        if (card == null)
        {
            root.destroy();
            return;
        }

        const opacity = card.getComponent(UIOpacity);
        tween(card)
            .to(0.1, { scale: v3(0.86, 0.86, 1) }, { easing: "quadIn" })
            .call(() => { if (root.isValid) root.destroy(); })
            .start();
        if (opacity != null) tween(opacity).to(0.1, { opacity: 0 }).start();
    }

    // -----------------------------------------------------------------------
    // 原生
    // -----------------------------------------------------------------------

    /**
     * 唤起 Google Play 的系统评价浮层。
     *
     * 只有 **Google Play 安装的正式包** 才会真的弹 —— 侧载 / debug 包会静默失败，
     * 这是 API 行为，不是没接上。另外它有配额（同一用户短期内调多次可能不显示），
     * 所以不能把这个当成"点了一定弹"的按钮来设计。
     */
    public static requestPlayReview(): void
    {
        if (!sys.isNative || sys.platform !== sys.Platform.ANDROID) return;
        try
        {
            native.reflection.callStaticMethod(
                "com/cocos/game/AppActivity", "requestInAppReview", "()V");
        }
        catch (e)
        {
            console.warn("[RatePopup] 唤起原生评价失败:", e);
        }
    }
}
