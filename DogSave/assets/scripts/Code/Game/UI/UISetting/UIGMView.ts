import { EDITOR, PREVIEW, BUILD } from "cc/env";
import { game, Button, EditBox, Label, Node, UITransform, native, sys } from "cc";
import { UIBaseView, UIView } from "../../../Module/UI/UIBaseView";
import { CacheManager } from "../../../Module/Player/CacheManager";
import { UILayerNames } from "../../../Module/UI/UILayerNames";
import { MsgBoxPara, UIMsgBoxWin } from "../UICommon/UIMsgBoxWin";
import { UIManager } from "../../../Module/UI/UIManager";
import { UIFit } from "../../../Module/UI/UIFit";
import { GameDataManager, ItemID } from "../../GameDataManager";
import { PuzzleProgress } from "../UIPuzzle/PuzzleProgress";
import type { UIPuzzleView } from "../UIPuzzle/UIPuzzleView";
import type { UIPuppyAlbumView } from "../UIPuzzle/UIPuppyAlbumView";
import type { UIGateView } from "../UIGate/UIGateView";

@UIView("UIGMView")
export class UIGMView extends UIBaseView {
    public static readonly PrefabPath = "ui/uiresult/prefabs/uiGMView";
    public getConstructor() { return UIGMView; }

    public static readonly editorPreview = !BUILD && (EDITOR || PREVIEW);

    public static allowed(): boolean {
        if (this.editorPreview) return true;
        if (!sys.isNative || sys.platform !== sys.Platform.ANDROID) return false;
        try {
            return native.reflection.callStaticMethod("com/cocos/game/AppActivity", "gmEnabled", "()Z") === true;
        } catch {
            return false;
        }
    }

    private panel: Node;
    private menu: Node;
    private level: EditBox;
    private quantity: EditBox;
    private status: Label;
    private levelStatus: Label;
    private current: Label;
    private stock: Label;
    private item: ItemID;

    public onCreate(): void {
        this.panel = this.node.getChildByName("panel");
        const child = (path: string) => this.panel.getChildByPath(path);
        this.menu = child("menu");
        this.level = child("level").getComponent(EditBox);
        this.quantity = child("quantity").getComponent(EditBox);
        this.status = child("status").getComponent(Label);
        this.levelStatus = child("levelStatus").getComponent(Label);
        this.current = child("current").getComponent(Label);
        this.stock = child("stock").getComponent(Label);
        const click = (path: string, fn: () => void) => child(path).on(Button.EventType.CLICK, fn, this);
        click("close", () => this.closeSelf());
        click("select", () => this.showMenu(!this.menu.active));
        click("jump", this.jump);
        click("grant", this.grant);
        click("unlockAlbum", this.unlockAlbum);
        click("clearCache", this.confirmClearCache);
        const retired = child("menu/item2");
        retired.active = false;
        const pitch = child("menu/item1").position.y - retired.position.y;
        this.menu.getComponent(UITransform).height -= pitch;
        this.menu.setPosition(0, this.menu.position.y + pitch / 2);
        child("menu/item1").setPosition(0, pitch);
        child("menu/item3").setPosition(0, 0);
        child("menu/item4").setPosition(0, -pitch);
        for (const id of [ItemID.RefreshLevelItem, ItemID.GoldenHammerItem, ItemID.UndoItem])
            click("menu/item" + id, () => this.choose(id));
    }

    public onEnable(): void {
        this.panel.active = UIGMView.allowed();
        if (!this.panel.active) {
            this.closeSelf();
            return;
        }
        UIFit.fitBg(this.node, "mask");
        this.level.string = String(GameDataManager.instance.mainLevel);
        this.current.string = "当前第 " + this.level.string + " 关";
        this.levelStatus.string = "仅本次运行有效";
        this.quantity.string = "1";
        this.choose(ItemID.RefreshLevelItem);
        this.refreshAlbumButton();
    }

    private showMenu(open: boolean): void {
        this.menu.active = open;
        for (const name of ["quantityTitle", "quantity", "grant", "status", "unlockAlbum", "clearCache"])
            this.panel.getChildByName(name).active = !open;
        this.panel.getChildByPath("select/arrow").getComponent(Label).string = open ? "▲" : "▼";
    }

    private choose(id: ItemID): void {
        this.item = id;
        const title = this.menu.getChildByPath("item" + id + "/Text").getComponent(Label).string;
        this.panel.getChildByPath("select/Text").getComponent(Label).string = title;
        this.showMenu(false);
        this.stock.string = "库存  " + GameDataManager.instance.GetItemNum(id);
        this.status.string = "";
    }

    private async jump(): Promise<void> {
        if (!UIGMView.allowed()) return;
        const data = GameDataManager.instance;
        const input = this.level.string.trim();
        if (!/^[1-9]\d*$/.test(input)) {
            this.levelStatus.string = "请输入正整数关卡号";
            return;
        }
        try {
            await data.LoadLevelConfig();
            if (!this.node?.activeInHierarchy) return;
            if (!data.setGMLevel(Number(input))) {
                this.levelStatus.string = "该关卡不存在";
                return;
            }
            UIManager.instance.getView<UIGateView>("UIGateView")?.refreshLevel();
            this.current.string = "当前第 " + input + " 关";
            this.levelStatus.string = "跳关成功，仅本次运行有效";
        } catch {
            this.levelStatus.string = "关卡加载失败";
        }
    }

    private confirmClearCache(): void {
        if (!UIGMView.allowed()) return;
        const prompt = new MsgBoxPara();
        prompt.content = "将删除全部本地存档，包括关卡、道具、图鉴和设置。清除后无法恢复。";
        prompt.cancelText = "取消";
        prompt.confirmText = UIGMView.editorPreview ? "确认清除" : "清除并重启";
        prompt.cancelCallback = win => win.closeSelf();
        prompt.confirmCallback = win => {
            win.closeSelf();
            if (!UIGMView.allowed() || !this.node?.activeInHierarchy) return;
            try {
                CacheManager.instance.clearAll();
            } catch (error) {
                console.error("GM clear cache failed", error);
                this.status.string = "缓存清除失败，请重试";
                return;
            }
            if (UIGMView.editorPreview) {
                this.status.string = "缓存已清除，当前预览继续运行";
                return;
            }
            game.restart();
        };
        UIManager.instance.openBox<UIMsgBoxWin, MsgBoxPara>(
            UIMsgBoxWin, UIMsgBoxWin.PrefabPath, prompt, null, null, null, UILayerNames.TipLayer
        );
    }

    private refreshAlbumButton(): void {
        const count = GameDataManager.instance.getAlbumCount();
        this.panel.getChildByPath("unlockAlbum/Text").getComponent(Label).string =
            (count === PuzzleProgress.DOGS ? "图鉴已全部解锁" : "解锁全部图鉴") +
            "  " + count + "/" + PuzzleProgress.DOGS;
    }

    private unlockAlbum(): void {
        if (!UIGMView.allowed()) return;
        const data = GameDataManager.instance;
        if (data.getAlbumCount() >= PuzzleProgress.DOGS) {
            this.status.string = "图鉴已全部解锁";
            return;
        }
        data.unlockAllAlbumGM();
        this.refreshAlbumButton();
        this.status.string = "全部图鉴已解锁并保存";
        const ui = UIManager.instance;
        ui.getView<UIGateView>("UIGateView", 1)?.refreshProgress();
        ui.getView<UIPuzzleView>("UIPuzzleView", 1)?.refresh();
        ui.getView<UIPuppyAlbumView>("UIPuppyAlbumView", 1)?.refresh();
    }

    private grant(): void {
        if (!UIGMView.allowed()) return;
        const data = GameDataManager.instance;
        const input = this.quantity.string.trim();
        const amount = Number(input);
        if (!/^[1-9]\d*$/.test(input) || data.GetItemNum(this.item) + amount > 2147483647) {
            this.status.string = "请输入有效的道具数量";
            return;
        }
        data.AddItemNum(this.item, amount);
        this.stock.string = "库存  " + data.GetItemNum(this.item);
        this.status.string = "已发放 " + amount + " 个道具";
    }
}
