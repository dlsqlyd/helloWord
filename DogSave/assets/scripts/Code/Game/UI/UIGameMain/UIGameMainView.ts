import { UIManager } from "../../../Module/UI/UIManager";
import { UISettingView } from "../UISetting/UISettingView";
import { Label, Node, find, math, RichText, Tween, tween } from "cc";
import type { GameMainObj } from "./GameMainObj";
import { IOnCreate } from "../../../Module/UI/IOnCreate";
import { LoopGridView } from "../../../../ThirdParty/SuperScrollView/GridView/LoopGridView";
import { LoopGridViewItem } from "../../../../ThirdParty/SuperScrollView/GridView/LoopGridViewItem";
import { LoopListView2 } from "../../../../ThirdParty/SuperScrollView/ListView/LoopListView2";
import { LoopListViewItem2 } from "../../../../ThirdParty/SuperScrollView/ListView/LoopListViewItem2";
import { IOnEnable } from "../../../Module/UI/IOnEnable";
import { UIBaseView, UIView } from "../../../Module/UI/UIBaseView";
import { UIEmptyView } from "../../../Module/UIComponent/UIEmptyView";
import { UIImage } from "../../../Module/UIComponent/UIImage";
import { UILoopGridView } from "../../../Module/UIComponent/UILoopGridView";
import { UILoopListView2 } from "../../../Module/UIComponent/UILoopListView2";
import { UIText } from "../../../Module/UIComponent/UIText";
import { MenuPara, UIMenu } from "../UICommon/UIMenu";



@UIView("UIGameMainView")
export class UIGameMainView extends UIBaseView implements IOnCreate, IOnEnable{

    public static readonly PrefabPath:string = "ui/uigamemain/prefabs/uiGameMainView";

    public getConstructor()
    {
        return UIGameMainView;
    }

    private board: GameMainObj;

    public onCreate(): void
    {
        this.board = this.node.getComponent<GameMainObj>("GameMainObj");
    }

    // 安全边距由关卡布局统一计算，根节点不再叠加旧版的宽度补偿。
    public onLayout(): void
    {
        this.board.layoutBoard();
    }

    // public image: UIImage;
	// public text: UIText;
    // public menu: UIMenu
     
    public loopGridView: UILoopGridView;
    public loopListView2: UILoopListView2;
    public welcome: UIEmptyView;

    public curId: number;
  

    private config: Map<number,string> =new Map<number,string>([
        [1, "欢迎"],
        [2, "网格列表"],
        [3, "无限循环滚动列表"],
    ]);

    // 每次进入玩法都让之前发出的设置请求失效，包括快速退出后才加载完成的请求。
    public static entryVersion = 0;

    public onEnable()
    {
        UIGameMainView.entryVersion++;
        const ui = UIManager.instance;
        // 仅关闭已加载的窗口。未完成的请求由主页在加载完成后处理。
        if (ui.isWindowActive(UISettingView, 2)) void ui.closeWindow(UISettingView);
    }

    public onMenuIndexChanged(para: MenuPara){
        // this.curId = para.id;
		// this.refreshItemSpaceShow();
    }

   

   
    public refreshItemSpaceShow()
    {
    }      
}
