import { IScene } from "../../Module/Scene/IScene";
import { UILayerNames } from "../../Module/UI/UILayerNames";
import { UIManager } from "../../Module/UI/UIManager";
import { UILoadingView } from "../UI/UILoading/UILoadingView";
import { UIMainView } from "../UI/UIMain/UIMainView";
import { UIGameMainView } from "../UI/UIGameMain/UIGameMainView";
import { UIGateView } from "../UI/UIGate/UIGateView";
import { DogNode } from "../UI/UIGameMain/DogNode";

export class LoginScene implements IScene
{
    private win: UILoadingView;
    private dontDestroyWindow: Array<new()=>void> = [UILoadingView];

    public getName(): string
    {
        return "login";
    }

    public getScenePath()
    {
        return "scenes/loginScene/login";
    }

    /**
     * 获取各阶段进度比例
     */
    public getProgressPercent(): [cleanup:number,loadScene:number,prepare:number]{
        const cleanup = 0.2;
        const loadScene = 0.65;
        const prepare = 0.15;
        return[cleanup, loadScene, prepare]
    }
    
    public getDontDestroyWindow(): Array<new()=>void>{
        return this.dontDestroyWindow;
    }
    /**
     * 场景切换中不释放，切换完毕后释放的资源列表
     */
    public getScenesChangeIgnoreClean():string[]{
        return [UILoadingView.PrefabPath]
    }
    /**
     * 创建：初始化一些需要全局保存的状态
     */
    public async onCreate(): Promise<void>{}

    /**
     * 加载前的初始化
     */
    public async onEnter(): Promise<void>{
        this.win = UIManager.instance.getView<UILoadingView>(UILoadingView, 1);
        if (this.win == null)
        {
            this.win = await UIManager.instance.openWindow<UILoadingView>(UILoadingView,UILoadingView.PrefabPath,null,null,null,null,UILayerNames.TipLayer);
        }
        this.win.setProgress(0);
    }

    /**
     * 设置进度
     * @param value 
     */
    public async setProgress(value: number): Promise<void>{
        this.win?.setProgress(value);
    }
    /**
     * 场景加载结束：后续资源准备（预加载等）
     * @param float 
     * @param progressStart 
     * @param float 
     * @param progressEnd 
     */
    public async onPrepare(progressStart: number,progressEnd: number): Promise<void>{
        // ⚠️ 静态狗脸必须在这里预热完。`DogNode._forceColorNow()` 要求**同步**拿到本色狗脸，
        //    而它依赖 `DogNode._dogfaceCache`；在 `GameMainObj.start()` 里再预热已经来不及
        //    —— 铺盘面和预热在同一个同步 tick，实测第一关会打出几十条「同步换色失败」。
        //    `onPrepare` 是场景管理器**会 await** 的预加载钩子，在这里 await 掉，
        //    进游戏时缓存就是满的。
        await DogNode.PrewarmDogfaces();
    }

    /**
     * 场景加载完毕
     */
    public async onComplete(): Promise<void>{}
    
    /**
     * 离开场景：清理场景资源
     */
    public async onLeave(): Promise<void>{}

    /**
     * 转场景结束
     */
    public async onSwitchSceneEnd(): Promise<void>{
        // await UIManager.instance.openWindow(UIMainView,UIMainView.PrefabPath);
        // await UIManager.instance.openWindow(UIGameMainView,UIGameMainView.PrefabPath);
        await UIManager.instance.openWindow(UIGateView, UIGateView.PrefabPath);
        await UIManager.instance.destroyWindow<UILoadingView>(UILoadingView);
        this.win = null;
    }
}