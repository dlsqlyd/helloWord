import { Label, UITransform } from "cc";
import { UIFit } from "../../../Module/UI/UIFit";
import { I18NKey } from "../../../Module/Const/I18NKey";
import { GameObjectPoolManager } from "../../../Module/Resource/GameObjectPoolManager";
import { IOnCreate } from "../../../Module/UI/IOnCreate";
import { IOnDisable } from "../../../Module/UI/IOnDisable";
import { IOnEnable } from "../../../Module/UI/IOnEnable";
import { PopupAnim, PopupAnimStyle } from "../../../Module/UI/PopupAnim";
import { UIText } from "../../../Module/UIComponent/UIText";
import { TimerManager } from "../../../../Mono/Module/Timer/TimerManager";
import { UIBaseView, UIView } from "../../../Module/UI/UIBaseView";
import { UIManager } from "../../../Module/UI/UIManager";
import { I18NManager } from "../../../Module/I18N/I18NManager";

class ToastAnimStyle extends PopupAnimStyle {
    public fromScale = 0.94;
    public fromOffsetY = -26;
    public peakScale = 1.025;
    public panelFade = 0.11;
    public panelRise = 0.21;
    public panelPopUp = 0.15;
    public panelPopSettle = 0.10;
    public hideDuration = 0.22;
    public hideScale = 0.985;
    public hideSink = 22;
}

@UIView("UIToast")
export class UIToast extends UIBaseView implements IOnCreate, IOnEnable<string | I18NKey, number | null>, IOnDisable {
    public static readonly PrefabPath = "ui/uicommon/prefabs/uiToast";
    private static current: UIToast = null;
    private static opening = false;
    private static latest: { message: string, duration: number } = null;

    public text: UIText;
    private pop: PopupAnim;
    private label: Label;
    private revision = 0;
    private closing = false;
    private dismissTimer = 0n;

    public getConstructor() {
        return UIToast;
    }

    public onCreate() {
        GameObjectPoolManager.instance.addPersistentPrefabPath(UIToast.PrefabPath);
        this.text = this.addComponent<UIText>(UIText, "Text");
        this.label = this.node.getChildByName("Text").getComponent(Label);
        this.pop = new PopupAnim(this.node, { style: new ToastAnimStyle() });
        this.pop.applyStartPose();
    }

    public onDisable() {
        if (UIToast.current === this) UIToast.current = null;
        ++this.revision;
        this.cancelDismiss();
        this.pop.stop();
        this.pop.resetPose();
    }

    public onLayout(): void {
        const area = UIFit.layout(this.node);
        // UIFit 会除以当前缩放，测量时消除入场动画对安全区宽度的影响。
        const widthLimit = Math.min(900, (area.right - area.left) * this.node.scale.x * 0.94);
        const box = this.label.node.getComponent(UITransform);
        this.label.overflow = Label.Overflow.NONE;
        this.text.forceUpdateRenderData();
        const maxText = Math.max(80, widthLimit - 156);
        if (box.width > maxText) {
            // 两行文案尽量均衡，避免第二行只剩一两个单词。
            const wrapWidth = Math.min(maxText, Math.ceil(box.width * 0.62));
            this.label.overflow = Label.Overflow.RESIZE_HEIGHT;
            this.label.enableWrapText = true;
            box.width = Math.floor(wrapWidth);
            this.text.forceUpdateRenderData();
        }
        const width = Math.ceil(box.width) + 156;
        const height = Math.max(126, Math.ceil(box.height) + 48);
        this.node.getComponent(UITransform).setContentSize(width, height);
        this.node.getChildByName("Paw").setPosition(66 - width / 2, 5, 0);
        const x = (area.left + area.right) * this.node.scale.x / 2;
        this.pop.setHomePosition(x, area.centerY + area.height * 0.12);
    }

    public onEnable(content: string | I18NKey, time: number | null) {
        UIToast.current = this;
        // 首次加载预制体时可能连点，首帧直接显示最新一条。
        const next = UIToast.latest;
        this.present(next?.message ?? UIToast.resolveText(content), next?.duration ?? time ?? 1500, true);
    }

    private present(message: string, duration: number, first = false) {
        const ticket = ++this.revision;
        const animate = first || this.closing;
        this.closing = false;
        if (first || this.label.string !== message) {
            this.text.setText(message);
            this.onLayout();
        }
        if (animate) this.pop.playShow();
        // 保留调用方自定义时长，默认时长的多行提示多留一点阅读时间。
        const delay = duration === 1500 && this.label.node.getComponent(UITransform).height > 85
            ? 2300 : duration;
        this.cancelDismiss();
        const timers = TimerManager.instance;
        this.dismissTimer = timers.newOnceTimer(timers.getTimeNow() + delay, 0, () => {
            if (ticket !== this.revision) return;
            this.dismissTimer = 0n;
            void this.closeSelf();
        }, this);
    }

    private cancelDismiss(): void {
        if (this.dismissTimer) TimerManager.instance?.remove(this.dismissTimer);
        this.dismissTimer = 0n;
    }

    public async closeSelf(): Promise<void> {
        if (this.closing) return;
        this.closing = true;
        this.cancelDismiss();
        const ticket = ++this.revision;
        if (this.node?.activeInHierarchy) await this.pop.playHideAsync();
        // 退出动画可被新消息打断，旧回调不能关闭刚更新的提示。
        if (ticket !== this.revision) return;
        if (UIToast.current === this) UIToast.current = null;
        await super.closeSelf();
    }

    private static resolveText(content: string | I18NKey): string {
        return typeof content === "string" ? content : I18NManager.instance.i18NGetText(content);
    }

    public static showToast(content: string | I18NKey, time = 1500): void {
        const message = UIToast.resolveText(content);
        if (!message?.trim()) return;
        if (UIToast.current?.node?.isValid) {
            UIToast.current.present(message, time);
            return;
        }
        UIToast.latest = { message, duration: time };
        if (UIToast.opening) return;
        UIToast.opening = true;
        UIManager.instance.openBox<UIToast, string, number>(UIToast, UIToast.PrefabPath, message, time)
            .catch(error => console.error("[UIToast] 打开失败", error))
            .finally(() => {
                UIToast.opening = false;
                UIToast.latest = null;
            });
    }
}
