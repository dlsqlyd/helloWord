import { _decorator, Color, Component, Graphics, Node, tween, Tween, Vec3 } from 'cc';
const { ccclass, property } = _decorator;

/** 根节点是点击目标，手套的锚点在指尖，按压不改变点击位置。 */
@ccclass('GuideHand')
export class GuideHand extends Component {
    @property(Node)
    public glove: Node = null;

    private tap: Tween<Node> = null;

    protected onEnable(): void {
        const ring = this.getComponent(Graphics);
        const rest = new Vec3(0, -18, 0);
        this.glove.setPosition(rest);
        this.glove.setScale(1, 1, 1);
        const press = tween<Node>()
            .delay(0.18)
            .to(0.16, { position: new Vec3(), scale: new Vec3(0.96, 0.89, 1) }, { easing: 'quadIn' })
            .call(() => this.drawRing(ring, 22, 255))
            .delay(0.09)
            .call(() => this.drawRing(ring, 34, 155))
            .to(0.18, { position: new Vec3(0, -22, 0), scale: new Vec3(1.02, 1.04, 1) }, { easing: 'quadOut' })
            .call(() => ring.clear())
            .to(0.14, { position: rest, scale: new Vec3(1, 1, 1) }, { easing: 'sineInOut' })
            .delay(0.22);
        this.tap = tween(this.glove).repeatForever(press).start();
    }

    private drawRing(g: Graphics, radius: number, alpha: number): void {
        g.clear();
        g.lineWidth = 8;
        g.strokeColor = new Color(255, 155, 34, alpha);
        g.circle(0, 0, radius);
        g.stroke();
        g.lineWidth = 4;
        g.strokeColor = new Color(255, 250, 205, alpha);
        g.circle(0, 0, radius - 2);
        g.stroke();
    }

    protected onDisable(): void {
        this.tap?.stop();
        this.tap = null;
        this.getComponent(Graphics)?.clear();
    }
}
