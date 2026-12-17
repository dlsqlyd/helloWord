import { Node, Sprite, SpriteFrame, Texture2D, UIOpacity, UITransform } from "cc";
import { UIManager } from "../../../Module/UI/UIManager";
import { UIFit } from "../../../Module/UI/UIFit";
import { AdsManager } from "../../Ads/AdsManager";

/** 四边共用一条渐变，只绘制边缘。纯显示节点不注册触摸，不影响贴边的狗和道具。 */
export class CountdownGlow {
    private readonly root = new Node("CountdownGlow");
    private readonly opacity: UIOpacity;
    private readonly edges: UITransform[] = [];
    private bannerVisible = false;

    constructor(private board: Node) {
        const size = 64;
        const pixels = new Uint8Array(size * 4);
        for (let i = 0; i < size; ++i) {
            const fade = 1 - i / (size - 1);
            pixels.set([255, 32, 24, Math.round(255 * fade * fade)], i * 4);
        }
        const texture = new Texture2D();
        texture.reset({ width: size, height: 1, format: Texture2D.PixelFormat.RGBA8888 });
        texture.setWrapMode(Texture2D.WrapMode.CLAMP_TO_EDGE, Texture2D.WrapMode.CLAMP_TO_EDGE);
        texture.uploadData(pixels);
        const frame = new SpriteFrame();
        frame.texture = texture;
        frame.packable = false;

        this.root.layer = board.layer;
        this.root.addComponent(UITransform);
        this.opacity = this.root.addComponent(UIOpacity);
        board.addChild(this.root);
        // 贴图左端最亮，分别朝屏幕内侧展开。
        for (const angle of [0, 180, -90, 90]) {
            const edge = new Node("edge");
            edge.layer = board.layer;
            this.root.addChild(edge);
            const transform = edge.addComponent(UITransform);
            transform.setAnchorPoint(0, 0.5);
            edge.angle = angle;
            const sprite = edge.addComponent(Sprite);
            sprite.sizeMode = Sprite.SizeMode.CUSTOM;
            sprite.spriteFrame = frame;
            this.edges.push(transform);
        }
        this.root.once(Node.EventType.NODE_DESTROYED, () => {
            frame.destroy();
            texture.destroy();
        });
        this.layout();
    }

    public layout(): void {
        const { x: width, y: height } = UIManager.instance.resolution;
        this.bannerVisible = !!AdsManager.instance?.isBannerVisible;
        const bottomInset = this.bannerVisible ? UIFit.gameBannerHeight() : 0;
        const h = height - bottomInset;
        const depth = Math.min(width, h) * 0.065;
        this.root.setScale(1 / this.board.scale.x, 1 / this.board.scale.y, 1);
        this.root.setPosition(0, bottomInset / (2 * this.board.scale.y), 0);
        const [left, right, top, bottom] = this.edges;
        left.setContentSize(depth, h);
        right.setContentSize(depth, h);
        top.setContentSize(depth, width);
        bottom.setContentSize(depth, width);
        left.node.setPosition(-width / 2, 0);
        right.node.setPosition(width / 2, 0);
        top.node.setPosition(0, h / 2);
        bottom.node.setPosition(0, -h / 2);
    }

    public pulse(phase: number, urgent: boolean): void {
        if (this.bannerVisible !== !!AdsManager.instance?.isBannerVisible) this.layout();
        this.root.active = true;
        const strength = (1 + Math.cos(Math.PI * phase)) / 2;
        this.opacity.opacity = Math.round(12 + strength * (urgent ? 173 : 142));
    }

    public hide(): void {
        this.root.active = false;
    }
}
