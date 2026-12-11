import { _decorator, Button, Component, Label, Node, Sprite } from 'cc';
import { DogColor, DogNode } from './DogNode';
import { ImageLoaderManager } from '../../../Module/Resource/ImageLoaderManager';
import { GameDataManager, LevelState } from '../../GameDataManager';
import { SoundManager } from '../../../Module/Resource/SoundManager';
import { AdsManager } from '../../Ads/AdsManager';
const { ccclass, property } = _decorator;

export enum RoomState {
    None, //空白
    Lock, //等待广告解锁
    Free, //可以使用
}


@ccclass('RoomNode')
export class RoomNode extends Component {
      
    @property(Node)
    public touchNode:Node

    @property(Button)
    public adsBtn: Button;

    @property(Sprite)
    public dogIcon: Sprite;

    /**
     * 抱锤子的狗被停进狗窝时，锤子跟着进来（`Dog` 节点下的 `hammer` 子节点）。
     * 只影响观感 —— "锤子在哪"的权威数据是 `GameDataManager.hammerInRoom`
     * （狗窝序号 -> 抱锤子那只狗的颜色）。
     */
    @property(Sprite)
    public hammerIcon: Sprite;

    @property(DogNode)
    public dogNode: DogNode;
    

    public sleepDogColor:DogColor;

    public roomIndex:number;

    public roomState:RoomState;
    
    public AnimDog:DogNode; //拷贝出来的动画狗狗

    /** 异步刷图的代次 —— 晚到的旧颜色不能盖掉新颜色（见 RfreshDogSprite） */
    private _spriteToken: number = 0;

    start() {
        this.sleepDogColor = DogColor.None;
        this.touchNode.on(Node.EventType.TOUCH_END, (event) => {
            console.log('room node touch down : roomIndex = ' + this.roomIndex);
            if (!GameDataManager.instance.isCanClick)
                return;
            if ( this.roomState == RoomState.Free)
                GameDataManager.instance.SetSelectRoomId(this.roomIndex);
        }, this);

        // 「看广告解锁狗窝」的点击入口 —— 同 DoorNode.start() 那处：
        // 全工程原先没有任何地方给 adsBtn 挂监听，"看广告解锁"整条流程是空的。
        // 接真广告 SDK 时把 onAdsUnlock() 挪进"广告成功"的回调即可。
        // `start()` 一辈子只跑一次，仍按惯例先 off 再 on。
        this.adsBtn.node.off(Button.EventType.CLICK, this.onAdsClick, this);
        this.adsBtn.node.on(Button.EventType.CLICK, this.onAdsClick, this);
    }

    /**
     * 广告看完之后解锁这个狗窝。
     *
     * 比门那边简单：狗窝没有"在等的颜色"这回事（`sleepDogColor` 表达的是
     * **里面有没有狗**，不是"在等什么色"），所以只把 state 改成 Free 就够了 ——
     * 之后 `touchNode` 那条 TOUCH_END 判据就会放行、能收狗了。
     */
    /**
     * 广告位按钮的实际点击入口。
     *
     * 原来 `adsBtn` 直接绑在 `onAdsUnlock` 上 —— 点了就解锁，广告是个摆设。
     * 现在先播激励，**看完**才走 `onAdsUnlock` 里那套解锁逻辑。
     * 没看完 / 没货 ⇒ showRewardAds 不回调，什么都不会发生（不给白嫖）。
     */
    private onAdsClick()
    {
        if (SoundManager.instance != null)
            SoundManager.instance.playSound(SoundManager.SFX_CLICK);
        AdsManager.instance.showRewardAds("unlock_room", () => this.onAdsUnlock());
    }

    private onAdsUnlock()
    {
        if (SoundManager.instance != null) 
            SoundManager.instance.playSound(SoundManager.SFX_CLICK);
        // 结算弹窗弹出后盘面冻住，这时不该还能解锁（同 DoorNode.onAdsUnlock）
        if (GameDataManager.instance == null) return;
        // 幂等：只有锁着的狗窝才需要解锁
        if (this.roomState != RoomState.Lock) return;

        this.roomState = RoomState.Free;
        this.RefreshLock();     // adsBtn 随之隐藏
    }

    update(deltaTime: number) {
        
    }

    CreateWithColor(color:DogColor) 
    {
        this.sleepDogColor = color;
        // 狗窝里的狗换了（或被清空）⇒ 锤子不能留下
        this.HideHammer();
        // 赋值，不是判等。同 DoorNode.CreateWithColor 那处：原先的 `==` 是空语句，
        // roomState 停在旧值，下面 adsBtn / RfreshDogSprite() 全都读到过期状态 ——
        // 结果是狗窝永远不显示 dogface_sad_<色>，一直停在 battle_alpha。
        this.roomState = RoomState.Free;
        this.dogIcon.node.active = this.sleepDogColor != DogColor.None;
        // roomState 刚在上一行被置为 Free，所以这里恒为 false。
        // 原来写成 `this.roomState == RoomState.Lock` —— 在赋值之后再做比较，
        // tsc 会直接报 TS2367（'RoomState.Free' 与 'RoomState.Lock' 无重叠）。
        // 之前不报错只是因为上面那行是空语句、roomState 还停在旧值。
        // 一个刚接下狗狗的房间不该显示广告按钮，写死 false 把意图说清楚。
        this.adsBtn.node.active = false;
        this.RfreshDogSprite();
    }

    public async RfreshDogSprite()
    {
        // 异步刷图 + 反复换色 ⇒ 必须校验代次：晚到的旧颜色不能盖掉新颜色
        //（同 DogNode._spriteToken 的注释）。狗窝只有 3 个，但换色同样频繁。
        const token = ++this._spriteToken;
        const color = this.sleepDogColor;
        let imgPath:string = "ui/uigamemain/atlas/";   
        let icon:string = "battle_alpha"; 
        if (this.roomState == RoomState.Free)
        {
            switch(color)
            {
                case DogColor.Orange:
                    icon = "dogface_orange";
                    break;
                case DogColor.Pink:
                    icon = "dogface_pink";
                    break;
                case DogColor.Blue:
                    icon = "dogface_blue";
                    break;
                case DogColor.Green:
                    icon = "dogface_green";
                    break;
                case DogColor.Purple:
                    icon = "dogface_purple";
                    break;
                case DogColor.Yellow:
                    icon = "dogface_yellow";
                    break;
                case DogColor.Mint:
                    icon = "dogface_mint";
                    break;
                case DogColor.Grey:
                    icon = "dogface_grey";
                    break;
                case DogColor.None:
                    icon = "battle_alpha";  
                    break
            } 
        }
        var sprite = await ImageLoaderManager.instance.loadSpriteAsync(imgPath + icon);      
        if (token !== this._spriteToken) return;
        if (this.sleepDogColor !== color) return;
        this.dogIcon.spriteFrame = sprite;
    }

    RefreshLock()
    {
        this.adsBtn.node.active = this.roomState == RoomState.Lock;
        if (this.roomState == RoomState.Lock)
            this.dogIcon.node.active = false;
    }

    PlayReciveAnim() 
    {
        
    }

    // ------------------------------------------------------------ 冰晶玩法的锤子
    /** `color` 是**被冻住那只狗**的颜色（= 锤子的颜色），不是窝里这只狗的颜色 */
    public async ShowHammer(color: DogColor): Promise<void>
    {
        if (this.hammerIcon == null || this.hammerIcon.node == null) return;
        const sf = await DogNode.LoadHammerFrame(color);
        if (this.hammerIcon == null || this.hammerIcon.node == null) return;
        if (sf != null) this.hammerIcon.spriteFrame = sf;
        this.hammerIcon.node.active = sf != null;
    }

    public HideHammer(): void
    {
        if (this.hammerIcon != null && this.hammerIcon.node != null) this.hammerIcon.node.active = false;
    }
}
