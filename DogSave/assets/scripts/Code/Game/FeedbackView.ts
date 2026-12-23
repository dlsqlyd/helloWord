import { instantiate, Label, Node, Prefab, tween, Tween, UIOpacity, UITransform, Vec3 } from "cc";
import type { GameMainObj } from "./UI/UIGameMain/GameMainObj";
import { I18NManager } from "../Module/I18N/I18NManager";
import { LangType } from "../Module/Const/LangType";
import { Highlights } from "./LevelFeedback";

function tr(zh: string, en: string) {
    return I18NManager.instance?.curLangType === LangType.Chinese ? zh : en;
}
function text(parent: Node, name: string, value: string) {
    const label = parent.getChildByName(name).getComponent(Label);
    if (label.font && /[一-鿿]/.test(value)) {
        label.useSystemFont = true;
        label.isBold = true;
    }
    label.string = value;
}

export function hardTag(parent: Node, visible: boolean) {
    const badge = parent.getChildByName("HardTag");
    // 刷新关卡或切换语言时，避免在同一个标记上叠加动画。
    Tween.stopAllByTarget(badge);
    badge.angle = 0;
    badge.active = visible;
    if (!visible) return;
    text(badge, "Text", tr("困难", "Hard"));
    tween(badge).repeatForever(tween<Node>()
        .to(.09, { angle: -6 }, { easing: "sineOut" })
        .to(.18, { angle: 6 }, { easing: "sineInOut" })
        .to(.09, { angle: 0 }, { easing: "sineIn" })
    ).start();
}

export class FeedbackView {
    constructor(private readonly board: GameMainObj) {}
    private modal: Node;
    private iqStartFraction: number;
    private static readonly IQ_DURATION = 0.66;
    private readonly iqDisplay = { value: 60, fraction: 0 };
    get blocking() { return !!this.modal; }

    start(top: Node, hard: boolean, enabled: boolean) {
        this.close();
        hardTag(top, hard);
        const hud = this.board.iqValue.node.parent;
        // 兼容旧版动态创建的同名节点，只显示预制体绑定的这一组。
        for (const child of top.children) {
            if (child.name === "IQ" && child !== hud) child.active = false;
        }
        hud.active = enabled;
        if (enabled) this.updateIQ(60, false);
        else this.stopIQ();
    }

    stopIQ() {
        Tween.stopAllByTarget(this.iqDisplay);
    }

    hideIQ() {
        this.stopIQ();
        const value = this.board.iqValue;
        if (!value?.isValid || !value.node.parent) return;
        Tween.stopAllByTarget(value.node.parent.getChildByName("Flash"));
        value.node.parent.active = false;
    }

    updateIQ(iq: number, animate = true) {
        const { iqProgress, iqValue } = this.board;
        const hud = iqValue.node.parent;
        const tip = hud.getChildByName("Tip");
        const flash = hud.getChildByName("Flash");
        const bar = iqProgress.node;
        const bounds = bar.getComponent(UITransform);
        const width = bounds.width * bar.scale.x;
        const left = bar.position.x - bounds.anchorX * width;
        const centerY = bar.position.y + (.5 - bounds.anchorY) * bounds.height * bar.scale.y;
        // 只在首次绑定时读取预制体星标的初始位置，换关时不能拿上局终点当起点。
        if (this.iqStartFraction == null) {
            this.iqStartFraction = Math.min(1, Math.max(0, (tip.position.x - left) / width));
        }
        const fraction = Math.min(1, Math.max(this.iqStartFraction, (iq - 60) / 150));
        const display = this.iqDisplay;
        const render = () => {
            iqValue.string = "IQ " + display.value.toFixed(1);
            iqProgress.fillRange = display.fraction;
            const x = left + width * display.fraction;
            tip.setPosition(x, centerY, 0);
            flash.setPosition(x, centerY, 0);
        };
        Tween.stopAllByTarget(display);
        Tween.stopAllByTarget(flash);
        flash.active = false;
        if (!animate || display.value === iq) {
            display.value = iq;
            display.fraction = fraction;
            render();
            return;
        }
        // 直接从上一帧显示值续播，数值和进度共用同一条缓动曲线。
        const duration = FeedbackView.IQ_DURATION;
        tween(display).to(duration, { value: iq, fraction }, {
            easing: "quadInOut", onUpdate: render
        }).call(render).start();
        flash.setScale(0, 0, 1);
        flash.active = true;
        tween(flash).delay(duration - .13).to(.13, { scale: Vec3.ONE }).to(.24, { scale: new Vec3(0, 0, 1) })
            .call(() => { flash.active = false; }).start();
    }

    close() {
        if (!this.modal) return;
        Tween.stopAllByTarget(this.modal);
        this.modal.active = false;
        this.modal.destroy();
        this.modal = null;
    }

    private open(root: Node, prefab: Prefab) {
        this.close();
        const mask = this.modal = instantiate(prefab);
        root.addChild(mask);
        const panel = mask.getChildByName("Panel");
        if (prefab !== this.board.resetFeedbackPrefab) return panel;
        panel.setScale(.45, .45, 1);
        tween(panel).to(.32, { scale: Vec3.ONE }, { easing: "backOut" }).start();
        return panel;
    }

    confirm(root: Node, wins: number, accept: () => void) {
        const panel = this.open(root, this.board.resetFeedbackPrefab);
        text(panel, "Title", tr("重置关卡", "Reset level?"));
        text(panel, "Warning", tr(`如果重置将清除当前的${wins}连胜纪录`, `Resetting will end your ${wins}-win streak.`));
        const bind = (name: string, title: string, action?: () => void) => {
            const button = panel.getChildByName(name);
            text(button, "Text", title);
            button.once(Node.EventType.TOUCH_END, () => {
                if (this.modal !== panel.parent) return;
                this.close();
                action?.();
            });
        };
        bind("Reset", tr("确认重置", "Reset"), accept);
        bind("Cancel", tr("取消", "Cancel"));
    }

    showEntry(root: Node, difficulty: number, streak: number) {
        const next = () => {
            if (streak >= 2) this.celebrate(root, { streak }, true);
        };
        if (!difficulty) return next();
        const panel = this.open(root, this.board.hardFeedbackPrefab);
        const mask = this.modal;
        const opacity = mask.getComponent(UIOpacity);
        const badge = panel.getChildByName("Badge");
        text(panel, "Title", tr("困难关卡", "Hard Level"));
        text(panel, "Score", tr("难度  ", "Difficulty  ") + difficulty.toFixed(1) + " / 100");
        text(panel, "Hint", tr("提前规划，记得留出空位！", "Plan ahead and save a free seat!"));
        opacity.opacity = 0;
        panel.setScale(1, .04, 1);
        tween(opacity).to(.14, { opacity: 255 }).start();
        tween(panel).to(.28, { scale: Vec3.ONE }, { easing: "backOut" }).start();
        this.appear(badge, .17, .32, 58);
        this.appear(panel.getChildByName("Score"), .25, .24, 14);
        this.appear(panel.getChildByName("Hint"), .36, .25, 14);
        tween(mask).delay(1.78).call(() => {
            tween(opacity).to(.22, { opacity: 0 }).start();
            tween(panel).to(.22, { scale: new Vec3(1, .1, 1) }, { easing: "quadIn" }).start();
        }).delay(.22).call(() => {
            if (mask !== this.modal) return;
            this.close();
            next();
        }).start();
    }

    private appear(node: Node, delay: number, duration: number, rise: number) {
        const end = node.position.clone();
        node.setPosition(end.x, end.y - rise, 0);
        node.setScale(0, 0, 1);
        tween(node).delay(delay).to(duration, { position: end, scale: Vec3.ONE }, { easing: "backOut" }).start();
    }

    private burst(panel: Node, intro: boolean, duration: number) {
        tween(panel.getChildByName("Sunburst")).by(duration, { angle: intro ? 25 : 48 }).start();
        const halo = panel.getChildByName("Halo");
        halo.setScale(.4, .4, 1);
        tween(halo).to(.32, { scale: new Vec3(1.19, 1.19, 1) }, { easing: "quadOut" })
            .to(.46, { scale: Vec3.ONE }).start();
        panel.getChildByName("Stars").children.forEach((star, i) => {
            star.setScale(0, 0, 1);
            const beat = .19 + (i % 3) * .045;
            tween(star).delay(.09 + (i * 7 % 13) * .037).repeatForever(tween<Node>()
                .to(beat, { scale: Vec3.ONE }, { easing: "quadOut" })
                .to(beat, { scale: new Vec3(.05, .05, 1) }).delay(.16)).start();
        });
        panel.getChildByName("Confetti").children.forEach((piece, i) => {
            const side = i % 2 ? 1 : -1;
            const x = side * (260 + (i * 73 % 254));
            const y = 160 + (i * 137 % 244);
            const flight = intro ? .53 : .76 + (i % 5) * .09;
            piece.active = true;
            piece.setScale(0, 0, 1);
            tween(piece).delay(.1 + i % 4 * .035)
                .to(.35, { position: new Vec3(x * .76, y), scale: Vec3.ONE, angle: side * 190 }, { easing: "quadOut" })
                .to(flight, { position: new Vec3(x, -480 - i % 5 * 50), angle: side * 635,
                    scale: new Vec3(.05, .15, 1) }, { easing: "quadIn" }).start();
        });
    }

    celebrate(root: Node, data: Highlights, intro: boolean, done?: () => void) {
        if (intro) {
            this.playAward(root, data, true, done);
            return;
        }
        const queue: Highlights[] = [];
        if (data.streak) queue.push({ streak: data.streak });
        if (data.seconds != null) queue.push({ seconds: data.seconds });
        if (data.iq) queue.push({ iq: data.iq });
        const next = () => {
            const award = queue.shift();
            if (award) this.playAward(root, award, false, next);
            else done?.();
        };
        next();
    }

    private playAward(root: Node, data: Highlights, intro: boolean, done?: () => void) {
        const duration = intro ? 1.5 : 2;
        const panel = this.open(root, intro ? this.board.introFeedbackPrefab : this.board.recordFeedbackPrefab);
        const mask = this.modal;
        const fade = mask.getComponent(UIOpacity);
        fade.opacity = 0;
        tween(fade).to(.15, { opacity: 255 }).start();
        const hero = panel.getChildByName("Hero");
        if (intro) this.appear(hero, 0, .31, 115);
        else {
            hero.setScale(.06, .06, 1);
            hero.angle = -12;
            tween(hero).to(.32, { scale: new Vec3(1.16, 1.16, 1), angle: 5 }, { easing: "quadOut" })
                .to(.15, { scale: Vec3.ONE, angle: 0 }, { easing: "quadInOut" })
                .by(.48, { position: new Vec3(0, 17, 0) }, { easing: "sineInOut" })
                .by(.48, { position: new Vec3(0, -17, 0) }, { easing: "sineInOut" }).start();
        }
        this.appear(panel.getChildByName("LeftStar"), .14, .25, 44);
        this.appear(panel.getChildByName("RightStar"), .19, .25, 44);
        const heading = panel.getChildByName("Heading");
        const title = intro ? tr("连胜！", "Win Streak!") : tr("新纪录！", "New Record!");
        text(heading, "Title", title);
        text(heading, "Shadow", title);
        this.appear(heading, intro ? .15 : .24, .28, 52);
        if (intro) {
            text(hero, "Count", String(data.streak));
            this.appear(hero.getChildByName("Badge"), .13, .26, 20);
            this.appear(hero.getChildByName("Count"), .16, .25, 20);
        } else {
            const row = panel.getChildByName("Result");
            this.appear(hero.getChildByName("Gem"), .26, .23, 8);
            if (data.streak) {
                text(row, "Text", tr(data.streak + " 连胜", data.streak + "-win streak"));
            } else if (data.seconds != null) {
                const pad = (n: number) => ("0" + n).slice(-2);
                text(row, "Text", tr("时间  ", "Time  ") + pad(Math.floor(data.seconds / 60)) + ":" + pad(data.seconds % 60));
            } else {
                text(row, "Text", "IQ  " + data.iq.toFixed(1));
            }
            this.appear(row, .46, .26, 38);
        }
        this.burst(panel, intro, duration);
        const exit = intro ? .26 : .30;
        tween(mask).delay(duration - exit).call(() => {
            if (!intro) tween(hero).to(exit, { scale: new Vec3(.15, .15, 1), angle: 12 }, { easing: "quadIn" }).start();
            tween(panel).by(exit, { position: new Vec3(0, intro ? 94 : 66, 0) }, { easing: "quadIn" }).start();
            tween(panel).to(exit, { scale: new Vec3(.84, .84, 1) }, { easing: "quadIn" }).start();
            tween(fade).to(exit, { opacity: 0 }, { easing: "quadIn" }).start();
        }).delay(exit).call(() => {
            if (mask !== this.modal) return;
            this.close();
            done?.();
        }).start();
    }
}
