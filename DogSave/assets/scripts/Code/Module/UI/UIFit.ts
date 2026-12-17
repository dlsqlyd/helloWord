import { Color, native, Node, screen, Sprite, sys, UITransform, view } from "cc";
import { UIManager } from "./UIManager";

/**
 * 屏幕适配的小工具。
 *
 * 背景：01–07 页的预制体是按"设计稿宽 → 1080、设计稿高 → 1920"两轴各算各的摆出来的，
 * 在 9:16 上会比设计稿宽 10~16%（圆按钮变椭圆）。改成把页面根节点横向压缩
 * `k = (16/9) × (设计稿宽 / 设计稿高)`，压缩完整个页面就是设计稿的等比放大。
 * 根节点缩放不碰任何脚本里的坐标，所以运行时代码不用改。
 */
export class UIFit
{
    /** 按 1080 设计宽度为底部常驻 Banner 和控件四周留白，不绘制广告底板。 */
    private static readonly BANNER_SPACE = 170;
    private static readonly EDGE_GAP = 44;

    /** SHOW_ALL 的安全区可超出设计稿范围。使用非对称边距，转为页面中心坐标。 */
    public static layout(root: Node)
    {
        const safe = sys.getSafeAreaRect(false);
        const visible = view.getVisibleSize();
        const cx = visible.width / 2;
        const cy = visible.height / 2;
        const margin = UIFit.EDGE_GAP;
        const sx = root.scale.x || 1;
        const top = safe.yMax - cy - margin;
        const safeBottom = safe.yMin - cy;
        const bottom = safeBottom + UIFit.BANNER_SPACE + margin;
        const left = (safe.xMin - cx + margin) / sx;
        const right = (safe.xMax - cx - margin) / sx;
        const headerY = top - 73.45;
        const playY = bottom - margin + safe.height * 0.075 + 120.65;
        return { top, bottom, safeBottom, left, right, height: top - bottom, headerY, playY,
            centerY: (top + bottom) / 2, margin };
    }

    /** 原生广告高度换算为游戏坐标。仅在布局或广告显隐变化时读取。 */
    public static gameBannerHeight(): number
    {
        if (sys.isNative && sys.platform === sys.Platform.ANDROID)
        {
            try
            {
                const px = native.reflection.callStaticMethod(
                    "com/cocos/game/AdMobBridge", "getBannerHeightPx", "()I");
                if (px > 0) return px / view.getScaleY();
            }
            catch {
                // 兼容只热更新了脚本、尚未更新原生广告接口的包。
            }
        }
        return 0;
    }

    /** 关卡的道具角标与广告之间只保留 8dp，其他页面沿用各自的按钮间距。 */
    public static gameToolsBottom(safeBottom: number): number
    {
        const scale = view.getScaleY();
        const bannerDp = 50;
        const gapDp = 8;
        if (sys.isNative && sys.platform === sys.Platform.ANDROID)
        {
            const height = this.gameBannerHeight();
            if (!height) return safeBottom + UIFit.BANNER_SPACE * (1 + gapDp / bannerDp);
            // 广告和安全区都从窗口底边算起，取更高的边界，避免叠加两次。
            const adTop = height - screen.windowSize.height / (2 * scale);
            return Math.max(safeBottom, adTop) + height * gapDp / bannerDp;
        }

        // 缩小网页预览时，模拟广告最多按 360 宽手机折算，避免窗口越窄棋盘越小。
        // 原生端保留真实广告高度，手势区仍由安全区处理。
        const unitsPerDp = screen.devicePixelRatio / scale;
        return safeBottom + (bannerDp + gapDp) * (sys.isBrowser ? Math.min(unitsPerDp, 1080 / 360) : unitsPerDp);
    }

    /** 子页的返回键贴安全区左侧，标题在余下空间内居中。 */
    public static header(root: Node, back: Node, title: Node)
    {
        const area = UIFit.layout(root);
        const { left, right, headerY } = area;
        const backWidth = back.getComponent(UITransform).width;
        const space = backWidth + 16;
        const scale = Math.min(1, (right - left - space) / title.getComponent(UITransform).width);
        back.setPosition(left + backWidth / 2, headerY);
        title.setScale(scale, scale, 1);
        title.setPosition((left + right + space) / 2, headerY);
        return area;
    }

    /** 普通页面整图铺满。关卡页要让地垫与暂存位对齐，只延展墙顶和地板。 */
    public static fitBg(root: Node, path: string, boardOffsetY = 0): void
    {
        if (root == null) return;
        const bg = root.getChildByPath(path);
        if (bg == null) return;
        const ut = bg.getComponent(UITransform);
        if (ut == null) return;

        const res = UIManager.instance != null ? UIManager.instance.resolution : null;
        const w = res != null ? res.x : 1080;
        const h = res != null ? res.y : 1920;

        // 抵消**直接父节点**的横向压缩（背景不该跟着一起变窄）
        const parent = bg.parent;
        const sx = parent != null && parent.scale.x != 0 ? parent.scale.x : 1;
        bg.setScale(1 / sx, 1, 1);
        const width = Math.max(w, 1080);
        const isBoard = path === "bg/background";
        ut.setContentSize(width, isBoard ? 1920 : Math.max(h, 1920));

        if (isBoard) bg.setPosition(0, boardOffsetY, 0);
        const frame = bg.getComponent(Sprite)?.spriteFrame;
        for (const isTop of [true, false])
        {
            const extra = isBoard ? (h - 1920) / 2 + (isTop ? -boardOffsetY : boardOffsetY) : 0;
            const edge = bg.getChildByName(isTop ? "bg_top_fill" : "bg_bottom_fill");
            if (edge == null) continue;
            edge.active = extra > 0.5 && frame != null;
            if (!edge.active) continue;

            // 从原图边缘镜像延展，不另载贴图。底部只取地板部分，避免重复地垫。
            const sprite = edge.getComponent(Sprite);
            const transform = edge.getComponent(UITransform);
            const strip = Math.min(extra, isTop ? 280 : 210);
            sprite.sizeMode = Sprite.SizeMode.CUSTOM;
            sprite.spriteFrame = frame;
            sprite.color = Color.WHITE;
            sprite.type = Sprite.Type.FILLED;
            sprite.fillType = Sprite.FillType.VERTICAL;
            sprite.fillRange = strip / 1920;
            sprite.fillStart = isTop ? 1 - sprite.fillRange : 0;
            transform.setAnchorPoint(0.5, isTop ? 1 : 0);
            transform.setContentSize(width, 1920 * extra / strip);
            edge.setScale(1, -1, 1);
            edge.setPosition(0, isTop ? 960 : -960, 0);
        }
    }
}
