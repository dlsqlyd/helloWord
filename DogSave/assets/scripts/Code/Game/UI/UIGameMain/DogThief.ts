import { _decorator, Component, Size, Rect, Sprite, SpriteFrame, Texture2D, Vec3, tween, Sorting2D, Node, UITransform } from 'cc';
import { LevelRules } from '../../LevelRules';
import { SoundManager } from '../../../Module/Resource/SoundManager';
const { ccclass, property } = _decorator;

enum Phase { Enter, Turn, Patrol, Think, Celebrate, Leave, ExitTurn, ExitSide }
enum Action { Walk, Think, Dance, Run }

@ccclass('DogThief')
export class DogThief extends Component {
    @property(Texture2D)
    sheet: Texture2D = null;

    @property(Texture2D)
    walkSheet: Texture2D = null;

    private frames: SpriteFrame[] = [];
    private sprite: Sprite;
    private elapsed = 0;
    private phase = Phase.Enter;
    private searchTime = 0;
    private direction = 1;
    private nextCheck: number = LevelRules.THIEF_FIRST_CHECK;
    private attempts = 0;
    private thoughtRolled = false;
    private static readonly ENTRY_SECONDS = 3.75;
    private static readonly TURN_SECONDS = 0.3;
    private startX = 0;
    private cornerY = 0;
    private halfRange = 500;
    private walkSpeed: number = LevelRules.THIEF_WALK_SPEED;
    private exitSpeed = 0;
    private carrying = false;

    protected onLoad(): void {
        this.sprite = this.getComponent(Sprite);
        // 动作表保留思考、庆祝和跑步三行，走路独立使用正背面各四帧。
        const rows = [312, 621, 932, 1254];
        for (let row = 0; row < 3; row++) {
            for (let col = 0; col < 4; col++)
                this.addFrame(this.sheet, new Rect(Math.round(col * 313.5), rows[row], 313, rows[row + 1] - rows[row]));
        }
        const w = this.walkSheet.width / 4;
        const h = this.walkSheet.height / 2;
        for (let row = 0; row < 2; row++) {
            for (let col = 0; col < 4; col++)
                this.addFrame(this.walkSheet, new Rect(Math.round(col * w), Math.round(row * h), Math.floor(w), Math.floor(h)));
        }
    }

    private addFrame(texture: Texture2D, rect: Rect): void {
        const frame = new SpriteFrame();
        frame.texture = texture;
        frame.rect = rect;
        frame.originalSize = new Size(rect.width, rect.height);
        frame.packable = false;
        this.frames.push(frame);
    }

    begin(startX: number, startY: number, boardScale: number): void {
        this.startX = startX;
        this.cornerY = startY;
        // 棋盘的局部 X=0 是过道中线。巡逻距离和速度按界面设计像素换算。
        this.halfRange = 500 / boardScale;
        this.walkSpeed = LevelRules.THIEF_WALK_SPEED / boardScale;
        this.node.setPosition(startX, startY);
        this.draw(Action.Walk, false);
    }

    private draw(action: Action, back: boolean): void {
        if (action === Action.Walk) {
            const step = this.elapsed / 0.15;
            this.sprite.spriteFrame = this.frames[12 + (back ? 4 : 0) + Math.floor(step) % 4];
            this.node.angle = Math.sin(step * Math.PI / 2) * 2;
            return;
        }
        const step = this.elapsed / [0, 0.36, 0.13, 0.09][action];
        this.sprite.spriteFrame = this.frames[(action - 1) * 4 + (back ? 2 : 0) + Math.floor(step) % 2];
        this.node.angle = Math.sin(step * Math.PI) * (action === Action.Dance ? 12 : 4);
    }

    private enter(phase: Phase): void {
        if (phase === Phase.Leave) {
            this.exitSpeed = this.walkSpeed * (this.carrying ? 2.5 : 1);
        }
        this.phase = phase;
        this.elapsed = 0;
    }

    // 入场计入寿命，思考动画提前播放，判定固定在第 5、8、11…29 秒。
    tick(dt: number, steal: (chance: number) => boolean): boolean {
        // 切回前台或加载卡顿时，不让单帧跨过入场、转身和巡逻。
        dt = Math.min(dt, 0.1);
        this.elapsed += dt;
        this.searchTime += dt;
        if (this.phase === Phase.Patrol || this.phase === Phase.Think) {
            const now = this.searchTime + 1e-6;
            if (now >= LevelRules.THIEF_SEARCH_SECONDS) {
                this.enter(Phase.Leave);
            } else if (now >= this.nextCheck) {
                const chance = Math.min(1, LevelRules.THIEF_STEAL_CHANCE + this.attempts * LevelRules.THIEF_CHANCE_STEP);
                this.attempts++;
                this.nextCheck += LevelRules.THIEF_CHECK_INTERVAL;
                this.carrying = steal(chance);
                this.thoughtRolled = false;
                if (this.carrying) this.enter(Phase.Celebrate);
                else if (this.phase === Phase.Think) this.enter(Phase.Patrol);
            } else if (!this.thoughtRolled && now >= this.nextCheck - 0.72) {
                // 每轮只抽一次，未命中时保持走路的连续帧。
                this.thoughtRolled = true;
                if (Math.random() < LevelRules.THIEF_THINK_CHANCE) this.enter(Phase.Think);
            }
        }
        switch (this.phase) {
            case Phase.Enter: {
                this.draw(Action.Walk, false);
                // 只改变 X，横向走到中线后再转向，不在拐角处斜切。
                const progress = Math.min(1, this.elapsed / DogThief.ENTRY_SECONDS);
                this.node.setPosition(this.startX * (1 - progress), this.cornerY, 0);
                if (progress === 1) this.enter(Phase.Turn);
                break;
            }
            case Phase.Turn:
                this.node.setPosition(0, this.cornerY, 0);
                this.draw(Action.Walk, this.elapsed >= DogThief.TURN_SECONDS / 2);
                if (this.elapsed >= DogThief.TURN_SECONDS) this.enter(Phase.Patrol);
                break;
            case Phase.Patrol: {
                this.draw(Action.Walk, this.direction > 0);
                const y = this.node.position.y + dt * this.walkSpeed * this.direction;
                const limit = this.halfRange * this.direction;
                const turn = (y - limit) * this.direction >= 0;
                this.node.setPosition(0, turn ? limit : y);
                if (turn) this.direction *= -1;
                break;
            }
            case Phase.Think:
                this.draw(Action.Think, this.direction > 0);
                break;
            case Phase.Celebrate:
                if (this.elapsed >= 0.46) this.draw(Action.Dance, this.elapsed > 0.88);
                if (this.elapsed >= 1.22) this.enter(Phase.Leave);
                break;
            case Phase.Leave: {
                // 先沿中线回到入场拐点，即使角色在拐点下方也不会瞬移。
                const dy = this.cornerY - this.node.position.y;
                const step = dt * this.exitSpeed;
                this.draw(this.carrying ? Action.Run : Action.Walk, dy > 0);
                if (Math.abs(dy) <= step) {
                    this.node.setPosition(0, this.cornerY, 0);
                    this.enter(Phase.ExitTurn);
                } else {
                    this.node.setPosition(0, this.node.position.y + Math.sign(dy) * step, 0);
                }
                break;
            }
            case Phase.ExitTurn:
                this.draw(Action.Walk, false);
                if (this.elapsed >= DogThief.TURN_SECONDS) this.enter(Phase.ExitSide);
                break;
            case Phase.ExitSide: {
                this.draw(this.carrying ? Action.Run : Action.Walk, false);
                const distance = Math.min(Math.abs(this.startX), this.elapsed * this.exitSpeed);
                this.node.setPosition(Math.sign(this.startX) * distance, this.cornerY, 0);
                return distance >= Math.abs(this.startX);
            }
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
