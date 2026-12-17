import { _decorator, Color, Component, Graphics } from 'cc';
const { ccclass } = _decorator;

/** 原点是指尖。固定目标，只切换三种按压姿态，不接收触摸。 */
@ccclass('GuideHand')
export class GuideHand extends Component {
    private elapsed = 0;
    private frame = -1;

    protected onEnable(): void {
        this.elapsed = 0;
        this.frame = -1;
        this.update(0);
    }

    update(dt: number): void {
        this.elapsed = (this.elapsed + dt) % 0.94;
        const frame = this.elapsed < 0.14 ? 1 : this.elapsed < 0.36 ? 2 : 0;
        if (frame === this.frame) return;
        this.frame = frame;
        const g = this.getComponent(Graphics);
        g.clear();
        if (frame) {
            g.lineWidth = frame === 1 ? 7 : 4;
            g.strokeColor = new Color(255, 231, 105, frame === 1 ? 255 : 175);
            g.circle(0, 0, frame === 1 ? 23 : 34);
            g.stroke();
        }
        const y = [ -16, 0, -7 ][frame];
        const ink = new Color(47, 37, 55);
        g.lineWidth = 6;
        g.strokeColor = ink;
        g.fillColor = Color.WHITE;
        g.moveTo(-15, -81);
        g.lineTo(-15, y - 16);
        g.bezierCurveTo(-15, y + 6, 15, y + 6, 15, y - 16);
        g.lineTo(15, -53);
        g.bezierCurveTo(20, -41, 40, -44, 42, -58);
        g.bezierCurveTo(53, -49, 67, -55, 68, -69);
        g.bezierCurveTo(81, -64, 92, -74, 91, -93);
        g.bezierCurveTo(91, -119, 78, -128, 77, -143);
        g.lineTo(-12, -143);
        g.bezierCurveTo(-16, -124, -43, -112, -55, -91);
        g.bezierCurveTo(-67, -71, -44, -59, -29, -72);
        g.lineTo(-15, -83);
        g.close();
        g.fill();
        g.stroke();
        g.lineWidth = 4;
        for (const [x, top] of [[15, -53], [42, -58], [68, -69]]) {
            g.moveTo(x, top);
            g.lineTo(x, top - 16);
        }
        g.stroke();
        g.lineWidth = 6;
        g.fillColor = new Color(61, 73, 104);
        g.roundRect(-21, -171, 107, 32, 10);
        g.fill();
        g.stroke();
        g.fillColor = new Color(255, 209, 69);
        g.circle(69, -155, 6);
        g.fill();
    }
}
