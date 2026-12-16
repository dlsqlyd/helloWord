import { AdsManager } from "../../Ads/AdsManager";
import { IUpdate } from "../../../../Mono/Module/Update/IUpdate";
import { UIFit } from "../../../Module/UI/UIFit";
import { IOnCreate } from "../../../Module/UI/IOnCreate";
import { IOnEnable } from "../../../Module/UI/IOnEnable";
import { UIBaseView, UIView } from "../../../Module/UI/UIBaseView";
import { UISlider } from "../../../Module/UIComponent/UISlider";
import { director, Director, game, Node, Sprite, UITransform } from "cc";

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
        this.slider = this.addComponent(UISlider,"loadingscreen/Slider");
        this.value = this.node.getChildByPath("loadingscreen/Slider/progress").getComponent(Sprite);
        this.fillFull = this.value.node.getComponent(UITransform).width;
    }

    public onLayout(): void
    {
        UILoadingView.layoutScreen(this.node);
    }

    /** 启动与热更新共用同一预制体，重排时保留进度。 */
    public static layoutScreen(root: Node): void
    {
        UIFit.fitBg(root, "loadingscreen/bg");
        const page = root.getChildByName("loadingscreen");
        const area = UIFit.layout(page);
        const center = (area.left + area.right) / 2;
        const items = ["Sprite", "Sprite-001", "quote", "Slider"]
            .map(name => page.getChildByName(name).getComponent(UITransform));
        const total = items.reduce((sum, item) => sum + item.height, 0);
        const scale = Math.min(1, (area.right - area.left) / 980, (area.height - 130) / total);
        const space = area.height - total * scale;
        const gaps = [0.26, 0.14, 0.20, 0.26];
        let y = area.top;
        items.forEach((item, i) => {
            const height = item.height * scale;
            y -= space * gaps[i];
            item.node.setScale(scale, scale, 1);
            item.node.setPosition(center, y - height / 2);
            y -= height;
        });
        const dogY = items[1].node.position.y;
        const quoteY = items[2].node.position.y;
        [209, -226, -268, -95].forEach((offset, i) => {
            const paw = page.getChildByName("deco_paw_" + i);
            paw.setScale(scale, scale, 1);
            paw.setPosition(paw.position.x, (i === 3 ? quoteY : dogY) + offset * scale);
        });
    }

    public onEnable() {
        AdsManager.instance?.OnLoadingEnter();
        this.progress = 0;
        // 首屏绘制完成后再撤下网页占位，避免把未渲染的画布露出来。
        const boot = typeof document !== "undefined" && document.getElementById?.("dog-boot");
        if (boot && typeof boot.remove === "function") director.once(Director.EVENT_AFTER_DRAW, () => boot.remove());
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