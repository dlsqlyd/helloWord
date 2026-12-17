import { Button, Graphics, Label, Mask, Node, ScrollView, UITransform } from "cc";
import { UIBaseView, UIView } from "../../../Module/UI/UIBaseView";
import { UIFit } from "../../../Module/UI/UIFit";
import { GameDataManager } from "../../GameDataManager";
import { PuzzleProgress } from "./PuzzleProgress";

@UIView("UIPuppyAlbumView")
export class UIPuppyAlbumView extends UIBaseView {
    public static readonly PrefabPath = "ui/uipuzzle/prefabs/uiPuppyAlbumView";
    public getConstructor() { return UIPuppyAlbumView; }

    private scroll: ScrollView;
    private track: Node;
    private thumb: Node;
    private focus = 0;
    private readonly contentHeight = Math.ceil(PuzzleProgress.DOGS / 3) * 326;

    // 使用预制体上的固定编号，避免调整卡片层级后改变收集顺序。
    private cards: Node[] = [];

    public onCreate(): void {
        this.scroll = this.node.getChildByName("scroll").getComponent(ScrollView);
        this.track = this.node.getChildByName("track");
        this.thumb = this.track.getChildByName("thumb");
        this.node.getChildByName("back").on(Button.EventType.CLICK, () => this.closeSelf(), this);
        this.scroll.node.on(ScrollView.EventType.SCROLLING, this.updateThumb, this);
        this.cards = Array.from({ length: PuzzleProgress.DOGS }, (_, id) =>
            this.scroll.content.getChildByName("puppy_" + id));
        this.cards.forEach(card => {
            const clip = card.getChildByName("clip");
            const mask = clip.getComponent(Mask) ?? clip.addComponent(Mask);
            mask.type = Mask.Type.GRAPHICS_STENCIL;
            const g = clip.getComponent(Graphics);
            g.clear();
            g.roundRect(-142, -142, 284, 284, 28);
            g.fill();
        });
    }

    public onEnable(): void {
        this.refresh();
    }

    public refresh(): void {
        const data = GameDataManager.instance;
        const { count, flags } = data.getPuzzleState();
        const pieces = PuzzleProgress.count(flags);
        const seen = data.getAlbumSeen();
        this.focus = PuzzleProgress.currentDog(count);
        this.node.getChildByPath("progress/count").getComponent(Label).string = count + "/" + PuzzleProgress.DOGS;
        this.cards.forEach((card, i) => {
            card.getChildByPath("clip/photo").active = i < count;
            card.getChildByPath("clip/locked").active = i >= count;
            const badge = card.getChildByName("new");
            const current = i === count;
            badge.active = current || (i >= seen && i < count);
            badge.getChildByName("Text").getComponent(Label).string = current
                ? pieces + "/" + PuzzleProgress.TOTAL : "NEW";
        });
        data.markAlbumSeen(count);
    }

    public onLayout(): void {
        UIFit.fitBg(this.node, "bg");
        const area = UIFit.header(this.node, this.node.getChildByName("back"), this.node.getChildByName("title"));
        const cx = (area.left + area.right) / 2;
        this.node.getChildByName("progress").setPosition(cx, area.headerY - 175);
        const top = area.headerY - 260;
        const s = Math.min(1, (area.right - area.left) / 994);
        const height = Math.min(this.contentHeight, (top - area.bottom) / s);
        const y = top - height * s / 2;
        const view = this.scroll.node;
        view.setPosition(cx - 12 * s, y);
        view.setScale(s, s, 1);
        view.getComponent(UITransform).height = height;
        view.getChildByName("view").getComponent(UITransform).height = height;
        this.track.setPosition(cx + 483 * s, y);
        this.track.setScale(s, s, 1);
        this.track.getComponent(UITransform).height = height;
        this.thumb.getComponent(UITransform).height = height * height / this.contentHeight;
        this.scroll.stopAutoScroll();
        const offset = Math.max(0, Math.min(this.contentHeight - height, Math.floor(this.focus / 3) * 326 + 163 - height / 2));
        this.scroll.content.setPosition(0, height / 2 + offset);
        this.updateThumb();
    }

    private updateThumb(): void {
        const h = this.track.getComponent(UITransform).height;
        const offset = Math.max(0, Math.min(this.contentHeight - h, this.scroll.content.position.y - h / 2));
        this.thumb.setPosition(0, (h - this.thumb.getComponent(UITransform).height) / 2 - offset * h / this.contentHeight);
    }
}
