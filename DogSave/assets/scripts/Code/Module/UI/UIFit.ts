import { Color, Node, Sprite, UITransform } from "cc";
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
    /** 普通页面整图铺满。关卡页要让地垫与暂存位对齐，只延展墙顶和地板。 */
    public static fitBg(root: Node, path: string): void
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

        const extra = isBoard ? (h - 1920) / 2 : 0;
        const frame = bg.getComponent(Sprite)?.spriteFrame;
        for (const isTop of [true, false])
        {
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
