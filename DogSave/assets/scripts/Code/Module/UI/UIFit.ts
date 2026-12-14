import { Node, UITransform } from "cc";
import { UIManager } from "./UIManager";

/**
 * 设计稿上一个矩形的像素框（原点在左上角）。
 * 01–07 这几页的设计稿是总览图里抠出来的缩略屏（宽 275~280、高 549 或 578），
 * 和 1080×1920 的画布不是同一个比例，所以这里所有换算都按"设计稿像素"走。
 */
export interface DesignBox
{
    x0: number;
    y0: number;
    x1: number;
    y1: number;
}

/** 一页设计稿：尺寸 + 顶部骨头 / 爪印两个角饰的外框 */
export interface DesignPage
{
    w: number;
    h: number;
    bone: DesignBox;
    paw: DesignBox;
}

/**
 * 角饰贴图里"图案本体"的外框（贴图像素）。
 * 贴图四周留了一圈透明边，按本体外框对齐设计稿，节点尺寸要按整张贴图算。
 */
const ART = {
    bone: { tw: 102, th: 79, ax: 1, ay: 1, aw: 97, ah: 73 },
    paw: { tw: 86, th: 80, ax: 4, ay: 6, aw: 77, ah: 73 },
};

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
    /**
     * 背景铺满整屏。
     *
     * - 抵消父节点的横向压缩（背景不该跟着一起变窄）；
     * - 宽度拉到逻辑分辨率宽，9:16 以外的屏幕左右不露黑边；
     * - 高度保持 1920：墙面/地板的分界要跟着内容走，瘦长屏上多出来的那一截
     *   由上下两块纯色填充接上（颜色取自背景贴图的顶行 / 底行）。
     */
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
        ut.setContentSize(Math.max(w, 1080), 1920);

        const extra = h - 1920;
        const show = extra > 0.5;
        const half = extra * 0.5;
        const top = bg.getChildByName("bg_top_fill");
        if (top != null)
        {
            top.active = show;
            if (show)
            {
                top.getComponent(UITransform).setContentSize(w, half);
                top.setPosition(0, 960 + half * 0.5, 0);
            }
        }
        const bottom = bg.getChildByName("bg_bottom_fill");
        if (bottom != null)
        {
            bottom.active = show;
            if (show)
            {
                bottom.getComponent(UITransform).setContentSize(w, half);
                bottom.setPosition(0, -960 - half * 0.5, 0);
            }
        }
    }

    /** 按设计稿重新摆放根节点下的 decor_bone / decor_paw */
    public static placeDecor(root: Node, page: DesignPage): void
    {
        if (root == null || page == null) return;
        this.placeOne(root, "decor_bone", ART.bone, page.bone, page);
        this.placeOne(root, "decor_paw", ART.paw, page.paw, page);
    }

    private static placeOne(root: Node, name: string, art: any, box: DesignBox, page: DesignPage): void
    {
        const node = root.getChildByName(name);
        if (node == null) return;
        const ut = node.getComponent(UITransform);
        if (ut == null) return;

        // 根节点已被横向压缩，所以横向按 1080/设计稿宽、纵向按 1920/设计稿高 换算
        const kx = 1080 / page.w;
        const ky = 1920 / page.h;
        const sx = (box.x1 - box.x0) / art.aw;
        const sy = (box.y1 - box.y0) / art.ah;
        const tw = art.tw * sx;
        const th = art.th * sy;
        const cx = box.x0 - art.ax * sx + tw * 0.5;
        const cy = box.y0 - art.ay * sy + th * 0.5;

        ut.setContentSize(tw * kx, th * ky);
        node.setPosition((cx - page.w * 0.5) * kx, (page.h * 0.5 - cy) * ky, 0);
    }
}
