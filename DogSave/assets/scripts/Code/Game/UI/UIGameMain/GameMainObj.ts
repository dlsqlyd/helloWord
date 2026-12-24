import { FeedbackView } from "../../FeedbackView";
import { LevelFeedback } from "../../LevelFeedback";
import { CacheKeys } from "../../../Module/Const/CacheKeys";
import { CacheManager } from "../../../Module/Player/CacheManager";
import { LangType } from "../../../Module/Const/LangType";
import { LevelRules } from "../../LevelRules";
import { native, sys, _decorator, Animation, AnimationClip, Button, Color, Component, director, find, Graphics, instantiate, Prefab, Label, Layout, Node, ParticleSystem2D, Rect, Size, Sprite, SpriteFrame, Tween, tween, UIOpacity, UITransform, Vec3, Widget } from 'cc';
import { $ } from '../../../../../../extensions/taowu-editor/source/panel';
import { BattleMode, CrystalPair, GameDataManager, HolderSpot, ItemID, LevelConfig, LevelState, SlotFlag } from '../../GameDataManager';
import { DogThief } from './DogThief';
import { CountdownGlow } from './CountdownGlow';
import { ChairNode } from './ChairNode';
import { DogColor, DogNode, DogState, DogMoveAudio } from './DogNode';
import { DoorNode, DoorState } from './DoorNode';
import { RoomNode, RoomState } from './RoomNode';
import { ResourceManager } from '../../../Module/Resource/ResourceManager';
import { SoundManager } from '../../../Module/Resource/SoundManager';
import { AdsManager } from '../../Ads/AdsManager';
import { load } from '../../../../../../extensions/taowu-editor/source/main';
import { UIManager } from '../../../Module/UI/UIManager';
import { UIFit } from '../../../Module/UI/UIFit';
import { UIGameResultView } from './UIGameResultView';
import { I18NKey } from '../../../Module/Const/I18NKey';
import { I18nLabelBinder } from "../../../Module/I18N/I18nLabelBinder";
import { I18NManager } from '../../../Module/I18N/I18NManager';
import { UIToast } from '../UICommon/UIToast';
const { ccclass, property } = _decorator;

@ccclass('GameMainObj')
export class GameMainObj extends Component {
      
    /** 爆炸特效的场次号：连锁爆炸时用来作废上一发挂着的收尾回调。 */
    private _bombFxToken: number = 0;

    @property(Button)
    public helpBtn: Button;

    @property(Prefab)
    public itemHelpPrefab: Prefab;
    @property(Label)
    public iqValue: Label;
    @property(Sprite)
    public iqProgress: Sprite;
    @property(Prefab)
    public resetFeedbackPrefab: Prefab;
    @property(Prefab)
    public introFeedbackPrefab: Prefab;
    @property(Prefab)
    public hardFeedbackPrefab: Prefab;
    @property(Prefab)
    public recordFeedbackPrefab: Prefab;

    @property(Prefab)
    public guideHandPrefab: Prefab;

    private guideHand: Node = null;
    private guideKennel = false;
    private kennelTip: Node = null;
    private kennelText: I18nLabelBinder = null;
    private guideHelp = false;
    private guideGreen = false;
    private guideHammer = false;
    private guideTarget: Node = null;

    private initGuides(): void {
        this.hideGuide();
        const data = GameDataManager.instance;
        const main = data.gameMode === BattleMode.Main;
        this.guideGreen = main && data.curFightLevelId === 1;
        this.guideHelp = main && data.curFightLevelId === 2;
        this.clearKennelTip();
        this.guideKennel = main && data.curFightLevelId === 3;
        this.guideHammer = data.crystalPairs.length > 0 && !CacheManager.instance.getInt("Dogsave_GuideHammer");
    }

    private hideGuide(): void {
        if (this.guideHand) this.guideHand.active = false;
        this.guideTarget = null;
    }

    private pointGuide(target: Node, above = false, other?: Node): void {
        if (!this.guideHand) {
            this.guideHand = instantiate(this.guideHandPrefab);
            this.node.addChild(this.guideHand);
        }
        const hand = this.guideHand;
        if (this.guideTarget !== target) {
            hand.active = false;
            // 右上角的问号从左下方点，避免袖口超出屏幕。
            hand.angle = above ? 190 : target === this.helpBtn.node ? -24 : 12;
            this.guideTarget = target;
            hand.active = true;
        }
        // 组内两端的中点即为指尖落点，布局变化后按世界坐标重新对齐。
        const a = target.worldPosition;
        const b = other ? other.worldPosition : a;
        hand.setWorldPosition((a.x + b.x) / 2, (a.y + b.y) / 2, a.z);
    }

    private refreshGuide(): void {
        const data = GameDataManager.instance;
        if (!data || data.levelState !== LevelState.Playing || this.itemHelp) return this.hideGuide();
        // 赎金是持续提醒，不受首次引导、选中或其他狗飞行的影响。
        if (data.stolenDogs.length && this.ransom?.activeInHierarchy) return this.pointGuide(this.ransom, true);
        if (this._isHammering || this._isShuffling || !data.isCanClick) return this.hideGuide();
        if (this.guideGreen) {
            const chairs = data.curLevelConfig.chairs;
            // 只在原来的两组绿狗仍在椅子末端时提示，重排后不指向错误颜色。
            const green = (id: number, count: number) => {
                const dogs = chairs[id]?.dogs;
                let i = data.GetTopDogSlot(id);
                const end = i;
                while (i >= 0 && dogs[i] === DogColor.Green) i--;
                return end - i === count;
            };
            if (green(0, 2) && green(1, 4)) {
                const id = data.curSelectChairIdx === 0 ? 1 : 0;
                const slots = this.chairNodes[id].sortDog;
                const end = data.GetTopDogSlot(id);
                return this.pointGuide(slots[end].node, false, slots[end - (id === 0 ? 1 : 3)].node);
            }
        }
        if (this.guideKennel) {
            const room = this.roomNodes[0];
            const slot = data.GetTopDogSlot(0);
            if (slot < 0 || room.sleepDogColor !== DogColor.None) return this.hideGuide();
            if (data.curSelectChairIdx === 0) return this.pointGuide(room.touchNode, true);
            return this.pointGuide(this.chairNodes[0].sortDog[slot].node);
        }
        if (this.guideHelp) return this.pointGuide(this.helpBtn.node);
        if (this.guideHammer && data.GetUsablePairs().length)
            return this.pointGuide(this.goldenHammerBtn.node, true);
        this.hideGuide();
    }

    private clearKennelTip(): void {
        this.unschedule(this.clearKennelTip);
        this.kennelText?.disable();
        this.kennelText = null;
        this.kennelTip?.destroy();
        this.kennelTip = null;
    }

    private showKennelTip(room: RoomNode): void {
        this.guideKennel = false;
        this.hideGuide();
        const tip = this.kennelTip = new Node("KennelTip");
        tip.layer = room.node.layer;
        room.node.addChild(tip);
        // 从第一个狗窝向右展开，尖角的横坐标保持在狗窝中心。
        tip.setPosition(0, 110, 0);
        const g = tip.addComponent(Graphics);
        const bubble = (offset: number, color: Color) => {
            g.fillColor = color;
            g.roundRect(-170, 26 + offset, 560, 94, 34);
            g.moveTo(-24, 29 + offset);
            g.lineTo(0, offset);
            g.lineTo(24, 29 + offset);
            g.close();
            g.fill();
        };
        bubble(-6, new Color(169, 96, 39, 150));
        bubble(0, new Color(236, 156, 65));
        g.fillColor = new Color(255, 247, 225);
        g.roundRect(-166, 30, 552, 86, 30);
        g.moveTo(-20, 33);
        g.lineTo(0, 6);
        g.lineTo(20, 33);
        g.close();
        g.fill();

        const text = new Node("Hint");
        text.layer = tip.layer;
        tip.addChild(text);
        text.setPosition(110, 73, 0);
        const label = text.addComponent(Label);
        label.useSystemFont = true;
        label.isBold = true;
        label.fontSize = 36;
        label.lineHeight = 48;
        label.color = new Color(94, 43, 23);
        label.enableWrapText = false;
        label.overflow = Label.Overflow.SHRINK;
        text.getComponent(UITransform).setContentSize(512, 66);
        label.string = I18NManager.instance?.curLangType === LangType.Chinese
            ? "狗窝可以临时存放一只狗狗在这里" : "";
        this.kennelText = new I18nLabelBinder(tip, [{ path: "Hint", key: I18NKey.Guide_Kennel }]);
        this.kennelText.enable();
        tip.setScale(0.2, 0.2, 1);
        tween(tip).to(0.22, { scale: new Vec3(1, 1, 1) }, { easing: "backOut" }).start();
        this.scheduleOnce(this.clearKennelTip, 5);
    }

    private itemHelp: Node = null;

    @property(Prefab)
    public thiefPrefab: Prefab;

    private thief: DogThief = null;
    private thiefClock = 0;
    private thiefSeen = false;
    private ransom: Node;

    private resetThief(): void {
        this.thief?.node.destroy();
        this.thief = null;
        this.thiefClock = 0;
        this.thiefSeen = false;
    }

    private layoutItemBar(): void {
        const data = GameDataManager.instance;
        const main = data.gameMode === BattleMode.Main;
        const level = data.curFightLevelId;
        const hammer = this.goldenHammerBtn.node;
        hammer.active = !main || level >= LevelRules.CRYSTAL_START_LEVEL;
        this.ransom.active = !main || level > LevelRules.THIEF_AFTER;

        // 保持预制体的按钮顺序和中心间距，每次换关都从中线重新排布。
        const buttons = [this.resetBtn.node, hammer, this.addtimeBtn.node, this.undoBtn.node, this.ransom]
            .filter(node => node.active);
        const middle = (buttons.length - 1) / 2;
        buttons.forEach((node, index) => {
            node.setPosition((index - middle) * 148, node.position.y, node.position.z);
        });
    }

    private setupRansom(): void {
        this.resetThief();
        this.ransom = this.undoBtn.node.parent.getChildByName("ransom_Button");
        this.ransom.off(Button.EventType.CLICK, this.onRansom, this);
        this.ransom.on(Button.EventType.CLICK, this.onRansom, this);
    }

    private tickThief(dt: number, data: GameDataManager): void {
        if ((data.gameMode === BattleMode.Main && data.curFightLevelId <= LevelRules.THIEF_AFTER) ||
            AdsManager.instance?.isFullScreenShowing) return;
        if (data.isFinalDelivery()) {
            if (this.thief) this.resetThief();
            return;
        }
        if (this.thief && this.thief.tick(dt, chance => this.trySteal(data, chance))) {
            this.thief.node.destroy();
            this.thief = null;
        }
        this.thiefClock += dt;
        if (this.thiefClock < LevelRules.THIEF_INTERVAL) return;
        this.thiefClock %= LevelRules.THIEF_INTERVAL;
        const chance = this.thiefSeen ? LevelRules.THIEF_REPEAT_CHANCE : LevelRules.THIEF_FIRST_CHANCE;
        if (this.thief || Math.random() >= chance) return;
        this.thiefSeen = true;
        const board = this.node.getChildByPath("bg/centerNode");
        const actor = instantiate(this.thiefPrefab);
        board.addChild(actor);
        this.thief = actor.getComponent(DogThief);
        const screen = UIManager.instance.resolution;
        const side = Math.random() < 0.5 ? -1 : 1;
        const edgeX = side * screen.x / (2 * this.node.scale.x);
        const startX = (edgeX - board.position.x) / board.scale.x + side * 80;
        const lowest = Math.min(...this.chairNodes.filter(c => c.node.activeInHierarchy).map(c => c.node.position.y));
        this.thief.begin(startX, lowest - 94, board.scale.y);
    }

    private trySteal(data: GameDataManager, chance: number): boolean {
        if (!data.isCanClick || this._isHammering || this._isShuffling) return false;
        // 先决定本轮是否出手，再对每把椅子的末端狗独立抽取，最多带走一只。
        if (Math.random() >= chance) return false;
        const targets: { id: number, slot: number }[] = [];
        data.curLevelConfig.chairs.forEach(({ dogs, isVisible }, id) => {
            if (!isVisible) return;
            const slot = data.GetTopDogSlot(id);
            if (!data.canSteal(id, slot)) return;
            const paired = slot > 0 && dogs[slot] === dogs[slot - 1];
            const probability = paired ? LevelRules.THIEF_PAIRED_CHANCE : LevelRules.THIEF_LONE_CHANCE;
            if (Math.random() < probability) targets.push({ id, slot });
        });
        if (!targets.length) return false;
        const { id, slot } = targets[Math.floor(Math.random() * targets.length)];
        const dog = this.chairNodes[id].sortDog[slot];
        if (!dog.dogIcon.spriteFrame || !dog.dogIcon.node.activeInHierarchy || !data.takeDog(id, slot)) return false;
        this.thief.capture(dog.dogIcon);
        dog.CreateDog(DogColor.None);
        this.layoutShelfSlots(id);
        data.CheckDogFlyToCar();
        const zh = I18NManager.instance?.curLangType === LangType.Chinese;
        UIToast.showToast(zh ? "狗狗被偷了！点击赎金找回" : "Dog stolen! Tap the paw coin to rescue it.");
        return true;
    }

    private onRansom(): void {
        const data = GameDataManager.instance;
        if (data.levelState !== LevelState.Playing || !data.isCanClick || this.itemHelp ||
            this._isHammering || this._isShuffling || !this.ransom.active) return;
        const zh = I18NManager.instance?.curLangType === LangType.Chinese;
        if (!data.stolenDogs.length) {
            UIToast.showToast(zh ? "没有需要赎回的狗狗" : "No stolen dogs.");
            return;
        }
        // 动画池也包含正在落下的副本。只取消实际选中，飞行和补位仍由 isCanClick 保护。
        const chairId = data.curSelectChairIdx;
        const roomId = data.curSelectRoomIdx;
        if (chairId >= 0) {
            data.ClearSelectChairId();
            this.PlayEndHover(chairId);
        }
        if (roomId > 0) {
            data.curSelectRoomIdx = -1;
            this.PlayEndHoverByRoomId(roomId);
        }
        // 已送走整排狗的椅子虽然数据全空，节点却已隐藏，不能作为赎回落点。
        const free: { id: number, slot: number }[] = [];
        data.curLevelConfig.chairs.forEach(({ isVisible }, id) => {
            if (!isVisible) return;
            const slot = data.GetTopDogSlot(id) + 1;
            if (data.canReturnDog(id, slot)) free.push({ id, slot });
        });
        if (!free.length) {
            UIToast.showToast(zh ? "请先腾出一个空位" : "Make room for a dog first.");
            return;
        }
        if (!data.GetItemNum(ItemID.RansomItem)) {
            this.GrantItemByAd(ItemID.RansomItem, "item_ransom", () => this.onRansom());
            return;
        }
        const { id, slot } = free[Math.floor(Math.random() * free.length)];
        if (!data.returnDog(id, slot)) return;
        this.layoutShelfSlots(id);
        const dog = this.chairNodes[id].sortDog[slot];
        dog._stopTween();
        dog.StopAnim();
        dog.ResetPosition();
        dog.ResetPose();
        dog.dogIcon.node.active = true;
        dog.CreateDog(data.curLevelConfig.chairs[id].dogs[slot]);
        this.ConsumeItem(ItemID.RansomItem);
        if (!data.stolenDogs.length) this.hideGuide();
        const release = data.BeginChairFlight(id);
        this.scheduleOnce(() => {
            if (release()) data.CheckDogFlyToCar();
        }, 0.45);
    }


    @property(Label)
    public levelText: Label;

    /**
     * 顶部倒计时文案（预制体里的 `bg/TopNode/timeBg/time_txt`，设计态写死的是 "120秒"）。
     *
     * 这个 Label 在预制体里一直存在、也一直显示，但**从来没有任何代码写过它** ——
     * 也就是说它显示的是一个和当前关卡无关的假数字。真正的倒计时在
     * GameDataManager.curTime 里，这里只负责把它画出来（见 update / RefreshTimeText）。
     */
    @property(Label)
    public timeText: Label;
    
    @property(Button)
    public settingBtn: Button;
    @property(Button)
    public resetBtn: Button;
    @property(Button)
    public addtimeBtn: Button;

    /** 第三个道具：金色锤子（预制体里的 `bg/bottomNode/golden_Button`） */
    @property(Button)
    public goldenHammerBtn: Button;
    @property(Button)
    public undoBtn: Button;

    /**
     * 四个道具按钮右下角的**数量**文案（预制体里 `reset_Button/count_txt`、
     * `add_Button/count_txt`、`golden_Button/count_txt`、`undo_Button/count_txt`）。
     *
     * 这几块原来是烘在 PNG 里的「+」角标 —— 加号换成数量之后就不能再烘了，
     * 数量是运行时数据（`GameDataManager.GetItemNum(ItemID)`），
     * 所以改成预制体里叠一个 Label，由 `RefreshItemCount()` 写。
     */
    @property(Label)
    public resetCountText: Label;
    @property(Label)
    public addtimeCountText: Label;
    @property(Label)
    public goldenHammerCountText: Label;
    @property(Label)
    public undoCountText: Label;

    @property(ChairNode)
    public chairNodes:ChairNode[] = [];

    @property(DoorNode)
    public doorNodes:DoorNode[] = [];

    @property(RoomNode)
    public roomNodes:RoomNode[] = [];

    @property(DogNode)
    public NoUsedDogs:DogNode[] = [];

    public UsingdDogs:DogNode[] = [];

    /** 「+20 秒」一次加多少秒 */
    private static readonly ADD_TIME_SECONDS: number = 20;

    // 以系统安全区宽度为基准。槽位按可见耳朵定位，忽略贴图两侧的透明边。
    private static readonly SHELF_GAP_RATIO = 0.091;
    private static readonly ROW_PITCH_RATIO = 0.196;
    private static readonly SHELF_DESIGN_WIDTH = 398;
    private static readonly INNER_SLOT_INSET = 37;
    // 各狗型从中心到左、右轮廓的距离，允许耳尖和脚边略微出屏。
    private static readonly EDGE_INSETS: Partial<Record<DogColor, [number, number]>> = {
        [DogColor.Orange]: [29, 32],
        [DogColor.Pink]: [36, 35],
        [DogColor.Blue]: [29, 32],
        [DogColor.Green]: [42, 42],
        [DogColor.Purple]: [32, 32],
        [DogColor.Yellow]: [32, 35],
        [DogColor.Mint]: [29, 32],
        [DogColor.Grey]: [46, 44],
    };
    private shelfWidth = GameMainObj.SHELF_DESIGN_WIDTH;
    private hoverReduction = 0;

    /** 顶栏和底部工具栏固定。先收起留白，连选中态也放不下时才缩小整排狗。 */
    private static fitRows(width: number, height: number, rows: number)
    {
        const gap = width * GameMainObj.SHELF_GAP_RATIO;
        const shelfWidth = (width - gap) / 2;
        const target = shelfWidth / GameMainObj.SHELF_DESIGN_WIDTH;
        const intervals = rows - 1;
        // 高度从原狗屋下沿量到托盘锚点。狗屋最多上移 46，屋顶距顶栏仍有 23。
        const doorTravel = 12;
        const regular = 140 + (162 + 54 + intervals * 168) * target;
        // 紧凑模式的最后一排需避开托盘选中态和墙脚线，二者取较高者。
        const compactRows = 139 + intervals * 152;
        const compact = compactRows * target + Math.max(108, 115 * target) - doorTravel;
        const compression = Math.max(0, Math.min(1, (regular - height) / (regular - compact)));
        const doorLift = doorTravel * compression;
        const space = height + doorLift;
        const scale = Math.min(target, space / (compactRows + 115), (space - 108) / compactRows);
        const above = (162 - 23 * compression) * scale;
        const regularBottom = 140 + 54 * scale;
        const below = regularBottom + (Math.max(108, 115 * scale) - regularBottom) * compression;
        const pitch = Math.min(width * GameMainObj.ROW_PITCH_RATIO,
            (space - above - below) / Math.max(1, intervals));
        return { gap, shelfWidth, scale, doorLift, compression, pitch, above, below };
    }

    /** 只调整各组的几何位置。切换屏幕尺寸时不要重新铺狗、复位选中态或重启计时。 */
    public layoutBoard(): void
    {
        const bg = this.node.getChildByName("bg");
        const top = bg.getChildByName("TopNode");
        const bottom = bg.getChildByName("bottomNode");
        const board = bg.getChildByName("centerNode");
        const flying = bg.getChildByName("AnimDog");
        // 子节点强制刷新对齐时也会递归重排已禁用的父 Widget，需同时清除固定的对齐边。
        for (const node of [top, bottom, board])
        {
            const widget = node.getComponent(Widget);
            if (widget != null) {
                widget.enabled = false;
                widget.isAlignTop = false;
                widget.isAlignBottom = false;
                widget.isAlignHorizontalCenter = false;
            }
        }

        const area = UIFit.layout(this.node);
        const centerX = (area.left + area.right) / 2;
        // 数量角标的下沿距 bottomNode 原点 325。底部整组固定在广告安全线，不随排数移动。
        const trayAnchorY = UIFit.gameToolsBottom(area.safeBottom) + 325;
        top.setPosition(centerX, area.headerY, 0);
        const back = top.getChildByName("Button").getComponent(UITransform);
        const timer = top.getChildByName("timeBg");
        back.setContentSize(142, 144);
        timer.getComponent(UITransform).setContentSize(230, 85);
        back.node.setPosition(area.left - centerX + back.width / 2, 0, 0);
        timer.setPosition(area.right - centerX - timer.getComponent(UITransform).width / 2, 0, 0);
        // 问号和计时器同级，避免跟着倒计时抖动。靠右避开下方的房子。
        this.helpBtn.node.setPosition(timer.position.x + 72, -96, 0);
        this.layoutItemHelp();
        this.countdownGlow?.layout();
        // 活动名称较长，预留两端爪印的位置，避免和文字叠在一起。
        const title = top.getChildByName("levelBg").getComponent(UITransform);
        const event = GameDataManager.instance.gameMode !== BattleMode.Main;
        title.setContentSize(event ? 540 : 442, event ? 135 : 128);
        // 活动关卡标题更宽，右上角标记要避开倒计时。
        const tagX = Math.min(title.node.position.x + title.width * title.node.scale.x / 2 - 38, timer.position.x - 171);
        top.getChildByName("HardTag").setPosition(tagX, title.node.position.y + title.height * title.node.scale.y / 2 - 14, 0);
        this.levelText.node.getComponent(UITransform).width = event ? 340 : 280;
        bottom.setPosition(centerX, trayAnchorY, 0);
        // 原图与托盘对齐时 bottomNode 在 -543.33，移动地垫时保留这段距离。
        UIFit.fitBg(this.node, "bg/background", trayAnchorY + 543.33);

        const chairs = GameDataManager.instance?.curLevelConfig?.chairs;
        if (!chairs?.length) return;
        const count = Math.min(chairs.length, this.chairNodes.length);
        const rows = Math.ceil(count / 2);
        // 行序由关卡表定义。不能用当前可见的椅子数，消除后剩余的狗应留在原位。
        const rowOrder = [3, 1, 0, 2, 4].filter(p => p < rows);
        const safeWidth = area.right - area.left + 2 * area.margin / (this.node.scale.x || 1);
        const doorBottom = area.headerY - 315;
        // 给狗窝上方的待补数量留出空间，队列清空前后保持同一套行距。
        const boardBottom = trayAnchorY + (this.reserveChairBadge ? 68 : 0);
        const available = doorBottom - boardBottom;
        if (safeWidth <= 0 || available <= 108) return;
        const fit = GameMainObj.fitRows(safeWidth, available, rows);
        const { gap, shelfWidth, scale, doorLift, compression } = fit;
        // 以预制体位置为基准，旋转、回前台及换关不会累积偏移。
        for (const door of this.doorNodes) {
            const pos = door.node.position;
            door.node.setPosition(pos.x, -237.9 + doorLift, pos.z);
        }
        const pitch = this.rowPitch = fit.pitch / scale;
        // 悬浮最大抬升约 34，行距从 168 收到 152 时同步减去 16。
        this.hoverReduction = 16 * compression / 34;
        this.shelfWidth = shelfWidth / scale;
        const shelfX = (shelfWidth + gap) / (2 * scale);
        const screenWidth = (UIManager.instance?.resolution?.x ?? 1080) / (this.node.scale.x || 1);
        const sideInset = (screenWidth - safeWidth) / 2;
        // 板面只横向拉长，抵消狗狗放大带来的厚度变化。
        const plateHeight = 54 / Math.max(1, scale);
        // 触摸区向中缝延伸，左右、上下各留出防误触间隙。
        const innerReach = gap / (2 * scale) - 8;
        const touchHeight = pitch - 6;
        const boardY = (doorBottom + doorLift - fit.above + boardBottom + fit.below) / 2;
        for (const group of [board, flying])
        {
            group.setPosition(centerX, boardY, 0);
            group.setScale(scale, scale, 1);
        }
        for (let i = 0; i < count; i++)
        {
            if (chairs[i].displayRow < 0) chairs[i].displayRow = rowOrder.indexOf(i >> 1);
            const row = chairs[i].displayRow;
            const y = ((rows - 1) / 2 - row) * pitch;
            const left = i % 2 === 0;
            // 仅将板面伸出屏幕以遮住外侧圆角，左右安全区可能不对称。
            const bleed = this.shelfWidth * 0.06 + Math.max(0, sideInset + (left ? centerX : -centerX)) / scale;
            const chair = this.chairNodes[i];
            const inward = left ? 1 : -1;
            chair.node.setPosition(left ? -shelfX : shelfX, y, 0);
            // 固定预制体板面上沿（-9.5 + 54 / 2），保证脚掌落在板上。
            chair.bg.setPosition(-inward * bleed / 2, 17.5 - plateHeight / 2, 0);
            chair.bg.getComponent(UITransform).setContentSize(this.shelfWidth + bleed, plateHeight);
            // 触摸区覆盖板面和悬浮的耳朵，避免点到上一排。
            const touch = chair.touchNode;
            touch.setPosition(inward * innerReach / 2, 67 - 7 * compression, touch.position.z);
            touch.getComponent(UITransform).setContentSize(this.shelfWidth + innerReach, touchHeight);
            this.layoutShelfSlots(i);
        }

        // 选中的狗由独立动画层绘制。换屏后只对齐仍被选中的拷贝，不干预正在飞行的动画。
        for (const chair of this.chairNodes)
            for (const dog of chair.sortDog)
                if (dog.AnimDog != null)
                    dog.AnimDog.node.setWorldPosition(dog.node.worldPosition);
        for (const room of this.roomNodes)
            if (room.AnimDog != null)
                room.AnimDog.node.setWorldPosition(room.dogIcon.node.worldPosition);
    }

    /** 动画写入子节点后，只对仍在货架上选中的副本补偿抬升，不改飞行轨迹和托盘。 */
    lateUpdate(): void
    {
        this.refreshGuide();
        // 即使无需压缩抬升高度，也要跟随正在上移的原槽位。
        for (const copy of this.UsingdDogs) {
            const source = copy.AnimDog;
            if (source?.AnimDog !== copy || copy.DogState !== DogState.InSelect) continue;
            const origin = source.node.worldPosition;
            const lift = copy.dogIcon.node.position.y * copy.node.worldScale.y;
            copy.node.setWorldPosition(origin.x, origin.y - lift * this.hoverReduction, origin.z);
        }
    }

    /** 外侧按第一只狗的轮廓贴边，内侧位置固定，中间槽位均分剩余宽度。 */
    private layoutShelfSlots(chairId: number): void
    {
        const gdm = GameDataManager.instance;
        const chair = this.chairNodes[chairId];
        const color = gdm.curLevelConfig.chairs[chairId].dogs[0];
        const left = chairId % 2 === 0;
        const inward = left ? 1 : -1;
        const inset = gdm.IsSlotCrystal(chairId, 0) ? 48
            : (GameMainObj.EDGE_INSETS[color]?.[left ? 0 : 1] ?? 37);
        const slots = chair.node.getChildByName("layout");
        // 关卡预制体会重新启用 Layout，防止帧末用固定间距覆盖槽位。
        const layout = slots.getComponent(Layout);
        if (layout) layout.enabled = false;
        // 从屏幕边向中缝排，左右镜像。保持原有节点顺序和移动规则。
        const span = this.shelfWidth - inset - GameMainObj.INNER_SLOT_INSET;
        const step = span / Math.max(1, slots.children.length - 1);
        for (let i = 0; i < slots.children.length; i++)
        {
            const slot = slots.children[i];
            const index = left ? i : slots.children.length - 1 - i;
            const dx = inward * (inset + index * step - this.shelfWidth / 2);
            slot.setPosition(dx - slots.position.x, slot.position.y, slot.position.z);
        }
    }

    /** 重排动画进行中 —— 期间不接受重复点击，也不让盘面被点 */
    private _isShuffling: boolean = false;

    /**
     * 金色锤子甩锤动画进行中 —— 同样挡重复点击。
     *
     * 和 `_isShuffling` 分开是因为两者可能各自在播（虽然实际不会同时），
     * 而且清锁的时机不一样：重排靠 scheduleOnce，这个靠动画结束回调。
     */
    private _isHammering: boolean = false;

    // Nice 随棋盘加载，其余表扬特效等首帧绘制后再补齐，反复开局只加载一次。
    protected onLoad(): void {
        this.scheduleOnce(() => this.loadPraiseClips(), 0.25);
    }

    private readonly extraPraise: AnimationClip[] = [];

    private loadPraiseClips(): void {
        const anim = this.node.getChildByName('PraiseFx')?.getComponent(Animation);
        if (!anim) return;
        const resources = ResourceManager.instance;
        for (const name of ['praise_wow', 'praise_perfect', 'praise_good', 'praise_well_done']) {
            if (anim.clips.some(clip => clip?.name === name)) continue;
            void resources.loadAsync(AnimationClip, 'ui/uigamemain/animations/fx/' + name).then(clip => {
                if (!clip) return;
                if (!this.isValid || !anim.isValid) {
                    resources.releaseAsset(clip);
                    return;
                }
                this.extraPraise.push(clip);
                anim.addClip(clip);
            }).catch(err => console.warn('[GameMainObj] Praise load failed', name, err));
        }
    }

    private restoreClock: (() => void) | null = null;

    // Creator 3.8.7 的 Scheduler 倍速不覆盖组件和动画。只在收尾期间
    // 放大传入 Director 的帧时间，让所有引擎系统共用同一个时间步长。
    public setDeliverySpeed(speed: 1 | typeof LevelRules.FINAL_DELIVERY_SPEED): void {
        if (speed === 1) {
            this.restoreClock?.();
            this.restoreClock = null;
            return;
        }
        if (this.restoreClock || !this.enabledInHierarchy) return;
        const clock = director as typeof director & { tick(dt: number): void };
        const original = clock.tick;
        const accelerated = (dt: number) => original.call(clock, dt * speed);
        this.restoreClock = () => {
            if (clock.tick === accelerated) clock.tick = original;
        };
        clock.tick = accelerated;
    }

    private showItemHelp(): void {
        const data = GameDataManager.instance;
        if (this.itemHelp || data?.levelState !== LevelState.Playing || data.isFinalDelivery()) return;
        SoundManager.instance?.playSound(SoundManager.SFX_CLICK);
        this.guideHelp = false;
        this.hideGuide();
        const root = this.itemHelp = instantiate(this.itemHelpPrefab);
        this.node.addChild(root);
        const card = root.getChildByName("card");
        const chinese = I18NManager.instance?.curLangType === LangType.Chinese;
        const seconds = GameMainObj.ADD_TIME_SECONDS;
        const set = (name: string, zh: string, en?: string) => {
            const label = card.getChildByName(name).getComponent(Label);
            if (chinese) {
                label.useSystemFont = true;
                label.isBold = !name.endsWith("Desc");
                label.string = zh;
            } else if (en) {
                label.string = en;
            }
        };
        set("title", "道具说明");
        set("shuffleTitle", "重排");
        set("shuffleDesc", "打乱椅子上的狗狗，寻找新的移动机会。");
        set("timeTitle", "加时");
        set("timeDesc", "为本关增加 " + seconds + " 秒。", "Add " + seconds + " seconds to the timer.");
        set("hammerTitle", "金锤");
        set("hammerDesc", "让抱着锤子的狗狗投出锤子，砸碎对应的冰晶。");
        set("thiefTitle", "偷狗贼");
        const lone = Math.round(LevelRules.THIEF_LONE_CHANCE * 100) + "%";
        const paired = Math.round(LevelRules.THIEF_PAIRED_CHANCE * 100) + "%";
        set("thiefDesc", `出手时只挑椅子末端的狗狗。落单时入选概率为${lone}，紧邻同色狗狗时为${paired}。`,
            `End dogs have a ${lone} chance of being targeted, or ${paired} beside a matching dog.`);
        // 编辑器尚未重新导入自定义裁剪时，避免显示整张动作表。
        const portrait = card.getChildByPath("thief/icon").getComponent(Sprite);
        const source = portrait.spriteFrame;
        if (source && source.rect.width > 324) {
            const frame = new SpriteFrame();
            frame.texture = source.texture;
            frame.rect = new Rect(24, 313, 300, 306);
            frame.originalSize = new Size(300, 306);
            frame.packable = false;
            portrait.spriteFrame = frame;
            root.once(Node.EventType.NODE_DESTROYED, () => frame.destroy());
        }
        set("ransomTitle", "赎金");
        set("ransomDesc", "花费一枚爪印金币，赎回一只狗狗，随机放回空位。");
        set("undoTitle", "撤销");
        set("undoDesc", "撤销上一步移动，让狗狗回到原位。");
        card.getChildByName("btn_close").once(Button.EventType.CLICK, () => {
            SoundManager.instance?.playSound(SoundManager.SFX_CLICK);
            Tween.stopAllByTarget(card);
            tween(card).to(0.13, { scale: new Vec3(0.85, 0.85, 1) }, { easing: "quadIn" })
                .call(() => this.hideItemHelp()).start();
        });
        this.layoutItemHelp();
        card.setScale(0.78, 0.78, 1);
        tween(card).to(0.25, { scale: new Vec3(1, 1, 1) }, { easing: "backOut" }).start();
    }

    private layoutItemHelp(): void {
        const root = this.itemHelp;
        if (!root) return;
        const area = UIFit.layout(this.node);
        const sx = this.node.scale.x || 1;
        const card = root.getChildByName("card");
        const size = card.getComponent(UITransform);
        const scale = Math.min(1, (area.right - area.left) * sx / (size.width * 1.08),
            area.height / (size.height * 1.08));
        root.setScale(scale / sx, scale, 1);
        const screen = UIManager.instance.resolution;
        for (const node of [root, root.getChildByName("bg")])
            node.getComponent(UITransform).setContentSize(screen.x / scale, screen.y / scale);
        card.setPosition((area.left + area.right) * sx / (2 * scale), area.centerY / scale, 0);
    }

    private hideItemHelp(): void {
        if (!this.itemHelp) return;
        Tween.stopAllByTarget(this.itemHelp.getChildByName("card"));
        this.itemHelp.destroy();
        this.itemHelp = null;
    }

    readonly feedbackView = new FeedbackView(this);

    protected onEnable(): void {
        I18NManager.instance?.onLanguageChangeEvt?.subscribe(this.updatePendingChairText);
    }

    protected onDisable(): void {
        I18NManager.instance?.onLanguageChangeEvt?.unsubscribe(this.updatePendingChairText);
        this.clearTimeBonusFx();
        this.feedbackView.close();
        this.clearKennelTip();
        this.hideGuide();
        this.resetTimerWarning();
        this.resetThief();
        this.hideItemHelp();
        this.setDeliverySpeed(1);
    }

    protected onDestroy(): void {
        this.feedbackView.stopIQ();
        this.setDeliverySpeed(1);
        for (const clip of this.extraPraise) ResourceManager.instance?.releaseAsset(clip);
    }

    start() {
        this.hideItemHelp();
        this.setDeliverySpeed(1);
        this.resetTimerWarning();
        const previous = GameDataManager.instance.gameMainObj;
        if (previous?.isValid && previous !== this) previous.feedbackView.hideIQ();
        GameDataManager.instance.gameMainObj = this;

        // 静态狗脸先预热：池子里的拷贝借出来那一刻必须**同步**换色（`DogNode._forceColorNow`），
        // 而它依赖 `DogNode._dogfaceCache`。⚠️ 这里只是**兜底** —— 真正的预热在
        // `LoginScene.onPrepare()`（被 await），因为铺盘面和这里的预热在同一个同步 tick，
        // 光靠这一句第一关一定会打出「同步换色失败」。
        void DogNode.PrewarmDogfaces();
        // 换关时清掉重排锁：上一关的重排动画可能正好跨过关（结算弹窗盖在盘面上），
        // 那个收尾回调虽然还会跑，但不能指望它 —— 它可能已经被 StopAll 干掉了。
        this._isShuffling = false;
        // 甩锤同理：动画的收尾回调挂在旧节点上，换关后不一定还回来
        this._isHammering = false;
        const i18n = I18NManager.instance;
        if (GameDataManager.instance.gameMode == BattleMode.Main)
            this.levelText.string = i18n != null
                ? i18n.tf(I18NKey.Game_Level_Format, GameDataManager.instance.curFightLevelId)
                : `第${GameDataManager.instance.curFightLevelId}关`;
        else if (GameDataManager.instance.gameMode == BattleMode.Calendar)
            this.levelText.string = i18n != null ? i18n.t(I18NKey.Game_Mode_Daily) : "每日挑战";
        else if (GameDataManager.instance.gameMode == BattleMode.Puzzle)
            this.levelText.string = i18n != null ? i18n.t(I18NKey.Game_Mode_Puzzle) : "拼图挑战";
        GameMainObj.fitText(this.levelText, 52, 40, 0.845);

        AdsManager.instance?.OnGameEnter(GameDataManager.instance.mainClearedLevel);
        let cfg:LevelConfig = GameDataManager.instance.curLevelConfig;
        for (const chair of this.chairNodes) {
            Tween.stopAllByTarget(chair.node);
            chair.node.setScale(1, 1, 1);
        }
        this.reserveChairBadge = GameDataManager.instance.pendingChairCount > 0;
        this.refreshPendingChairs();
        // 连续换关会复用同一界面，按新关卡的行数重算布局。
        this.layoutBoard();
        for (let i = 0; i < this.chairNodes.length; i++)
        {
            let chairNode:ChairNode = this.chairNodes[i];
            if (i < cfg.chairs.length)
            {
                chairNode.node.active = true;
                chairNode.InitFlipSlot();
                chairNode.RefreshAllSlot(cfg.chairs[i].dogs, i);
            }
            else
                chairNode.node.active = false;
        }


        let levelId = GameDataManager.instance.curFightLevelId;
        let lockIndex = (levelId < LevelRules.LOCK_START_LEVEL || levelId % LevelRules.LOCK_INTERVAL == 0) ? 2 : 1;
        for (let i = 0; i < this.doorNodes.length; i++)
        {
            let doorNode:DoorNode = this.doorNodes[i];
            doorNode.doorIndex = i + 1;
            doorNode.doorState = i < lockIndex ? DoorState.Idle : DoorState.Lock;
            // ⚠️ 颜色必须跟着一起复位，不能只复位 doorState。
            //
            // `lockIndex` 是**会变小**的：第 5 关是 2（门 0/1 都是 Idle、都被
            // CreateWithColor 赋了色），第 6 关变成 1（门 1 转 Lock）。而
            // `RefreshLock()` 只同步 adsBtn / dogIcon / 车门开合，**不碰 waitDogColor**
            // ⇒ 门 1 带着第 5 关的颜色继续"等"。
            //
            // 后果不是"少一点观感"：`FlyToCar` 找门时**只看 waitDogColor、不看 doorState**，
            //     for (let i = doorNodes.length - 1; i >= 0; i--)
            //         if (doorNodes[i].waitDogColor == color) { toDoor = ...; break; }
            // 找到之后紧接着 `toDoor.doorState = DoorState.Open` ⇒ 狗飞进**锁着的**门，
            // 广告锁被整个绕过；而门还画成锁着的样子（adsBtn 亮着、dogIcon 被 RefreshLock 关掉）。
            // 实测：100 关里 76 关的锁门带着残留色，且这 76 关的残留色**全部**出现在本关盘面上
            // ⇒ 76 关全部可被真的利用。
            //
            // 清掉是安全的：第 8 项已经用严格模型（Lock 门没有颜色）证过 100/100 可解，
            // 所以这一行只会让实机与模型一致，不可能让任何一关变得不可解。
            // 判据见 level_tools/verify_level_loop.py 第 18 项。
            doorNode.waitDogColor = DogColor.None;
            doorNode.RefreshLock();
        }

        // ⚠️ 门色的随机**不在这里**，挪到 `ApplyCrystalPairs()` 之后了。
        //    原因：门色要避开"被冰晶挡住的颜色"、还要优先取"抱锤子的狗的颜色"，
        //    这两条都得等冰晶/锤子配对生成完才知道。见下面那段（`start()` 末尾）。

        for (let i = 0; i < this.roomNodes.length; i++)
        {
            let roomNode:RoomNode = this.roomNodes[i];
            roomNode.roomIndex = i + 1;
            roomNode.roomState = i < 1 ? RoomState.Free : RoomState.Lock;
            // ⚠️ 同门那边：颜色字段也要复位。狗窝的"里面有没有狗"**完全**由
            // `sleepDogColor != DogColor.None` 决定（见 GameDataManager.SetSelectRoomId）——
            // 非 None 时这个狗窝只能被"悬浮选中"、**收不了狗**。
            //
            // 而 `sleepDogColor` 只在 `RoomNode.start()` 里被置过一次 None，
            // component 的 `start()` **一辈子只跑一次** ⇒ 换关没人清它。
            // 于是：某一关带着狗窝里的狗超时判负（带着狗**不可能过关**：那只狗不在盘面上，
            // 它的颜色永远凑不满一根椅子）⇒ 下一关这个狗窝**看着是空的**
            // （下面那句 dogIcon.node.active = false 把它画没了）却**收不了狗**，
            // 点它还会悬浮一只本关根本不存在的"幽灵狗"。
            // 判据见 level_tools/verify_level_loop.py 第 18 项。
            roomNode.sleepDogColor = DogColor.None;
            roomNode.dogIcon.node.active = false;
            roomNode.RefreshLock();
        }
        // start() 每次换关都会被 GameDataManager.SetLevelCfgById() 重调，
        // 而 Node.on 是**追加**、不去重 ⇒ 不先 off 的话每过一关就多挂一个监听，
        // 玩到第 100 关时点一次 settingBtn 会触发 100 次回调。
        // （同一个坑 UIGameResultView.bindButtons/unbindButtons 是成对写的。）
        this.helpBtn.node.off(Button.EventType.CLICK, this.showItemHelp, this);
        this.helpBtn.node.on(Button.EventType.CLICK, this.showItemHelp, this);
        this.settingBtn.node.off(Button.EventType.CLICK, this.onClickEvent, this);
        this.settingBtn.node.on(Button.EventType.CLICK, this.onClickEvent, this);

        // ⚠️ 这里原来写的是 `this.onResetEvent` —— 本类**没有**这个方法（只有
        //    onResetClickEvent）。传 undefined 进去，Cocos 不会报错，只是这个按钮
        //    一辈子不响应：点上去连点击音都没有。改成真正的处理函数。
        this.resetBtn.node.off(Button.EventType.CLICK, this.onResetClickEvent, this);
        this.resetBtn.node.on(Button.EventType.CLICK, this.onResetClickEvent, this);

        this.undoBtn.node.off(Button.EventType.CLICK, this.onUndoClick, this);
        this.undoBtn.node.on(Button.EventType.CLICK, this.onUndoClick, this);

        this.addtimeBtn.node.off(Button.EventType.CLICK, this.onAddTimeClickEvent, this);
        this.addtimeBtn.node.on(Button.EventType.CLICK, this.onAddTimeClickEvent, this);

        // 金色锤子按钮：老工程里没有这个节点时 `goldenHammerBtn` 是 null，
        // 这里用 `?.` 兜住 —— 少一个按钮不该让整个主界面报错（下面还有路径兜底）。
        if (this.goldenHammerBtn != null)
        {
            this.goldenHammerBtn.node.off(Button.EventType.CLICK, this.onGoldenHammerClickEvent, this);
            this.goldenHammerBtn.node.on(Button.EventType.CLICK, this.onGoldenHammerClickEvent, this);
        }

        // timeText 的 @property 绑定是新增的（预制体里的 "timeText" 字段）。
        // 兜底：万一编辑器没把这条绑定读进来（或有人在编辑器里解绑了），按路径再找一次。
        // 路径取自预制体的实际结构 bg/TopNode/timeBg/time_txt，名字唯一，
        // 不踩"同名子节点只认第一个"的坑（结算弹窗那两个同名 bg 就是被这个坑过的）。
        if (this.timeText == null)
        {
            let timeNode: Node = find("bg/TopNode/timeBg/time_txt", this.node);
            if (timeNode != null) this.timeText = timeNode.getComponent(Label);
        }

        // 数量 Label 的兜底，同上。⚠️ 路径必须带上按钮名 ——
        // 两个按钮下都叫 `count_txt`，只写 "count_txt" 会只认第一个（find 取首个匹配），
        // 加时按钮就永远刷不到数字。
        if (this.resetCountText == null)
        {
            let n: Node = find("bg/bottomNode/reset_Button/count_txt", this.node);
            if (n != null) this.resetCountText = n.getComponent(Label);
        }
        if (this.addtimeCountText == null)
        {
            let n: Node = find("bg/bottomNode/add_Button/count_txt", this.node);
            if (n != null) this.addtimeCountText = n.getComponent(Label);
        }
        // 金色锤子：按钮和数量都按路径兜底。按钮是**后加**的，老预制体里没有，
        // 所以绑定时它还是 null —— 在这里找到之后要补一次 on（先 off 保证不重复）。
        if (this.goldenHammerBtn == null)
        {
            let n: Node = find("bg/bottomNode/golden_Button", this.node);
            if (n != null)
            {
                this.goldenHammerBtn = n.getComponent(Button);
                if (this.goldenHammerBtn != null)
                {
                    this.goldenHammerBtn.node.off(Button.EventType.CLICK, this.onGoldenHammerClickEvent, this);
                    this.goldenHammerBtn.node.on(Button.EventType.CLICK, this.onGoldenHammerClickEvent, this);
                }
            }
        }
        if (this.goldenHammerCountText == null)
        {
            let n: Node = find("bg/bottomNode/golden_Button/count_txt", this.node);
            if (n != null) this.goldenHammerCountText = n.getComponent(Label);
        }
        // start() 每次换关都会被重调 ⇒ 顺带把数量刷一遍（数量是跨关的，换关后可能已经变了）
        this.setupRansom();
        this.layoutItemBar();
        this.RefreshItemCount();

        // 倒计时是"这一关"的状态，必须在**铺完盘之后**才启动。
        // start() 每次换关都会被 GameDataManager.SetLevelCfgById 再调一遍，
        // 所以这里同时也是"重开一关时把倒计时重置"的地方。
        this.warningVibrated = false;
        GameDataManager.instance.StartLevel();
        const session = GameDataManager.instance;
        const { enabled, hard } = session.feedback;
        this.feedbackView.start(find("bg/TopNode", this.node), hard, enabled);
        if (enabled) this.feedbackView.showEntry(this.node, hard ? session.curLevelConfig.difficulty : 0,
            session.gameMode === BattleMode.Main ? LevelFeedback.streak : 0);
        this.RefreshTimeText();
        // ⚠️ 必须在**铺完盘之后**：GenerateCrystalPairs 读的是 curLevelConfig.chairs[*].dogs，
        //    而 flags 数组是这里现建的（关卡表里没有这个字段，见 LevelChairData.flags）。
        //    放在 RefreshAllSlot 之前也不会崩，只是会在还没建好的 flags 上写标记。
        this.ApplyCrystalPairs();
        this.initGuides();

        // 门色：**一定**要在冰晶/锤子配对生成之后（上面这一句）。
        //   · 要排除"被冰晶挡住的颜色"（那种狗在冰晶碎之前搬不出来，门等它就是空等）；
        //   · 要优先取"抱锤子的狗的颜色"（门等锤子色 ⇒ 玩家为了送狗必然去消锤子狗
        //     ⇒ 锤子飞出去砸冰晶 ⇒ 被挡住的狗跟着放开，这是这玩法的正循环）。
        //   两条都依赖 crystalPairs，所以只能排在这里。
        for (let i = 0; i < this.doorNodes.length; i++)
        {
            let doorNode:DoorNode = this.doorNodes[i];
            if (doorNode == null) continue;
            if (doorNode.doorState == DoorState.Idle)
            {
                let doorColor:DogColor = this.GetRandomDoorColor();
                doorNode.CreateWithColor(doorColor);
            }
        }

        // ⚠️ 走 `PutAnimEndDog` 而不是自己 `unshift`：这里原来直接往池子里塞，
        // 既不去重、也不 `MarkRecycled()`。于是这些节点身上**还在飞的 tween 收尾**
        // （`PlayEndHover` / `FlyToNear` / `_FlyToRoom` 的 `callback()`）稍后触发时
        // 会再还一次 —— 同一个节点在池子里出现两条记录，之后被 pop 两次就会同时
        // 借给两只狗，屏幕上就是「悬浮起来的狗颜色不对」。
        // 先把表拷出来再清空：`PutAnimEndDog` 自己会从 `UsingdDogs` 里摘，
        // 边遍历边摘会漏。
        const inUse: DogNode[] = this.UsingdDogs.slice();
        this.UsingdDogs = [];
        for (let i = 0; i < inUse.length; i++)
        {
            // ⚠️ 实参必须是**裸标识符**（不能写 `inUse[i]`）：verify_level_loop.py 第 9 项
            // 刻意把判据做成笨规则 —— `PutAnimEndDog(...)` 的实参里出现 `.` 或 `[` 就算错，
            // 目的是保证"进回调之前已经把它摘成局部量"。`inUse` 本身是快照，语义上安全，
            // 但与其去放宽那条检查，不如在这里多绑一次，判据保持严格。
            const recycleDog: DogNode = inUse[i];
            this.PutAnimEndDog(recycleDog);
        }

        // ===== [DBGDUMP] 临时诊断：?dbg=1 时把整棵界面树的运行时世界坐标打到控制台 =====
        if (typeof location !== 'undefined' && location.search.indexOf('dbg=1') >= 0) {
            this.scheduleOnce(() => this.DbgDumpTree(), 2.5);
        }
    }

    private DbgDumpTree(): void {
        const walk = (n: Node, path: string): void => {
            const wp = n.worldPosition;
            const ut = n.getComponent(UITransform);
            const sp = n.getComponent(Sprite);
            let s = path + ' wp=(' + wp.x.toFixed(1) + ',' + wp.y.toFixed(1) + ')';
            if (ut) s += ' size=(' + ut.width.toFixed(1) + ',' + ut.height.toFixed(1) + ') anc=(' + ut.anchorX + ',' + ut.anchorY + ')';
            if (sp && sp.spriteFrame) s += ' spr=' + sp.spriteFrame.name;
            s += ' act=' + (n.activeInHierarchy ? 1 : 0);
            console.log('[DUMP] ' + s);
            for (let i = 0; i < n.children.length; i++) walk(n.children[i], path + '/' + (n.children[i].name || '?'));
        };
        walk(this.node, this.node.name);
    }

    private async onClickEvent(button: Button){
        console.log('onClickEvent setting');
        if (SoundManager.instance != null) 
            SoundManager.instance.playSound(SoundManager.SFX_CLICK);
        const data = GameDataManager.instance;
        if (this.feedbackView.blocking || data.levelState !== LevelState.Playing || data.isFinalDelivery()) return;
        const exit = () => data.FinishLevel(false, { skipInterstitial: true });
        const streak = data.feedback.enabled && data.gameMode === BattleMode.Main ? LevelFeedback.streak : 0;
        if (streak > 0) this.feedbackView.confirm(this.node, streak, exit);
        else exit();
    }

    // ------------------------------------------------------------ 道具（数量 / 扣减）
    private onUndoClick(): void {
        SoundManager.instance?.playSound(SoundManager.SFX_CLICK);
        const gdm = GameDataManager.instance;
        if (!gdm || gdm.levelState !== LevelState.Playing || !gdm.isCanClick ||
            this._isHammering || this._isShuffling) return;
        if (!gdm.canUndoMove) {
            UIToast.showToast(I18NManager.instance?.t(I18NKey.Game_Toast_NoUndo) || "没有可回退的步骤");
            return;
        }
        if (gdm.GetItemNum(ItemID.UndoItem) <= 0) {
            const step = gdm.undoStepToken;
            this.GrantItemByAd(ItemID.UndoItem, "item_undo", () => {
                if (this.isValid && step === gdm.undoStepToken) this.onUndoClick();
            });
            return;
        }
        if (gdm.UndoMove()) this.ConsumeItem(ItemID.UndoItem);
    }

    public PlayUndo(chairs: {id: number, dogs: number[]}[], roomId: number,
                    roomColor: DogColor, restore: () => void): void {
        const gdm = GameDataManager.instance;
        const cfg = gdm.curLevelConfig;
        const room = roomId ? this.GetRoomNode(roomId) : null;
        // 只搬动占用状态变化的槽位，避免带走目的椅上原有的同色狗。
        type Seat = { dog: DogNode, chair: ChairNode, slot: number };
        const sources: Seat[] = [], targets: Seat[] = [];
        for (const { id, dogs } of chairs) {
            const chair = this.GetChairNodeByChairId(id);
            dogs.forEach((oldColor, slot) => {
                const current = cfg.chairs[id].dogs[slot];
                const seat = { dog: chair.sortDog[slot], chair, slot };
                if (current && !oldColor) sources.push(seat);
                if (!current && oldColor) targets.push(seat);
            });
        }
        sources.reverse();
        const count = Math.max(sources.length, targets.length);
        const launch = () => {
            if (cfg !== gdm.curLevelConfig) return;
            if (!count || gdm.levelState !== LevelState.Playing) { restore(); return; }
            let pending = count;
            const landed = () => {
                if (--pending === 0 && cfg === gdm.curLevelConfig) restore();
            };
            for (let i = 0; i < count; i++) {
                const from = sources[i], to = targets[i];
                const fly = this.GetUnusedAnimDog();
                if (!fly) { landed(); continue; }
                const origin = from ? from.dog.node : room.dogIcon.node;
                const color = from ? from.dog.DogColor : room.sleepDogColor;
                fly.AnimDog = null;
                fly.node.position = gdm.WorldToLocal(fly.node.parent, origin.worldPosition.clone());
                fly.CreateDog(color, -1);
                if (from) {
                    this.CopyHammerOverlay(fly, from.chair.chairId, from.slot, color);
                    from.dog.CreateDog(DogColor.None, -1);
                } else {
                    const hammer = gdm.GetHammerColorInRoom(roomId);
                    if (hammer >= 0) fly.ShowHammer(hammer);
                    if (gdm.bombInRoom === roomId) fly.ShowBomb();
                    room.CreateWithColor(DogColor.None);
                }
                const finish = () => {
                    this.PutAnimEndDog(fly);
                    landed();
                };
                if (roomColor && !to) fly._FlyToRoom(room, finish);
                else {
                    const x = from?.chair.node.position.x || 0;
                    const inward = x * to.chair.node.position.x > 0 ? -Math.sign(x) : 0;
                    fly.FlyToNear(to.dog, finish, i * 0.075, inward, i, count);
                }
            }
        };
        // 等全部悬浮副本落地并归还，再借飞行节点。
        if (gdm.curSelectChairIdx >= 0) this.PlayEndHover(gdm.curSelectChairIdx, launch);
        else if (gdm.curSelectRoomIdx > 0) this.PlayEndHoverByRoomId(gdm.curSelectRoomIdx, launch);
        else launch();
    }

    private RefreshItemCount(): void
    {
        const gdm: GameDataManager = GameDataManager.instance;
        if (gdm == null) return;
        if (this.ransom) this.ransom.getChildByName("count_txt").getComponent(Label).string = String(gdm.GetItemNum(ItemID.RansomItem));
        if (this.undoCountText != null)
            this.undoCountText.string = String(gdm.GetItemNum(ItemID.UndoItem));
        if (this.resetCountText != null)
            this.resetCountText.string = String(gdm.GetItemNum(ItemID.RefreshLevelItem));
        if (this.addtimeCountText != null)
            this.addtimeCountText.string = String(gdm.GetItemNum(ItemID.AddTimeItem));
        if (this.goldenHammerCountText != null)
            this.goldenHammerCountText.string = String(gdm.GetItemNum(ItemID.GoldenHammerItem));
    }

    /** 先入账，广告关闭后再给玩家 0.2 秒看清盘面，然后重走按钮的状态检查。 */
    private GrantItemByAd(id: ItemID, adId: string, retry: () => void): void
    {
        const gdm = GameDataManager.instance;
        if (!gdm) return;
        const level = gdm.curLevelConfig;
        const useItem = () => {
            if (!this.isValid || !this.node.activeInHierarchy || GameDataManager.instance !== gdm ||
                gdm.curLevelConfig !== level || gdm.levelState !== LevelState.Playing ||
                gdm.GetItemNum(id) <= 0) return;
            retry();
        };
        AdsManager.instance.showRewardAds(adId, () => {
            gdm.AddItemNum(id, 1);
            if (this.isValid) this.RefreshItemCount();
        }, played => {
            if (!this.isValid) return;
            if (played) this.scheduleOnce(useItem, 0.2);
            else useItem();
        });
    }

    private CheckItem(id: ItemID): boolean
    {
        const gdm: GameDataManager = GameDataManager.instance;
        if (gdm == null) return false;
        if (gdm.GetItemNum(id) > 0) return true;

        const i18n = I18NManager.instance;
        UIToast.showToast(i18n != null ? i18n.t(I18NKey.Game_Toast_NoItem) : "道具不足");
        return false;
    }

    /**
     * 消耗一个道具并刷新角标。
     *
     * ⚠️ 必须**先 CheckItem 再用**，这里不重复判数量：`AddItemNum` 只在 key 存在时生效，
     * 而 key 是 `init()` 里建好的（新玩家各 2 个），不会凭空多出来。
     */
    private ConsumeItem(id: ItemID): void
    {
        const gdm: GameDataManager = GameDataManager.instance;
        if (gdm == null) return;
        gdm.AddItemNum(id, -1);
        this.RefreshItemCount();
    }

    /**
     * 「重排」按钮：把当前盘面的狗**打乱重排**，并播放交换动画。
     *
     * 流程刻意分成"先改数据、再播动画"（TODO 里的建议）：
     *   1. `GameDataManager.ShuffleBoard()` 只置换颜色，不动位置 ⇒ 每根椅子的占位数量、
     *      颜色总数都不变，不会写出带空洞的非法盘面；
     *   2. 这里拿洗牌后的数据和 `ChairNode.sortDog[j].DogColor` 逐格比对，
     *      **只给真的变了颜色**的那些格播 `PlayShuffleSwap`；
     *   3. 动画期间把 `isCanClick` 锁住 —— 否则玩家能在狗还是旧颜色的时候点它搬走，
     *      搬完数据是新的、画面是旧的，两边彻底错位；
     *   4. 收尾补一次 `CheckDogFlyToCar()`：重排有可能刚好把某根椅子凑满同色，
     *      和普通走子一样该让它飞向卡车。
     *
     * 有狗悬在半空（选中态）时先让它落回椅子再洗 —— 悬浮的那批是 AnimDog **拷贝**，
     * 数据洗了、拷贝还是旧颜色，会看到"一只颜色对不上的狗飞回去"。
     */
    private onResetClickEvent(button: Button){
        if (SoundManager.instance != null) 
            SoundManager.instance.playSound(SoundManager.SFX_CLICK);

        const gdm: GameDataManager = GameDataManager.instance;
        if (gdm == null || gdm.levelState != LevelState.Playing) return;
        // 有狗正在飞 / 正在结算，先别动盘面
        if (!gdm.isCanClick || this._isShuffling) return;
        // 道具数量在这里判、**扣减放在 DoShuffleBoard 里**：
        // 洗牌有可能"洗完没变化"（盘面不足 2 格 / 全是同色）而直接 return，
        // 那种情况下不该白扣一个。
        if (gdm.GetItemNum(ItemID.RefreshLevelItem) <= 0)
        {
            this.GrantItemByAd(ItemID.RefreshLevelItem, "item_shuffle", () => this.onResetClickEvent(null));
            return;
        }

        if (gdm.curSelectChairIdx >= 0 || gdm.curSelectRoomIdx > 0)
        {
            // 椅子是 0 基、狗窝是 1 基（同 SetSelectRoomId 里的说明）
            if (gdm.curSelectChairIdx >= 0) this.PlayEndHover(gdm.curSelectChairIdx);
            if (gdm.curSelectRoomIdx > 0) this.PlayEndHoverByRoomId(gdm.curSelectRoomIdx);
            gdm.curSelectChairIdx = -1;
            gdm.curSelectRoomIdx = -1;
            // PlayEndHover 是 0.1s 的 tween，等它把 AnimDog 还回池子再洗
            this.scheduleOnce(() => this.DoShuffleBoard(), 0.16);
            return;
        }
        this.DoShuffleBoard();
    }

    /** 重排的实际执行（数据已在 ShuffleBoard 里换好，这里只驱动动画与锁） */
    private DoShuffleBoard(): void
    {
        const gdm: GameDataManager = GameDataManager.instance;
        if (gdm == null || gdm.levelState != LevelState.Playing || this._isShuffling) return;

        if (!gdm.ShuffleBoard()) return;   // 盘面不足 2 格 / 洗完没变化，什么都不用做

        // 真的洗了才扣道具（上面那句 return 的情况一个都不扣）
        this.ConsumeItem(ItemID.RefreshLevelItem);

        this._isShuffling = true;
        gdm.isCanClick = false;

        const cfg: LevelConfig = gdm.curLevelConfig;
        let maxDelay: number = 0;
        for (let i = 0; i < cfg.chairs.length && i < this.chairNodes.length; i++)
        {
            const chairNode: ChairNode = this.chairNodes[i];
            if (chairNode == null || !chairNode.node.active) continue;

            const dogs: number[] = cfg.chairs[i].dogs;
            for (let j = 0; j < chairNode.sortDog.length && j < dogs.length; j++)
            {
                const dog: DogNode = chairNode.sortDog[j];
                if (dog == null) continue;
                if (dogs[j] <= 0) continue;              // 空位不参与
                if (dog.DogColor == dogs[j]) continue;   // 颜色没变就别白抖一下

                // 错峰：按椅子铺开、再按槽位细错开，看起来像"一波波洗过去"
                const delay: number = i * 0.03 + j * 0.02;
                if (delay > maxDelay) maxDelay = delay;
                dog.PlayShuffleSwap(dogs[j], delay);
                // 在最外侧狗缩小换色时更新间距，避免展开后跳位。
                if (j === 0) this.scheduleOnce(() => {
                    if (gdm.curLevelConfig === cfg) this.layoutShelfSlots(i);
                }, delay + 0.10);
            }
        }

        // PlayShuffleSwap 本体 0.34s（0.10 + 0.16 + 0.08）
        // 收尾回调里要防"洗到一半换关"：`SetLevelCfgById` 每次都 Clone 一份新配置，
        // 所以拿引用当"第几关"的令牌就够了。换关时 `start()` 已经清过 _isShuffling，
        // 这里直接退出，别去动新关的 isCanClick / 别在新关盘面上触发飞行。
        const cfgRef: LevelConfig = cfg;
        this.scheduleOnce(() => {
            if (gdm.curLevelConfig !== cfgRef) return;
            this._isShuffling = false;
            gdm.isCanClick = true;
            // 洗牌途中可能刚好超时判负（FinishLevel 已把状态切走），那就别再起飞了
            if (gdm.levelState != LevelState.Playing) return;
            // 重排后可能刚好凑满一根椅子 —— 交给统一的判定去起飞
            gdm.CheckDogFlyToCar();
        }, maxDelay + 0.36);
    }

    private flyingClock: Node = null;

    private clearTimeBonusFx(): void {
        if (this.flyingClock?.isValid) {
            Tween.stopAllByTarget(this.flyingClock);
            this.flyingClock.destroy();
        }
        this.flyingClock = null;
        const text = this.timeText?.node.parent?.getChildByName("timeBonusText");
        if (text) {
            Tween.stopAllByTarget(text);
            text.active = false;
        }
    }

    public PlayTimeBonus(chairId: number, slot: number, seconds: number): void {
        this.RefreshTimeText();
        const bg = this.timeText?.node.parent;
        const target = bg?.getChildByName("timeIcon");
        const dog = this.GetDogNodeBySlot(chairId, slot);
        const source = dog?.dogIcon.node.getChildByName("timeBonus");
        const start = (source ?? dog?.node)?.worldPosition.clone();
        dog?.setTimeBonus(false);
        if (!target) return;

        const arrive = () => {
            if (GameDataManager.instance.curTime > GameMainObj.WARNING_SECONDS) this.PlayTimeAddAnim();
            const text = bg.getChildByName("timeBonusText");
            if (!text) return;
            text.getComponent(Label).string = "+" + seconds + "s";
            const opacity = text.getComponent(UIOpacity) || text.addComponent(UIOpacity);
            opacity.opacity = 255;
            text.active = true;
            text.setPosition(10, 42, 0);
            tween(text).to(0.22, {position: new Vec3(10, 78, 0)}, {easing: "backOut"})
                .delay(0.38).to(0.32, {position: new Vec3(10, 105, 0)}, {
                    onUpdate: (_, ratio) => { opacity.opacity = 255 * (1 - ratio); }
                }).call(() => { text.active = false; }).start();
        };
        if (!start || !source) { arrive(); return; }
        const clock = this.flyingClock = instantiate(source);
        clock.parent = this.node;
        clock.active = true;
        clock.setWorldPosition(start);
        const from = clock.position.clone();
        const end = this.node.getComponent(UITransform).convertToNodeSpaceAR(target.worldPosition);
        tween(clock).to(0.52, {scale: new Vec3(0.77, 0.77, 1)}, {
            onUpdate: (_, t) => {
                clock.setPosition(from.x + (end.x - from.x) * t,
                    from.y + (end.y - from.y) * t + 360 * t * (1 - t), 0);
                clock.angle = -18 * Math.sin(Math.PI * t);
            }
        }).call(() => {
            clock.destroy();
            this.flyingClock = null;
            arrive();
        }).start();
    }

    /**
     * 「+20 秒」按钮。
     *
     * 只加时间、不动盘面。加完**立刻**刷新 Label —— `update()` 只在"整秒数变了"才写，
     * 而从 47.6s 加到 67.6s 的下一秒 before=68/after=68 可能相等，那一帧就不写了。
     * 动画照 TODO 的要求：先放大 → 左右摇晃 → 缩回原大小。
     */
    private onAddTimeClickEvent(button: Button){
        if (SoundManager.instance != null) 
            SoundManager.instance.playSound(SoundManager.SFX_CLICK);

        const gdm: GameDataManager = GameDataManager.instance;
        if (gdm == null || gdm.levelState != LevelState.Playing) return;
        if (gdm.GetItemNum(ItemID.AddTimeItem) <= 0)
        {
            this.GrantItemByAd(ItemID.AddTimeItem, "item_addtime", () => this.onAddTimeClickEvent(null));
            return;
        }

        gdm.curTime += GameMainObj.ADD_TIME_SECONDS;
        this.RefreshTimeText();
        if (gdm.curTime > GameMainObj.WARNING_SECONDS) this.PlayTimeAddAnim();
        else this.resetTimerWarning();
        this.ConsumeItem(ItemID.AddTimeItem);
    }

    /**
     * 「金色锤子」按钮：让一只抱锤子的狗**主动**把锤子甩出去，砸它对应的冰晶。
     *
     * 表现完全复用普通玩法那套（`PlayHammerBreak`），区别只有两点：
     *   1. 抱锤子的狗**不消失** —— 只是锤子脱手飞走，狗留在原地继续玩；
     *   2. 由玩家点按钮触发，所以必须先把锤子从狗（或狗窝）身上"摘"下来，
     *      否则飞出去的那把和还举着的那把会同时出现在屏幕上。
     *
     * 场上没有被冰晶锁住的狗时**完全不响应**（用户要求：点了没法反应）——
     * 连"道具不足"都不弹，避免玩家以为是用错了道具。
     */
    private onGoldenHammerClickEvent(button: Button){
        if (SoundManager.instance != null)
            SoundManager.instance.playSound(SoundManager.SFX_CLICK);

        const gdm: GameDataManager = GameDataManager.instance;
        if (gdm == null || gdm.levelState != LevelState.Playing) return;
        if (!gdm.isCanClick || this._isShuffling || this._isHammering) return;

        // 判据只看数据：有没有"没碎 + 冰晶格还在 + 锤子找得到"的一对
        const pair: CrystalPair = gdm.PickUsablePair();
        if (pair == null) return;

        const spot: HolderSpot = gdm.FindHolderSpot(pair);
        if (spot == null) return;
        const fromWorld: Vec3 = this.GetHolderWorld(spot);
        if (fromWorld == null) return;

        if (this.guideHammer) {
            this.guideHammer = false;
            CacheManager.instance.setInt("Dogsave_GuideHammer", 1);
            this.hideGuide();
        }
        if (gdm.GetItemNum(ItemID.GoldenHammerItem) <= 0)
        {
            this.GrantItemByAd(ItemID.GoldenHammerItem, "item_hammer", () => this.onGoldenHammerClickEvent(null));
            return;
        }
        this.ConsumeItem(ItemID.GoldenHammerItem);

        // 先摘标记 + 收掉覆盖层，再让临时节点从原地飞出去。
        // 顺序不能反 —— 先飞再摘的话，狗身上那把会一直挂到 BreakCrystal 才消失。
        gdm.DetachHammer(pair);
        this.HideHolderHammer(spot);

        this._isHammering = true;
        gdm.isCanClick = false;
        this.PlayHammerBreak(pair, fromWorld, () => {
            this._isHammering = false;
            // 换关后 curLevelConfig 已经是新对象，但 isCanClick 是全局的、归 true 才对
            gdm.isCanClick = true;
            // 冰晶一碎，那根椅子可能刚好凑满同色 ⇒ 补一次"该不该飞"的判定。
            // 普通玩法里这次判定由消除回调链带出来，道具这条路没人带 —— 不补的话
            // 玩家得再随便走一步，那根已经齐了的椅子才起飞。
            this.scheduleOnce(() => {
                if (gdm.levelState == LevelState.Playing) gdm.CheckDogFlyToCar();
            }, 0.4);
        });
    }

    /** 抱锤子那只狗（或狗窝）的世界坐标 —— 锤子飞行的起点 */
    private GetHolderWorld(spot: HolderSpot): Vec3
    {
        const gdm: GameDataManager = GameDataManager.instance;
        if (gdm == null || spot == null) return null;
        if (spot.chair >= 0)
        {
            const dog: DogNode = this.GetDogNodeBySlot(spot.chair, spot.slot);
            if (dog == null || dog.node == null) return null;
            return gdm.LocalToWorld(dog.node.parent, dog.node.position);
        }
        if (spot.room > 0)
        {
            const room: RoomNode = this.GetRoomNode(spot.room);
            if (room == null || room.dogIcon == null || room.dogIcon.node == null) return null;
            return gdm.LocalToWorld(room.dogIcon.node.parent, room.dogIcon.node.position);
        }
        return null;
    }

    /** 把锤子覆盖层从它现在待的地方收掉（椅子上那只 / 狗窝上那把） */
    private HideHolderHammer(spot: HolderSpot): void
    {
        if (spot == null) return;
        if (spot.chair >= 0)
        {
            const dog: DogNode = this.GetDogNodeBySlot(spot.chair, spot.slot);
            if (dog != null) dog.HideHammer();
        }
        if (spot.room > 0)
        {
            const room: RoomNode = this.GetRoomNode(spot.room);
            if (room != null) room.HideHammer();
        }
    }

    private static readonly WARNING_SECONDS = 30;
    private countdownGlow: CountdownGlow = null;
    private timerColor: Color = null;
    private timerShake: Tween<Node> = null;
    private warningElapsed = 0;
    private warningVibrated = false;

    private vibrateWarning(): void {
        if (CacheManager.instance?.getInt(CacheKeys.Vibrate, 1) === 0) return;
        try {
            if (sys.isNative && sys.platform === sys.Platform.ANDROID) {
                native.reflection.callStaticMethod("com/cocos/lib/CocosHelper", "vibrate", "(F)V", 0.18);
            } else if (typeof navigator !== "undefined") {
                navigator.vibrate?.(180);
            }
        } catch (error) {
            console.warn("Countdown vibration unavailable", error);
        }
    }

    public resetTimerWarning(): void {
        this.countdownGlow?.hide();
        this.timerShake?.stop();
        this.timerShake = null;
        this.warningElapsed = 0;
        if (!this.timeText) return;
        if (this.timerColor) this.timeText.color = this.timerColor.clone();
        this.timeText.node.parent.angle = 0;
    }

    private PlayTimeAddAnim(repeat = false): void {
        if (!this.timeText) return;
        this.resetTimerWarning();
        // 摇动整个背板，保留文字按语言适配后的缩放。
        const bg = this.timeText.node.parent;
        const shake = tween<Node>()
            .to(0.06, { angle: 9 })
            .to(0.08, { angle: -9 })
            .to(0.08, { angle: 7 })
            .to(0.08, { angle: -7 })
            .to(0.06, { angle: 0 });
        this.timerShake = repeat ? tween(bg).repeatForever(shake) : tween(bg).then(shake);
        this.timerShake.start();
    }

    /** 保留锁定和接狗中的房子，只修正空闲房子的失效目标。 */
    public refreshIdleDoors(): boolean {
        let changed = false;
        for (const door of this.doorNodes) {
            if (door.doorState !== DoorState.Idle) continue;
            const color = this.GetRandomDoorColor(door);
            if (color === door.waitDogColor) continue;
            door.CreateWithColor(color);
            changed = true;
        }
        return changed;
    }

    GetRandomDoorColor(target?: DoorNode): DogColor
    {
        let gdm: GameDataManager = GameDataManager.instance;
        if (gdm == null) return DogColor.None;

        let exclude:number[] = [];
        for (let k = 0; k < this.doorNodes.length; k++)
        {
            let d = this.doorNodes[k];
            if (d == null || d === target) continue;
            if (d.doorState != DoorState.Idle && d.doorState != DoorState.Open) continue;
            if (d.waitDogColor == DogColor.None) continue;
            if (exclude.indexOf(d.waitDogColor) >= 0) continue;
            exclude.push(d.waitDogColor);
        }
        return gdm.PickDoorColor(exclude, target?.waitDogColor) as DogColor;
    }


    //不能删除 预留方案
     GetFirstChairBottomColor() : DogColor
    {
        let doorColor:DogColor = DogColor.None;
        let cfg:LevelConfig = GameDataManager.instance.curLevelConfig;
        for (let i = 0; i < cfg.chairs.length; i++)
        {
            if (!cfg.chairs[i].isVisible) continue;
            let list = cfg.chairs[i].dogs;
            for (let j = 0; j < list.length; j++)
            {
                if (list[j] > 0 && !this.IsHaveSameInDoor(list[j]))
                {
                    return list[j];
                }
            }
        }
        return doorColor;
    }

    IsHaveSameInDoor(color:DogColor) : Boolean
    {
        let isHave = false;
        for (let k = 0; k < this.doorNodes.length; k++)
        {
            if (color == this.doorNodes[k].waitDogColor)
            {
                isHave = true;
                return isHave;
            }
        }
        return isHave
    }

    update(deltaTime: number) {
        const gdm = GameDataManager.instance;
        if (this.feedbackView.blocking || this.itemHelp || gdm?.levelState !== LevelState.Playing || AdsManager.instance?.isFullScreenShowing) {
            if (this.timerShake || this.warningElapsed) this.resetTimerWarning();
            return;
        }

        // 只在"秒数真的变了"的时候写 Label —— 给 Label.string 赋值会触发重新排版，
        // 每帧无脑写等于每帧重排一次文字。
        // 顺带一提 deltaTime 是秒，和关卡表里的 time（秒）同一量纲。
        let before: number = gdm.GetRemainSeconds();
        gdm.TickLevel(deltaTime);
        if (gdm.levelState === LevelState.Playing) this.tickThief(deltaTime, gdm);
        const seconds = gdm.GetRemainSeconds();
        if (seconds > GameMainObj.WARNING_SECONDS) this.warningVibrated = false;
        if (seconds !== before) {
            this.RefreshTimeText();
            if (seconds > GameMainObj.WARNING_SECONDS && seconds % 5 === 0) this.PlayTimeAddAnim();
        }
        if (gdm.levelState !== LevelState.Playing || gdm.isFinalDelivery()) {
            if (this.timerShake || this.warningElapsed) this.resetTimerWarning();
        } else if (seconds > 0 && seconds <= GameMainObj.WARNING_SECONDS) {
            if (!this.warningVibrated) {
                this.warningVibrated = true;
                this.vibrateWarning();
            }
            const urgent = gdm.curTime < 10;
            if (urgent && !this.timerShake) this.PlayTimeAddAnim(true);
            if (!urgent && this.timerShake) this.resetTimerWarning();
            this.warningElapsed += deltaTime;
            // 红光峰值和计时器变红同步，最后 10 秒从每秒一次加快到两次。
            const phase = this.warningElapsed / (urgent ? 0.25 : 0.5);
            if (this.timeText) this.timeText.color = Math.floor(phase) % 2 ? this.timerColor : Color.RED;
            if (!this.countdownGlow) this.countdownGlow = new CountdownGlow(this.node);
            this.countdownGlow.pulse(phase - 0.5, urgent);
        } else if (this.warningElapsed) {
            this.resetTimerWarning();
        }
    }

    /**
     * 把剩余秒数画到 time_txt 上。格式跟设计态一致："240秒"
     *
     * public 是给**复活**用的：`update()` 只在"秒数变了"的时候才写 Label，
     * 而复活把 curTime 从 0 直接跳到 30 —— 下一帧 before=30、after=ceil(29.98)=30，
     * 前后相等 ⇒ 那一帧不写。不显式补这一下，盘面已经能动了、倒计时还停在"0秒"。
     */
    public RefreshTimeText()
    {
        if (this.timeText == null) return;
        if (!this.timerColor) this.timerColor = this.timeText.color.clone();
        const secs = GameDataManager.instance.GetRemainSeconds();
        const i18n = I18NManager.instance;
        this.timeText.string = i18n != null
            ? i18n.tf(I18NKey.Game_Time_Format, secs)
            : `${secs}秒`;
        GameMainObj.fitText(this.timeText, 44, 34, 1.2);
    }

    /**
     * 按语言把一处文字的**字号 / 行高 / 横向压缩**摆到设计稿 08 的版式上。
     *
     * 设计稿那套英文字体比 Baloo2 窄 15~22%，而引擎的 TTF 标签在画布模式下
     * **不支持字距**（`spacingX` 只对 BMFont 生效，实测改了没反应），
     * 所以英文这边先把字号放到与设计稿一致的大写高度，再用节点的横向缩放把整行宽度收回来；
     * 中文没有"大写高度"这回事，字号保持原来的值、也不压。
     */
    private static fitText(label: Label, enSize: number, zhSize: number, enScaleX: number): void
    {
        if (label == null) return;
        const text = label.string != null ? label.string : "";
        const isZh = /[\u4e00-\u9fff]/.test(text);
        const size = isZh ? zhSize : enSize;
        if (label.fontSize !== size) label.fontSize = size;
        label.lineHeight = Math.round(size * 1.2);
        const node = label.node;
        if (node != null) node.setScale(isZh ? 1 : enScaleX, 1, 1);
    }

    // ------------------------------------------------------------ 冰晶 / 锤子（第 5 关起）
    /**
     * 开局生成配对并套上覆盖层。`start()` 里**铺完盘之后**调。
     *
     * 数据（谁被冻住、谁抱锤子）在 `GameDataManager.flags` 里，这里只负责画。
     * 少于 3 种颜色的关卡不会出对（见 GenerateCrystalPairs 的分档），
     * 3 色关卡（第 5~14 关）有一半概率是 0 对 —— 这是规则本身决定的，不是没接上。
     */
    public ApplyCrystalPairs(): void
    {
        this.clearTimeBonusFx();
        const gdm: GameDataManager = GameDataManager.instance;
        if (gdm == null) return;
        const n: number = gdm.GenerateCrystalPairs();
        if (n > 0)
        {
            const desc: string = gdm.crystalPairs
                .map(p => `冻${p.crystalColor}(椅${p.crystalChair})/锤${p.holderColor}(椅${gdm.GetChairOfHolder(p)})`)
                .join(' ');
            console.log(`[Crystal] 第${gdm.curFightLevelId}关生成 ${n} 对：${desc}`);
        }
        // 炸弹必须在这里独立抽一次：不能挂在 GenerateCrystalPairs 尾巴上，
        // 那边有多处提前 return（1~2 色关卡 / 本关 0 对），会把炸弹一起吞掉。
        // 只挑 SlotFlag.Normal，天然避开冰晶与锤子狗。
        //
        // ⚠️ 必须排在 RefreshCrystalOverlays **之前**：铺盘时 RefreshAllSlot 已经把
        //    六只狗画好了，函数末尾这一次刷新才会把 `flag == Bomb -> dog.ShowBomb()`
        //    真正执行到。先刷后抽的话，数据上有炸弹、画面上却看不到。
        gdm.GenerateBomb();
        gdm.GenerateTimeBonus();
        this.RefreshCrystalOverlays();
    }

    /**
     * 按数据把冰晶 / 锤子覆盖层重画一遍。**幂等**，随时可以调 ——
     * 搬狗、进狗窝、破冰之后都靠它把画面对齐（数据永远是权威）。
     */
    public RefreshCrystalOverlays(): void
    {
        const gdm: GameDataManager = GameDataManager.instance;
        if (gdm == null || gdm.curLevelConfig == null) return;

        for (let i = 0; i < this.chairNodes.length; i++)
        {
            const chairNode: ChairNode = this.chairNodes[i];
            if (chairNode == null) continue;
            const chairId: number = chairNode.chairId;
            // 开局结冰和破冰都会改变外侧轮廓，空板保留原位直到下一只落板。
            if (gdm.curLevelConfig.chairs[i]?.dogs[0] > 0) this.layoutShelfSlots(i);
            for (let j = 0; j < chairNode.sortDog.length; j++)
            {
                const dog: DogNode = chairNode.sortDog[j];
                if (dog == null) continue;
                const hasDog: boolean = dog.DogColor > DogColor.None;
                const flag: number = gdm.GetSlotFlag(chairId, j);
                dog.ShowCrystal(hasDog && flag == SlotFlag.Crystal);

                if (hasDog && flag == SlotFlag.Hammer)
                {
                    const pair: CrystalPair = gdm.GetUnbrokenPairByHolderColor(dog.DogColor);
                    if (pair != null) dog.ShowHammer(pair.crystalColor);
                    else dog.HideHammer();
                }
                else dog.HideHammer();

                // 炸弹：普通槽位上挂 5 帧循环动画；搬椅子/进窝由 flags 带着走
                if (hasDog && flag == SlotFlag.Bomb) dog.ShowBomb();
                else dog.HideBomb();
                dog.setTimeBonus(hasDog && flag == SlotFlag.TimeBonus);
            }
        }

        // 锤子被停进狗窝的那段时间，锤子画在窝上
        for (let i = 0; i < this.roomNodes.length; i++)
        {
            const room: RoomNode = this.roomNodes[i];
            if (room == null) continue;
            const hammerColor: number = gdm.GetHammerColorInRoom(room.roomIndex);
            if (hammerColor >= 0 && room.sleepDogColor > DogColor.None)
            {
                room.ShowHammer(hammerColor);
            }
            else room.HideHammer();
            const clock = room.dogIcon.node.getChildByName("timeBonus");
            if (clock) clock.active = room.sleepDogColor > DogColor.None && gdm.timeBonusInRoom === room.roomIndex;
        }
    }

    private GetDogNodeBySlot(chairId: number, slot: number): DogNode
    {
        const chairNode: ChairNode = this.GetChairNodeByChairId(chairId);
        if (chairNode == null) return null;
        if (slot < 0 || slot >= chairNode.sortDog.length) return null;
        return chairNode.sortDog[slot];
    }

    /**
     * 某一根椅子上、某个槽位的狗被消除之后，把它的锤子甩出去砸冰晶。
     *
     * 由 `GameDataManager.CheckDogFlyToCar()` 在 `FlyToCar` 返回 true **之后**调，
     * 而且必须赶在清 `dogs / flags` 之前 —— 那只狗一旦从数据里消失，
     * 这里就再也算不出它的世界坐标了。
     */
    public PlayHammerBreakFromChair(chairId: number, slot: number): void
    {
        const gdm: GameDataManager = GameDataManager.instance;
        if (gdm == null) return;
        const dog: DogNode = this.GetDogNodeBySlot(chairId, slot);
        if (dog == null || dog.DogColor <= DogColor.None) return;

        const pair: CrystalPair = gdm.GetUnbrokenPairByHolderColor(dog.DogColor);
        if (pair == null) return;

        // 狗**先带着锤子飞一段**（FlyToCar 里 0.3s 后才真正起飞），锤子再脱手。
        // 立刻收掉的话，画面上是"狗跑了、锤子凭空消失"，玩家根本看不到"它抱着锤子"。
        // 这里先留一份备用坐标：万一 0.34s 后那只狗已经被回收，仍然要能把冰晶敲开 ——
        // 敲不开这一对就永久锁死，那根椅子永远飞不了。
        const fallback: Vec3 = gdm.LocalToWorld(dog.node.parent, dog.node.position);
        const cfgRef: LevelConfig = gdm.curLevelConfig;
        this.scheduleOnce(() => {
            // 0.34s 内换关的话，盘面已经换了一批节点 —— 别拿旧关卡的一对去砸新关卡
            if (gdm.curLevelConfig !== cfgRef) return;
            const alive: boolean = dog != null && dog.node != null && dog.node.active;
            const fromWorld: Vec3 = alive
                ? gdm.LocalToWorld(dog.node.parent, dog.node.position)
                : fallback;
            if (alive) dog.HideHammer();
            this.PlayHammerBreak(pair, fromWorld);
        }, 0.34);
    }

    /**
     * 抱锤子的狗被消除（跟着椅子飞向卡车）之后：锤子从原地飞向冰晶狗，砸碎冰晶。
     *
     * 用一个**临时节点**当锤子，而不是复用狗身上的那个 —— 那只狗正在飞、马上要被
     * `chairNode.node.active = false` 一起关掉，锤子挂在它身上会跟着消失。
     *
     * @param onDone 收尾回调（**所有**出口都会调一次，包括提前 return 的分支）。
     *               金色锤子道具靠它解 `isCanClick` 锁 —— 少调一次盘面就永久卡住。
     */
    private async PlayHammerBreak(pair: CrystalPair, fromWorld: Vec3, onDone?: () => void): Promise<void>
    {
        // 保证只回调一次：正常播完走 tween 的 .call，中途换关走早退分支
        let finished: boolean = false;
        const finish = () => {
            if (finished) return;
            finished = true;
            if (onDone != null) onDone();
        };

        const gdm: GameDataManager = GameDataManager.instance;
        if (gdm == null || pair == null || pair.broken) { finish(); return; }

        const crystalDog: DogNode = this.GetDogNodeBySlot(pair.crystalChair, pair.crystalSlot);
        const sf: SpriteFrame = await DogNode.LoadHammerFrame(pair.crystalColor);
        // 等图期间可能已经换关（crystalPairs 会被重建）—— 旧关卡的一对就别再动了
        if (gdm.crystalPairs.indexOf(pair) < 0) { finish(); return; }
        if (crystalDog == null || !crystalDog.node.active || sf == null)
        {
            // 冰晶狗不在了（理论上不该发生）也别把这一对卡住：直接按已破处理
            gdm.BreakCrystal(pair);
            this.RefreshCrystalOverlays();
            finish();
            return;
        }

        // 锤子挂在一个"握柄轴"节点上：Sprite 放进子节点、整体挪开 grip 偏移，
        // 旋转轴就搬到了**手握的位置**。
        // 为什么不能直接转贴图中心：锤头离贴图中心只有 14px，绕着中心转等于让锤子
        // 原地打转（头几乎不动、柄在甩）—— 这正是上一版"没有往下砸的感觉"的原因。
        // 绕握柄转，锤头离轴 45px，才会扫出一道真正的圆弧。
        const fly: Node = new Node("hammerFly");
        fly.layer = this.node.layer;
        this.node.addChild(fly);
        fly.setSiblingIndex(this.node.children.length - 1);

        const spNode: Node = new Node("hammerSprite");
        spNode.layer = fly.layer;
        fly.addChild(spNode);
        spNode.setPosition(-GameMainObj.HAMMER_GRIP_X, -GameMainObj.HAMMER_GRIP_Y, 0);
        // 与 DogNode.prefab 里 hammer 覆盖层的尺寸一致（84×84，见 ice_src/add_overlay_nodes.py）
        spNode.addComponent(UITransform).setContentSize(84, 84);
        const sp: Sprite = spNode.addComponent(Sprite);
        sp.sizeMode = Sprite.SizeMode.CUSTOM;
        sp.spriteFrame = sf;

        const from: Vec3 = gdm.WorldToLocal(this.node, fromWorld);
        const toWorld: Vec3 = gdm.LocalToWorld(crystalDog.node.parent, crystalDog.node.position);
        const to: Vec3 = gdm.WorldToLocal(this.node, toWorld);

        // 起点 = 狗身上覆盖层的中心 (14,-26) + 握柄偏移 —— 脱手的那一帧锤子不会"跳"。
        fly.setPosition(from.x + GameMainObj.HAMMER_HOLD_X + GameMainObj.HAMMER_GRIP_X,
                        from.y + GameMainObj.HAMMER_HOLD_Y + GameMainObj.HAMMER_GRIP_Y, 0);

        // 抱在怀里的姿态 = 覆盖层的 -10°（prefab 里就是这么歪着放的）
        fly.angle = GameMainObj.HAMMER_ANG_HELD;

        // 轨迹：抛到两点上方 → 滑到冰晶正上方 → **举起来蓄力** → 抡下去 → 触底回弹。
        // 总时长约 1.03s（旧版 0.4s，用户反馈"飞得太快"）。
        //
        // ⚠️ 这里摆的是**握柄**，但玩家看的是**锤头**落在哪。所以每个关键帧都先定
        // "锤头要到哪"，再反算握柄该放哪（PivotForHead）—— 直接按握柄摆的话，
        // 锤头会永远差一个锤身，砸不到冰晶上。
        const arc: Vec3 = new Vec3((from.x + to.x) / 2, Math.max(from.y, to.y) + 110, 0);
        const pAbove: Vec3 = GameMainObj.PivotForHead(to.x, to.y + 118, GameMainObj.HAMMER_ANG_ABOVE, new Vec3());
        const pWind: Vec3 = GameMainObj.PivotForHead(to.x + 6, to.y + 152, GameMainObj.HAMMER_ANG_WIND, new Vec3());
        const pHit: Vec3 = GameMainObj.PivotForHead(to.x, to.y + 20, GameMainObj.HAMMER_ANG_HIT, new Vec3());
        const pRest: Vec3 = GameMainObj.PivotForHead(to.x, to.y + 32, GameMainObj.HAMMER_ANG_HIT + 5, new Vec3());

        tween(fly)
            .to(0.46, { position: arc, angle: GameMainObj.HAMMER_ANG_FLY }, { easing: 'sineOut' })
            .to(0.24, { position: pAbove, angle: GameMainObj.HAMMER_ANG_ABOVE }, { easing: 'sineInOut' })
            // 举起来：握柄再往上抬 30 多像素、锤头朝天 —— 给玩家"要砸了"的预告
            .to(0.16, { position: pWind, angle: GameMainObj.HAMMER_ANG_WIND }, { easing: 'sineOut' })
            // 抡下去：0.11s 转 176°（-34° → -210°），锤头从朝天一路扫到朝下
            .to(0.11, { position: pHit, angle: GameMainObj.HAMMER_ANG_HIT - 6, scale: new Vec3(1.12, 1.12, 1) },
                { easing: 'quadIn' })
            // 触底回弹：角度收 5°、锤头抬 12px，砸下去那一下才有"吃到力"的手感
            .to(0.06, { position: pRest, angle: GameMainObj.HAMMER_ANG_HIT + 2, scale: new Vec3(1, 1, 1) },
                { easing: 'sineOut' })
            .call(() => {
                fly.destroy();
                gdm.BreakCrystal(pair);
                this.PlayCrystalBreak(crystalDog);
                finish();
            })
            .start();
    }

    // ------------------------------------------------------------ 锤子飞行动画的几何
    //
    // 锤子图是"头朝上、柄朝下"再整体歪 **-24°** 烘出来的（见 ice_src/build_assets.py
    // 里那句 `rotate(-24 64 64)`），所以锤头**不在正上方**，而是偏左上 24°：
    // 角度为 0 时锤头方向是 114°。按"锤头朝上 = 90°"去算角度，锤子会整把歪 24°，
    // 这就是上一版"砸下去朝向没对"的根因。
    /** 角度 0 时锤头方向（度） */
    private static readonly HAMMER_HEAD_BASE: number = 114;
    /**
     * 握柄轴 → 锤头中心的距离（px）。
     * 84×84 显示尺寸下按贴图 alpha 实测：锤头中心在轴 +13.7px、握柄在轴 -31.5px，
     * 所以两者相距 45px。见 ice_src/preview_hammer_swing.py。
     */
    private static readonly HAMMER_HEAD_DIST: number = 45;

    /**
     * 贴图中心 → 握柄（旋转轴）的偏移。Sprite 挂在子节点上时往反方向挪这么多，
     * 就等于把轴搬到手握的位置。
     */
    private static readonly HAMMER_GRIP_X: number = 12.8;
    private static readonly HAMMER_GRIP_Y: number = -28.8;

    /** 覆盖层相对狗的位置 */
    private static readonly HAMMER_HOLD_X: number = 14;
    private static readonly HAMMER_HOLD_Y: number = -26;

    /** 抱在怀里（= prefab 里 hammer 节点的角度） */
    private static readonly HAMMER_ANG_HELD: number = -10;
    /** 飞行途中：略微前倾，看得出是被"带着走"的 */
    private static readonly HAMMER_ANG_FLY: number = 14;
    /** 悬在冰晶正上方：锤头基本朝天 */
    private static readonly HAMMER_ANG_ABOVE: number = -2;
    /** 蓄力：锤头朝天并往右后仰 */
    private static readonly HAMMER_ANG_WIND: number = -34;
    /**
     * 砸中：-210° ⇒ 锤头方向 114-210 = -96°，即**几乎垂直朝下**。
     * 用 -210 而不是 +150（两者视觉等价），是为了让 tween 从 -34 一路**递减**过去，
     * 旋转方向始终一致（顺时针抡下来）；跨 ±180 回绕会让中间帧反向抽一下。
     */
    private static readonly HAMMER_ANG_HIT: number = -210;

    /** 角度 a 时，锤头中心相对**握柄轴**的偏移 */
    private static HeadOffset(a: number, out: Vec3): Vec3
    {
        const rad: number = (GameMainObj.HAMMER_HEAD_BASE + a) * Math.PI / 180;
        return out.set(GameMainObj.HAMMER_HEAD_DIST * Math.cos(rad),
                       GameMainObj.HAMMER_HEAD_DIST * Math.sin(rad), 0);
    }

    /** 想让**锤头**落在 (x, y)，握柄轴该放哪 */
    private static PivotForHead(x: number, y: number, a: number, out: Vec3): Vec3
    {
        const off: Vec3 = GameMainObj.HeadOffset(a, new Vec3());
        return out.set(x - off.x, y - off.y, 0);
    }

    /** 冰晶碎裂：弹一下 + 淡出，然后按数据重画（这时冰晶格已经恢复成普通格） */
    private PlayCrystalBreak(dog: DogNode): void
    {
        // 锤子砸中的那一下：金属敲击接水晶碎裂。
        // 放在函数最前面、不依赖 crystalIcon 节点是否存在，避免视觉异常时音效一起丢。
        SoundManager.instance.playSound('audio/sound/crystal_break');

        // 砸中的这一帧就解冻：玩家要看到"冰一碎，狗立刻又开始喘气"。
        // 不能等 0.24s 淡出结束后的 RefreshCrystalOverlays —— 那样会晚半拍。
        if (dog != null) dog.Unfreeze();

        const c: Sprite = dog != null ? dog.crystalIcon : null;
        const n: Node = c != null ? c.node : null;
        if (n == null)
        {
            this.RefreshCrystalOverlays();
            return;
        }
        let op: UIOpacity = n.getComponent(UIOpacity);
        if (op == null) op = n.addComponent(UIOpacity);
        op.opacity = 255;
        n.setScale(1, 1, 1);

        Tween.stopAllByTarget(n);
        Tween.stopAllByTarget(op);
        tween(n)
            .to(0.08, { scale: new Vec3(1.2, 1.2, 1) }, { easing: 'backOut' })
            .to(0.16, { scale: new Vec3(1.04, 1.04, 1) })
            .start();
        tween(op)
            .to(0.24, { opacity: 0 })
            .call(() => {
                n.active = false;
                n.setScale(1, 1, 1);
                op.opacity = 255;
                this.RefreshCrystalOverlays();
            })
            .start();
    }

    /**
     * 把"这只狗抱不抱锤子"复制到它的**动画拷贝**（AnimDog）上。
     *
     * 为什么要单独做：选中椅子时抬起来的是 `NoUsedDogs` 池子里的另一只节点，
     * 它跟槽位上的那只**不是同一个对象**，锤子是挂在槽位那只身上的。
     * 不复制的话，玩家会看到"槽位上的狗抱着锤子，抬到半空的那只却空着手"，
     * 接着飞向别的椅子、落地之后锤子又冒出来 —— 中间断了一截。
     */
    private CopyHammerOverlay(animDog: DogNode, chairId: number, slot: number, color: DogColor): void
    {
        const gdm: GameDataManager = GameDataManager.instance;
        if (animDog == null || gdm == null) return;
        const flag: SlotFlag = gdm.GetSlotFlag(chairId, slot);
        // ⚠️ 锤子和炸弹必须**各自独立**判一次。
        //    原来这里是「不是锤子就 HideHammer + return」，后面那句 ShowBomb / HideBomb
        //    对抱炸弹的狗**永远走不到** —— 悬浮起来的那只是池子里的拷贝，光着手，
        //    落到别的椅子上炸弹才又冒出来，中间断一截。
        if (flag == SlotFlag.Hammer)
        {
            const pair: CrystalPair = gdm.GetUnbrokenPairByHolderColor(color);
            if (pair != null) animDog.ShowHammer(pair.crystalColor);
            else animDog.HideHammer();
        }
        else animDog.HideHammer();

        // 炸弹同样要复制：悬浮起来的那只是池子里的节点拷贝
        if (flag == SlotFlag.Bomb) animDog.ShowBomb();
        else animDog.HideBomb();
        animDog.setTimeBonus(flag == SlotFlag.TimeBonus);
    }

    async PlayHoverUpByRoomId(roomId:number) 
    {
        let roomNode = this.GetRoomNode(roomId);
        // 先把 AnimDog 借到手再动 dogIcon。借不到就整个返回 —— 反过来写（先隐 dogIcon
        // 再借）一旦池子空了，狗窝的图标被藏起来却没有人再放回来。
        let freeDog:DogNode = this.GetUnusedAnimDog();
        if (freeDog == null) return;
        roomNode.dogIcon.node.active = false;
        roomNode.AnimDog = freeDog;
        freeDog.AnimDog = roomNode.dogNode;
        let out:Vec3 = GameDataManager.instance.LocalToWorld(roomNode.dogIcon.node.parent, roomNode.dogIcon.node.position);
        let newpos:Vec3 = GameDataManager.instance.WorldToLocal(freeDog.node.parent, out);
        freeDog.node.position = newpos;
        await freeDog.CreateDog(roomNode.sleepDogColor, -1);
        if (roomNode.AnimDog !== freeDog) return;
        // 窝里这只如果抱着锤子，悬浮的拷贝也得抱上（见 CopyHammerOverlay）
        const roomHammer: number = GameDataManager.instance.GetHammerColorInRoom(roomId);
        if (roomHammer >= 0) freeDog.ShowHammer(roomHammer);
        else freeDog.HideHammer();
        if (GameDataManager.instance.bombInRoom == roomId) freeDog.ShowBomb();
        else freeDog.HideBomb();
        freeDog.setTimeBonus(GameDataManager.instance.timeBonusInRoom == roomId);
        DogMoveAudio.select();
        freeDog.PlayHoverUp();
        freeDog.DebugBorrowSnapshot('room' + roomId);
    }

    //悬浮椅子上的狗狗
    async PlayHoverUp(chairId:number) {
        let playedSelect = false;

        let chairNode:ChairNode = this.GetChairNodeByChairId(chairId);
        let len = chairNode.sortDog.length;
        let firstColor = DogColor.None;
        for (let i = len - 1; i >= 0; i--)
        {
            // 被冰晶封住的那只**抬不起来** —— 它下面压着的狗自然也出不来。
            // 少了这一句，玩家会看到冰晶狗连同冰晶一起飘在半空（而 IsCanChange
            // 又拒绝这次搬动），看起来像"点了没反应 + 一只浮空的狗"。
            if (GameDataManager.instance.IsSlotCrystal(chairId, i)) break;
            let dogNode = chairNode.sortDog[i];
            if (dogNode.DogState == DogState.None)
                continue;
            if (firstColor == DogColor.None)
                firstColor = dogNode.DogColor;
            if (firstColor == dogNode.DogColor)
            {
                // 先借再隐。反过来写（先 `active = false` 再借）一旦借不到，这只狗会被
                // 藏起来却没有悬浮拷贝 —— 凭空少一只。
                let freeDog:DogNode = this.GetUnusedAnimDog();
                if (freeDog == null) break;
                dogNode.node.active = false;
                dogNode.AnimDog = freeDog;
                freeDog.AnimDog = dogNode;
                let out:Vec3 = GameDataManager.instance.LocalToWorld(dogNode.node.parent, dogNode.node.position);
                let newpos:Vec3 = GameDataManager.instance.WorldToLocal(freeDog.node.parent, out);
                freeDog.node.position = newpos;
                await freeDog.CreateDog(dogNode.DogColor, -1);
                // 抱锤子的狗被抬起来时，锤子也要跟到这只拷贝上
                this.CopyHammerOverlay(freeDog, chairId, i, dogNode.DogColor);
                if (!playedSelect) {
                    DogMoveAudio.select();
                    playedSelect = true;
                }
                freeDog.PlayHoverUp();
                freeDog.DebugBorrowSnapshot('chair' + chairId + '/slot' + i);
            }
            else
                break;
        }
       
    }

    PlayEndHoverByRoomId(roomId:number, done?: () => void)
    {
        let roomNode = this.GetRoomNode(roomId);
        let animDog:DogNode = roomNode.AnimDog;
        if (animDog != null)
        {
            // 立刻把字段摘下来。PlayEndHover 是个 0.1s 的 tween，回调要等动画跑完；
            // 若把 `= null` 留在回调里，这 0.1s 内再点一次这个狗窝会**重新领一只并
            // 覆盖字段**，旧动画回来时读到的就是新那只 —— 把一只正在悬浮的狗塞回池子，
            // 随后被别人借走（两只共用一个节点），而旧那只永远回不来。
            // 见 level_tools/verify_level_loop.py 第 9 项。
            if (GameDataManager.instance.levelState === LevelState.Playing) DogMoveAudio.deselect();
            roomNode.AnimDog = null;
            animDog.PlayEndHover( ()=>{
                this.PutAnimEndDog(animDog);
                roomNode.dogIcon.node.active = roomNode.sleepDogColor !== DogColor.None && !roomNode.AnimDog;
                if (done) this.scheduleOnce(done, 0);
            });
            
        } else done?.();
    }

    //结束悬浮 狗狗回到椅子上
    PlayEndHover(chairId:number, done?: () => void)
    {
        let chairNode:ChairNode = this.GetChairNodeByChairId(chairId);
        let pending = 0;
        let len = chairNode.sortDog.length;
        let firstColor = DogColor.None;
        for (let i = len - 1; i >= 0; i--)
        {
            let dogNode = chairNode.sortDog[i];
            if (dogNode.DogState == DogState.None)
                continue;
            if (firstColor == DogColor.None)
                firstColor = dogNode.DogColor;
            if (firstColor == dogNode.DogColor)
            {
                let animDog:DogNode = dogNode.AnimDog;
                if (animDog != null)
                {
                    // 同 PlayEndHoverByRoomId：先摘字段再进动画。否则这 0.1s 内重新选中
                    // 同一根椅子会借走新的一只，而旧回调把**新那只**还回池子。
                    dogNode.AnimDog = null;
                    // 同组狗狗共用一次落下音效。
                    if (!pending && GameDataManager.instance.levelState === LevelState.Playing) DogMoveAudio.deselect();
                    pending++;
                    animDog.PlayEndHover( ()=>{
                        this.PutAnimEndDog(animDog);
                        if (dogNode.DogColor === DogColor.None || dogNode.AnimDog) dogNode.node.active = false;
                        if (--pending === 0 && done) this.scheduleOnce(done, 0);
                    });
                   
                }
            }
        }
        if (!pending) done?.();
    }

    GetRoomNode(roomId:number):RoomNode
    {
        for (let i = this.roomNodes.length - 1; i >= 0; i--)
        {
            if (this.roomNodes[i].roomIndex == roomId)
            {
                return this.roomNodes[i];
            }
        }
        return null;
    }

    FlyToSameColorChairFromRoomId(roomId:number, toChairId:number)
    {
        GameDataManager.instance.isCanClick = false;
        let roomNode = this.GetRoomNode(roomId);
        let toChairNode:ChairNode = this.GetChairNodeByChairId(toChairId); 
        this.layoutShelfSlots(toChairId);

        let reciveNode:DogNode[] = [];
        for (let i = 0; i < toChairNode.sortDog.length; i++)
        {
            if (toChairNode.sortDog[i].DogColor == DogColor.None)
            {
                reciveNode.push(toChairNode.sortDog[i]);
            }
        }


        let animDog:DogNode = roomNode.AnimDog;
        if (animDog != null)
        {
            // 同 PlayEndHoverByRoomId：FlyToNear 要飞 dis/2500 秒，这期间字段必须已经
            // 是 null，否则重入时旧回调会把**新领的那只**还给池子。
            const finishFlight = GameDataManager.instance.BeginChairFlight(toChairId, roomId);
            roomNode.AnimDog = null;
            animDog.FlyToNear(reciveNode[0], ()=>{
                this.PutAnimEndDog(animDog);
                if (!finishFlight()) return;
                GameDataManager.instance.isCanClick = true;
                roomNode.CreateWithColor(DogColor.None);
                this.RefreshCrystalOverlays();
                GameDataManager.instance.CheckDogFlyToCar();
            });   
        } else {
            GameDataManager.instance.isCanClick = true;
        }
    }

    //飞入同色椅子
    FlyToSameColorChair(fromChairId:number, toChairId:number, callback: () => void)
    {
        GameDataManager.instance.isCanClick = false;
        const finishFlight = GameDataManager.instance.BeginChairFlight(toChairId);
        if (this.guideGreen && fromChairId === 0 && toChairId === 1) {
            this.guideGreen = false;
            this.hideGuide();
        }
        let fromChairNode:ChairNode = this.GetChairNodeByChairId(fromChairId);   
        let toChairNode:ChairNode = this.GetChairNodeByChairId(toChairId); 
        // 数据已更新，先确定空板第一只狗的落点再开始飞行。
        this.layoutShelfSlots(toChairId);
        // 用椅子中心判断列，避免同一批狗因起落槽位不同而走不同方向。
        const fromX = fromChairNode.node.position.x;
        const toX = toChairNode.node.position.x;
        const inward = fromX * toX > 0 ? -Math.sign(fromX) : 0;
        let toColor = 0;
        let reciveNum = 0;
        const sourceDogs = GameDataManager.instance.curLevelConfig.chairs[fromChairId].dogs;
        for (let i = toChairNode.sortDog.length - 1; i >= 0; i--)
        {
            if (toChairNode.sortDog[i].DogColor > DogColor.None)
            {
                toColor = toChairNode.sortDog[i].DogColor;
                break;
            }
        }

        if (toColor == 0)
        {
            for (let i = fromChairNode.sortDog.length - 1; i >= 0; i--)
            {
                if (fromChairNode.sortDog[i].DogColor > DogColor.None)
                {
                    toColor = fromChairNode.sortDog[i].DogColor;
                    break;
                }
            }
        }

        let reciveNode:DogNode[] = [];
        for (let i = 0; i < toChairNode.sortDog.length; i++)
        {
            if (toChairNode.sortDog[i].DogColor == DogColor.None)
            {
                reciveNum++;
                reciveNode.push(toChairNode.sortDog[i]);
            }
        }

       
        let sendNode:DogNode[] = [];
        for (let i = fromChairNode.sortDog.length - 1; i >= 0; i--)
        {
            if (fromChairNode.sortDog[i].DogColor > DogColor.None)
            {
                if (toColor == fromChairNode.sortDog[i].DogColor)
                {
                    sendNode.push(fromChairNode.sortDog[i])

                }
                else
                    break;
            }
        }

        // 最后一只落地才解锁目标椅。其他椅子可以同时搬动。
        const moveCount = sendNode.slice(0, reciveNode.length).filter(dog => dog.AnimDog != null).length;
        let flying: number = 0;
        let landed: number = 0;
        const onLanded = () => {
            landed++;
            if (landed === flying && finishFlight()) {
                GameDataManager.instance.isCanClick = true;
                callback();
            }
        };

        for (let i = 0; i < sendNode.length; i++)
        {
            let animDog:DogNode = sendNode[i].AnimDog;
            // 连续操作可能用完动画池。只补画数据中已经搬走的狗，冰晶下面的狗仍留在原位。
            if (!animDog && i < reciveNode.length && !sourceDogs[fromChairNode.sortDog.indexOf(sendNode[i])])
            {
                reciveNode[i].CreateDog(sendNode[i].DogColor, -1);
                sendNode[i].CreateDog(DogColor.None, -1);
            }
            if (animDog != null)
            {
                // 先摘字段再进动画（FlyToNear 要飞 dis/2500 秒）。顺带把两个分支的归还
                // 都统一成"只还局部量" —— 第 9 项那条笨规则（实参必须是裸标识符）
                // 才能管住整份文件，不用做控制流分析去分辨哪个分支在回调里。
                sendNode[i].AnimDog = null;
                if (i < reciveNode.length)
                {
                    // 起飞时就腾出源槽位，落地回调不能清掉后来移入这里的狗。
                    sendNode[i].DogColor = DogColor.None;
                    sendNode[i].DogState = DogState.None;
                    flying++;
                    animDog.FlyToNear(reciveNode[i], ()=>{
                        this.PutAnimEndDog(animDog);
                        // 落地的这只狗刚被 CreateDog 清过覆盖层（见 DogNode.CreateDog）——
                        // 它要是抱锤子的那只，锤子得马上补回来，否则会空手到下次重画
                        this.RefreshCrystalOverlays();
                        onLanded();
                    }, (flying - 1) * 0.075, inward, flying - 1, moveCount);
                }
                else
                {
                    sendNode[i].node.active = true;
                    this.PutAnimEndDog(animDog);
                }
            }
        }
        if (flying === 0 && finishFlight()) {
            GameDataManager.instance.isCanClick = true;
            this.RefreshCrystalOverlays();
            callback();
        }
    }

    IsHaveFlyAllDog() : boolean
    {
        for (let i = 0; i < this.chairNodes.length; i++)
        {
            let chairNode:ChairNode = this.chairNodes[i];
            for (let i = chairNode.sortDog.length - 1; i >= 0; i--)
            {
                if (chairNode.node.active && chairNode.sortDog[i].node.active)
                    return false;
            }
        }
        return true;
    }

    /**
     * 同色消除时在狗狗头顶播放表扬特效。
     * 从已就绪的表扬特效中随机选择，画面和人声使用同一个名字。
     * 同色消除时头顶飘字：wow / nice / perfect / good / well done 五选一。
     * `PraiseFx` 是 uiGameMainView.prefab 里的独立节点，自带 5 个 .anim clip。
     */
    private PlayPraise(worldPos: Vec3): void
    {
        // 20% 概率同时跳过飘字和人声。
        if (Math.random() < 0.2) return;
        const n = this.node.getChildByName('PraiseFx');
        const anim = n?.getComponent(Animation);
        const names = anim?.clips.filter(clip => clip != null).map(clip => clip.name) || [];
        if (names.length === 0) names.push('praise_nice');
        const pick: string = names[Math.floor(Math.random() * names.length)];
        // 特效暂不可用时仍播放人声。
        SoundManager.instance.playSound('audio/sound/' + pick.replace('praise_', ''));
        if (!anim || !anim.clips.length) return;
        for (let i = 0; i < names.length; i++)
        {
            const st = anim.getState(names[i]);
            if (st != null) st.stop();
        }
        const ut: UITransform = this.node.getComponent(UITransform);
        if (ut != null)
            n.setPosition(ut.convertToNodeSpaceAR(new Vec3(worldPos.x, worldPos.y + 190, worldPos.z)));
        n.active = true;
        // ⚠️ 必须先 `anim.stop()` 再 `anim.play(pick)`。
        // 引擎的 CrossFade.crossFade()（cross-fade.ts:97-106）对「已经在托管表里的
        // state」不会调 state.play()，只排队一次淡入 —— 上面虽然逐个 stop 了 state，
        // 但它们仍在 CrossFade 的托管表里，第二次播同一句就完全不动。
        // `anim.stop()` 会 `clear()` 清空托管表，之后 play 才能重新起播。
        anim.stop();
        // 飘字播完要把节点关掉：动画最后一帧虽已淡出，但节点仍然 active，
        // 会以「一帧几乎透明的残影」压在 BombBoomFx 之上。
        // 先 off 再 on，防止每次开播都往回调队列里追加一份。
        anim.off(Animation.EventType.FINISHED, this.OnPraiseAnimFinished, this);
        anim.on(Animation.EventType.FINISHED, this.OnPraiseAnimFinished, this);
        anim.play(pick);
        // 飘字人声已在函数开头播过（见上），这里只管动画。
    }

    /** 飘字动画结束：直接把 PraiseFx 隐藏。 */
    private OnPraiseAnimFinished(): void
    {
        if (this.node == null || !this.node.isValid) return;
        const n: Node = this.node.getChildByName('PraiseFx');
        if (n != null && n.isValid) n.active = false;
    }

    /**
     * 炸弹狗被消除：在**炸弹实际所在的位置**播 6 帧爆炸 + 喷花。
     * 炸点要跟炸弹走、不是跟椅子走：炸弹挂在狗狗身上（bomb 子节点偏 (14,-26)*0.6），
     * 椅子中心比炸弹高、也比它靠左，用椅子坐标炸出来会明显"炸偏半个狗身"。
     */
    public PlayBombExplode(chairId: number, slot: number = -1): void
    {
        const chair: ChairNode = this.GetChairNodeByChairId(chairId);
        if (chair == null) return;
        const ut: UITransform = this.node.getComponent(UITransform);
        if (ut == null) return;
        // 炸点优先级：炸弹子节点 > 背炸弹的那只狗 > 椅子中心（兜底）
        let p: Vec3 = chair.node.worldPosition;
        const dog: DogNode = (slot >= 0 && chair.sortDog != null && slot < chair.sortDog.length)
            ? chair.sortDog[slot] : null;
        if (dog != null && dog.node != null && dog.node.isValid && dog.node.active)
        {
            p = dog.node.worldPosition;
            const icon: Sprite = dog.bombIcon;
            if (icon != null && icon.node != null && icon.node.isValid && icon.node.active)
            {
                p = icon.node.worldPosition;
            }
        }
        const local: Vec3 = ut.convertToNodeSpaceAR(new Vec3(p.x, p.y, p.z));
        // 晚一点点起爆：FlyToCar 里那批狗是 0.3s 才起飞的，原来第 0 帧就炸，
        // 狗还端端正正站在椅子上、身上挂着炸弹，观感是"炸弹凭空炸了一下"。
        // 推到 0.34s（狗刚离手）起爆，炸点正好接在狗狗刚离开的那一瞬。
        this.scheduleOnce(() => {
            if (this.node == null || !this.node.isValid) return;
            this.DoBombExplode(local);
        }, 0.34);
    }

    private DoBombExplode(local: Vec3): void
    {
        // 音效先播：不依赖 BombBoomFx 节点/动画是否存在
        SoundManager.instance.playSound('audio/sound/bomb_explode');
        SoundManager.instance.playSound('audio/sound/confetti');
        const n: Node = this.node.getChildByName('BombBoomFx');
        if (n == null) return;
        const anim: Animation = n.getComponent(Animation);
        if (anim == null) return;
        n.setPosition(local);
        // `anim.stop()` 会把 CrossFade 的托管表清空，紧接着的 `play` 才会真正重新起播
        // （见 PlayPraise 里的说明：表里已有的 state 不会被再次 play）。
        anim.stop();
        n.active = true;
        // 炸开的入场：从炸点大小迅速撑开再回落，接住"炸弹原地消失"那一帧，
        // 否则小星芒会凭空出现在椅子上、和炸弹的离场断开成两段。
        Tween.stopAllByTarget(n);
        n.setScale(0.55, 0.55, 1);
        tween(n)
            .to(0.07, { scale: new Vec3(1.16, 1.16, 1) }, { easing: 'quadOut' })
            .to(0.11, { scale: new Vec3(1, 1, 1) }, { easing: 'quadIn' })
            .start();
        anim.play('boom');
        // 三路喷花直接复用结算界面的粒子节点（见 patch_prefabs.py）
        // 延后一帧再 reset：n.active 刚刚才置 true，同一帧里粒子的 onEnable 还没跑完，
        // resetSystem 会失效、只零星发几颗（"只看见 1-2 片"的直接原因之一）。
        this.scheduleOnce(() => {
            if (n == null || !n.isValid || !n.active) return;
            const ps: ParticleSystem2D[] = n.getComponentsInChildren(ParticleSystem2D);
            for (let i = 0; i < ps.length; i++)
            {
                if (ps[i] == null || !ps[i].isValid) continue;
                ps[i].resetSystem();
            }
        }, 0.034);
        // 只停发射、不马上关节点：纸屑要飞完整个抛物线（life 1.15+0.32）才落干净。
        // 原来的 0.6s 直接把节点 active=false，喷花刚起飞就被掐掉，看起来"没有喷花"。
        //
        // 两次爆炸可能挨着来（连锁消除），回调必须带 token：否则上一发的 1.75s
        // 会把这一发刚喷出来的纸屑连节点一起关掉。
        const token: number = ++this._bombFxToken;
        this.scheduleOnce(() => {
            if (token !== this._bombFxToken) return;
            if (n == null || !n.isValid) return;
            const list: ParticleSystem2D[] = n.getComponentsInChildren(ParticleSystem2D);
            for (let i = 0; i < list.length; i++)
            {
                if (list[i] != null && list[i].isValid) list[i].stopSystem();
            }
        }, 0.36);
        this.scheduleOnce(() => {
            if (token !== this._bombFxToken) return;
            if (n == null || !n.isValid) return;
            n.active = false;
        }, 1.75);
    }

    private reserveChairBadge = false;
    private rowPitch = 0;

    private readonly updatePendingChairText = (): void => {
        const count = GameDataManager.instance?.pendingChairCount;
        if (!count) return;
        const label = this.node.getChildByPath("bg/bottomNode/pendingChairs/count").getComponent(Label);
        const mgr = I18NManager.instance;
        if (mgr?.isChinese) {
            label.string = `椅子 ${count}`;
            return;
        }
        const key = count === 1 ? I18NKey.Game_PendingChair : I18NKey.Game_PendingChairs;
        const text = mgr?.tf(key, count);
        label.string = text && text !== String(key) ? text : `${count} ${count === 1 ? "Chair" : "Chairs"}`;
    };

    private refreshPendingChairs(): void {
        const badge = this.node.getChildByPath("bg/bottomNode/pendingChairs");
        const count = GameDataManager.instance.pendingChairCount;
        Tween.stopAllByTarget(badge);
        badge.active = count > 0;
        if (!count) return;
        this.updatePendingChairText();
        badge.setScale(1, 1, 1);
        const pulse = tween<Node>()
            .to(0.78, { scale: new Vec3(1.07, 1.07, 1) }, { easing: "sineInOut" })
            .to(0.78, { scale: new Vec3(1, 1, 1) }, { easing: "sineInOut" });
        tween(badge).repeatForever(pulse).start();
    }

    private slideInChair(id: number, complete: () => void): void {
        const data = GameDataManager.instance;
        const moved = data.retireChair(id);
        const incoming = this.chairNodes[id];
        const chairs = data.curLevelConfig.chairs;
        // 保留列和节点编号，逐行上移，换屏后 layoutBoard 仍使用新的行号。
        const position = (index: number) => new Vec3(this.chairNodes[index].node.position.x,
            ((GameDataManager.VISIBLE_CHAIRS / 2 - 1) / 2 - chairs[index].displayRow) * this.rowPitch, 0);
        moved.forEach((index, step) => {
            const node = this.chairNodes[index].node;
            tween(node).delay(step * 0.045).to(0.29, { position: position(index) },
                { easing: "quadOut" }).start();
        });
        const end = position(id);
        incoming.node.setPosition(end.x, end.y - this.rowPitch * 0.7, 0);
        incoming.node.setScale(0.05, 0.05, 1);
        for (const dog of incoming.sortDog) {
            dog._stopTween();
            dog.AnimDog = null;
        }
        incoming.InitFlipSlot();
        incoming.RefreshAllSlot(chairs[id].dogs, id);
        this.layoutShelfSlots(id);
        this.RefreshCrystalOverlays();
        this.refreshPendingChairs();
        tween(incoming.node).delay(moved.length * 0.045)
            .to(0.34, { position: end, scale: new Vec3(1, 1, 1) }, { easing: "backOut" })
            .call(complete).start();
    }

    //飞入到指定颜色的汽车
    FlyToCar(color:DogColor, chairId:number, callback: () => void) : Boolean
    {
        GameDataManager.instance.isCanClick = false;
        let toDoor:DoorNode = null;
        for (let i = this.doorNodes.length - 1; i >= 0; i--)
        {
            if (this.doorNodes[i].doorState === DoorState.Idle && this.doorNodes[i].waitDogColor == color)
            {
                toDoor = this.doorNodes[i];
                break;
            }
        }
        if (toDoor == null)
            return false;
        const gdm = GameDataManager.instance;
        const level = gdm.curLevelConfig;
        const finishFlight = gdm.BeginChairFlight(chairId);
        const refill = gdm.pendingChairCount > 0;
        if (refill) gdm.beginRefill(chairId);
        // 其他批次落地时，这把椅子可能刚被玩家选中。
        const selected = gdm.curSelectChairIdx;
        if (selected === chairId) {
            gdm.ClearSelectChairId();
            this.PlayEndHover(selected);
        }
        // 赋值，不是判等。狗要飞进来了，门切成 Open —— 紧接着的 RfreshDogSprite()
        // 靠 doorState 决定 openCarIcon/closeCarIcon 以及 dogface_<色> 还是 dogface_sad_<色>。
        // 原先写成 `==` 是空语句，门一直停在旧状态（表情不会变开心、车门也不开）。
        toDoor.doorState = DoorState.Open;
        toDoor.RfreshDogSprite();
        let chairNode:ChairNode = this.GetChairNodeByChairId(chairId);
        // 视频里的"停一下"：先在椅子上方播飘字，六只狗统一播 smile，
        // 0.3s 之后（下面那个 scheduleOnce）才真正起飞。
        this.PlayPraise(chairNode.node.worldPosition);
        for (let i = chairNode.sortDog.length - 1; i >= 0; i--)
        {
            chairNode.sortDog[i].DogState = DogState.FlyToDoor;
            chairNode.sortDog[i].RfreshDogSprite();
            // 统一 smile + 原地停 0.3s，**不抬升**。
            // ⚠️ 这里原来调的是 `PlayHoverUp()`，而 hover_up 会把 dog 子节点抬 42px，
            //    导致后面 FlyToCarDoor 的落点整体偏高（"飞进房子的位置不对"）。
            //    也不要写成「先 PlayFrameAction('smile') 再 PlayHoverUp()」——
            //    PlayHoverUp 会同步顶掉 `_idleToken`，在途的 smile 必然失效。
            chairNode.sortDog[i].PlayFlyOutSmile();
        }
        const complete = () => {
            if (gdm.curLevelConfig !== level || !finishFlight()) return;
            if (refill) gdm.endRefill();
            gdm.isCanClick = true;
            callback();
        };
        const refreshDoors = () => {
            toDoor.waitDogColor = DogColor.None;
            toDoor.CreateWithColor(this.GetRandomDoorColor());
            this.refreshIdleDoors();
        };
        this.scheduleOnce(() => {
            if (gdm.curLevelConfig !== level) return;
            // 旧目标已起飞。保留 Open 占位，直到最后一只落地，避免重复分配。
            toDoor.dogIcon.node.active = false;
            toDoor.dogIcon.spriteFrame = null;
            chairNode.touchNode.active = false;
            const batchSize = chairNode.sortDog.length;
            let remaining = batchSize;
            const arrived = () => {
                if (gdm.curLevelConfig !== level || remaining <= 0) return;
                remaining = 0;
                if (!refill) {
                    gdm.retireChair(chairId);
                    chairNode.node.active = false;
                    refreshDoors();
                    complete();
                    return;
                }
                tween(chairNode.node)
                    .to(0.16, { scale: new Vec3(0.04, 0.04, 1) }, { easing: "quadIn" })
                    .call(() => {
                        if (gdm.curLevelConfig !== level) return;
                        this.slideInChair(chairId, complete);
                        refreshDoors();
                    }).start();
            };
            const landed = () => {
                if (remaining <= 0 || gdm.curLevelConfig !== level) return;
                // 按实际落地顺序计数，连续消除的每批狗独立播放。
                const order = batchSize - remaining + 1;
                if ((order === 1 || order === 3 || order === 5) &&
                    gdm.levelState === LevelState.Playing && this.node.activeInHierarchy) {
                    DogMoveAudio.home(color);
                }
                if (remaining === 1) arrived();
                else if (remaining > 1) remaining--;
            };
            let flightTime = 0;
            for (let i = chairNode.sortDog.length - 1; i >= 0; i--) {
                const duration = chairNode.sortDog[i].FlyToCarDoor(i * 0.1, toDoor, true, landed);
                flightTime = Math.max(flightTime, duration);
            }
            // 动画意外中断时按本批实际飞行时长兜底，正常情况由落地回调完成。
            this.scheduleOnce(arrived, flightTime + 0.25);
        }, 0.3);
        return true;
    }

    //飞到任意狗窝
    FlyToRoom(fromChairId:number, roomid:number, callback?: () => void)
    {
        GameDataManager.instance.isCanClick = false;
        let fromChairNode:ChairNode = this.GetChairNodeByChairId(fromChairId);   
        let roomNode:RoomNode = this.GetRoomNode(roomid); 
        let toColor = 0;
        if (toColor == 0)
        {
            for (let i = fromChairNode.sortDog.length - 1; i >= 0; i--)
            {
                if (fromChairNode.sortDog[i].DogColor > DogColor.None)
                {
                    toColor = fromChairNode.sortDog[i].DogColor;
                    break;
                }
            }
        }

       
       
        let sendNode:DogNode[] = [];
        for (let i = fromChairNode.sortDog.length - 1; i >= 0; i--)
        {
            if (fromChairNode.sortDog[i].DogColor > DogColor.None)
            {
                if (toColor == fromChairNode.sortDog[i].DogColor)
                {
                    sendNode.push(fromChairNode.sortDog[i])
                }
                else
                    break;
            }
        }

        if (!sendNode[0]?.AnimDog) {
            GameDataManager.instance.isCanClick = true;
            return;
        }

        for (let i = 0; i < sendNode.length; i++)
        {
            let animDog:DogNode = sendNode[i].AnimDog;
            if (animDog != null)
            {
                // 同 FlyToSameColorChair：先摘字段再进动画，且两个分支都只还局部量。
                sendNode[i].AnimDog = null;
                if (i == 0)
                {
                    const finishFlight = GameDataManager.instance.BeginChairFlight(fromChairId, roomid);
                    animDog._FlyToRoom(roomNode, ()=>{
                        this.PutAnimEndDog(animDog);
                        if (!finishFlight()) return;
                        GameDataManager.instance.isCanClick = true;
                        sendNode[i].DogColor = DogColor.None;
                        sendNode[i].DogState = DogState.None;
                        if (this.guideKennel && fromChairId === 0 && roomNode === this.roomNodes[0] &&
                            GameDataManager.instance.levelState === LevelState.Playing) {
                            this.showKennelTip(roomNode);
                        }
                        // 狗（可能抱着锤子）已经落进窝里，窝的 sleepDogColor 此刻才是新的
                        if (callback != null) callback();
                    });
                }
                else
                {
                    sendNode[i].node.active = true;
                    this.PutAnimEndDog(animDog);
                }
            }
        }
    }

    GetUnusedAnimDog() : DogNode
    {
        let freeDog:DogNode = null;
        // ⚠️ 不能只 `pop()` 一次就完事：池子里可能混进**正在使用**的节点
        // （重复归还 / 复位循环和在途回调撞车）。把这样的节点借出去，两只狗会共用
        // 一个节点，后借的那只 `CreateDog` 会把前一只的颜色顶掉 —— 屏幕上就是
        // 「悬浮起来的狗颜色不对」。这里一路 pop 到干净的一只为止。
        while (this.NoUsedDogs.length > 0)
        {
            const cand:DogNode = this.NoUsedDogs.pop(); //从末尾拿出来
            if (cand == null) continue;
            if (this.UsingdDogs.indexOf(cand) >= 0)
            {
                console.error("[AnimDog] 池子里混进了正在使用的节点，已丢弃（避免两只狗共用一个节点）: "
                              + cand.node.name);
                continue;
            }
            freeDog = cand;
            break;
        }
        if (freeDog == null)
        {
            // 池子只有 12 只（uiGameMainView.prefab 的 NoUsedDogs 数组，12 个
            // cc.TargetOverrideInfo 接进去），正常玩法同时最多借 6 只（PlayHoverUp
            // 一次借走选中椅子整列同色的狗）。走到这里说明有 AnimDog 借出去没还回来。
            // 别硬闯 `freeDog.node` —— 那会在某个 tween 回调里抛 TypeError，
            // 栈上看不出是谁借漏了。留一条能指路的日志。
            console.error("[AnimDog] 池子空了：有 AnimDog 借出未归还。"
                          + "检查 PlayHoverUp / PlayEndHover / FlyToNear / _FlyToRoom "
                          + "这几处的重入路径（见 level_tools/verify_level_loop.py 第 9 项）");
            return null;
        }
        this.UsingdDogs.unshift(freeDog);//添加到头部
        freeDog.node.active = true;
        return freeDog;
    }

    PutAnimEndDog(dog:DogNode)
    {
        if (dog == null) return;
        // ⚠️ **幂等**：同一只节点可能被还两次 —— 复位循环把它还了，它身上在途的
        // tween / await 收尾回调（`PlayEndHover` / `FlyToNear` / `_FlyToRoom` 的
        // `callback()`）又还一次。不去重的话 `NoUsedDogs` 里会出现同一个节点两条记录，
        // 之后 `pop()` 两次就会把同一个节点同时借给两只狗，屏幕上就是
        // 「悬浮起来的狗颜色不对」。`MarkRecycled()` 让在途回调在入口就退出，
        // 这里再去重兜底 —— 两道防线。
        const alreadyInPool: boolean = this.NoUsedDogs.indexOf(dog) >= 0;
        if (alreadyInPool)
        {
            console.warn("[AnimDog] 重复归还，已忽略: " + dog.node.name);
        }
        else
        {
            this.NoUsedDogs.unshift(dog);//添加到头部
        }
        dog.MarkRecycled();
        dog.StopAnim();
        dog._stopTween();
        dog.node.active = false
        // 倒着摘：同一只可能因为历史 bug 在 `UsingdDogs` 里出现不止一次
        for (let i = this.UsingdDogs.length - 1; i >= 0; i--)
        {
            if (this.UsingdDogs[i] == dog)
            {
                // `splice(i)` 是"从 i 删到末尾"，会把后面还在飞的狗一起踢出记录；
                // 这里只该摘掉这一只。这张表目前没人读，所以一直没暴露，
                // 但它记的是"正在飞的那些狗"，留着错的迟早会咬人。
                this.UsingdDogs.splice(i, 1);
            }
        }
        // if (this.UsingdDogs.length <= 0)
        //     GameDataManager.instance.isCanClick = true;
    }


    GetChairNodeByChairId(chairId:number) : ChairNode
    {
        for (let i = 0; i < this.chairNodes.length; i++)
        {
            let chairNode:ChairNode = this.chairNodes[i];
            if (chairId == chairNode.chairId)
            {
                return chairNode;
            }
        }
        return null;
    }
}

