import { _decorator, Component, Size, Rect, Sprite, SpriteFrame, Texture2D, Vec3, tween, Sorting2D, Node, UITransform } from 'cc';
import { LevelRules } from '../../LevelRules';
import { SoundManager } from '../../../Module/Resource/SoundManager';
const { ccclass, property } = _decorator;

enum Phase { Patrol, Think, Celebrate, Leave }
enum Action { Walk, Think, Dance, Run }

@ccclass('DogThief')
export class DogThief extends Component {
    @property(Texture2D)
    sheet: Texture2D = null;

    private frames: SpriteFrame[] = [];
    private sprite: Sprite;
    private elapsed = 0;
    private phase = Phase.Patrol;
    private searchTime = 0;
    private direction = 1;
    private nextCheck = 0;
    private exitY = -1500;
    private carrying = false;

    protected onLoad(): void {
        this.sprite = this.getComponent(Sprite);
        // 每行一个动作，前两列正面，后两列背面。行间切线避开头发与鞋子。
        const rows = [0, 312, 621, 932, 1254];
        for (let i = 0; i < 16; i++) {
            const row = i >> 2;
            const frame = new SpriteFrame();
            frame.texture = this.sheet;
            frame.rect = new Rect(Math.round((i % 4) * 313.5), rows[row], 313, rows[row + 1] - rows[row]);
            frame.originalSize = new Size(frame.rect.width, frame.rect.height);
            frame.packable = false;
            this.frames.push(frame);
        }
    }

    begin(exitY: number): void {
        this.exitY = exitY;
        this.node.setPosition(0, -500);
        this.draw(Action.Walk, true);
    }

    private draw(action: Action, back: boolean): void {
        const step = this.elapsed / [0.16, 0.36, 0.13, 0.09][action];
        this.sprite.spriteFrame = this.frames[action * 4 + (back ? 2 : 0) + (Math.floor(step) % 2)];
        this.node.angle = Math.sin(step * Math.PI) * (action === Action.Dance ? 12 : 4);
    }

    private enter(phase: Phase): void {
        this.phase = phase;
        this.elapsed = 0;
    }

    // 从出现开始计时，停下思考也算在搜索时间内。成功后不再触发超时离场。
    tick(dt: number, steal: () => boolean): boolean {
        this.elapsed += dt;
        if (this.phase === Phase.Patrol || this.phase === Phase.Think) {
            this.searchTime += dt;
            if (this.searchTime >= LevelRules.THIEF_SEARCH_SECONDS) {
                this.enter(Phase.Leave);
            } else if (this.searchTime >= this.nextCheck && this.searchTime >= 3.2) {
                this.nextCheck = this.searchTime + 0.15;
                if (steal()) {
                    this.carrying = true;
                    this.enter(Phase.Celebrate);
                }
            }
        }
        switch (this.phase) {
            case Phase.Patrol: {
                this.draw(Action.Walk, this.direction > 0);
                const y = this.node.position.y + dt * 440 * this.direction;
                this.node.setPosition(0, Math.max(-500, Math.min(500, y)));
                if (Math.abs(y) >= 500) {
                    this.direction *= -1;
                    this.enter(Phase.Think);
                }
                break;
            }
            case Phase.Think:
                this.draw(Action.Think, this.direction < 0 && this.elapsed < 0.36);
                if (this.elapsed >= 1) this.enter(Phase.Patrol);
                break;
            case Phase.Celebrate:
                if (this.elapsed >= 0.46) this.draw(Action.Dance, this.elapsed > 0.88);
                if (this.elapsed >= 1.22) this.enter(Phase.Leave);
                break;
            case Phase.Leave:
                this.draw(this.carrying ? Action.Run : Action.Walk, false);
                this.node.setPosition(0, this.node.position.y - dt * (this.carrying ? 1350 : 440));
                return this.node.position.y < this.exitY;
        }
        return false;
    }

    capture(icon: Sprite): void {
        const copy = new Node('StolenDog');
        copy.layer = this.node.layer;
        this.node.addChild(copy);
        const sprite = copy.addComponent(Sprite);
        sprite.sizeMode = Sprite.SizeMode.CUSTOM;
        sprite.spriteFrame = icon.spriteFrame;
        copy.addComponent(Sorting2D).sortingOrder = 12;
        copy.getComponent(UITransform).setContentSize(icon.getComponent(UITransform).contentSize);
        copy.setWorldPosition(icon.node.worldPosition);
        copy.setWorldScale(icon.node.worldScale);
        const scale = copy.scale.clone();
        tween(copy).to(0.12, { scale: scale.multiplyScalar(1.25) })
            .to(0.34, { position: new Vec3(), scale: new Vec3(0.08, 0.08, 1) }, { easing: 'quadIn' })
            .call(() => {
                copy.destroy();
                SoundManager.instance?.playSound('ui/uigamemain/atlas/thief-success');
            }).start();
    }

    protected onDestroy(): void {
        for (const frame of this.frames) frame.destroy();
    }
}
