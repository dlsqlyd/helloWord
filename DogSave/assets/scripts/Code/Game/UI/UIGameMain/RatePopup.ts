import {
    BlockInputEvents,
    Button,
    Color,
    Label,
    LabelOutline,
    Node,
    Sprite,
    SpriteFrame,
    UIOpacity,
    UITransform,
    native,
    resources,
    sys,
    tween,
    v3,
} from "cc";
import { CacheManager } from "../../../Module/Player/CacheManager";
import { I18NKey } from "../../../Module/Const/I18NKey";
import { I18NManager } from "../../../Module/I18N/I18NManager";

/**
 * 引导评价弹窗（第 4 关过关后，叠在结算界面上出现）。
 *
 * 为什么**用代码搭**而不是做成预制体：
 *   · 整个界面只有"一张卡片 + 两行字 + 两个按钮"，手写 prefab 的 JSON（要维护
 *     cc.UITransform / cc.Sprite / cc.Label 的引用序号）比这里 200 行 TS 更容易出错；
 *   · 图片走 resources 动态加载，改美术不用碰预制体与 uuid。
 *
 * 层级：节点挂在**结算界面的根节点**下面并排在最后 —— 同层里后添加的盖在上面，
 * 结算界面 setActive(false) 时它跟着一起消失，不会留个孤儿遮罩挡住主界面。
 *
 * 资源：`assets/resources/ui/rate/` 下三张图（卡片 / 绿色主按钮 / 橙色次按钮），
 * 图里都不含文字，文案走 I18N，中英文各一套。
 */
export class RatePopup
{
    /** 只弹一次用的缓存键。玩家重复打第 4 关不该每次都弹评价 */
    private static readonly KEY_SHOWN: string = "RatePopupShown";

    private static readonly CARD_W: number = 720;
    private static readonly CARD_H: number = 861;
    private static readonly BTN_W: number = 440;
    private static readonly BTN_H: number = 160;

    /** 卡片右上角那个圆形关闭钮在**图片**里的位置，换算成以卡片中心为原点的坐标 */
    private static readonly CLOSE_POS = v3(277, 348, 0);
    private static readonly CLOSE_SIZE: number = 120;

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
     * @param force  忽略"只弹一次"，调试用
     */
    public static async show(parent: Node, force: boolean = false): Promise<void>
    {
        if (parent == null || !parent.isValid) return;
        if (!force && RatePopup.hasShown) return;
        if (RatePopup._root != null && RatePopup._root.isValid) return;

        const frames = await RatePopup.loadFrames();
        if (frames == null) return;

        CacheManager.instance.setInt(RatePopup.KEY_SHOWN, 1);
        RatePopup._root = RatePopup.build(parent, frames[0], frames[1], frames[2]);
    }

    // -----------------------------------------------------------------------
    // 资源
    // -----------------------------------------------------------------------

    private static loadSpriteFrame(path: string): Promise<SpriteFrame>
    {
        return new Promise<SpriteFrame>((resolve) => {
            resources.load(path, SpriteFrame, (err, asset: SpriteFrame) => {
                if (err != null || asset == null)
                {
                    console.warn("[RatePopup] 加载失败:", path, err);
                    resolve(null);
                    return;
                }
                resolve(asset);
            });
        });
    }

    private static async loadFrames(): Promise<SpriteFrame[]>
    {
        const card = await RatePopup.loadSpriteFrame("ui/rate/rate_card/spriteFrame");
        const main = await RatePopup.loadSpriteFrame("ui/rate/rate_btn_main/spriteFrame");
        const sub = await RatePopup.loadSpriteFrame("ui/rate/rate_btn_sub/spriteFrame");
        if (card == null || main == null || sub == null) return null;
        return [card, main, sub];
    }

    // -----------------------------------------------------------------------
    // 组装
    // -----------------------------------------------------------------------

    private static label(parent: Node, text: string, size: number, color: Color, bold: boolean, y: number): Label
    {
        const node = new Node("label");
        parent.addChild(node);
        node.setPosition(0, y, 0);

        const tf = node.addComponent(UITransform);
        tf.setContentSize(RatePopup.CARD_W - 80, size + 12);

        const lb = node.addComponent(Label);
        lb.useSystemFont = true;
        lb.fontFamily = "Arial";
        lb.fontSize = size;
        lb.lineHeight = size + 8;
        lb.isBold = bold;
        lb.color = color;
        lb.horizontalAlign = Label.HorizontalAlign.CENTER;
        lb.verticalAlign = Label.VerticalAlign.CENTER;
        lb.overflow = Label.Overflow.NONE;
        lb.string = text;
        return lb;
    }

    private static build(parent: Node, card: SpriteFrame, mainBtn: SpriteFrame, subBtn: SpriteFrame): Node
    {
        const root = new Node("RatePopup");
        root.layer = parent.layer;
        parent.addChild(root);
        root.setPosition(0, 0, 0);

        // 铺满父节点的一块透明区域，负责吃掉点击，防止点到下面的结算按钮
        const parentTf = parent.getComponent(UITransform);
        const w = (parentTf != null && parentTf.width > 0) ? parentTf.width : 1080;
        const h = (parentTf != null && parentTf.height > 0) ? parentTf.height : 1920;
        root.addComponent(UITransform).setContentSize(w, h);
        root.addComponent(BlockInputEvents);

        // ---- 卡片 ----
        const cardNode = new Node("card");
        root.addChild(cardNode);
        cardNode.addComponent(UITransform).setContentSize(RatePopup.CARD_W, RatePopup.CARD_H);
        const cardSprite = cardNode.addComponent(Sprite);
        cardSprite.sizeMode = Sprite.SizeMode.CUSTOM;
        cardSprite.spriteFrame = card;

        const cardOpacity = cardNode.addComponent(UIOpacity);
        cardOpacity.opacity = 0;

        // ---- 文案 ----
        const title = RatePopup.label(cardNode, RatePopup.text(I18NKey.Rate_Title, "感谢评价我们"),
            58, new Color(255, 138, 30, 255), true, 200);
        const titleOutline = title.node.addComponent(LabelOutline);
        titleOutline.color = new Color(122, 59, 18, 255);
        titleOutline.width = 5;

        RatePopup.label(cardNode, RatePopup.text(I18NKey.Rate_Desc, "如果玩得开心，给个五星鼓励吧～"),
            34, new Color(138, 90, 43, 255), false, 100);

        // ---- 按钮 ----
        // 五星按钮要把「5 星」写出来（光五个星号玩家不知道点了会发生什么）
        RatePopup.button(cardNode, mainBtn, RatePopup.text(I18NKey.Rate_Btn_Star5, "★★★★★  5 星"),
            42, new Color(255, 255, 255, 255), new Color(26, 105, 20, 255), -75, () => {
                RatePopup.requestPlayReview();
                RatePopup.close();
            });

        RatePopup.button(cardNode, subBtn, RatePopup.text(I18NKey.Rate_Btn_Star14, "1-4 星"),
            44, new Color(122, 59, 18, 255), null, -282, () => {
                // 低分不引去商店：直接收起，把不满留在游戏内
                RatePopup.close();
            });

        // ---- 关闭 ----
        const closeNode = new Node("btnClose");
        cardNode.addChild(closeNode);
        closeNode.setPosition(RatePopup.CLOSE_POS);
        closeNode.addComponent(UITransform).setContentSize(RatePopup.CLOSE_SIZE, RatePopup.CLOSE_SIZE);
        const closeBtn = closeNode.addComponent(Button);
        closeBtn.transition = Button.Transition.SCALE;
        closeBtn.zoomScale = 1.1;
        closeNode.on(Button.EventType.CLICK, () => RatePopup.close());

        // ---- 弹出动画：和 PopupAnim 的"过冲再回落"同一套手感 ----
        cardNode.setScale(v3(0.72, 0.72, 1));
        tween(cardOpacity).to(0.12, { opacity: 255 }).start();
        tween(cardNode)
            .to(0.16, { scale: v3(1.06, 1.06, 1) }, { easing: "quadOut" })
            .to(0.12, { scale: v3(1, 1, 1) }, { easing: "sineInOut" })
            .start();

        return root;
    }

    private static button(
        parent: Node, frame: SpriteFrame, text: string,
        fontSize: number, textColor: Color, outlineColor: Color, y: number, onClick: () => void): Node
    {
        const node = new Node("button");
        parent.addChild(node);
        node.setPosition(0, y, 0);
        node.addComponent(UITransform).setContentSize(RatePopup.BTN_W, RatePopup.BTN_H);

        const sp = node.addComponent(Sprite);
        sp.sizeMode = Sprite.SizeMode.CUSTOM;
        sp.spriteFrame = frame;

        const lb = RatePopup.label(node, text, fontSize, textColor, true, 6);
        lb.node.getComponent(UITransform).setContentSize(RatePopup.BTN_W - 40, fontSize + 12);
        if (outlineColor != null)
        {
            const ol = lb.node.addComponent(LabelOutline);
            ol.color = outlineColor;
            ol.width = 4;
        }

        const btn = node.addComponent(Button);
        btn.transition = Button.Transition.SCALE;
        btn.zoomScale = 1.06;
        node.on(Button.EventType.CLICK, onClick);
        return node;
    }

    // -----------------------------------------------------------------------
    // 收起 / 原生调用
    // -----------------------------------------------------------------------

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

        // 收起期间不能再点（按钮已经没反应，因为马上销毁），直接掐掉输入
        const block = root.getComponent(BlockInputEvents);
        if (block != null) block.enabled = true;

        const opacity = card.getComponent(UIOpacity);
        tween(card)
            .to(0.1, { scale: v3(0.86, 0.86, 1) }, { easing: "quadIn" })
            .call(() => { if (root.isValid) root.destroy(); })
            .start();
        if (opacity != null) tween(opacity).to(0.1, { opacity: 0 }).start();
    }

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

    /** 取文案；表里还没这一条时退回默认值，不至于弹个空标签 */
    private static text(key: I18NKey, fallback: string): string
    {
        if (I18NManager.instance == null) return fallback;
        const s = I18NManager.instance.t(key);
        return (s == null || s.length === 0 || s === String(key)) ? fallback : s;
    }
}
