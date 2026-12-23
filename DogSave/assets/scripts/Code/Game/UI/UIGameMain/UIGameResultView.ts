import { LangType } from "../../../Module/Const/LangType";
import { LevelFeedback } from "../../LevelFeedback";
import { grade, Goal } from "../../VictoryStats";
import { Sprite, Tween, tween, Vec3, Button, Label, Node, ParticleSystem2D, UITransform } from "cc";
import { UIFit } from "../../../Module/UI/UIFit";
import { PuzzleProgress } from "../UIPuzzle/PuzzleProgress";
import { BattleMode, GameDataManager } from "../../GameDataManager";
import { IOnCreate } from "../../../Module/UI/IOnCreate";
import { IOnDisable } from "../../../Module/UI/IOnDisable";
import { IOnEnable } from "../../../Module/UI/IOnEnable";
import { PopupAnim } from "../../../Module/UI/PopupAnim";
import { UIBaseView, UIView } from "../../../Module/UI/UIBaseView";
import { MenuPara } from "../UICommon/UIMenu";
import { UIManager } from "../../../Module/UI/UIManager";
import { UIGateView } from "../UIGate/UIGateView";
import { UIGameMainView } from "./UIGameMainView";
import { SoundManager } from "../../../Module/Resource/SoundManager";
import { I18NKey } from "../../../Module/Const/I18NKey";
import { I18NManager } from "../../../Module/I18N/I18NManager";
import { AdsManager } from "../../Ads/AdsManager";
import { RatePopup } from "./RatePopup";

/**
 * 胜利 / 失败是两张不同尺寸的设计稿（275×549 / 277×578）。
 * 按对应的设计稿比例设置根节点宽度。
 */
const PAGE_WIN = { w: 275, h: 549 };
const PAGE_FAIL = { w: 277, h: 578 };


// ---------------------------------------------------------------------------
// 结算界面的弹出动画
// ---------------------------------------------------------------------------
// 动画本身在 `Module/UI/PopupAnim` 里（结算 / 消息框 / Toast 三个弹窗共用一套），
// 这里只负责结算界面**特有**的两件事：
//   1) 结果（win / fail）决定 win_node / fail_node 谁 active，动画再按 active 挑要弹的按钮；
//   2) 顶部的标题是 win/fail **共用**的一行，需要调用方给（见 ResultPara 的注释）。
//
// 预制体结构：根下两个**同名**子节点 "bg" —— 索引 0 是全屏遮罩，索引 1 是弹窗底板。
// PopupAnim 按"谁下面挂着 win_node/fail_node"来认底板，不靠名字（见 PopupAnim.resolve）。
//
// ⚠️ 时序约束：`UIBaseContainer.setActive(true)` 的顺序是
//   onEnable() -> afterOnEnable() -> node.active = true，
//   也就是 **onEnable 跑完节点才 active**。起始姿态必须在 onEnable（或更早的 onCreate）里就位，
//   否则会先闪一帧"完整尺寸 + 完整不透明"的成品画面，再跳回 0.72 倍开始动。
//   所以 onCreate 和 playShow 里各摆一次。
//
// ⚠️ 结果（isWin）必须在 playShow() **之前**定下来 —— 动画是按 `active` 挑按钮的，
//   切晚了会去弹上一个结果的那个按钮。
export class ResultPara
{
    /** true = 过关（显示 win_node），false = 失败（显示 fail_node）。不传就不动 */
    public isWin?: boolean;

    /**
     * 顶部标题（`titlebg/Text`，预制体里写死的是"恭喜过关"）。
     *
     * ⚠️ 这一行在 `win_node` / `fail_node` **之外**，是两种结果共用的一行 ——
     * 也就是说失败时它照样显示"恭喜过关"。预制体里没有失败版的标题文案，
     * 所以这里不编，由调用方传；不传就不动它。
     */
    public title?: string;
}

@UIView("UIGameResultView")
export class UIGameResultView extends UIBaseView implements IOnCreate, IOnEnable<ResultPara>, IOnDisable {

    public static readonly PrefabPath:string = "ui/uiresult/prefabs/uiGameResultView";

    private _pop: PopupAnim = null;

    /** 两个按钮的 cc.Button，onEnable 挂、onDisable 摘（节点会被复用，不能挂两次） */
    private _winButton: Button = null;
    private _failButton: Button = null;
    private _reviveButton: Button = null;
    private _homeButton: Button = null;
    private _homeButton2: Button = null;

    /** 收起动画只允许触发一次：双击不能让 closeSelf() 跑两遍 */
    private _closing: boolean = false;

    /** 本次是赢还是输。安卓返回键要按"默认那个按钮"处理，得知道是哪种结果 */
    private _lastIsWin: boolean = true;

    /**
     * win_node / fail_node / 标题的设计态，第一次解析时记一次。
     * 因为 setResult() / applyResult() 会改它们，而节点是池子复用的 —— 不复位的话下一次打开
     * 会带着上一次的结果（"上次是失败，这次一打开还是失败文案"）。
     */
    private _winDefaultActive: boolean = null;
    private _defaultTitle: string = null;

    /**
     * 礼花（`Confetti` 容器下的三套 ParticleSystem2D：粉 / 黄 / 蓝各一套）。
     *
     * ⚠️ 这里**按节点名找**，没有在脚本上开 `@property` 引用 ——
     *   粒子节点是 `fx_tools/patch_prefabs.py` 按 `fx_defs.py` 的参数**生成**的，
     *   脚本一开 @property，prefab 里就多一份"必须和生成器同步"的连线；
     *   哪天加第四种颜色，忘了回编辑器连线就是静默不显示。
     *   按名字找则加/删颜色都不用碰脚本。
     *
     * 缓存是因为 `getComponentsInChildren` 每次都新建数组，而这里每次开关弹窗都要用。
     * `null` = 还没解析过；解析过但预制体里没有礼花就是空数组（静默跳过，不报错）。
     */
    private _confetti: ParticleSystem2D[] = null;

    public getConstructor()
    {
        return UIGameResultView;
    }

    public onCreate()
    {
        UIFit.fitBg(this.node, "bg");
        this._pop = new PopupAnim(this.node, {
            // 每次 playShow 都重新取 —— win/fail 切换后生效的按钮会变，不能在构造时取一次
            extraTargets: () => this.isWinShown() ? [] : this.activeButtonNodes(),
        });
        this._pop.resolve();

        // 此刻节点是干净的（刚实例化出来），是唯一能安全记"设计态"的时机
        this.captureDefaults();

        // 赶在第一次渲染之前把起始姿态摆好，见文件头的时序约束
        this._pop.applyStartPose();
    }

    public onEnable(para?: ResultPara)
    {
        this._closing = false;

        // 每次打开都从"预制体的默认结果"起算。节点是池子复用的，
        // 不复位的话上一次的 win/fail 会留给这一次的返回键用。
        // 不传 para 时（例如 settingBtn 那个调试入口）预制体默认开的是 win_node ⇒ true
        this._lastIsWin = true;

        // 1) 结果必须最先定 —— 它决定 win_node/fail_node 的 active，动画挑按钮全看它
        if (para != null) this.applyResult(para);
        if (this._winDefaultActive == null) this.captureDefaults();

        // 2) 挂按钮回调
        this.bindButtons();

        // 3) 礼花：赢了才撒。放在 playShow 之前 —— onEnable 跑完节点才 active，
        //    粒子系统一旦 active 就开始跑，赶在这一帧就位才不会先空一拍。
        this.applyConfetti(this.isWinShown());

        // 4) 最后才播动画
        this.playShow();
    }

    private presenting = false;
    private get win(): Node { return this.node.getChildByName("win_node"); }
    private get reward(): Node { return this.node.getChildByName("Reward"); }

    private say(parent: Node, name: string, zh: string, en: string) {
        const label = parent.getChildByName(name).getComponent(Label);
        const chinese = I18NManager.instance?.curLangType === LangType.Chinese;
        if (chinese && label.font) {
            label.useSystemFont = true;
            label.isBold = true;
        }
        label.string = chinese ? zh : en;
    }

    private pop(n: Node, delay: number, duration = .31) {
        Tween.stopAllByTarget(n);
        n.setScale(0, 0, 1);
        tween(n).delay(delay).to(duration, { scale: Vec3.ONE }, { easing: "backOut" }).start();
    }

    private presentVictory() {
        const game = GameDataManager.instance;
        const main = game.gameMode === BattleMode.Main;
        const goal = main ? game.victoryGoal : null;
        const win = this.win;
        this.presenting = true;
        this._pop.playShow();
        const level = win.getChildByName("levelBg");
        level.active = main;
        if (main) this.say(level, "level_txt", "第" + game.curFightLevelId + "关", "LEVEL " + game.curFightLevelId);
        const stats = win.getChildByName("Stats");
        const track = win.getChildByName("Goal");
        track.active = !!goal;
        this.onLayout();
        this.pop(win.getChildByName("titlebg"), 0);
        if (main) this.pop(level, .11);
        this.pop(win.getChildByName("Sprite-009"), .19, .37);
        this.pop(win.getChildByName("star_l"), .26);
        this.pop(win.getChildByName("star_r"), .34);
        const enabled = game.feedback.enabled;
        stats.active = enabled;
        win.getChildByName("Praise").active = enabled;
        if (enabled) this.presentStats(game, main, stats);
        const goalDelay = enabled ? 1.63 : .63;
        if (goal) {
            this.drawGoal(goal, goalDelay + .34);
            this.pop(track, goalDelay);
            track.getChildByName("Gift").on(Node.EventType.TOUCH_END, this.previewGift, this);
        }
        const buttons = goal ? goalDelay + .53 : 1.45;
        this.pop(win.getChildByName("btn_next"), buttons);
        this.pop(win.getChildByName("btn_home"), buttons + (main ? .14 : 0));
        tween(win).delay(buttons + .47).call(() => {
            this.presenting = false;
            if (goal && goal.count === goal.target) {
                const next = game.claimWinGift();
                if (next) this.showGift(goal, next);
            }
        }).start();
    }

    private presentStats(game: GameDataManager, main: boolean, stats: Node) {
        const win = this.win;
        const sec = Math.floor(game.feedback.elapsed);
        const pad = (v: number) => ("0" + v).slice(-2);
        const time = pad(Math.floor(sec / 60)) + ":" + pad(sec % 60);
        const timeRank = grade(game.feedback.elapsed, game.curLevelConfig.time, true);
        const moveRank = grade(game.moves, game.curLevelConfig.steps, false);
        const cards = [
            ["Time", "时间", "Time", time, timeRank],
            ["Steps", "步数", "Moves", String(game.moves), moveRank],
            ["Streak", "连胜", "Streak", main ? String(LevelFeedback.streak) : "", ""]
        ];
        cards.forEach(([name, zh, en, value, rank], i) => {
            const card = stats.getChildByName(name);
            card.active = main || i < 2;
            if (!card.active) return;
            card.setPosition((i - (main ? 1 : .5)) * 302, 0, 0);
            this.say(card, "Title", zh, en);
            const label = card.getChildByName("Value").getComponent(Label);
            label.string = value;
            const delay = .55 + i * .23;
            this.pop(card, delay);
            if (!rank) return;
            const badge = card.getChildByName("Grade");
            // 外层播放等比弹出动画，内层抵消页面根节点的横向压缩。
            for (const child of badge.children) {
                child.active = child.name === rank;
                if (child.active) child.setScale(this.node.scale.y / this.node.scale.x, 1, 1);
            }
            this.pop(badge, delay + .25);
        });
        const speed = [
            ["你比99%的玩家都快！", "Faster than 99% of players!"],
            ["时间魔术师！你的用时超过了99%的玩家！", "Time wizard! Faster than 99% of players!"],
            ["神速！你的用时超过了99%的玩家！", "Lightning fast! You beat 99% of players on time!"],
            ["最速传送！你的速度傲视群雄，超过99%的玩家！", "Warp speed! You outpaced 99% of players!"],
            ["闪电归家！狗狗们一眨眼就到家啦！", "Home in a flash! Every pup made it back!"],
            ["快如疾风！连小狗的尾巴都追不上你！", "Faster than a wagging tail!"],
            ["争分夺秒！你把倒计时甩在了身后！", "You left the clock in the dust!"],
            ["一路飞奔！这趟回家之旅快得惊人！", "What a sprint! Those pups flew home!"],
            ["快爪冠军！你的速度超过了99%的玩家！", "Speedy paws! Faster than 99% of players!"]
        ];
        const strategy = [
            ["策略典范！你的步数超过了99%的玩家！", "Master strategist! Fewer moves than 99% of players!"],
            ["解密天才！你的步数超过了99%的玩家！", "Puzzle genius! Fewer moves than 99% of players!"],
            ["妙手调度！每只狗狗都找到了自己的队伍！", "Perfect lineup! Every pup found its pack!"],
            ["步步精准！狗狗们为你摇起了尾巴！", "Smart moves! Those tails are wagging for you!"],
            ["眼光独到！再乱的队伍也难不倒你！", "Sharp eyes! No mixed-up pack can stump you!"],
            ["排队高手！这条回家路线真漂亮！", "Pack leader! What a clever route home!"],
            ["神来一手！最后一步让全场欢呼！", "That last move deserves a round of a-paws!"]
        ];
        const ranks = ["A", "S", "Plus"];
        const delta = ranks.indexOf(moveRank) - ranks.indexOf(timeRank);
        const pool = delta > 0 ? strategy : delta < 0 ? speed : speed.concat(strategy);
        const quote = pool[Math.floor(Math.random() * pool.length)];
        this.say(win, "Praise", quote[0], quote[1]);
        this.pop(win.getChildByName("Praise"), main ? 1.35 : 1.1);
    }

    private setItems(panel: Node, goal: Goal) {
        const icons = this.win.getChildByName("ItemIcons");
        goal.items.forEach((id, i) => {
            const item = panel.getChildByName("Item" + i);
            const frame = icons.getChildByName(String(id)).getComponent(Sprite).spriteFrame;
            item.getComponent(Sprite).spriteFrame = frame;
            // 预制体给出图标高度。抵消旧版整页的横向压缩，保持原图比例。
            const bounds = item.getComponent(UITransform);
            const size = frame.originalSize;
            bounds.width = bounds.height * size.width / size.height * this.node.scale.y / this.node.scale.x;
        });
    }

    private drawGoal(goal: Goal, fillDelay: number) {
        const group = this.win.getChildByName("Goal");
        const track = group.getChildByName("Track");
        const pitch = (track.getComponent(UITransform).width - 16) / goal.target;
        track.children.forEach((slot, i) => {
            slot.active = i < goal.target;
            if (!slot.active) return;
            slot.setPosition((i - (goal.target - 1) / 2) * pitch, 0, 0);
            slot.setScale((pitch - 7) / 40, 1, 1);
            const fill = slot.getChildByName("Fill");
            fill.active = i < goal.count;
            if (fillDelay && i === goal.count - 1) this.pop(fill, fillDelay);
        });
        const left = goal.target - goal.count;
        this.say(group, "Hint", left ? "再完成 " + left + " 个关卡" : "奖励已解锁！",
            left ? left + (left === 1 ? " level to go" : " levels to go") : "Reward unlocked!");
        const preview = group.getChildByName("Preview");
        preview.active = false;
        this.setItems(preview, goal);
    }

    private previewGift() {
        if (this.reward.active || this._closing) return;
        const bubble = this.win.getChildByName("Goal").getChildByName("Preview");
        bubble.active = !bubble.active;
        if (!bubble.active) return;
        this.pop(bubble, 0, .2);
        tween(bubble).delay(2.5).call(() => { bubble.active = false; }).start();
    }

    private showGift(earned: Goal, next: Goal) {
        this.drawGoal(next, 0);
        const card = this.reward.getChildByName("Card");
        this.setItems(card.getChildByName("Tray"), earned);
        this.say(card, "Title", "通关奖励！", "Level Rewards!");
        this.say(card, "Dismiss", "点击任意位置继续", "Tap anywhere to continue");
        this.reward.active = true;
        this.pop(card, 0, .38);
        this.pop(card.getChildByName("Title"), .18);
        this.pop(card.getChildByName("Tray"), .36);
        this.pop(card.getChildByName("Dismiss"), .56);
        ["StarL", "StarR", "StarMini"].forEach((key, i) => this.pop(card.getChildByName(key), .24 + i * .07));
        for (const key of ["Item0", "Qty0", "Item1", "Qty1"])
            this.pop(card.getChildByName("Tray").getChildByName(key), key.endsWith("0") ? .47 : .58);
        const lid = card.getChildByName("Gift").getChildByName("Lid");
        lid.setPosition(0, 24, 0);
        lid.angle = 0;
        tween(lid).delay(.28).to(.28, { position: new Vec3(12, 66, 0), angle: -13 }, { easing: "backOut" }).start();
        tween(card.getChildByName("Rays")).by(6, { angle: 75 }).start();
        this.reward.once(Node.EventType.TOUCH_END, this.dismissGift, this);
    }

    private dismissGift() {
        this.reward.off(Node.EventType.TOUCH_END, this.dismissGift, this);
        this.stopEffects(this.reward);
        this.reward.active = false;
    }

    private stopEffects(n: Node) {
        Tween.stopAllByTarget(n);
        for (const child of n.children) this.stopEffects(child);
    }

    public onLayout(): void
    {
        // 背景正在播放 PopupAnim 时只更新铺满尺寸，保留当前的弹出进度。
        const panel = this.panelNode();
        const progress = panel?.scale.y ?? 1;
        UIFit.fitBg(this.node, "bg");
        if (panel && progress !== 1) panel.setScale(panel.scale.x * progress, progress, 1);

        const area = UIFit.layout(this.node);
        const centerX = (area.left + area.right) / 2;
        const win = this.isWinShown();
        const group = this.node.getChildByName(win ? "win_node" : "fail_node");
        if (win) {
            const fit = Math.min(1, area.height / 1710, (area.right - area.left) / 1030);
            group.setScale(fit, fit, 1);
            group.setPosition(centerX, area.centerY, 0);
            this.reward.setScale(fit, fit, 1);
            this.reward.setPosition(centerX, area.centerY, 0);
            const main = GameDataManager.instance.gameMode === BattleMode.Main;
            const early = !GameDataManager.instance.feedback.enabled;
            // 前五关用大狗狗填补成绩区域；活动没有主线关卡牌和礼包。
            const puppy = group.getChildByName("Sprite-009");
            puppy.getComponent(UITransform).setContentSize(early ? 560 : main ? 386 : 474, early ? 509 : main ? 351 : 431);
            puppy.setPosition(0, early ? 112 : main ? 233 : 281, 0);
            group.getChildByName("titlebg").setPosition(0, early ? 662 : 681, 0);
            group.getChildByName("levelBg").setPosition(0, early ? 433 : 478, 0);
            group.getChildByName("star_l").setPosition(early ? -325 : -261, early ? 213 : 282, 0);
            group.getChildByName("star_r").setPosition(early ? 320 : 255, early ? 61 : 155, 0);
            group.getChildByName("Goal").setPosition(0, early ? -247 : -386, 0);
            group.getChildByName("btn_next").setPosition(0, early ? -518 : -614, 0);
            group.getChildByName("btn_home").setPosition(0, main ? (early ? -706 : -766) : -512, 0);
            this.node.getChildByName("Confetti")?.setPosition(centerX, area.top + area.margin - 960, 0);
            RatePopup.onLayout(this.node);
            return;
        }
        const puppy = group.getChildByName(win ? "Sprite-009" : "Sprite-010");
        // 预制体在 1640 高时能留出狗狗上下的空隙，1030 宽可容纳按钮的 1.08 倍回弹。
        // 缩放整组，保留按钮自身的动画、狗狗和周围星星及爪印的相对位置。
        const scale = Math.min(1, area.height / 1640, (area.right - area.left) / 1030);
        const puppyY = area.centerY + area.height * (win ? 0.01 : 0.055);
        const originY = puppyY - puppy.position.y * scale;
        group.setScale(scale, scale, 1);
        group.setPosition(centerX, originY, 0);

        let top = (area.top - area.height * 0.025 - originY) / scale;
        for (const name of ["titlebg", "levelBg"])
        {
            const item = group.getChildByName(name);
            if (!item?.active) continue;
            const height = item.getComponent(UITransform).height;
            item.setPosition(item.position.x, top - height / 2, 0);
            top -= height + 18;
        }

        // 从 Main Menu 向上排，日常挑战胜利时只有一个按钮，放在主页 Play 的高度。
        const actions = this.activeButtonNodes().reverse();
        let bottom = (area.bottom + area.height * 0.032 - originY) / scale;
        for (const button of actions)
        {
            const height = button.getComponent(UITransform).height;
            const y = actions.length === 1 ? (area.playY - originY) / scale : bottom + height / 2;
            button.setPosition(button.position.x, y, 0);
            bottom += height + 36;
        }

        // 发射器在预制体内位于设计屏顶部上方 20。
        this.node.getChildByName("Confetti")?.setPosition(centerX, area.top + area.margin - 960, 0);
        RatePopup.onLayout(this.node);
    }

    public onDisable()
    {
        this.presenting = false;
        this.win.getChildByName("Goal").getChildByName("Gift").off(Node.EventType.TOUCH_END, this.previewGift, this);
        this.stopEffects(this.win);
        this.dismissGift();
        this._pop.stop();
        // 礼花必须**显式停**：粒子是 FREE（世界坐标烘焙）的，节点停用只是不再更新，
        // 粒子会停在半空；下次打开如果只 reset 不 stop，就会先闪一帧"上次那一屏"。
        this.applyConfetti(false);
        // 复位到设计态：借出去的节点回收后会再借给下一次 openBox，
        // 不复位的话下一次打开的第一帧就是上次停在的半透明/半缩放状态，
        // 而且会带着上一次的结果文案（见 _winDefaultActive 的注释）
        this.resetVariant();
        this._pop.resetPose();
        this.unbindButtons();
    }

    // -----------------------------------------------------------------------
    // 动画（转发给 PopupAnim；做成 public 是为了"换了 win/fail 之后再弹一次"这种场景）
    // -----------------------------------------------------------------------

    public playShow()
    {
        if (this.isWinShown()) this.presentVictory();
        else this._pop.playShow();
    }

    public playHide(onComplete?: () => void)
    {
        this._pop.playHide(onComplete);
    }

    /**
     * 收起动画 + 关掉自己。
     *
     * 覆盖 `closeSelf()` 而不是另开一个 `closeWithAnim()`，是为了让**所有**关闭路径都带上动画
     * —— 两个按钮的回调、`onInputKeyBack()`（安卓返回键）、以及外面 `win.closeSelf()`。
     * 工程里关弹窗只有 `UIManager.closeBox()` 这一条路，没有"按层批量关 box"的逻辑
     * （`closeWindowByLayer` / `destroyWindowExceptNames` 处理的都是 window 不是 box）。
     */
    public async closeSelf(): Promise<void> {
        if (this._closing) return;
        this._closing = true;

        // 节点已经被停用时不要再等动画（tween 不会跑，等下去就永远关不掉）
        if (this._pop != null && this.node != null && this.node.activeInHierarchy) {
            await this._pop.playHideAsync();
        }
        return super.closeSelf();
    }

    /**
     * 安卓返回键。
     *
     * ⚠️ **不能**像别的弹窗那样只关掉自己：关卡结算之后盘面是冻住的
     * （见 GameDataManager.LevelState —— 只有 Playing 才接受点击），
     * 光关弹窗会留下一个"既玩不了、又不会再弹结算"的死局。
     * 所以返回键按"默认那个按钮"处理 —— 赢了当「下一关」、输了当「重玩」。
     */
    public onInputKeyBack(): Promise<void> {
        if (this.reward.active) {
            this.dismissGift();
            return Promise.resolve();
        }
        return this.onResultButton(this._lastIsWin);
    }

    // -----------------------------------------------------------------------
    // 结果（win / fail）
    // -----------------------------------------------------------------------

    /**
     * 只切 win_node / fail_node 的 active，不碰标题、不重播动画。
     * 给"弹窗已经开着、结果才定下来"的场景用；刚打开就走 ResultPara。
     */
    public setResult(isWin: boolean)
    {
        const panel = this.panelNode();
        if (panel == null) return;

        const winNode = panel.parent.getChildByName("win_node");
        const failNode = panel.parent.getChildByName("fail_node");
        if (winNode != null) winNode.active = isWin;
        if (failNode != null) failNode.active = !isWin;

        // 胜利 / 失败两套设计稿尺寸不同：根节点压缩系数和背景铺满都跟着结果走
        const page = isWin ? PAGE_WIN : PAGE_FAIL;
        this.node.setScale((16 / 9) * (page.w / page.h), 1, 1);
        UIFit.fitBg(this.node, "bg");
        // 底板（整屏背景）刚被换了缩放，弹窗动画的设计态缩放要跟着更新
        if (this._pop != null) this._pop.refreshHomeScale();
        if (this.activeSelf) this.onLayout();

        // 礼花跟着结果走：弹窗已经开着、结果才定下来（"先弹窗后算账"）时也要跟上，
        // 否则会出现"输了还在撒花"或者"赢了没花"。
        this.applyConfetti(isWin);
    }

    private applyResult(para: ResultPara)
    {
        if (para.isWin != null)
        {
            this._lastIsWin = para.isWin;
            this.setResult(para.isWin);
        }

        // if (para.title != null)
        // {
        //     const label = this.titleLabel();
        //     if (label != null) label.string = para.title;
        // }
    }

    public onMenuIndexChanged(para: MenuPara){
        // this.curId = para.id;
        // this.refreshItemSpaceShow();
    }

    public refreshItemSpaceShow()
    {
    }

    // -----------------------------------------------------------------------
    // 按钮
    // -----------------------------------------------------------------------

    /**
     * 挂按钮回调。
     *
     * 用"已解析出来的节点 + getComponent(Button)"，**不用**
     * `this.addComponent<UIButton>(UIButton, "bg/win_node/btn_next")` ——
     * 按路径解析走的是 getChildByPath，第一个 "bg" 就匹配到全屏遮罩了，
     * 后面根本找不到 win_node，结果是 Log.error + 按钮点不动。
     */
    private bindButtons()
    {
        this.unbindButtons();

        const winBtnNode = this.buttonNode("win_node", "btn_next");
        const failBtnNode = this.buttonNode("fail_node", "btn_replay");
        const reviveBtnNode = this.buttonNode("fail_node", "btn_revive");
        const _homeNode = this.buttonNode("win_node", "btn_home");
        const _homeNode2 = this.buttonNode("fail_node", "btn_home");

        this._winButton = winBtnNode != null ? winBtnNode.getComponent(Button) : null;
        this._failButton = failBtnNode != null ? failBtnNode.getComponent(Button) : null;
        this._reviveButton = reviveBtnNode != null ? reviveBtnNode.getComponent(Button) : null;
        this._homeButton = _homeNode != null ? _homeNode.getComponent(Button) : null;
        this._homeButton2 = _homeNode2 != null ? _homeNode2.getComponent(Button) : null;

        if (this._winButton != null) this._winButton.node.on(Button.EventType.CLICK, this.onClickNext, this);
        if (this._failButton != null) this._failButton.node.on(Button.EventType.CLICK, this.onClickReplay, this);
        if (this._reviveButton != null) this._reviveButton.node.on(Button.EventType.CLICK, this.onClickRevive, this);
        if (this._homeButton != null) this._homeButton.node.on(Button.EventType.CLICK, this.onClickHome, this);
        if (this._homeButton2 != null) this._homeButton2.node.on(Button.EventType.CLICK, this.onClickHome, this);
        this._winButton.node.active = GameDataManager.instance.gameMode == BattleMode.Main;
    }

    private unbindButtons()
    {
        if (this._winButton != null) this._winButton.node.off(Button.EventType.CLICK, this.onClickNext, this);
        if (this._failButton != null) this._failButton.node.off(Button.EventType.CLICK, this.onClickReplay, this);
        if (this._reviveButton != null) this._reviveButton.node.off(Button.EventType.CLICK, this.onClickRevive, this);
        if (this._homeButton != null) this._homeButton.node.off(Button.EventType.CLICK, this.onClickHome, this);
        if (this._homeButton2 != null) this._homeButton2.node.off(Button.EventType.CLICK, this.onClickHome, this);
        this._winButton = null;
        this._failButton = null;
        this._reviveButton = null;
        this._homeButton = null;
        this._homeButton2 = null;
    }

    /**
     * 结算弹窗里「下一关 / 重玩」这两个按钮的公共出口。
     * （第三个按钮「复活」不走这里 —— 它不换关、不重铺，见 onRevive。）
     *
     * 弹窗自己**不认识关卡**（连 curFightLevelId 都不该知道），只把"玩家选了哪个"报上去；
     * 「下一关到底是第几关」交给 GameDataManager —— 只有它同时握着当前关卡号和关卡总数。
     *
     * 顺序是「先收弹窗、再推进关卡」，不能反过来：反过来的话新盘会在弹窗底下先铺好，
     * 收起动画那 0.2 秒里玩家能看到"新盘已经在了"的穿帮。
     */
    private async onResultButton(isNext: boolean)
    {
        if (this.presenting || this.reward.active || this._closing) return;
        console.log("[UIGameResultView] 点击 " + (isNext ? "btn_next" : "btn_replay"));
        const game = GameDataManager.instance;
        if (isNext && game?.gameMode === BattleMode.Puzzle && game.getAlbumCount() >= PuzzleProgress.DOGS) {
            await this.onClickHome();
            return;
        }
        await this.closeSelf();
        if (GameDataManager.instance != null) GameDataManager.instance.OnResultButton(isNext);
    }

    private onClickNext() { 
        if (SoundManager.instance != null) 
            SoundManager.instance.playSound(SoundManager.SFX_CLICK);
        this.onResultButton(true); 
    }
    /**
     * 「重玩」：要过一次激励广告。
     * 广告**看完**才收弹窗、重开本关（没看完 / 没货 ⇒ `showRewardAds` 不回调，按钮等于没生效，
     * 这是 AdsManager 里刻意保留的「宁可不出、不可白给」行为）。
     */
    private onClickReplay() { 
        if (SoundManager.instance != null) 
            SoundManager.instance.playSound(SoundManager.SFX_CLICK);
        this.onResultButton(false);
    }

    /**
     * 「复活」：**不重开本关**，把同一盘棋继续下去，只补时间。
     *
     * ⚠️ 原先这里是 `this.onResultButton(false)` —— 和「重玩」一字不差，
     * 玩家看到「复活」、拿到「重玩」（盘面重铺、进度全丢）。那是**功能缺口**，
     * 不是按钮绑错；现在改走 GameDataManager.ReviveLevel()：
     * 盘面原样保留、levelState 回到 Playing、倒计时补一段。
     *
     * 顺序和 onResultButton 一致 ——「先收弹窗、再动作」，否则复活后盘面会在
     * 弹窗底下先动起来，收起动画那 0.2 秒里玩家能看到穿帮。
     */
    private async onRevive()
    {
        console.log("[UIGameResultView] 点击 btn_revive（复活：补时继续本关）");
        await this.closeSelf();
        if (GameDataManager.instance != null) GameDataManager.instance.ReviveLevel();
    }

    private async onClickHome() {
        if (this.presenting || this.reward.active || this._closing) return;
        if (SoundManager.instance != null) 
            SoundManager.instance.playSound(SoundManager.SFX_CLICK);
        await this.closeSelf();
        await UIManager.instance.destroyWindow<UIGameMainView>(UIGameMainView);

        // 回哪里，取决于这一局是**从哪儿进的**：
        //  · 普通关卡（大门 / 每日挑战）：大门一直在栈底，重开一次大门就能回到它；
        //  · 拼图活动：关卡界面是压在拼图界面上面开的（见 UIPuzzleView.onClickStart），
        //    这时候重开大门会把大门顶到最上层、把拼图界面盖住，玩家就"没退回拼图界面"了。
        //    正确做法是重新激活拼图窗口本身：openWindow 走已有窗口，会把节点顶到最前
        //    并再跑一次 onEnable -> refresh()，正好把刚解锁的格子刷出来。
        // 按名字操作，不走静态 import —— UIPuzzleView / UIGameMainView / 本文件
        // 之间已经是一圈循环依赖，多一条边只会让打包时的循环告警更多。
        const puzzleWin = UIManager.instance.getWindow(UIGameResultView.PUZZLE_UI_NAME, 1);
        if (puzzleWin != null)
        {
            // openWindow 的泛型要从类推断，这里只有名字，所以单独放宽一次签名
            const openByName = UIManager.instance.openWindow as unknown as
                (ui: string, path: string) => Promise<void>;
            await openByName.call(UIManager.instance, UIGameResultView.PUZZLE_UI_NAME, UIGameResultView.PUZZLE_PREFAB_PATH);
        }
        else
        {
            await UIManager.instance.openWindow(UIGateView, UIGateView.PrefabPath);
        }
     }

    /** 拼图界面在 UIManager 里的注册名 / 预制体路径。这里只用来"回到拼图界面"，不 import 那个类 */
    private static readonly PUZZLE_UI_NAME: string = "UIPuzzleView";
    private static readonly PUZZLE_PREFAB_PATH: string = "ui/uipuzzle/prefabs/uiPuzzleView";

    /** 「复活」：同样要过一次激励广告，看完才补时继续本关 */
    private onClickRevive() { 
        if (SoundManager.instance != null) 
            SoundManager.instance.playSound(SoundManager.SFX_CLICK);
        AdsManager.instance.showRewardAds("result_revive", () => this.onRevive());
    }

    // -----------------------------------------------------------------------
    // 节点取用
    // -----------------------------------------------------------------------

    private panelNode(): Node
    {
        return this._pop != null ? this._pop.panel : null;
    }

    // -----------------------------------------------------------------------
    // 礼花
    // -----------------------------------------------------------------------

    /**
     * 屏幕上现在展示的是不是"赢"。
     *
     * 直接看 `win_node` 的 active，不看 `_lastIsWin` —— 后者只由 `ResultPara.isWin` 维护，
     * `setResult()` 改不了它，两处状态会漂。屏幕上是什么就是什么，只认一个来源。
     */
    private isWinShown(): boolean
    {
        const panel = this.panelNode();
        if (panel == null) return true;
        const winNode = panel.parent.getChildByName("win_node");
        return winNode != null ? winNode.active : true;
    }

    /**
     * 开/关礼花。`Confetti` 容器下的所有 ParticleSystem2D 一起处理
     * （三套发射器只是颜色不同，参数在 `fx_tools/fx_defs.py` 里，和参考视频对过）。
     *
     * ⚠️ 关的时候必须 `stopSystem()`，不能用"把 emissionRate 调 0"：
     *   调 0 只是不再产生新粒子，已经在飞的会一直飞完（3.45 秒），
     *   而弹窗 0.18 秒就收完了 —— 那段时间礼花会挂在已经消失的界面上。
     *   `stopSystem()` 会把 `_stopped` 置 true，`_canRender()` 立刻返回 false，
     *   当帧全部消失。这正是关弹窗想要的效果（代价是它**不能**用来做"停止发射但让粒子飞完"，
     *   引擎那句注释是错的）。
     */
    private applyConfetti(on: boolean)
    {
        const list = this.confettiSystems();
        for (let i = 0; i < list.length; i++)
        {
            const ps = list[i];
            if (ps == null || !ps.isValid || ps.node == null) continue;
            if (on) ps.resetSystem();
            else ps.stopSystem();
        }
    }

    /** 懒解析 + 缓存。预制体里没有 `Confetti` 时返回空数组（老版本预制体不会报错）。 */
    private confettiSystems(): ParticleSystem2D[]
    {
        if (this._confetti != null) return this._confetti;

        const holder = this.node.getChildByName("Confetti");
        this._confetti = holder != null
            ? holder.getComponentsInChildren(ParticleSystem2D)
            : [];
        return this._confetti;
    }

    /**
     * 生效的变体（win_node / fail_node）里**所有**可见按钮；两个变体都关着时返回空数组。
     *
     * ⚠️ 这里以前只返回**一个**节点：
     *        return owner.getChildByName(owner === winNode ? "btn_next" : "btn_replay");
     *   而预制体 `uiGameResultView` 的 fail_node 下挂着**两个**按钮 ——
     *   `btn_replay`（x=-140，"重玩"）和 `btn_revive`（x=+140，"复活"），同一排并排、
     *   两个都是 active。于是 `btn_revive` 虽然挂了点击回调、也画在屏幕上，却不进
     *   PopupAnim 的 `_targets`：
     *     a) 不参与"按钮比底板晚一拍"的弹出 —— 重玩从 0.80 倍弹上来，复活一直停在 1.0 倍，
     *        同一排两个按钮动作不一致；
     *     b) 不参与 `setButtonsInteractable(false)` —— 弹出那 0.42s 里重玩点不动、复活点得动。
     *
     * 根因是**同一份按钮名单写了两处**（`bindButtons()` 一份、这里又手写一份），两份漂了。
     * 所以改成**从变体的子节点里扫**：谁挂着 cc.Button 谁就是按钮 —— 名单不存在了，
     * 以后预制体再加按钮也不会漏。
     *
     * 只扫**直接**子节点：预制体里按钮都是变体的直接子节点，没有再嵌一层。
     * 判据见 `level_tools/verify_level_loop.py` 第 17 项。
     */
    private activeButtonNodes(): Node[]
    {
        const panel = this.panelNode();
        if (panel == null) return [];

        const winNode = panel.parent.getChildByName("win_node");
        const failNode = panel.parent.getChildByName("fail_node");

        const owner = (winNode != null && winNode.active) ? winNode
                    : ((failNode != null && failNode.active) ? failNode : null);
        if (owner == null) return [];

        const result: Node[] = [];
        const children = owner.children;
        for (let i = 0; i < children.length; i++)
        {
            const child = children[i];
            if (!child.active) continue;
            if (child.getComponent(Button) == null) continue;
            result.push(child);
        }
        return result;
    }

    private buttonNode(variantName: string, buttonName: string): Node
    {
        const panel = this.panelNode();
        if (panel == null) return null;
        const variant = panel.parent.getChildByName(variantName);
        return variant != null ? variant.getChildByName(buttonName) : null;
    }

    private titleLabel(): Label
    {
        const panel = this.panelNode();
        if (panel == null) return null;
        const winNode = panel.parent.getChildByName("win_node");
        const titlebg = winNode.getChildByName("levelBg");
        const textNode = titlebg != null ? titlebg.getChildByName("level_txt") : null;
        return textNode != null ? textNode.getComponent(Label) : null;
    }

    private captureDefaults()
    {
        const panel = this.panelNode();
        if (panel == null) return;

        const winNode = panel.parent.getChildByName("win_node");
        this._winDefaultActive = winNode != null ? winNode.active : true;

        const label = this.titleLabel();
        label.node.parent.active = GameDataManager.instance.gameMode == BattleMode.Main
        label.string = I18NManager.instance != null
            ? I18NManager.instance.tf(I18NKey.Game_Level_Format, GameDataManager.instance.curFightLevelId)
            : `第${GameDataManager.instance.curFightLevelId}关`;
        // this._defaultTitle = label != null ? label.string : "";
    }

    private resetVariant()
    {
        const panel = this.panelNode();
        if (panel == null) return;

        if (this._winDefaultActive != null)
        {
            const winNode = panel.parent.getChildByName("win_node");
            const failNode = panel.parent.getChildByName("fail_node");
            if (winNode != null) winNode.active = this._winDefaultActive;
            if (failNode != null) failNode.active = !this._winDefaultActive;
        }

        // if (this._defaultTitle != null)
        // {
        //     const label = this.titleLabel();
        //     if (label != null) label.string = this._defaultTitle;
        // }
    }
}
