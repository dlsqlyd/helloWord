import { SoundManager } from '../../../Module/Resource/SoundManager';
import { _decorator, Animation, AnimationClip, AnimationState, Button, Component, game, Label, Node, ParticleSystem2D, Sprite, SpriteFrame, Tween, Vec2, Vec3, tween } from 'cc';
import { ImageLoaderManager } from '../../../Module/Resource/ImageLoaderManager';
import { ResourceManager } from '../../../Module/Resource/ResourceManager';
import { GameDataManager } from '../../GameDataManager';
import { DoorNode } from './DoorNode';
import { RoomNode } from './RoomNode';
const { ccclass, property } = _decorator;

// 动画 clip（assets/assetsPackage/ui/uigamemain/animations/）
//   breathe    呼吸      2.4s   Loop
//   born       出生      0.6s   Normal
//   hover_up   起浮      0.25s  Normal
//   hover      悬浮待机  1.6s   Loop
//
// 四个 clip 写的都是同一个子节点 dog 的 scale / position / eulerAngles，
// 同时播会互相抢轨道 —— 任何时刻只能有一个在播，所以必须靠 FINISHED 串起来：
//     born     播完 -> breathe
//     hover_up 播完 -> hover
// 落回槽位没有单独的 clip，用 tween 补那 0.18s（见 PlayDrop）。
//
// 注意 hover 是「整体上下浮动」：它只写 position 一条轨道，不碰 scale / eulerAngles。
// 所以它不会覆盖别的系统给 dog 设的角度；反过来，离开悬浮时也指望不上它归位 ——
// 必须显式 ResetPose()。
const CLIP_BREATHE = 'breathe';
const CLIP_BORN = 'born';
const CLIP_HOVER_UP = 'hover_up';
const CLIP_HOVER = 'hover';
const ALL_CLIPS = [CLIP_BREATHE, CLIP_BORN, CLIP_HOVER_UP, CLIP_HOVER];

const BREATHE_DURATION = 2.4;

// ---------------------------------------------------------------------------
// 待机随机动作（替代原来的 breathe clip）
//
// 原来的呼吸是「整只狗一起 scale 1.0 → 1.06」，60 只狗同屏就是整块面板在同步脉动，
// 很假。现在换成序列帧里的随机小动作：大多数时候在 idle 循环，偶尔眨个眼 / 笑一下 /
// 叫一声 / 挥个爪，每只狗各走各的。
//
// **hop 不参与**：它是"整只跳起来"，待机里随机冒出来会显得莫名其妙，
// 而且和悬浮 / 落下的位移观感撞车。
// ---------------------------------------------------------------------------
const IDLE_ACTIONS: string[] = ['idle', 'blink', 'smile', 'bark', 'wave'];

/** 和 `IDLE_ACTIONS` 一一对应。idle 60%，其余四个各 10%，和必须 = IDLE_WEIGHT_TOTAL */
const IDLE_ACTION_WEIGHTS: number[] = [60, 10, 10, 10, 10];
const IDLE_WEIGHT_TOTAL = 100;

/** 两次抽动作之间的间隔（秒）。这段时间 idle 一直在循环播。 */
const IDLE_GAP_MIN = 2.5;
const IDLE_GAP_MAX = 5.5;

/**
 * 看门狗的宽限时间（秒）。
 *
 * 「下一次抽签最晚什么时候必须发生」用 `_idleNextAt` 记（见 `_keepIdleAlive`）。
 * 看门狗（`update()`）发现已经过了这个点还没人接着干，就把整条随机链重新起一遍。
 * 宽限给 1s：正常的 gap（2.5~5.5s）一定在这之前排上，不会误判。
 */
const IDLE_WATCHDOG_GRACE = 1.0;

/** 异步播放（clip 要现加载）期间，最多允许多久没人接手就重启 */
const IDLE_ASYNC_ALIVE = 8.0;

/**
 * 在途异步请求的**硬超时**（秒）。
 *
 * `_idlePending > 0` 期间看门狗本来是不许重起的（否则会白顶掉 token）。
 * 但如果那次 `loadAsync` 永远不返回（bundle 读盘挂死 / Promise 悬空），
 * 计数就永远降不回 0 ⇒ 看门狗被**永久**封死，这只狗从此一动不动。
 * 所以给一个上限：超过它就当"卡住了"，允许强行重起。
 */
const IDLE_PENDING_TIMEOUT = 15.0;

/**
 * 单个序列帧 clip 的加载超时（秒）。必须**小于** `IDLE_PENDING_TIMEOUT`。
 *
 * 光靠看门狗的硬超时救不了"读盘挂死"：重起的链会再次 `await` `_frameLoading` 里
 * **同一个悬空 Promise**（并发去重表把它缓存住了），一帧都推不动。
 * 所以在加载层就判失败：超时 ⇒ 当成没加载到 ⇒ 退回 breathe clip 并照常排下一次抽签，
 * 同时把 key 从去重表里摘掉，下一轮才会真的重新发请求。
 */
const FRAME_LOAD_TIMEOUT = 12.0;

/**
 * 序列帧 clip 的目录（相对 bundle `ui_uigamemain`，见 `ResourceManager.getBundleAndAssetName`：
 * 前两段拼成 bundle 名，剩下的才是 bundle 内的路径）。
 */
const FRAME_CLIP_DIR = 'ui/uigamemain/animations/dog';

const lifts = ['dog_lift_01', 'dog_lift_02'];
const wood = ['dog_wood_01', 'dog_wood_02', 'dog_wood_03'];
const prefix = 'audio/sound/';

export class DogMoveAudio {
    private static lastLift = -1;
    private static lastWood = -1;
    static async preload() {
        const sound = SoundManager.instance;
        if (!sound) return;
        const clips = ['dog_select', 'dog_deselect', ...lifts, ...wood, 'dog_nest',
            ...Object.keys(FRAME_COLOR_KEY).map(id => 'dog_' + FRAME_COLOR_KEY[Number(id)] + '_home')];
        for (let i = 0; i < clips.length && sound === SoundManager.instance; i += 4)
            await Promise.all(clips.slice(i, i + 4).map(name => sound.preloadCue(prefix + name)));
    }

    static select() { SoundManager.instance?.playCue(prefix + 'dog_select'); }

    static deselect() { SoundManager.instance?.playCue(prefix + 'dog_deselect'); }

    static launch() {
        this.lastLift = this.lastLift < 0 ? Math.floor(Math.random() * 2) : 1 - this.lastLift;
        SoundManager.instance?.playCue(prefix + lifts[this.lastLift], 0.8);
    }

    static wood(index: number, count: number) {
        if (index !== count - 1) return;
        this.lastWood = (this.lastWood + 1 + Math.floor(Math.random() * (this.lastWood < 0 ? 3 : 2))) % wood.length;
        SoundManager.instance?.playCue(prefix + wood[this.lastWood], 0.76);
    }

    static nest() { SoundManager.instance?.playCue(prefix + 'dog_nest', 0.8); }

    static home(color: DogColor) {
        const sound = SoundManager.instance;
        const key = FRAME_COLOR_KEY[color];
        if (!key || !sound || sound.SoundVolume <= 0) return;
        sound.playCue(prefix + 'dog_' + key + '_home');
    }
}

// 落回槽位的时长。比 hover_up（0.25s）短 —— 下落有重力加速，本来就该更快。
const DROP_DURATION = 0.18;

// 拖尾发射点沿运动反方向后移的距离（世界像素）。
// 光条贴图是左右对称的透镜形、粒子以自身中心为原点 —— 不后移的话 120px 的光条
// 会有一半戳到狗前面去（离线预览里一眼就能看到）。后移 46px 之后变成
// "狗前 14 / 狗后 106"，整条落在身后。
// 数值与 fx_tools/fx_defs.py 里的 TRAIL_BACK_OFFSET 一致，改一处要改两处。
const TRAIL_BACK_OFFSET = 46;

// _oneShot 的取值：正在占着轨道的那些"播完就结束"的动作
const SHOT_BORN = 'born';
const SHOT_HOVER_UP = 'hover_up';
const SHOT_DROP = 'drop';

/**
 * `_oneShot` 的**超时宽限**（秒）。
 *
 * `_oneShot` 原来只靠 `Animation` 的 FINISHED 事件清（`OnAnimFinished`）。这条链在
 * 池子复用的节点上会**永久卡住**：`anim.play(name)` 对"已经在 CrossFade 托管表里的
 * state"不会重播 ⇒ 第二次 `PlayBorn()` 之后 born 不再跑 ⇒ 也就没有 FINISHED ⇒
 * `_oneShot` 永远停在 'born'。
 *
 * 后果不是"出生动作播不出来"这么局部 —— `_canIdle()` 里有 `_oneShot !== ''` 这一条，
 * 于是**每一次待机抽签都被丢弃**：idle 因为 `PlayBreathe()` 不看 `_canIdle` 还在循环，
 * 但 blink / smile / bark / wave 一次都抽不出去。用户看到的就是"这三个动作从来没播过"。
 *
 * 所以占用标记必须带自己的时间上限：`_markOneShot()` 记 deadline，`update()` 过期就清。
 */
const ONESHOT_GRACE = 0.4;

// 枚举定义
export enum DogState {
    None, //空白
    Idle, //待机备选
    InSelect, //选中悬浮中
    FlyToFriend, //飞向右方
    FlyToDoor, //飞向车门
}

export enum DogColor {
    None = 0,
    Orange = 1,// 1	橙色	
    Pink = 2, // 2	粉色	
    Blue = 3,// 3	蓝色	
    Green = 4,// 4	绿色	
    Purple = 5,// 5	紫色	
    Yellow = 6,// 6	黄色	
    Mint = 7, // 7	薄荷绿	
    Grey = 8,// 8	灰色	
}

/**
 * 序列帧 clip 的颜色前缀 —— 必须和 `doganim_src/build_dog_frame_anims.py` 的 COLORS
 * 以及 `dogAtlas/<color>/` 的目录名完全一致（clip 名形如 `blue_idle`）。
 */
const FRAME_COLOR_KEY: { [c: number]: string } = {
    [DogColor.Orange]: 'orange',
    [DogColor.Pink]: 'pink',
    [DogColor.Blue]: 'blue',
    [DogColor.Green]: 'green',
    [DogColor.Purple]: 'purple',
    [DogColor.Yellow]: 'yellow',
    [DogColor.Mint]: 'mint',
    [DogColor.Grey]: 'grey',
};

/** 序列帧的 6 个动作，和 `dogAtlas/<color>/` 下的子目录同名 */
export const FRAME_ACTIONS: string[] = ['idle', 'blink', 'smile', 'bark', 'wave', 'hop'];

@ccclass('DogNode')
export class DogNode extends Component {
      
    @property(Sprite)
    public dogIcon: Sprite;

    /**
     * 冰晶覆盖层（`DogNode.prefab` 里 `dog` 之后的 `crystal` 子节点）。
     *
     * 玩法上表示"这只狗被封住了"：不能移动、不能被消除，也不会被同色椅子带走。
     * 冰晶是**半透明**的 —— 玩家要能透过去看出这只狗的颜色，才知道该等哪把锤子。
     */
    @property(Sprite)
    public crystalIcon: Sprite = null;

    /**
     * 锤子覆盖层（`hammer` 子节点）。
     *
     * 谁抱着锤子，锤子的颜色就是**被冻住那只狗**的颜色 —— 注意不是这只狗自己的颜色。
     * 这只狗被消除（跟着椅子飞向卡车）时，锤子会飞出去砸碎同色的冰晶，见
     * `GameMainObj.PlayHammerBreak`。
     */
    @property(Sprite)
    public hammerIcon: Sprite = null;

    /**
     * 炸弹覆盖层（`bomb` 子节点，也是一个 5 帧 Animation）。
     * 第 11 关起按 20% 概率挂在一只普通狗身上，跟狗搬椅子 / 进窝。
     */
    @property(Sprite)
    public bombIcon: Sprite = null;

    /** 炸弹帧动画组件（挂在 bomb 子节点上） */
    @property(Animation)
    public bombAnim: Animation = null;

    /** 炸弹动画是否正处于「已挂出且在播」的状态，ShowBomb 用它做幂等判断 */
    private _bombShowing: boolean = false;

    public DogState = DogState.None;
    public DogColor = DogColor.None;
    public SlotIdx:number;
    public AnimDog:DogNode; //拷贝出来的动画狗狗

    @property(Animation)
    private _anim: Animation = null;

    /**
     * 序列帧专用的 Animation —— 挂在 **`dog` 子节点**上（不是本节点）。
     *
     * 为什么单独一个组件、而不是复用根节点那个：
     *   根节点那个跑的是 born / hover_up / hover（写 `dog` 的 scale / position），
     *   序列帧写的是 `dog` 自己的 `spriteFrame`。分开放，两套 clip 的轨道路径互不干扰
     *   （序列帧的轨道是自节点 `["spriteFrame"]`，根节点那套是子节点 `["dog", ...]`），
     *   也不用在同一个 `_clips` 里混 52 个 clip。
     *
     * 这个组件在 `DogNode.prefab` 的 `dog` 节点上是**空**的（`_clips: []`）——
     * 48 个 clip 一旦挂上去，加载预制体就会连带把 1008 张帧图全读进内存。
     * 现在由 `LoadFrameClip()` 按「颜色 + 动作」单个加载，再 `addClip()` 挂上来。
     */
    private _frameAnim: Animation = null;

    /**
     * 拖尾光条 / 火星 / 星星（DogNode.prefab 上的 TrailStreak / TrailSpark / TrailStar）。
     * 三个都是 _positionType = FREE，所以粒子停在**被发射时的世界位置**，
     * 狗往前走、光条留在原地 => 拖尾。详见 fx_tools/fx_defs.py。
     *
     * 渲染顺序就是 prefab 里 _children 的顺序（后者盖前者）：
     *     TrailStreak -> TrailSpark -> TrailStar -> dog
     * 整组都在狗身后，星星压在最上面 —— 星星是唯一会"往外闪"的，放最后一层才不会
     * 被光带糊掉。
     */
    @property(ParticleSystem2D)
    private _trailStreak: ParticleSystem2D = null;

    @property(ParticleSystem2D)
    private _trailSpark: ParticleSystem2D = null;

    @property(ParticleSystem2D)
    private _trailStar: ParticleSystem2D = null;

    /** 当前占着轨道的一次性动作（born / hover_up / drop），'' 表示轨道空闲 */
    private _oneShot: string = '';

    /**
     * `_oneShot` 的到期时刻（0 = 没有占用）。
     *
     * 占用不能被 FINISHED 事件独家把持 —— 事件一旦丢失（state 没重播、节点失活、
     * 切关重建），`_oneShot` 就永久非空、`_canIdle()` 永久 false，待机随机动作全废。
     * 见 `ONESHOT_GRACE`。`update()` 在过期时强行把占用还回来。
     */
    private _oneShotDeadline: number = 0;

    /**
     * 是否被冰晶冻住。冻住期间**不呼吸**（冰里还在喘气很怪），姿态也锁死在原位。
     *
     * 这个标记只是视觉开关，权威状态在 `GameDataManager.flags`（见 `ShowCrystal`）。
     */
    private _frozen: boolean = false;

    /**
     * 递增令牌。延迟回调（出生错峰）和 tween 回调都靠它判断自己是否已过期 ——
     * 狗被复用到别的颜色/状态时，旧回调必须安静退出，不能回头再抢轨道。
     */
    private _token: number = 0;

    /**
     * 待机随机动作的令牌。`StopAnim()` / 冻结 / 出生 都会 `++` 它，
     * 让已经排上的 `scheduleOnce` 安静退出 —— 否则狗被回收、换关之后
     * 还会突然眨一下眼 / 叫一声。
     */
    private _idleToken: number = 0;

    /**
     * 当前正在播的序列帧动作（'' = 没在播）。
     * 自己记而不是读 `AnimationState.isPlaying` —— 那个 getter 不在公开声明里。
     */
    private _curFrameAction: string = '';

    /**
     * 一次性序列帧动作「最晚该播完」的时刻（0 = 没有在等）。
     *
     * wrapMode = Normal 的 state 播完会自己停并派发 FINISHED，`OnFrameAnimFinished`
     * 就在那里把 idle 接回来。但这套 chain 跑在 60 只狗 + 反复失活/复用的节点上，
     * FINISHED 有可能被吞掉（节点失活、state 被 `stop()`、切关时组件重建）。
     * 吞掉之后 `_curFrameAction` 会一直停在 blink / smile / bark / wave 上，
     * 随机链就再也不会往前走了。`update()` 用这个 deadline 兜底（见 `_reviveIdleIfShotStuck`）。
     */
    private _frameShotDeadline: number = 0;

    /**
     * 待机动作的「袋子」。
     *
     * 直接按 60/10/10/10/10 做独立随机，看上去权重是对的，但每只是**独立**抽签，
     * 一局下来完全可能出现某只狗几千次都没抽到 smile 的情况（用户就是这么发现的）。
     * 改成洗牌轮转：一个袋子装 6 张 idle + blink / smile / bark / wave 各 1 张，
     * 抽空再洗 —— 比例仍然是 60/10/10/10/10，但保证每 10 次里四种动作必定各来一次。
     */
    private _idleBag: string[] = [];

    /**
     * 异步刷脸的**代次**。每次换色 / 重新刷图都 +1。
     *
     * 为什么必须有：`RfreshDogSprite()` 是 `await loadSpriteAsync()` 之后再写
     * `spriteFrame` 的，而槽位 / 池子里的节点是**反复复用**的。上一只狗是黄色、
     * 这一只换成粉色时，黄色的那次异步加载如果晚一步回来，就会把粉色的贴图盖回去 ——
     * 画面上就是「粉狗飞过去，落地变成黄狗」。这类"晚到的旧结果覆盖新状态"只能靠
     * 代次判定挡住，不能靠"加载很快、应该不会撞"。
     */
    private _spriteToken: number = 0;

    /**
     * **回收代次**。`GameMainObj.PutAnimEndDog()` 把这只节点还回池子时 +1。
     *
     * 为什么 `_token` / `_idleToken` / `_spriteToken` 都不够：这三个都只管
     * 「这只狗自己的动作 / 刷图」。而池子里的节点被还回去之后，它身上**还在飞的
     * tween 回调**（`PlayEndHover` / `FlyToNear` / `_FlyToRoom` 的 `onComplete`）
     * 仍然会在稍后触发，末尾那句 `callback()` 又会再调一次 `PutAnimEndDog(this)`。
     * 一旦这中间节点已经被别人借走，`NoUsedDogs` 里就会出现**同一个节点两条记录**，
     * 之后 `pop()` 两次就会把同一个节点同时借给两只狗 —— 屏幕上就是
     * 「悬浮起来的那只狗颜色不对」。所以回收必须有一个自己的代次，
     * 让在途回调在**入口**就安静退出。
     */
    private _recycleGen: number = 0;

    /** 回收代次（只读）。tween 回调在起跑时抓一份，入口处比对。 */
    public get RecycleGen(): number { return this._recycleGen; }

    /** 节点被还回池子 —— 作废所有在途的 tween / await 收尾回调。 */
    public MarkRecycled(): void { this._recycleGen++; }

    /**
     * 在途的异步播放计数（`_playFrame` 还没 await 回来）。
     *
     * >0 时看门狗不许重启 —— 否则「加载 clip 期间」会被误判成"链路断了"，
     * 白白把 token 顶掉、当前动作被作废。
     */
    private _idlePending: number = 0;

    /** `_idlePending` 从 0 变 1 的时刻（秒，见 `_nowSec`），用于卡死判定 */
    private _idlePendingSince: number = 0;

    /**
     * 统一时间源：**秒**。
     *
     * ⚠️ 这里踩过一个致命的坑，务必别再改回去：
     * `director.getTotalTime()` 在 3.8 里是 `game.totalTime` 的别名，单位是**毫秒**
     * （engine/cocos/game/director.ts:648 → game.ts:438「以毫秒为单位」）。
     * 早期代码把它当秒用，于是所有秒级超时全缩成了毫秒级：
     *   · `_keepIdleAlive(8)` 只把 deadline 推后 8 **毫秒** ⇒ 每帧都判定"链断了"；
     *   · 看门狗于是每帧 `_startIdleCycle()` ⇒ `++_idleToken` 每秒几十次；
     *   · `_scheduleIdlePick` 排的 `scheduleOnce(gap≈3.5s)` 回调到点时
     *     `token !== _idleToken` 必然成立 ⇒ **回调被全部丢弃，抽签一次都没真正执行**。
     * 表现就是用户反复报的：idle 一直在循环，blink / smile / bark / wave 永远不出现。
     */
    private _nowSec(): number {
        return game.totalTime * 0.001;
    }

    /**
     * 「最晚到这一刻，必须有人在管这条随机链」的时间戳（秒，见 `_nowSec`）。
     *
     * 这条链有好几个**会断**的出口，靠"每个出口都记得接上"是守不住的：
     *   · `PlayEndHover` / `FlyToNear` 之后原狗被重新显示，但没人重启循环；
     *   · `CreateDog(color, -1)`（接收飞来的狗）时 `PlayBorn` 因 delay<0 直接 return；
     *   · clip 加载失败 / 冻结 / 有一次性动作占轨道时，回调选择"安静退出"。
     * 所以改成**自愈**：每排一次抽签就把这个点往后推，看门狗超时没人接手就重起。
     */
    private _idleNextAt: number = 0;

    onLoad() {
        this._anim = this.getComponent(Animation);
        if (this._anim) {
            this._anim.on(Animation.EventType.FINISHED, this.OnAnimFinished, this);
        } else {
            console.warn('[DogNode] 预制件上没有 cc.Animation 组件，动画不会播放');
        }

        // 序列帧的 Animation 在 `dog` 子节点上。预制体里已经放了一个空的；
        // 万一被谁删了（或老预制体），这里补一个，保证待机动作不会静默失效。
        const dogNode = this.dogIcon != null ? this.dogIcon.node : null;
        if (dogNode != null) {
            this._frameAnim = dogNode.getComponent(Animation);
            if (this._frameAnim == null) this._frameAnim = dogNode.addComponent(Animation);
            if (this._frameAnim != null) {
                this._frameAnim.playOnLoad = false;
                this._frameAnim.on(Animation.EventType.FINISHED, this.OnFrameAnimFinished, this);
            }
        }
    }

    onDestroy() {
        if (this._anim) {
            this._anim.off(Animation.EventType.FINISHED, this.OnAnimFinished, this);
        }
        if (this._frameAnim) {
            this._frameAnim.off(Animation.EventType.FINISHED, this.OnFrameAnimFinished, this);
        }
        this._token++;  // 作废所有在途回调
        this._idleToken++;
        this._stopTween();
    }

    /**
     * 待机随机链的**看门狗** —— 保证「随机动作一直播，播完这轮接下一轮，永不停」。
     *
     * 为什么需要它：这条链有好几个会断的出口（见 `_idleNextAt` 的注释 ——
     * `PlayEndHover` / `FlyToNear` 之后原狗被放回来却没人重启循环、
     * `CreateDog(color, -1)` 接收飞来的狗时 `PlayBorn` 直接 return、
     * clip 加载失败 / 冻结 / 一次性动作占轨道时回调选择安静退出）。
     * 逐个出口补 `PlayBreathe()` 是守不住的 —— 漏一条就有狗从此僵住。
     *
     * 所以这里兜底：狗处于 Idle、没冻住、没有一次性动作占轨道，
     * 却已经过了「最晚接手时间」还没人在管 ⇒ 整条链重起。
     *
     * 两个前提让这个兜底不会误伤：
     *   · 引擎只在节点 active 时调 `update` ⇒ 被隐藏的狗（悬浮期间的原狗、
     *     池子里的 AnimDog 拷贝）天然不会触发；
     *   · `_idlePending > 0`（有 clip 正在异步加载）时不重起，否则会白顶掉 token。
     */
    update(dt: number) {
        const now = this._nowSec();

        // ① 先处理"占用超时" —— 必须在所有 `_canIdle()` 判断之前。
        //    `_oneShot` 一旦因为 FINISHED 丢失而永久非空，`_canIdle()` 就恒 false，
        //    整条待机随机链会静默停摆（表现：只有 idle 在循环，blink / smile /
        //    bark / wave 永远不出现）。这里到点强行还回轨道，并把下一次抽签提前到现在。
        if (this._oneShot !== '' && this._oneShotDeadline > 0 && now > this._oneShotDeadline) {
            this._oneShot = '';
            this._oneShotDeadline = 0;
            this._idleNextAt = 0;
        }

        // 有 clip 正在异步加载时先等等；但**不能无限等** —— 加载卡死（Promise 悬空）
        // 的话计数永远降不回 0，看门狗就被永久封死了。超过硬超时按"卡住"处理。
        if (this._idlePending > 0) {
            if (now < this._idlePendingSince + IDLE_PENDING_TIMEOUT) return;
            // ⚠️ 必须**清零**再继续：只"放行"不清零的话，从这里往下每帧都会走到
            // `_startIdleCycle()`（8s 一次），而且 `_idlePending` 永远不会回 0，
            // 后续每一次带 await 的起播都会被这个陈旧的计数挡住 —— 表现就是
            // "idle 时有时无、狗在原地抽动"。
            this._idlePending = 0;
        }
        // 一次性动作该播完却没收到 FINISHED ⇒ 手动接回 idle，别让随机链停在 blink/smile 上。
        if (this._frameShotDeadline > 0 && now > this._frameShotDeadline) {
            this._frameShotDeadline = 0;
            if (this._curFrameAction !== 'idle' && this._canIdle()) {
                this._startIdleCycle();
                return;
            }
        }
        if (!this._canIdle()) return;
        if (now < this._idleNextAt) return;
        this._startIdleCycle();
    }

    /** 记一次"有异步在途"。从 0→1 时打时间戳，卡死判定靠它。 */
    private _pushIdlePending(): void {
        if (this._idlePending === 0) this._idlePendingSince = this._nowSec();
        this._idlePending++;
    }

    /** 配对的出栈。`>0` 才减 —— 被硬超时强行重起后，旧的悬空 Promise 回来时不能减成负数。 */
    private _popIdlePending(): void {
        if (this._idlePending > 0) this._idlePending--;
    }

    /** 子节点 dog —— 所有 clip 的轨道目标就是它 */
    private get _dogNode(): Node {
        return this.dogIcon ? this.dogIcon.node : null;
    }

    public ResetPosition()
    {
        this.node.position = new Vec3(0,0,0);
    }

    /**
     * 停掉挂在本组件上的 tween。
     *
     * ⚠️ **两个目标都要停，缺一不可** —— 本类的 tween 分两拨，目标**不是同一个节点**：
     *   · `PlayDrop()` → `tween(dog)`，`dog = this._dogNode`（**子**节点 dogIcon）
     *   · `PlayEndHover` / `FlyToNear` / `_FlyToRoom` / `FlyToCarDoor` / `FlyToRoom`
     *     → `tween(this.node)`（**根**节点）
     * 原先只停了子节点 ⇒ 那 5 个飞行 tween **一个都停不掉**。`StopAnim()`（以及
     * `ChairNode.RefreshAllSlot()` 里那句）看着像"把上一关的飞行收掉"，其实只收了姿态那条。
     *
     * 一直没出事，只是因为飞行都很短（`FlyToCarDoor` 的 delay ≤ 0.5s + `dis/2500` ≈ 0.4s），
     * 在换关之前自己就跑完了 —— **靠的是"侥幸足够短"，不是代码成立**。而
     * `FlyToCarDoor` 的 onComplete 里写着 `this.node.active = false`：一旦有飞行跨过关，
     * 新一关刚被 RefreshAllSlot 放回来的狗会被它重新藏起来。
     *
     * 判据见 `level_tools/verify_level_loop.py` 第 10 项：它要求每个 `tween(X)` 的 X
     * 都能在下面找到**同名**的 stopAllByTarget —— 加新 tween 忘了配，那条检查会响。
     */
    public _stopTween() {
        Tween.stopAllByTarget(this.node);
        const dog = this._dogNode;
        if (dog) Tween.stopAllByTarget(dog);
    }

    /**
     * 只播 name，把其余 clip 的状态全部停掉。
     * Animation.play() 不会自动停别的 state，多条 clip 会同时写同一批轨道。
     */
    private _playOnly(name: string) {
        if (!this._anim) return;
        for (const n of ALL_CLIPS) {
            if (n === name) continue;
            const st = this._anim.getState(n);
            if (st) st.stop();
        }
        this._anim.play(name);
    }

    /** 一次性动作播完（或落定）后把轨道标记交还 */
    private _finishOneShot(token: number): boolean {
        if (token !== this._token) return false;
        this._oneShot = '';
        this._oneShotDeadline = 0;
        return true;
    }

    private _cancelOneShot() {
        this._token++;
        this._oneShot = '';
        this._oneShotDeadline = 0;
        this._stopTween();
    }

    /**
     * 标记"轨道被占用 seconds 秒"。到点由 `update()` 自动还回来。
     *
     * `_oneShot` 一律走这里赋值 —— 只写字符串不写 deadline 的话，FINISHED 一丢
     * 就是永久占用（`_canIdle()` 恒 false，待机动作全不播）。
     */
    private _markOneShot(kind: string, seconds: number): void {
        this._oneShot = kind;
        this._oneShotDeadline = this._nowSec() + Math.max(seconds, 0) + ONESHOT_GRACE;
    }

    /** born / hover_up 播完之后的接力 —— 见文件头注释 */
    private OnAnimFinished(type: Animation.EventType, state: AnimationState) {
        if (!state || !state.clip) return;
        switch (state.clip.name) {
            case CLIP_BORN:
                this._finishOneShot(this._token);
                // 出生期间可能已经被点中，那就别再起呼吸去抢悬浮的轨道
                if (this.DogState === DogState.Idle) this.PlayBreathe();
                break;
            case CLIP_HOVER_UP:
                this._finishOneShot(this._token);
                if (this.DogState === DogState.InSelect) this.PlayHover();
                break;
        }
    }

    /**
     * 待机入口（名字沿用 "Breathe"，调用点很多，见 `RefreshDogState` / `PlayDrop` /
     * `OnAnimFinished` / `PlayShuffleSwap` / `_setFrozen`）。
     *
     * 现在**不再播 breathe clip**，改成序列帧的随机小动作：
     *   · 抽到 idle（60%）→ 循环播 idle，隔 2.5~5.5s 再抽；
     *   · 抽到 blink / smile / bark / wave（各 10%）→ 播一遍，播完回 idle 再抽。
     * hop 不参与随机（它是整只跳起来，待机里出现很怪）。
     *
     * 没有序列帧资源时（颜色未定、或资源还没导进来）自动退回老的 breathe clip。
     */
    public PlayBreathe() {
        if (!this._anim) return;
        // 冻住的狗不动。解冻时由 `_setFrozen` 立刻把待机接回来 ——
        // 所以这里直接返回是安全的，不会出现"解冻后整只狗僵着"。
        // 顺手 `_freezePose()` 一次：出生 / 下落这类一次性动作刚播完时也会走到这儿，
        // 那一下要把姿态收回原位，否则冰里的狗会停在动作的最后一帧。
        if (this._frozen) { this._freezePose(); return; }
        this._oneShot = '';
        this._oneShotDeadline = 0;
        this._startIdleCycle();
    }

    /** 起一轮待机随机动作；重复调用等价于重来（旧令牌立刻作废） */
    private _startIdleCycle(): void {
        const token = ++this._idleToken;
        // 起链的这一下就先续命：clip 是现加载的，第一次读盘可能要好几秒，
        // 这期间看门狗不能判成"断了"。
        this._keepIdleAlive(IDLE_ASYNC_ALIVE);
        this._runIdleCycle(token);
    }

    /**
     * 把「最晚什么时候必须有人接手」往后推 `seconds` 秒。
     * 所有会接手 / 会等的地方都要调一次，看门狗靠它判断链路是否还活着。
     */
    private _keepIdleAlive(seconds: number): void {
        this._idleNextAt = this._nowSec() + seconds;
    }

    /** 当前是否允许跑待机随机链（看门狗和各个出口共用这一套判据） */
    private _canIdle(): boolean {
        // 序列帧由 `dog` 子节点上的 `_frameAnim` 播放，两个组件缺一不可
        if (!this._anim || !this._frameAnim) return false;
        if (!this.dogIcon || !this.dogIcon.isValid) return false;
        // ⚠️ 失活时不能算"可以播"：`Animation.onDisable` 只 `_crossFade.pause()`
        //（animation-component.ts:180），此时 `play()` 仍会把 state 挂上但不调度
        //（cross-fade.ts:114 `if (!this.isMotionless) this._scheduleThis()`），
        // 恢复后才 `onResume`。所以失活期间一律当作"没播起来"，让调用方稍后重试。
        if (!this.node.activeInHierarchy) return false;
        if (this.DogState !== DogState.Idle) return false;
        if (this._frozen) return false;
        if (this._oneShot !== '') return false;   // 出生 / 悬浮 / 下落占着轨道
        return true;
    }

    /**
     * 先把 idle 落下来，再排下一次抽签。
     *
     * 这里必须 await —— 序列帧 clip 是**按颜色 + 动作现加载**的，第一次跑要走一次
     * bundle 读盘（idle 一色 36 帧，几 MB）。加载失败（资源没打进包 / 颜色是 None）
     * 就退回老的 breathe clip，**但随机链不能断** —— 照样排下一次，过几秒再试。
     */
    private async _runIdleCycle(token: number): Promise<void> {
        this._pushIdlePending();
        let ok = false;
        try {
            ok = await this._playFrame('idle', false, token);
        } finally {
            this._popIdlePending();
        }
        if (token !== this._idleToken) return;      // 等加载期间被接管了
        if (!ok) {
            this._playOnly(CLIP_BREATHE);
            const st = this._anim != null ? this._anim.getState(CLIP_BREATHE) : null;
            if (st) st.setTime(Math.random() * BREATHE_DURATION);
            // ⚠️ 原来这里直接 return ⇒ 序列帧没加载出来时，整条随机链就**永久**断了，
            // 狗从此一动不动。现在照常排下一次（隔 2.5~5.5s 再试一次加载）。
            this._scheduleIdlePick(token);
            return;
        }
        this._scheduleIdlePick(token);
    }

    /**
     * 隔 2.5~5.5s 抽下一个动作。
     *
     * ⚠️ 回调里**不要**再用 `if (!this._canIdle()) return;` 直接放弃 —— 那一下是
     * **静默丢签**：这一次抽签被吞掉，谁也不知道，只能等看门狗（8s）再重起整条链。
     * 一只狗在一局里被吞几十次，四个 10% 的动作就真的轮不到（用户报的就是这个）。
     * 现在改成"条件没放开就短间隔重试"，直到条件允许，签一定抽得掉。
     */
    private _scheduleIdlePick(token: number): void {
        const gap = IDLE_GAP_MIN + Math.random() * (IDLE_GAP_MAX - IDLE_GAP_MIN);
        this._keepIdleAlive(gap + IDLE_WATCHDOG_GRACE);
        this.scheduleOnce(() => {
            if (token !== this._idleToken) return;   // 被 StopAnim / 冻结 / 出生接管了
            this._idleRetry(token, 0);
        }, gap);
    }

    /**
     * 抽签前的等待：软条件（选中 / 悬浮 / 冻结 / 一次性动作占轨道）没放开就每 0.3s 再看一次。
     *
     * 上限 40 次（≈12s）：超过就放弃这一次，交回看门狗 —— 避免狗被点了悬浮之后
     * 还挂着一串重试定时器。放弃时**不丢整条链**，`_idleNextAt` 会让看门狗接手。
     */
    private _idleRetry(token: number, count: number): void {
        if (token !== this._idleToken) return;
        if (this._canIdle()) { this._pickIdleAction(token); return; }
        if (count >= 40) return;
        // 重试期间也要续命：否则看门狗会以为链断了，把 token 顶掉
        this._keepIdleAlive(IDLE_WATCHDOG_GRACE + 0.5);
        this.scheduleOnce(() => { this._idleRetry(token, count + 1); }, 0.3);
    }

    private async _pickIdleAction(token: number): Promise<void> {
        const action = this._rollIdleAction();
        this._pushIdlePending();
        try {
            if (action === 'idle') {
                // 已经在循环 idle 就别重播 —— play() 会把时间拉回第 0 帧，看起来顿一下
                await this._playFrame('idle', false, token);
                if (token !== this._idleToken) return;
                this._scheduleIdlePick(token);       // 加载失败也继续排，下一轮再试
                return;
            }
            // 一次性动作，播完由 OnFrameAnimFinished 接回 idle 并重排下一次
            const ok = await this._playFrame(action, true, token);
            if (token !== this._idleToken) return;
            if (!ok) this._scheduleIdlePick(token);  // 没播起来（加载失败）就别断链
        } finally {
            this._popIdlePending();
        }
    }

    /**
     * 从「袋子」里取下一个待机动作（洗牌轮转，见 `_idleBag`）——
     * **这是待机链唯一在用的抽签入口**（`_pickIdleAction` 调它）。
     *
     * 比例是 idle 60%、blink / smile / bark / wave 各 10%，但一个袋子抽完
     * 必然把这四种一次性动作都过一遍，不会出现"某只狗一直只眨眼"的情况。
     *
     * 早先这里还有一个 `private static RollIdleAction()`（纯独立随机、按权重单抽），
     * 从来没被任何代码调用 —— 注释写着"按权重抽一个待机动作"，看起来像入口，
     * 排查时极容易被当成"smile / bark / wave 不播"的现场。已删除，避免再误导。
     * 纯随机单抽在 60 只狗上无法保证 10% 的动作真的出现，这也是当初换袋子的原因。
     */
    private _rollIdleAction(): string {
        if (this._idleBag.length === 0) {
            const bag: string[] = [];
            for (let i = 0; i < IDLE_ACTIONS.length; i++) {
                const n = Math.max(1, Math.round(IDLE_ACTION_WEIGHTS[i] / 10));
                for (let k = 0; k < n; k++) bag.push(IDLE_ACTIONS[i]);
            }
            // Fisher-Yates
            for (let i = bag.length - 1; i > 0; i--) {
                const j = Math.floor(Math.random() * (i + 1));
                const t = bag[i]; bag[i] = bag[j]; bag[j] = t;
            }
            this._idleBag = bag;
        }
        return this._idleBag.pop();
    }

    /** clip 名是不是"当前颜色的一次性待机动作"（blink / smile / bark / wave） */
    private _isIdleFrameShot(clipName: string): boolean {
        const key = FRAME_COLOR_KEY[this.DogColor];
        if (key == null || !clipName) return false;
        if (clipName.indexOf(key + '_') !== 0) return false;
        const action = clipName.substring(key.length + 1);
        return action !== 'idle' && FRAME_ACTIONS.indexOf(action) >= 0;
    }

    /**
     * 播一段**序列帧**动画（`dogAtlas/<color>/<action>/` 那套，12fps）。
     *
     * clip 名是 `<color>_<action>`，由 `doganim_src/build_dog_frame_anims.py` 生成，
     * **不挂在预制体上** —— 每个 clip 都引用一整套帧图（idle 36 张、wave 28 张…），
     * 48 个全挂上去就是 1008 张、约 98MB 显存，而且 8 种颜色里一关最多用 4~5 种。
     * 所以按「颜色 + 动作」现加载：加载 clip 时引擎会顺着依赖把这一套帧图一起拉进来，
     * 一个 clip 只带自己那 10~36 张。
     *
     * @param action      六个动作之一：idle / blink / smile / bark / wave / hop
     * @param restartIdle idle 已经在循环时是否重播。待机循环里继续 idle 要传 false，
     *                    否则每次抽到 idle 都会把相位拉回第 0 帧，看起来顿一下。
     * @returns 加载失败 / 颜色未定 / 期间被接管 ⇒ false
     */
    public PlayFrameAction(action: string, restartIdle: boolean = true): Promise<boolean> {
        return this._playFrame(action, restartIdle, this._idleToken);
    }

    /**
     * 失败时留一条（每个 color_action_reason 只打一次）日志。
     *
     * 这条日志是给"smile / bark / wave 到底哪一步没走通"用的：以前所有失败都
     * `return false` 静默退出，表现和"根本没播"完全一样，只能靠猜。
     */
    private _failFrame(key: string, action: string, reason: string): false {
        if (action !== 'idle') {
            const id = key + '_' + action + ':' + reason;
            if (!DogNode._frameFailReported.has(id)) {
                DogNode._frameFailReported.add(id);
                console.warn('[DogNode] 序列帧没播起来: ' + key + '_' + action
                             + ' reason=' + reason + ' (同一原因只报一次)');
            }
        }
        return false;
    }

    private async _playFrame(action: string, restartIdle: boolean, token: number): Promise<boolean> {
        const key = FRAME_COLOR_KEY[this.DogColor];
        if (key == null) return false;

        const anim = this._frameAnim;
        if (anim == null || !anim.isValid) return this._failFrame(key, action, 'no-frame-anim');

        // idle 已经在循环了：直接返回，**不要重播** —— 重播会把播放头拉回第 0 帧，
        // 60 只狗每次抽到 idle 都顿一下。
        if (action === 'idle' && !restartIdle && this._curFrameAction === 'idle'
            && anim.getState(key + '_idle') != null) return true;

        const clip = await DogNode.LoadFrameClip(key, action).catch((e: any) => {
            // 读盘 / bundle 异常不能冒泡到调用方（这里全是 fire-and-forget）
            console.warn('[DogNode] 序列帧加载异常: ' + key + '_' + action, e);
            return null as AnimationClip;
        });
        // await 期间可能：换关了 / 被冻住 / 换了颜色 / 节点销毁 —— 全部安静退出
        if (clip == null) return this._failFrame(key, action, 'clip-load');
        if (token !== this._idleToken) return this._failFrame(key, action, 'token');
        if (FRAME_COLOR_KEY[this.DogColor] !== key) return this._failFrame(key, action, 'color-changed');

        const anim2 = this._frameAnim;
        if (anim2 == null || !anim2.isValid) return this._failFrame(key, action, 'no-frame-anim2');
        // 失活期间 play() 挂得上但不推进（见 `_canIdle` 的说明）。
        // 这里必须返回 false —— 否则调用方会以为"已经在播 idle"，
        // 而 `_curFrameAction` 又让后面每一次 idle 抽签都走早退分支，狗就永久僵住。
        if (!this.node.activeInHierarchy) return this._failFrame(key, action, 'inactive');

        const name = clip.name;
        if (action === 'idle' && !restartIdle && this._curFrameAction === 'idle'
            && anim2.getState(name) != null) return true;

        // ── 关于「smile / bark / wave 从来不播」的真正根因 ──
        //
        // 不在播放器这一层，而在 `_canIdle()` 的 `_oneShot !== ''`：`_oneShot` 原来只靠
        // born / hover_up 的 FINISHED 清，事件一丢（state 没重播、节点失活、池子复用）
        // 它就永久非空 ⇒ 每一次 `_scheduleIdlePick` 的回调都在 `_canIdle()` 上被丢弃 ⇒
        // 除了 `PlayBreathe()` 直接起的 idle 循环，四个一次性动作一次都抽不出去。
        // 修法见 `ONESHOT_GRACE` / `_markOneShot()` / `update()` 的超时回收，
        // 以及 `_idleRetry()`（条件没放开就重试，绝不静默丢签）。
        //
        // 这里仍然**重建 state**，是为了让每次起播都从"干净状态"开始：
        // 引擎的 `play(name)` 走 `crossFade(name, 0)`，duration 为 0 时会 `clear()`
        // 清表再 `state.play()`，复用旧 state 理论上也能重播，但旧 state 的
        // `time / speed / wrapMode` 得逐个复位，漏一处就是静默定格、且很难查。
        // 新建一个 state 这些都不存在，代价只有一次对象分配。
        //
        // ⚠️ 重建之前必须 `anim2.stop()`：它清空 CrossFade 托管表并停掉所有 state。
        // 只 `removeState(name)` 的话，旧 state 可能还留在表里被每帧 update，
        // 新旧两条 state 同时往 `dog.spriteFrame` 上写 —— 画面上就是"狗一直在抖"。
        anim2.stop();
        if (anim2.getState(name) != null) anim2.removeState(name);
        const st = anim2.createState(clip, name);
        if (st == null) return this._failFrame(key, action, 'no-state');
        st.wrapMode = action === 'idle' ? AnimationClip.WrapMode.Loop : AnimationClip.WrapMode.Normal;
        st.speed = 1;

        // 呼吸（写 dog 的 scale）和序列帧不冲突，但同一个节点上同时有两条 clip
        // 在跑很容易让 `_curFrameAction` 的判断失真 —— 起播序列帧就把它停掉。
        const breathe = this._anim != null ? this._anim.getState(CLIP_BREATHE) : null;
        if (breathe != null) breathe.stop();

        anim2.play(name);

        this._curFrameAction = action;
        if (action === 'idle') {
            // 60 只狗同相待机 = 整块面板一起眨眼，随机相位打散
            st.setTime(Math.random() * Math.max(st.duration, 0.01));
            this._frameShotDeadline = 0;
        } else {
            // 一次性动作的"最晚该播完的时间"。播完会派发 FINISHED 由
            // `OnFrameAnimFinished` 接回 idle；万一被吞掉，`update()` 靠这个 deadline 兜底。
            this._frameShotDeadline = this._nowSec() + Math.max(st.duration, 0.1) + 0.35;
        }
        // 播放期间必须续命，否则看门狗会在动作播到一半时把整条链重起一遍。
        this._keepIdleAlive(Math.max(st.duration, 0.1) + IDLE_WATCHDOG_GRACE);
        return true;
    }

    /** 序列帧的一次性动作播完 ⇒ 回 idle，再隔一会儿抽下一次 */
    private OnFrameAnimFinished(type: Animation.EventType, state: AnimationState) {
        if (!state || !state.clip) return;
        if (!this._isIdleFrameShot(state.clip.name)) return;
        if (!this._canIdle()) return;
        const token = this._idleToken;
        this._pushIdlePending();
        this._playFrame('idle', false, token)
            .then(() => {
                if (token !== this._idleToken) return;
                // 加载失败也照排下一次 —— 随机链不能断（失败时 `_playFrame` 里
                // 没有把 idle 播起来，看门狗会在超时后整体重起）。
                this._scheduleIdlePick(token);
            })
            .catch(() => { /* 异常不该冒泡到引擎的事件分发里 */ })
            .then(() => { this._popIdlePending(); });
    }

    /**
     * 已加载的序列帧 clip（key = `<color>_<action>`）。
     *
     * 全局共享：8 色 × 6 动作最多 48 个 clip，一关真正会用到的是「本关出现的颜色 ×
     * 被随机抽到的动作」，通常 5~15 个。60 个 DogNode 共用同一份，不会每只狗各加载一次。
     */
    private static _frameClips: Map<string, AnimationClip> = new Map<string, AnimationClip>();
    /** 正在加载的（同 key 并发只发一次请求） */
    private static _frameLoading: Map<string, Promise<AnimationClip>> = new Map<string, Promise<AnimationClip>>();
    /** 已经报过"序列帧没播起来"的 key+原因，同一个只报一次，避免刷屏 */
    private static _frameFailReported: Set<string> = new Set<string>();

    public static async LoadFrameClip(colorKey: string, action: string): Promise<AnimationClip> {
        const key = colorKey + '_' + action;
        const hit = DogNode._frameClips.get(key);
        if (hit != null && hit.isValid) return hit;

        const pending = DogNode._frameLoading.get(key);
        if (pending != null) return pending;

        if (ResourceManager.instance == null) return null;
        const path = FRAME_CLIP_DIR + '/' + colorKey + '/' + action;
        const raw = ResourceManager.instance.loadAsync<AnimationClip>(AnimationClip, path);
        // ⚠️ 必须包超时：去重表 `_frameLoading` 会把这个 Promise 缓存住，
        // 它一旦悬空（bundle 读盘挂死），之后每一次重起都只是在 await 同一个死 Promise，
        // 看门狗怎么重起都推不动 —— 狗会永久僵在某一帧上。
        const task = DogNode._withLoadTimeout(raw, key, path);
        DogNode._frameLoading.set(key, task);
        try {
            const clip = await task;
            if (clip == null) {
                console.warn('[DogNode] 序列帧 clip 加载失败: ' + path);
                return null;
            }
            DogNode._frameClips.set(key, clip);
            return clip;
        } finally {
            DogNode._frameLoading.delete(key);
        }
    }

    /**
     * 给一次 `loadAsync` 套上超时。超时 / 抛错都**resolve 成 null**（不当成 reject），
     * 让调用方走"加载失败"的既有分支，而不是让整条 Promise 链悬着。
     *
     * 超时时必须**主动把 key 从 `_frameLoading` 摘掉** —— 否则下一轮抽签会再次
     * 命中去重表、拿回同一个死 Promise，永远发不出新请求。
     */
    private static _withLoadTimeout(
        raw: Promise<AnimationClip>, key: string, path: string): Promise<AnimationClip> {
        return new Promise<AnimationClip>((resolve) => {
            let settled = false;
            const done = (v: AnimationClip) => {
                if (settled) return;
                settled = true;
                resolve(v);
            };
            const timer: any = setTimeout(() => {
                if (settled) return;
                console.warn('[DogNode] 序列帧 clip 加载超时（' + FRAME_LOAD_TIMEOUT + 's）: ' + path);
                DogNode._frameLoading.delete(key);
                done(null);
            }, FRAME_LOAD_TIMEOUT * 1000);

            raw.then((clip: AnimationClip) => {
                clearTimeout(timer);
                if (settled) {
                    // 超时之后才回来：clip 已经读进内存了，登记进缓存，
                    // `ReleaseFrameClips()` 才收得掉它（否则漏一份引用）。
                    if (clip != null) DogNode._frameClips.set(key, clip);
                    return;
                }
                done(clip);
            }).catch((e: any) => {
                clearTimeout(timer);
                console.warn('[DogNode] 序列帧 clip 加载异常: ' + path, e);
                DogNode._frameLoading.delete(key);
                done(null);
            });
        });
    }

    /**
     * 释放所有已加载的序列帧 clip。
     * ⚠️ 只能在**没有任何狗在播序列帧**的时候调（回主界面 / 切场景），
     * 否则正在播的那只狗会引用到已经 decRef 掉的 clip。
     */
    public static ReleaseFrameClips(): void {
        if (ResourceManager.instance != null) {
            DogNode._frameClips.forEach((clip: AnimationClip) => {
                if (clip != null) ResourceManager.instance.releaseAsset(clip);
            });
        }
        DogNode._frameClips.clear();
    }

    /**
     * 把狗定格在 idle 第 0 帧（中性表情）。
     * 停序列帧之前必须调 —— 否则停在 blink 的闭眼帧 / bark 的张嘴帧上，
     * 接下来飞行或进冰晶的整段时间都是那副怪表情。
     *
     * ⚠️ **不能指望 clip 自己把第 0 帧画出来**：引擎里
     *   · `AnimationState.play()`（animation-state.ts:515 onPlay）只 `setTime` + 注册；
     *   · `setTime()`（:472）只改时间，**不采样**；
     *   · `stop()`（:523 onStop）只注销，**不采样**；
     *   · 真正写 `spriteFrame` 的只有 `update()`（:482 → `_process` → `sample`）。
     * 所以「play + setTime(0) + stop」在引擎里**一个像素都不会写** ——
     * 池子里的拷贝借出来时，屏幕上留着的还是**上一只狗**的最后一帧。
     * 这就是"悬浮起来的狗没按颜色刷新"的根因。
     *
     * 所以这里先**无条件同步**贴一张本色的静态狗脸兜住（缓存没有就交给
     * `RfreshDogSprite()` 的异步那一条），clip 只负责"下次从第 0 帧起播"。
     */
    /**
     * 把狗定格在中性表情 —— **只做"同步贴一张本色静态狗脸"这一件事**。
     *
     * ⚠️ 这里**故意不再有** `play(name) + setTime(0) + stop()`。那一串在引擎里
     * 一个像素都不会写（`setTime`/`play`/`stop` 都不采样，只有 `update()` 采样，
     * 见 animation-state.ts:472 / :515 / :523），却会**把状态注册进全局动画管理器**：
     *
     *   · `Animation.play()` → `CrossFade.crossFade(state, 0)` → `state.play()`
     *     → `onPlay()` → `_onReplayOrResume()` → `AnimationManager.addAnimation()`；
     *   · 而 `AnimationManager.update()`（animation-manager.ts:92-99）**只判
     *     `isMotionless`，完全不判节点是否 active** ⇒ 失活节点上的 state 照样每帧采样、
     *     照样每帧写 `spriteFrame`；
     *   · 更糟的是 `CrossFade` 自己的 `play()`：若此刻它是 `_isPlaying && _isPaused`
     *     （节点刚被 `onDisable` 暂停过），会走 `onResume()` 把 `_managedStates`
     *     里的旧 state 全部 `resume()` → 重新 `addAnimation`。
     *
     * 而 `StopAnim()` 恰恰是在**节点已经失活之后**被调用的（`PlayEndHover` /
     * `FlyToNear` / `_FlyToRoom` 都是先 `node.active = false` 再 `callback()`
     * → `PutAnimEndDog()` → `StopAnim()`），所以这一串每次回收都会踩一遍。
     *
     * 真正让画面换色的只有下面这一句同步贴图；clip 只负责"下次从第 0 帧起播"。
     */
    private _snapIdleFrame(): void {
        this._forceColorNow();
    }

    /**
     * 停掉这只狗身上**所有**序列帧动作（并定格在中性帧）。
     *
     * ⚠️ 必须先 `anim.stop()`（而不是只逐个 `state.stop()`）：
     * `Animation.stop()` → `CrossFade.stop()` → `onStop()` → `clear()`，会把
     * `_managedStates` / `_fadings` **清空**并把 CrossFade 的 `_isPlaying` 置 false。
     * 只逐个停 state 的话，CrossFade 仍然记着那些 state、仍然 `_isPlaying = true`，
     * 下一次 `onEnable()` → `_crossFade.resume()` 就可能把上一只狗的 clip 重新挂回
     * 全局管理器 —— 池子里的节点借出去时，屏幕上就是上一只狗的颜色。
     */
    private _stopFrameActions(): void {
        // ⚠️ 状态先清，且**不要**挂在 `_frameAnim == null` 的早退上：
        // 组件被删 / 老预制体没挂时，`_curFrameAction` 和 deadline 也得归零，
        // 否则看门狗会一直认为"有个动作占着轨道"，随机链再也起不来。
        this._curFrameAction = '';
        this._frameShotDeadline = 0;
        this._snapIdleFrame();

        const anim = this._frameAnim;
        if (anim == null || !anim.isValid) return;
        // ① 整体停：清空 CrossFade 的托管表，杜绝 onEnable 复活旧 state。
        anim.stop();
        // ② 兜底：CrossFade 没托管到的 state（理论上没有）也逐个停掉。
        const clips = anim.clips;
        for (let i = 0; i < clips.length; i++) {
            const c = clips[i];
            if (c == null) continue;
            const st = anim.getState(c.name);
            if (st != null) st.stop();
        }
        anim.clips = [];
    }

    /** delay: 秒，用于让一列狗自下而上依次弹出 */
    public PlayBorn(delay: number = 0) {        if (delay < 0)
            return;
        if (!this._anim) return;
        this._cancelOneShot();
        // 出生期间不要抽待机动作；序列帧也要停在中性帧上，免得长出来第一眼就是闭眼。
        // 顺序在隐藏之前 —— 节点 inactive 时 Animation.play 不生效，定格会落空。
        this._idleToken++;
        this._stopFrameActions();
        this.dogIcon.node.active = false;
        // delay 期间也算占用（错峰出生的狗还没开始播，不能让待机链抽签）
        this._markOneShot(SHOT_BORN, delay + 0.6);
        const token = this._token;
        if (delay > 0) {
            this.scheduleOnce(() => {
                // 错峰期间狗可能已经被重新赋值/换色，过期的回调直接丢掉
                if (token !== this._token || !this._anim || !this._anim.isValid) return;
                this.dogIcon.node.active = true;
                this._playOnly(CLIP_BORN);
            }, delay);
        } else {
            this.dogIcon.node.active = true;
            this._playOnly(CLIP_BORN);
        }
    }

    /**
     * 选中：从静止位起浮，播完自动接 hover（见 OnAnimFinished）。
     *
     * @param frameAction 起浮期间播哪个序列帧动作，默认 'idle'（中性脸）。
     *
     * ⚠️ `frameAction` 必须走**这一个**入口，不能在外面先 `PlayFrameAction('smile')`
     * 再调 `PlayHoverUp()` —— 那两句连着写是**必然失效**的：
     *   · `PlayFrameAction` 是 async，起跑时抓的是**当时**的 `_idleToken`；
     *   · `PlayHoverUp()` 紧接着同步 `_idleToken++` + `_stopFrameActions()`，
     *     于是 smile 那次 await 回来时 `token !== this._idleToken` 直接 return false，
     *     动作一个像素都不会写；再往后 `PlayFrameAction('idle')` 还把轨道占了。
     *   表现就是"让它笑一下再飞"，实际整段飞出去都是中性脸。
     */
    public PlayHoverUp(frameAction: string = 'idle') {
        if (!this._anim) return;
        this._cancelOneShot();
        this._idleToken++;                       // 起浮期间不抽待机动作
        this.DogState = DogState.InSelect;
        this._markOneShot(SHOT_HOVER_UP, 0.25);
        // ⚠️ 抬起来的这只**多半是从池子里借出来的拷贝**，屏幕上还留着上一只狗的最后一帧。
        //    这里必须先把上一只狗的序列帧全部收掉，再**同步**贴一张本色的静态狗脸 ——
        //    绝不能"等本色 clip 读盘回来再说"（首次读盘要几秒，那几秒就是错的颜色）。
        //    `CreateDog` 里那一次不保险：狗脸没进同步缓存时它走异步，而异步回来时
        //    DogState 已经被这一句改成 InSelect 了。
        this._stopFrameActions();
        this._forceColorNow();
        // 把表情收到指定动作（默认中性 idle：正停在 blink 的闭眼帧时，整段悬浮都会闭着眼）。
        // ⚠️ 必须放在 `_idleToken++` / `_stopFrameActions()` **之后** ——
        // `PlayFrameAction` 抓的是**此刻**的 `_idleToken`，写反了就又变成"必然失效"。
        void this.PlayFrameAction(frameAction, true);
        this._playOnly(CLIP_HOVER_UP);
    }

    /**
     * 消除后「停一下再飞」：**不抬升**，只把表情切成 smile 并把姿态归零。
     *
     * 为什么不能复用 `PlayHoverUp('smile')`：`hover_up` 会把 `dog` 子节点抬到
     * `position.y = 42`（hover_up.anim 的 position 轨道末帧就是 42），而
     * `FlyToCarDoor` 的落点是按「姿态为零」算的（门世界坐标 - (240, 220)）
     * ⇒ 整段飞行、以及落点都**高 42px**，这就是"飞进房子的位置不对"。
     *
     * 这里只切表情，不播根节点那套 clip：狗停在槽位原位上笑 0.3s，再原地起飞。
     */
    public PlayFlyOutSmile(): void {
        // 先收根节点那套 clip（born / hover_up / hover）和拖尾 —— 留着 hover 循环的话
        // 它每帧都在写 `dog` 的 position，会立刻把下面 `ResetPose()` 抵消掉。
        // ⚠️ `StopRootAnim()` **不碰**序列帧，所以表情还在我们手里。
        this.StopRootAnim();
        this._idleToken++;
        this._stopFrameActions();
        this._forceColorNow();
        // 先归位再笑 —— 上一只狗可能停在悬浮 / 锤子砸击的旋转姿态上
        this.ResetPose();
        void this.PlayFrameAction('smile', true);
    }

    /**
     * 不管有没有 clip 在播，**同步**把本色的静态狗脸贴上（缓存没有就什么都不做，
     * 交给 `RfreshDogSprite()` 的异步那一条）。
     *
     * 只在"这一帧就必须换色、一帧都不能等"的地方用（借池子里的拷贝出来悬浮）。
     * 正常待机路径不要用 —— clip 正在播时硬贴一张定格图会闪一下。
     */
    private _forceColorNow(): void {
        if (this.dogIcon == null) return;
        const cached = this._syncDogface(this.DogColor);
        if (cached != null) {
            this.dogIcon.spriteFrame = cached;
            return;
        }
        // ⚠️ 静默失败是这里最贵的地方：借池子里的拷贝出来悬浮时，如果这一句拿不到
        // 贴图，屏幕上就还是上一只狗的颜色，而异步那条要等读盘回来才纠正。
        // 留一条日志，好在真机上区分"缓存没命中"和"clip 没停干净"这两类问题。
        console.warn('[DogNode] 同步换色失败（静态狗脸不在缓存里），画面会短暂保持上一色: color='
                     + this.DogColor + ' icon=' + DogNode.DogfaceIcon(this.DogColor));
    }

    /**
     * 借用诊断：从池子里借出拷贝时打一条快照。
     *
     * 目的只有一个 —— 把"屏幕上到底是哪张图"变成**可以贴进聊天窗口的证据**。
     * 之前几轮都在靠静态分析猜（"应该是同步换色了"），而真机上仍然复现；
     * 与其继续猜，不如让日志直接回答三件事：
     *   ① `dogIcon.spriteFrame` 此刻是哪张图（`sf.name`）；
     *   ② 这只节点上**还有哪些序列帧 state 活着**（`isPlaying` / `isPaused`）——
     *      引擎的 `AnimationManager` 不判节点是否 active，失活节点上的 state 照样采样，
     *      所以"还活着的 state 属于哪个颜色"是判断串色最直接的证据；
     *   ③ 静态脸缓存有没有命中（`_syncDogface` 拿不拿得到）。
     *
     * 借用是低频操作（一次点击最多 6 只），所以这里**无条件**打一行，不做静默。
     */
    public DebugBorrowSnapshot(where: string): void
    {
        const sf: any = this.dogIcon != null ? this.dogIcon.spriteFrame : null;
        const live: string[] = [];
        const anim = this._frameAnim;
        if (anim != null)
        {
            const clips = anim.clips;
            for (let i = 0; i < clips.length; i++)
            {
                const c = clips[i];
                if (c == null) continue;
                const st: any = anim.getState(c.name);
                if (st == null) continue;
                const playing: boolean = st.isPlaying === true;
                const paused: boolean = st.isPaused === true;
                if (playing || paused)
                    live.push(c.name + (playing ? '[playing]' : '') + (paused ? '[paused]' : ''));
            }
        }
        console.log('[DogNode][借用诊断] ' + where
            + ' node=' + this.node.name
            + ' color=' + this.DogColor + '(' + DogNode.DogfaceIcon(this.DogColor) + ')'
            + ' sprite=' + (sf == null ? '<null>' : String(sf.name != null ? sf.name : sf))
            + ' syncFace=' + (this._syncDogface(this.DogColor) != null ? 'hit' : 'MISS')
            + ' active=' + this.node.activeInHierarchy
            + ' dogChildActive=' + (this.dogIcon != null && this.dogIcon.node != null
                                    ? this.dogIcon.node.activeInHierarchy : false)
            + ' curAction=' + (this._curFrameAction === '' ? '-' : this._curFrameAction)
            + ' liveStates=' + (live.length > 0 ? live.join(',') : 'none'));
    }

    /**
     * 悬浮待机循环：整体上下浮动（纯竖直平移，不旋转不缩放）。
     * 抬升高度是烘焙在 clip 的 y 轨道里的，退出悬浮要显式 ResetPose() 归位。
     */
    public PlayHover() {
        if (!this._anim) return;
        this._oneShot = '';
        this._oneShotDeadline = 0;
        this._playOnly(CLIP_HOVER);
        // 浮着的时候表情继续随机（idle / 眨眼 / 叫），只有位置归 hover clip 管
        this._startIdleCycle();
    }

    // ------------------------------------------------------------------
    // 拖尾粒子（飞行期间播放）
    // ------------------------------------------------------------------

    /**
     * 开拖尾。dirX / dirY 是这次飞行的**运动方向**（不用归一化）。
     *
     * 方向为什么要传进来：粒子参数 angle 决定了发射角，而 rotationIsDir 会把
     * 光条的长轴对齐到发射方向（引擎里 particle.rotation = -toDegree(atan2(dir.y, dir.x))）。
     * prefab 里的 angle 只是个占位值 —— 同一个 prefab 要往上下左右各个方向飞，
     * 静态参数没法覆盖所有方向，只能在起飞这一刻按实际方向写进去。
     *
     * 注意 FREE 模式下 sourcePos 只在节点局部系里平移、不做旋转，
     * 而本节点（DogNode 根节点）没有旋转，所以局部系 == 世界系，直接按世界方向算即可。
     */
    public PlayTrail(dirX: number, dirY: number) {
        this.aimTrail(dirX, dirY);
        for (const fx of [this._trailStreak, this._trailSpark, this._trailStar]) {
            if (fx?.isValid) fx.resetSystem();
        }
    }

    // 转向时不重置已经发出的粒子。
    private aimTrail(dirX: number, dirY: number) {
        const len = Math.hypot(dirX, dirY) || 1;
        const back = -TRAIL_BACK_OFFSET / len;
        if (this._trailStreak?.isValid) {
            this._trailStreak.angle = Math.atan2(dirY, dirX) * 180 / Math.PI;
            this._trailStreak.sourcePos.set(dirX * back, dirY * back);
        }
        if (this._trailStar?.isValid) this._trailStar.sourcePos.set(dirX * back, dirY * back);
    }

    /**
     * 停拖尾。
     *
     * 注意：引擎的 stopSystem() **并不会**让已发出的粒子淡完，尽管它的文档注释是
     * 那么写的（particle-system-2d.ts:887 "发射出去的粒子将继续运行，直至粒子生命结束"）。
     * 实现是 stopSystem() 把 `_stopped` 置 true（:893），而 `_canRender()` 要求
     * `!this._stopped`（:1228）⇒ 渲染当场被掐断，还活着的粒子直接消失。
     * 所以飞行结束时尾巴是**硬切**的，不是淡出的。
     *
     * 想要尾巴自然消散，得改成把 emissionRate 归零、等粒子自己死光再收尾
     * （注意那样 `elapsed` 不再累加，引擎不会自动 stop，要自己补一次 stopSystem）。
     * 详见 fx_tools/fx_defs.py 顶部的不变量说明。
     *
     * 这里仍用 stopSystem 的原因：拖尾是在 StopAnim() 里收的，而 StopAnim 也覆盖
     * 回收/复位路径 —— 那些场景下"立刻消失"正是想要的。
     */
    public StopTrail() {
        if (this._trailStreak && this._trailStreak.isValid) this._trailStreak.stopSystem();
        if (this._trailSpark && this._trailSpark.isValid) this._trailSpark.stopSystem();
        if (this._trailStar && this._trailStar.isValid) this._trailStar.stopSystem();
    }

    //结束悬浮 回到椅子上
    public PlayEndHover(callback: () => void)
    {
        // `this` 是**悬浮的拷贝**，`this.AnimDog` 才是它代表的那只原狗（椅子上 / 狗窝里）。
        // 原狗在起浮时被 `node.active = false` 藏了起来，这里要把它放回去。
        // ⚠️ 先把引用抓到局部变量：`RoomNode.dogNode` 在预制体里**没有绑定**（是 null），
        //    原来直接 `this.AnimDog.node` 会在狗窝这条路径上空指针。
        const originDog: DogNode = this.AnimDog;
        // 取消选择时冻结当前抬升，避免回落过程中悬浮动画把狗推回上一排。
        this.StopRootAnim();
        let newpos: Vec3 = this.node.position.clone();
        if (originDog != null && originDog.node != null)
        {
            let out:Vec3 = GameDataManager.instance.LocalToWorld(originDog.node.parent, originDog.node.position);
            newpos = GameDataManager.instance.WorldToLocal(this.node.parent, out);
        }
        newpos.y -= this.dogIcon.node.position.y * this.node.scale.y;
        this.DogState = DogState.Idle;
        // ⚠️ 这 0.1s 里**必须**把这条拷贝上的待机随机链掐掉。
        // 上面把 `DogState` 置回了 Idle，而 `PlayHover()` 早就把 `_oneShot` 清成了 ''，
        // `_canIdle()` 于是返回 true ⇒ 看门狗 `update()` 会在回落途中给它起一轮新的
        // 随机动作，`_playFrame` 的 clip 读盘也就跟着发出去了。节点马上就回池子，
        // 这条链除了"给池子添一条在途的 clip 加载"之外没有任何意义，
        // 而在途加载回来时节点可能已经被别人借走、换了颜色。
        this._idleToken++;
        this._stopFrameActions();
        // ⚠️ 起跑时抓一份回收代次：这 0.1s 里节点可能已经被别的路径还回池子
        // （关卡复位 / 另一条重入路径），那样这个 onComplete 就**不该**再跑 ——
        // 它末尾的 `callback()` 会把已经借给别人的节点再还一次。
        const recycleGen: number = this._recycleGen;
        const originalY = originDog?.node.worldPosition.y;
        tween(this.node)
        .to(0.1, { position: newpos }, {
            onUpdate: () => {
                if (!originDog || recycleGen !== this._recycleGen) return;
                // 回落时完整叠加椅子的位移，不改变原来的下降曲线。
                const delta = originDog.node.worldPosition.y - originalY;
                if (delta) {
                    const pos = this.node.position;
                    this.node.setPosition(pos.x, pos.y + delta / this.node.parent.worldScale.y, pos.z);
                }
            },
            onComplete: (target?: object) => {
                if (recycleGen !== this._recycleGen) return;
                if (originDog != null && originDog.node != null)
                {
                    originDog.node.active = true;
                    // ⚠️ 必须显式把待机随机动作接回去 —— 原狗被隐藏期间它身上的
                    // `scheduleOnce` 是暂停的，而且"谁把它放回来"这件事本来就没写。
                    // 不接这一步，狗回到椅子上就只剩 idle 循环、再也不眨眼 / 叫 / 摇爪。
                    originDog.PlayBreathe();
                }
                this.AnimDog = null;
                // ⚠️ **顺序不能反**：先 `callback()`（→ `PutAnimEndDog` → `StopAnim()`），
                // 再把自己隐藏。`StopAnim()` 里要停序列帧 state，而 `AnimationManager`
                // 根本不判节点是否 active（animation-manager.ts:92-99）—— 在失活节点上
                // 停/播 state 会留下一堆"失活却仍在全局管理器里采样"的状态，
                // 下次从池子里借出来时它们会把上一只狗的颜色写回 spriteFrame。
                // `PutAnimEndDog` 自己会在 `StopAnim()` 之后把节点隐藏，所以下面那句是幂等的。
                callback();
                this.node.active = false;
            }
        }).start();
    }

    //飞到选中的椅子
    public FlyToNear(targetDog:DogNode, callback: () => void, delay = 0, inward = 0, index = 0, count = 1)
    {
        this.StopAnim();
        let out:Vec3 = GameDataManager.instance.LocalToWorld(targetDog.node.parent, targetDog.node.position);
        let newpos:Vec3 = GameDataManager.instance.WorldToLocal(this.node.parent, out);
        // newpos.x = newpos.x - 30;
        newpos.y = newpos.y - 35;
        // 先算好方向再开 tween —— 在 .call() 里读 this.node.position 也行，
        // 但那样要依赖"call 一定在第一帧 to 之前执行"这个实现细节，不如现在就取。
        const dirX = newpos.x - this.node.position.x;
        const dirY = newpos.y - this.node.position.y;
        const start = this.node.position.clone();
        const distance = Math.hypot(dirX, dirY);
        const time = Math.min(0.42, 0.21 + distance / 3400) * (inward ? 1.265 : 1);
        // 同列只做横向拱起，纵向保持单调；跨列和狗窝来路沿用原弧线。
        const height = Math.min(112, 36 + distance * 0.14);
        const lift = inward ? 0 : height;
        const side = inward
            ? inward * Math.min(116, 44 + Math.abs(dirY) * 0.144)
            : Math.abs(dirX) < Math.abs(dirY) ? Math.sign(dirY) * height * 0.65 : 0;
        const targetLocal = new Vec3();
        const recycleGen = this._recycleGen;
        tween(this.node).delay(delay)
        .call(() => {
            if (index === 0 && recycleGen === this._recycleGen) DogMoveAudio.launch();
            this.PlayTrail(dirX + 4 * side, dirY + 4 * lift);
        })
        .to(time, { position: newpos }, {
            onUpdate: (_, ratio) => {
                if (recycleGen !== this._recycleGen) return;
                const t = (1 - Math.cos(Math.PI * ratio)) / 2;
                const arc = 4 * t * (1 - t);
                // 目标可能在延迟起飞或飞行中上移，按最新落点计算弧线。
                GameDataManager.instance.WorldToLocal(this.node.parent, targetDog.node.worldPosition, targetLocal);
                const dx = targetLocal.x - start.x;
                const dy = targetLocal.y - 35 - start.y;
                this.node.setPosition(start.x + dx * t + side * arc,
                    start.y + dy * t + lift * arc, start.z + (targetLocal.z - start.z) * t);
                this.aimTrail(dx + (4 - 8 * t) * side, dy + (4 - 8 * t) * lift);
            },
            onComplete: async (target?: object) => {
                // 飞行途中被回收 ⇒ 整个收尾都不做（`callback()` 里那句
                // `PutAnimEndDog(this)` 会把已经在用的节点再还一次）。
                if (recycleGen !== this._recycleGen) return;
                this.AnimDog = null;
                DogMoveAudio.wood(index, count);
                await targetDog.CreateDog(this.DogColor , -1);
                if (recycleGen !== this._recycleGen) return;
                // ⚠️ `CreateDog` 内部没有 await，这个 await 只跨一个微任务，
                // 期间被回收的概率极低；真撞上也要**照常收尾** ——
                // `callback()` 里还要解 `isCanClick` 的锁，`PutAnimEndDog`
                // 现在是幂等的，重复归还会被挡住。
                targetDog.node.active = true;
                // ⚠️ 同 `PlayEndHover`：先 `callback()`（→ `PutAnimEndDog` → `StopAnim()`）
                // 再隐藏自己，别在失活节点上停 / 播序列帧 state。
                callback();
                this.node.active = false;
            }
        }).start();
    }

     //飞到选中的椅子
    public _FlyToRoom(roomNode:RoomNode, callback: () => void)
    {
        this.StopAnim();
        let out:Vec3 = GameDataManager.instance.LocalToWorld(roomNode.dogIcon.node.parent, roomNode.dogIcon.node.position);
        let newpos:Vec3 = GameDataManager.instance.WorldToLocal(this.node.parent, out);
        // newpos.x = newpos.x - 30;
        newpos.y = newpos.y - 35;
         let dis = Vec3.distance(out, newpos);
        let time = dis / 4000;
        // 先算好方向再开 tween —— 在 .call() 里读 this.node.position 也行，
        // 但那样要依赖"call 一定在第一帧 to 之前执行"这个实现细节，不如现在就取。
        const dirX = newpos.x - this.node.position.x;
        const dirY = newpos.y - this.node.position.y;
        const recycleGen: number = this._recycleGen;
        tween(this.node)
        .call(() => {
            if (recycleGen === this._recycleGen) DogMoveAudio.launch();
            this.PlayTrail(dirX, dirY);
        })
        .to(time, { position: newpos }, {
            easing: 'sineInOut',
            onComplete: (target?: object) => {
                if (recycleGen !== this._recycleGen) return;
                DogMoveAudio.nest();
                this.AnimDog = null;
                roomNode.CreateWithColor(this.DogColor);
                roomNode.dogIcon.node.active = true;
                // ⚠️ 同 `PlayEndHover`：先 `callback()`（→ `PutAnimEndDog` → `StopAnim()`）
                // 再隐藏自己，别在失活节点上停 / 播序列帧 state。
                callback();
                this.node.active = false;
            }
        }).start();
    }


    //飞到指定的卡车门
    // 返回值：这只狗**从被调用的那一刻算起**，还要多少秒才落地（delay + 飞行时间）。
    // 调用方（GameMainObj.FlyToCar）拿它算"什么时候才能把整根椅子关掉" —— 原先
    // 那里写死 1s，比最后一只狗真正落地的时间短，狗会在半空中被父节点一起关掉。
    /**
     * @param keepFrameAction 飞行期间是否**保留**脸上的序列帧表情（消除时统一 smile）。
     *                        false = 老行为（`StopAnim()`，表情定格回中性脸）。
     *
     * ⚠️ `keepFrameAction = true` 时**必须在节点失活前**把序列帧 state 停干净：
     *    引擎的 `AnimationManager` 不判节点是否 active（animation-manager.ts:92-99），
     *    失活节点上的 state 照样在全局管理器里采样 —— 槽位被下一关复用成别的颜色时，
     *    那条残留的 state 会把上一只狗的帧写回 spriteFrame（就是"粉色飞过去变黄色"那类串色）。
     */
    public FlyToCarDoor(delay: number, targetDoor:DoorNode, keepFrameAction: boolean = false, landed?: () => void) : number
    {
        if (keepFrameAction) this.StopRootAnim();
        else this.StopAnim();
        // ⚠️ 起飞前**必须**把 `dog` 子节点的姿态归零：
        //    下面的落点是「门的世界坐标 - (240, 220)」，这个偏移是按**姿态为零**量出来的。
        //    而 hover_up 的 position 轨道会把 `dog` 抬到 y=42（悬浮过的狗都带着这个抬升），
        //    不归零的话整段飞行 + 落点都高 42px —— 玩家看到的就是"飞进房子的位置不对"。
        this.ResetPose();
        let out:Vec3 = GameDataManager.instance.LocalToWorld(targetDoor.node.parent, targetDoor.node.position);
        let newpos:Vec3 = GameDataManager.instance.WorldToLocal(this.node.parent, out);
        // newpos.x = 240;
        // newpos.y = 220;
        let dis = Vec3.distance(out, newpos);
        let time = dis / 4000;
        const dirX = newpos.x - this.node.position.x;
        const dirY = newpos.y - this.node.position.y;
        tween(this.node).delay(delay)
        // 拖尾要等 delay 走完再开。FlyToCar 里这批狗是错开 0.1s 起飞的，
        // 若在函数入口就开，还没轮到起飞的狗会在原地先堆出一坨粒子。
        .call(() => {
            this.PlayTrail(dirX, dirY);
        })
        .to(time, { position: newpos }, {
            easing: 'sineInOut',
            onComplete: (target?: object) => {
                // 落地即隐藏 —— 隐藏**之前**把表情收干净（见 keepFrameAction 的说明）。
                if (keepFrameAction) { this._idleToken++; this._stopFrameActions(); }
                this.node.active = false;
                this.AnimDog = null;
                targetDoor.PlayHitEff();
                landed?.();
            }
        },).start();
        return delay + time;
    }

     //飞到指定的狗窝
    public FlyToRoom(targetRoom:RoomNode)
    {
        this.StopAnim();
        let out:Vec3 = GameDataManager.instance.LocalToWorld(targetRoom.node.parent, targetRoom.node.position);
        let newpos:Vec3 = GameDataManager.instance.WorldToLocal(this.node.parent, out);
         let dis = Vec3.distance(out, newpos);
        let time = dis / 4000;
        const dirX = newpos.x - this.node.position.x;
        const dirY = newpos.y - this.node.position.y;
        tween(this.node)
        .call(() => {
            DogMoveAudio.launch();
            this.PlayTrail(dirX, dirY);
        })
        .to(time, { position: newpos }, {
            easing: 'sineInOut',
            onComplete: (target?: object) => {
                DogMoveAudio.nest();
                this.node.active = false;
                this.AnimDog = null;
                targetRoom.PlayReciveAnim();
            }
        }).start();
    }

    /**
     * 从悬浮姿态落回槽位，落定后自动接呼吸。
     * 没有单独的下落 clip —— hover 的抬升是烘焙在 y 轨道里的，
     * 停掉 clip 只会让姿态僵在原地，所以这段用 tween 补。
     */
    public PlayDrop() {
        const dog = this._dogNode;
        if (!dog) {
            this.PlayBreathe();
            return;
        }
        this._cancelOneShot();
        this._markOneShot(SHOT_DROP, DROP_DURATION);
        const token = this._token;
        tween(dog)
            .to(DROP_DURATION, {
                position: new Vec3(0, 0, 0),
                eulerAngles: new Vec3(0, 0, 0),
                scale: new Vec3(1, 1, 1),
            }, { easing: 'sineIn' })
            .call(() => {
                if (!this._finishOneShot(token)) return;  // 期间被别的状态接管了
                this.PlayBreathe();
            })
            .start();
    }

    /**
     * 立刻把子节点 dog 的变换复位。
     * 悬浮的「抬升 29.5px（36 ± 6.5 上下浮动）」是烘焙进 hover_up / hover 的
     * position 轨道里的 —— 该轨道写的是绝对局部坐标，代码另外去设节点 y 会被直接覆盖。
     * 代价就是退出 InSelect 时必须显式归位。
     *
     * 这里三个通道都要显式复位，不能省：hover 只写 position，不再写 scale / eulerAngles，
     * 所以离开悬浮时它并不会帮你把角度和缩放收回来。
     */
    public ResetPose() {
        this._cancelOneShot();
        const dog = this._dogNode;
        if (!dog) return;
        dog.setPosition(0, 0, 0);
        dog.setRotationFromEuler(0, 0, 0);
        dog.setScale(1, 1, 1);
    }

    public StopAnim() {
        this._cancelOneShot();
        // 待机随机动作也要一起收：作废待抽的回调 + 把表情定格在中性帧
        this._idleToken++;
        this._stopFrameActions();
        this.StopTrail();
        if (!this._anim) return;
        this._anim.stop();
        for (const n of ALL_CLIPS) {
            const st = this._anim.getState(n);
            if (st) st.stop();
        }
    }

    /**
     * 只收**根节点**那套 clip（born / breathe / hover_up / hover）+ 拖尾，
     * **不动** `dog` 子节点上的序列帧表情。
     *
     * 用在"狗要飞走了，但脸上那个一次性动作必须播完"的地方（消除时统一 smile）。
     * `StopAnim()` 会把序列帧一起停掉并定格回中性脸 —— 对飞向车门的狗来说
     * 就是"刚笑起来就变回面无表情"，那 0.3s 之后的表情全白做了。
     */
    public StopRootAnim() {
        this._cancelOneShot();
        this.StopTrail();
        if (!this._anim) return;
        this._anim.stop();
        for (const n of ALL_CLIPS) {
            const st = this._anim.getState(n);
            if (st) st.stop();
        }
    }

    /**
     * bornDelay: 秒。同一根椅子上的狗按槽位错开，整列就会自下而上"长出来"。
     */
    public async CreateDog(color: DogColor, bornDelay: number = 0)
    {
        this.DogColor = color;
        // 换色第一件事：把在途的异步刷图作废（见 _spriteToken）。
        // 槽位是复用的，上一色的加载可能还在路上。
        this._spriteToken++;
        // 槽位是被复用的：上一关的水晶 / 锤子不能跟过来（覆盖层由 GameDataManager
        // 在铺完盘之后重新套，见 GameMainObj.ApplyCrystalPairs）
        this.ClearOverlays();
        if (color > DogColor.None)
        {
            // 先置状态再刷贴图 —— RfreshDogSprite 会据此选伤感脸
            this.node.active = true;
            this.DogState = DogState.Idle;
            // ⚠️ 顺序不能反：先停上一色的序列帧（它每帧都在写 spriteFrame），
            // 再刷本色贴图。反过来的话，停帧那一下会把刚画好的本色帧盖回上一色的帧。
            this._stopFrameActions();
            this.RfreshDogSprite();
            this.PlayBorn(bornDelay);
            // bornDelay < 0 = "不要播出生动画"（接收飞来的狗 / 悬浮用的拷贝）。
            // 这条路径下 PlayBorn 第一行就 return ⇒ **没有任何人起待机随机链**，
            // 而槽位是复用的：上一只狗的序列帧 clip 还挂在这个 Animation 上、
            // 状态可能还在跑。显式清场 + 起链（看门狗只是兜底，不能指望它等几秒）。
            if (bornDelay < 0)
            {
                this.PlayBreathe();
            }
        }
        else
        {
            this.DogState = DogState.None;
            this.RfreshDogSprite();
            this.StopAnim();
            this.ResetPose();
            this.node.active = false;
        }
    }

    /** DogColor -> 图集里的静态狗脸文件名。序列帧没加载出来时用它兜底。 */
    private static DogfaceIcon(color: DogColor): string
    {
        switch (color)
        {
            case DogColor.Orange: return "dogface_orange";
            case DogColor.Pink: return "dogface_pink";
            case DogColor.Blue: return "dogface_blue";
            case DogColor.Green: return "dogface_green";
            case DogColor.Purple: return "dogface_purple";
            case DogColor.Yellow: return "dogface_yellow";
            case DogColor.Mint: return "dogface_mint";
            case DogColor.Grey: return "dogface_grey";
            default: return "battle_alpha";
        }
    }

    /**
     * DogNode **自己**的静态狗脸缓存。
     *
     * 为什么不能只靠 `ImageLoaderManager.loadSpriteSync()`：那是它 LRU 缓存的一次查询，
     * 命中与否取决于 refCount / `cleanup()` / `clear()` 这些**外部**状态。池子里的拷贝
     * 借出来那一刻必须**同步**换色（`_forceColorNow`），一旦这里返回 null，
     * `_forceColorNow()` 就会**静默什么都不做**，屏幕上留着的还是上一只狗的颜色 ——
     * 只能干等异步那条回来。所以这里自己再存一份，只要这局里见过这个颜色就必定命中。
     */
    private static _dogfaceCache: Map<number, SpriteFrame> = new Map<number, SpriteFrame>();

    /** 换关 / 回主界面时清掉（配合 `ReleaseFrameClips`） */
    public static ReleaseDogfaces(): void {
        DogNode._dogfaceCache.clear();
    }

    /**
     * 预热静态狗脸缓存。
     *
     * 为什么需要：`_forceColorNow()` 要求**同步**拿到本色狗脸，而
     * `ImageLoaderManager.loadSpriteSync()` 在资源还没读进内存时返回 null。
     * 实测（web 构建 + CDP）一局的第一关里 `CreateDog` 会打出**几十条**
     * 「同步换色失败」—— 那几十条全是"静态狗脸不在缓存里"，也就是说那一关的狗
     * 全靠异步那一条纠正。在异步回来之前从池子里借拷贝出来悬浮，`_forceColorNow()`
     * 就会落空，屏幕上留的是上一只狗的颜色。
     *
     * ⚠️ **光在 `GameMainObj.start()` 里调是不够的**：铺盘面和这个预热在**同一个同步
     * tick**，预热必然来不及。所以真正的入口是 `LoginScene.onPrepare()`（场景管理器的
     * 预加载钩子，被 await 之后才开界面）—— 在那里 `await` 这个方法，进游戏时缓存已满。
     * `start()` 里那一次保留成兜底（换关 / 缓存被清过之后）。
     *
     * @returns 8 张脸全部尝试完（**永不 reject**，单张失败只是回到异步刷图那条路）
     */
    public static PrewarmDogfaces(): Promise<void> {
        const colors: number[] = [
            // ⚠️ `DogColor.None` 也要预热：空槽位走 `CreateDog(None)` → `StopAnim()`
            // → `_stopFrameActions()` → `_forceColorNow()`，那张图是 `battle_alpha`。
            // 不预热的话它会照样打「同步换色失败」—— 槽位本来就是隐藏的，不影响画面，
            // 但会把这句告警刷成几十条，把真正的换色问题淹掉。
            DogColor.None,
            DogColor.Orange, DogColor.Pink, DogColor.Blue, DogColor.Green,
            DogColor.Purple, DogColor.Yellow, DogColor.Mint, DogColor.Grey,
        ];
        if (ImageLoaderManager.instance == null) return Promise.resolve();
        const jobs: Promise<void>[] = [];
        for (let i = 0; i < colors.length; i++) {
            const c: number = colors[i];
            if (DogNode._dogfaceCache.get(c) != null) continue;
            const path = "ui/uigamemain/atlas/" + DogNode.DogfaceIcon(c);
            jobs.push(
                ImageLoaderManager.instance.loadSpriteAsync(path)
                    .then((sf: SpriteFrame) => {
                        if (sf != null) DogNode._dogfaceCache.set(c, sf);
                    })
                    .catch(() => { /* 预热失败不影响游戏，只是回到异步刷图那条路 */ })
            );
        }
        return Promise.all(jobs).then(() => { /* 全部 settle 完就返回 */ });
    }

    /** 同步取本色静态狗脸（缓存优先，其次 ImageLoaderManager 的同步缓存）；没有就返回 null */
    private _syncDogface(color: DogColor): SpriteFrame
    {
        const own = DogNode._dogfaceCache.get(color);
        if (own != null) return own;
        if (ImageLoaderManager.instance == null) return null;
        const sf = ImageLoaderManager.instance.loadSpriteSync("ui/uigamemain/atlas/" + DogNode.DogfaceIcon(color));
        if (sf != null) DogNode._dogfaceCache.set(color, sf);
        return sf;
    }

    /**
     * 当前是不是有**本色**的序列帧**真的在播** `dog` 的 spriteFrame。
     *
     * ⚠️ 必须看 `isPlaying`，不能只看"state 存不存在"：停掉的 state 照样能 `getState()` 到。
     * 只判存在的话，一次**合法**的静态刷图会被静默丢掉 —— 池子里的拷贝借出来那一刻
     * 就会留着上一只狗的最后一帧（用户报的"悬浮起来的狗没按颜色刷新"）。
     *
     * `isPlaying` 不在公开声明里（见 `_curFrameAction` 的注释），但运行时是
     * `Playable` 的 getter，所以这里强转一下再读。
     */
    private _frameClipIsDriving(): boolean
    {
        if (this._curFrameAction === '' || this._frameAnim == null) return false;
        const key = FRAME_COLOR_KEY[this.DogColor];
        if (key == null) return false;
        const st = this._frameAnim.getState(key + '_' + this._curFrameAction);
        if (st == null) return false;
        return (st as any).isPlaying === true;
    }

    /**
     * 把一张静态狗脸贴到 `dog` 上。
     *
     * 序列帧正在播时**不贴**：那一帧的画面归 clip 管，贴上去会先闪一下定格图、
     * 紧接着又被下一帧 clip 顶掉（看起来就是狗抖了一下）。
     */
    private _applyDogface(sf: SpriteFrame): void
    {
        if (sf == null || this.dogIcon == null) return;
        // 异步拿到的贴图也要存进自己的缓存 —— 下一次从池子里借出来才能同步换色。
        DogNode._dogfaceCache.set(this.DogColor, sf);
        if (this._frameClipIsDriving()) return;
        this.dogIcon.spriteFrame = sf;
    }

    public async RfreshDogSprite()
    {
        const token = ++this._spriteToken;
        const color = this.DogColor;
        const path = "ui/uigamemain/atlas/" + DogNode.DogfaceIcon(color);

        // ① 先同步刷一次。本色的狗脸在开局那轮 CreateDog 里就进缓存了，
        //    命中率接近 100%。同步刷是"换色不闪上一色"的关键 —— 异步那一下
        //    至少要等一个微任务，在 60fps 里就是一帧，而这一帧玩家正好盯着狗看。
        const cached = this._syncDogface(color);
        if (cached != null)
        {
            this._applyDogface(cached);
            return;
        }

        // ② 没缓存才走异步。回来时必须确认"还是同一代、还是同一个颜色"，
        //    否则就是上面 `_spriteToken` 注释里那个"粉狗变黄狗"。
        //
        // ⚠️ **不能**再拿 `DogState` 做判据：贴图完全由 `color` 决定（`path` 里没有状态），
        //    拿状态去比只会误杀。悬浮这条路上 `CreateDog` 先把状态置成 Idle、
        //    紧接着 `PlayHoverUp` 又改成 InSelect —— 异步回来时状态必然对不上，
        //    于是**每一次**从池子里借出来的悬浮拷贝都拿不到本色的静态脸，
        //    只能干等序列帧 clip 读盘（首次要几秒），期间屏幕上就是上一只狗的颜色。
        const sprite = await ImageLoaderManager.instance.loadSpriteAsync(path);
        if (token !== this._spriteToken) return;
        if (this.DogColor !== color) return;
        this._applyDogface(sprite);
    }

    // ------------------------------------------------------------------
    // 冰晶 / 锤子覆盖层（第 5 关起的新玩法）
    //
    // 两个覆盖层都是本节点的子节点、排在 `dog` 之后 ⇒ 渲染在狗狗上面。
    // 状态本身**不存在这里** —— 谁被冻住、谁抱锤子由 `GameDataManager` 的
    // `LevelChairData.flags` 记着，这里只负责画。
    // ------------------------------------------------------------------

    /** DogColor -> 图集里的文件名后缀 */
    private static readonly HAMMER_SUFFIX: { [k: number]: string } = {
        [DogColor.Orange]: "orange",
        [DogColor.Pink]: "pink",
        [DogColor.Blue]: "blue",
        [DogColor.Green]: "green",
        [DogColor.Purple]: "purple",
        [DogColor.Yellow]: "yellow",
        [DogColor.Mint]: "mint",
        [DogColor.Grey]: "grey",
    };

    /** 8 张锤子图只加载一次，之后跨关复用（同一帧里 3 把锤子也不会重复读盘） */
    private static _hammerFrames: Map<number, SpriteFrame> = new Map<number, SpriteFrame>();

    public static async LoadHammerFrame(color: DogColor): Promise<SpriteFrame>
    {
        if (DogNode._hammerFrames.has(color)) return DogNode._hammerFrames.get(color);
        const suffix: string = DogNode.HAMMER_SUFFIX[color];
        if (suffix == null) return null;
        const sf: SpriteFrame = await ImageLoaderManager.instance.loadSpriteAsync("ui/uigamemain/atlas/hammer_" + suffix);
        if (sf != null) DogNode._hammerFrames.set(color, sf);
        return sf;
    }

    public ShowCrystal(show: boolean): void
    {
        if (this.crystalIcon != null && this.crystalIcon.node != null)
            this.crystalIcon.node.active = show;
        // 冰晶在 ⇒ 冻住：停呼吸、姿态锁死。冰晶碎掉 ⇒ 解冻并**立刻**接回呼吸。
        // 这个函数被 `RefreshCrystalOverlays` 反复调用（每次落子/进窝都会重刷一遍），
        // 所以 `_setFrozen` 必须是幂等的，不能每次都重启一次呼吸。
        this._setFrozen(show, true);
    }

    /**
     * 冻结 / 解冻。
     *
     * @param frozen        目标状态
     * @param resumeBreathe 解冻时是否立刻起呼吸（换关复用槽位时传 false ——
     *                      那一刻马上要播 born，不该先抢一次呼吸的轨道）
     */
    private _setFrozen(frozen: boolean, resumeBreathe: boolean): void
    {
        if (frozen === this._frozen) return;
        this._frozen = frozen;
        if (frozen) this._freezePose();
        else if (resumeBreathe && this.DogState === DogState.Idle) this.PlayBreathe();
    }

    /**
     * 冻住的那一帧：把呼吸循环停掉，并把姿态收回原位。
     *
     * 为什么要显式收姿态：`breathe.anim` 有一条 `dog/scale` 轨道（1.0 → 1.06 → 1.0，循环），
     * 只 `state.stop()` 的话，缩放会**停在停下来的那一帧**（可能是 1.06），
     * 冰晶里的狗就永远是"胀着"的。position / eulerAngles 同理。
     */
    private _freezePose(): void
    {
        if (!this._anim) return;
        // 待机随机动作停掉（冰里的狗不该还在眨眼），并定格在中性帧
        this._idleToken++;
        this._stopFrameActions();
        const st = this._anim.getState(CLIP_BREATHE);
        if (st != null) st.stop();
        // 一次性动作（出生 / 悬浮 / 下落）正在播时不要打断它，只停呼吸循环；
        // 没有一次性动作 ⇒ 当前写姿态的就是呼吸，直接归位，别冻在半口气上。
        if (this._oneShot !== '') return;
        const dog = this._dogNode;
        if (dog == null) return;
        dog.setPosition(0, 0, 0);
        dog.setRotationFromEuler(0, 0, 0);
        dog.setScale(1, 1, 1);
    }

    /** 冰晶碎了：解冻并立刻接回呼吸（`PlayCrystalBreak` 在砸中的那一帧调） */
    public Unfreeze(): void
    {
        this._setFrozen(false, true);
    }

    /**
     * 挂上锤子。`color` 是**被冻住那只狗**的颜色（= 锤子的颜色），
     * 不是抱锤子这只狗自己的颜色 —— 调用方别传错。
     */
    public async ShowHammer(color: DogColor): Promise<void>
    {
        if (this.hammerIcon == null || this.hammerIcon.node == null) return;
        const sf: SpriteFrame = await DogNode.LoadHammerFrame(color);
        // 等图期间这只狗可能已经被复用（换关 / 换色）—— 再判一次
        if (this.hammerIcon == null || this.hammerIcon.node == null) return;
        if (sf != null) this.hammerIcon.spriteFrame = sf;
        this.hammerIcon.node.active = sf != null;
    }

    public HideHammer(): void
    {
        if (this.hammerIcon != null && this.hammerIcon.node != null) this.hammerIcon.node.active = false;
    }

    /** 抱上炸弹：开循环帧动画（clip 已挂在 prefab 的 bomb 子节点 Animation 上） */
    public ShowBomb(): void
    {
        if (this.bombIcon == null || this.bombIcon.node == null) return;
        const node: Node = this.bombIcon.node;
        // 兜底取组件：bombAnim 是 @property 绑定，万一某个实例化路径上丢了绑定，
        // 就会走到「图标显示、动画不动」——第二次才出现炸弹时最容易被踩到。
        // bomb 节点本身就是 bombIcon.node，直接 getComponent 一定拿得到。
        if (this.bombAnim == null)
        {
            this.bombAnim = node.getComponent(Animation);
        }
        // 幂等判断：标记说「该是挂着的」+ 引擎说「确实还在跑」，缺一个就重播。
        //
        // `RefreshCrystalOverlays()` 在搬狗、破冰、换关都会走一遍，每次都调 ShowBomb，
        // 所以这里必须幂等，否则每刷一次就把动画拽回第 0 帧（火苗看着像静止图）。
        // 但也不能只认一边：
        //   · 只看 _bombShowing —— 节点被复用/重建、动画其实已经死了，会被误判成正常；
        //   · 只看 state.isPlaying —— 节点 active=false 之后它可能还留着 true，
        //     于是第二次出现的炸弹永远不会重播。
        // 两边都带上，两种误判都躲开。
        if (node.active && this._bombShowing && this.bombAnim != null)
        {
            const cur: AnimationState = this.bombAnim.getState('bomb');
            if (cur != null && cur.isPlaying) return;
        }
        node.active = true;
        if (this.bombAnim == null) return;
        // 组件若在某个路径上被 disable 过，play 是不生效的（不报错，就是不播）
        if (!this.bombAnim.enabled) this.bombAnim.enabled = true;
        // 必须 `stop()` + `play()`：只调 `st.play()` 的话 state 不在 CrossFade 的
        // 托管表里，组件不会每帧 update 它，炸弹会定格在第 0 帧不动（见 `_playFrame`）。
        this.bombAnim.stop();
        const st: AnimationState = this.bombAnim.getState('bomb');
        if (st != null)
        {
            st.wrapMode = AnimationClip.WrapMode.Loop;
            st.time = 0;
            st.speed = 1;
        }
        this.bombAnim.play('bomb');
        const st2: AnimationState = this.bombAnim.getState('bomb');
        if (st2 != null)
        {
            st2.wrapMode = AnimationClip.WrapMode.Loop;
        }
        // 再兜一层：节点刚从 inactive 转 active 的同一帧，组件的 onEnable 可能还没把
        // CrossFade 准备好，play 会悄悄不生效。下一帧自检一次，没在跑就补一次。
        this._bombShowing = true;
        this.unschedule(this.RetryBombAnim);
        this.scheduleOnce(this.RetryBombAnim, 0);
    }

    private RetryBombAnim(): void
    {
        if (this.bombAnim == null || this.bombIcon == null || this.bombIcon.node == null) return;
        if (!this.bombIcon.node.active) return;
        const st: AnimationState = this.bombAnim.getState('bomb');
        if (st == null || !st.isPlaying)
        {
            this.bombAnim.stop();
            this.bombAnim.play('bomb');
            let s2: AnimationState = this.bombAnim.getState('bomb');
            // clip 名字对不上就退回「clips[0]」：bomb 节点上只挂了这一条 clip
            if (s2 == null)
            {
                const clips: AnimationClip[] = this.bombAnim.clips;
                if (clips != null && clips.length > 0 && clips[0] != null)
                {
                    this.bombAnim.play(clips[0].name);
                    s2 = this.bombAnim.getState(clips[0].name);
                }
            }
            if (s2 != null) s2.wrapMode = AnimationClip.WrapMode.Loop;
            this._bombShowing = true;
        }
    }

    public HideBomb(): void
    {
        this._bombShowing = false;
        this.unschedule(this.RetryBombAnim);
        if (this.bombAnim != null) this.bombAnim.stop();
        if (this.bombIcon != null && this.bombIcon.node != null) this.bombIcon.node.active = false;
    }

    public setTimeBonus(visible: boolean): void
    {
        const clock = this.dogIcon?.node.getChildByName("timeBonus");
        if (clock) clock.active = visible;
    }

    /** 换关 / 槽位复用时清理道具。 */
    public ClearOverlays(): void
    {
        if (this.crystalIcon != null && this.crystalIcon.node != null)
            this.crystalIcon.node.active = false;
        // 静默解冻：换关时这只狗马上就要 PlayBorn，不该先起一次呼吸再被顶掉
        this._setFrozen(false, false);
        this.HideHammer();
        this.HideBomb();
        this.setTimeBonus(false);
    }


    /**
     * 重排（洗牌）用的换色动画：缩小并歪一下 → **在缩到最小的那一帧换色** → 弹回原位。
     *
     * 为什么换色要卡在缩放最小处：重排时狗的位置不动、只有颜色变。如果直接原地换贴图，
     * 看起来像"同一只狗闪了一下"；缩到 0.35 再换，玩家读到的是"这只被换走了"。
     *
     * ⚠️ 必须 `StopAnim()`，**不能只用 `_cancelOneShot()`**：
     *   `breathe.anim` 有一条 `dog/scale` 的 VectorTrack（1.0 → 1.06 → 1.0，wrapMode=2 循环），
     *   而 `_cancelOneShot()` 只递增 token + 停 tween，**不停 AnimationState** ⇒
     *   呼吸 clip 会继续每帧写 scale，和下面这条 scale tween 抢同一条轨道
     *   （谁后更新谁生效，缩放动画可能整段看不见，且结果依赖引擎的更新顺序）。
     *   所以这里显式 `StopAnim()` 把 clip 停掉，结束时补 `PlayBreathe()` 把呼吸循环接回去，
     *   否则整盘狗都静止。
     *
     * delay 用于错峰：60 个槽位同时播会糊成一片，调用方按椅子/槽位给一个递增延迟。
     */
    public PlayShuffleSwap(color: DogColor, delay: number = 0, callback: () => void = null)
    {
        const dog = this._dogNode;
        if (dog == null)
        {
            // 没有视觉子节点（理论上不会）：退化成直接换色，别把回调吞掉
            this.DogColor = color;
            this.RfreshDogSprite();
            if (callback != null) callback();
            return;
        }

        // 停 clip + 停 tween + 作废旧回调（breathe 会写 scale，见上面的说明）
        this.StopAnim();
        // 开局出生的错峰是靠 `scheduleOnce` 里 `dogIcon.node.active = true` 打开的。
        // 如果玩家在错峰还没走完时就点重排，上面这句 StopAnim 会把那个回调作废
        // （token 变了）⇒ 这只狗的 dogIcon 会永远停在隐藏状态，重排后就凭空少一只。
        // 这里补一次显式打开。
        dog.active = true;
        const token = this._token;

        tween(dog)
            .delay(delay)
            .to(0.10, { scale: new Vec3(0.35, 0.35, 1), eulerAngles: new Vec3(0, 0, -20) },
                { easing: 'sineIn' })
            .call(() => {
                // 期间被 StopAnim / 换关接管了就安静退出，别回头抢姿态
                if (token !== this._token) return;
                this.DogColor = color;
                this.DogState = DogState.Idle;
                this.RfreshDogSprite();
            })
            .to(0.16, { scale: new Vec3(1.12, 1.12, 1), eulerAngles: new Vec3(0, 0, 6) },
                { easing: 'backOut' })
            // position 也要一起归零：hover_up / hover 这两个 clip 写的是 `dog` 的
            // **绝对局部坐标**，狗被隐藏再放回来时可能还停在悬浮的抬升位上。
            // 只复位 scale / 角度的话，重排后那只狗会整体偏高一截。
            .to(0.08, {
                scale: new Vec3(1, 1, 1),
                eulerAngles: new Vec3(0, 0, 0),
                position: new Vec3(0, 0, 0),
            }, { easing: 'sineOut' })
            .call(() => {
                if (token !== this._token) return;
                this.PlayBreathe();
                if (callback != null) callback();
            })
            .start();
    }

    public RefreshDogState(state:DogState)
    {
        if (this.DogState === state) return;
        const prev = this.DogState;
        this.DogState = state;
        switch(this.DogState)
        {
            case DogState.None:
                this.StopAnim();
                this.ResetPose();
                break;
            case DogState.Idle:
                // 出生/起浮/下落还在进行时不要抢轨道
                if (this._oneShot !== '') break;
                if (prev === DogState.InSelect) {
                    // 从悬浮位落回槽位，落定后自动接呼吸
                    this.PlayDrop();
                } else {
                    this.PlayBreathe();
                }
                break;
            case DogState.InSelect:
                // 起浮 0.25s，播完自动接悬浮循环
                this.PlayHoverUp();
                break;
            case DogState.FlyToFriend:
                // TODO 飞行动画（飞行期间姿态归位，免得带着悬浮的抬升飞出去）
                this.ResetPose();
                break;
            case DogState.FlyToDoor:
                // TODO 飞向车门（同时把贴图切成开心脸）
                this.ResetPose();
                break;
        }
    }
}
