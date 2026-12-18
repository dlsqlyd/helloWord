import { _decorator, Color, Component, Sprite, SpriteFrame, Texture2D, Node, tween, Tween, Vec3 } from 'cc';
const { ccclass, property } = _decorator;

/** 根节点是点击目标，手套的锚点在指尖，按压不改变点击位置。 */
@ccclass('GuideHand')
export class GuideHand extends Component {
    @property(Node)
    public glove: Node = null;

    @property(Node)
    public ring: Node = null;

    private readonly texture = new Texture2D();
    private readonly frame = new SpriteFrame();

    // 用与手套相同的 Sprite 渲染路径。光圈挂在手套的指尖锚点，随手套一起变换。
    protected onLoad(): void {
        const size = 160;
        const pixels = new Uint8Array(size * size * 4);
        for (let y = 0; y < size; y++) {
            for (let x = 0; x < size; x++) {
                const distance = Math.hypot(x - 79.5, y - 79.5);
                const alpha = Math.min(1, (distance - 54) / 2, (74 - distance) / 2);
                if (alpha <= 0) continue;
                const offset = (y * size + x) * 4;
                pixels[offset] = 255;
                pixels[offset + 1] = distance < 64 ? 250 : 155;
                pixels[offset + 2] = distance < 64 ? 205 : 34;
                pixels[offset + 3] = Math.round(alpha * 255);
            }
        }
        this.texture.reset({ width: size, height: size, format: Texture2D.PixelFormat.RGBA8888 });
        this.texture.uploadData(pixels);
        this.frame.texture = this.texture;
        this.frame.packable = false;
        this.ring.getComponent(Sprite).spriteFrame = this.frame;
    }

    private tap: Tween<Node> = null;

    protected onEnable(): void {
        this.ring.active = false;
        const rest = new Vec3(0, -18, 0);
        this.glove.setPosition(rest);
        this.glove.setScale(1, 1, 1);
        const press = tween<Node>()
            .delay(0.18)
            .to(0.16, { position: new Vec3(), scale: new Vec3(0.96, 0.89, 1) }, { easing: 'quadIn' })
            .call(() => this.drawRing(22, 255))
            .delay(0.09)
            .call(() => this.drawRing(34, 155))
            .to(0.18, { position: new Vec3(0, -22, 0), scale: new Vec3(1.02, 1.04, 1) }, { easing: 'quadOut' })
            .call(() => { this.ring.active = false; })
            .to(0.14, { position: rest, scale: new Vec3(1, 1, 1) }, { easing: 'sineInOut' })
            .delay(0.22);
        this.tap = tween(this.glove).repeatForever(press).start();
    }

    private drawRing(radius: number, alpha: number): void {
        this.ring.active = true;
        this.ring.getComponent(Sprite).color = new Color(255, 255, 255, alpha);
        this.ring.setScale(radius / 32, radius / 32, 1);
    }

    protected onDisable(): void {
        this.tap?.stop();
        this.tap = null;
        this.ring.active = false;
    }

    protected onDestroy(): void {
        this.frame.destroy();
        this.texture.destroy();
    }
}
