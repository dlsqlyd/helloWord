import { IUpdate } from "../../../../Mono/Module/Update/IUpdate";
import { UIFit } from "../../../Module/UI/UIFit";
import { IOnCreate } from "../../../Module/UI/IOnCreate";
import { IOnEnable } from "../../../Module/UI/IOnEnable";
import { UIBaseView, UIView } from "../../../Module/UI/UIBaseView";
import { UISlider } from "../../../Module/UIComponent/UISlider";
import { game, Sprite, UITransform } from "cc";

@UIView("UILoadingView")
export class UILoadingView extends UIBaseView implements IOnCreate, IOnEnable, IUpdate{

    public static readonly PrefabPath:string = "ui/uiloading/prefabs/uiLoadingView";
    private slider: UISlider
    public value: Sprite;
    private fillFull: number = 0;

    private progress: number
    public getConstructor()
    {
        return UILoadingView;
    }

    public onCreate()
    {
        UIFit.fitBg(this.node, "loadingscreen/bg");
        this.slider = this.addComponent(UISlider,"loadingscreen/Slider");
        this.value = this.node.getChildByPath("loadingscreen/Slider/progress").getComponent(Sprite);
        this.fillFull = this.value.node.getComponent(UITransform).width;
    }

    public onEnable() {
        this.progress = 0;
    }

    public update() {
        this.setProgress(this.progress + game.deltaTime / Math.max(5, this.progress*100));
    }

    public setProgress(value: number) {
        if (value > this.progress)
        {
            this.progress = Math.min(1, value);
        }
        this.slider.setValue(this.progress);
        // 填充条用九宫格胶囊，按宽度驱动，保证右端是圆头（与设计稿一致）
        const ut = this.value.node.getComponent(UITransform);
        ut.setContentSize(Math.max(62, this.fillFull * this.progress), ut.height);
    }
}