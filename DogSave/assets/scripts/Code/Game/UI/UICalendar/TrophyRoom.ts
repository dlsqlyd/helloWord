import { Color, Graphics, instantiate, Label, Mask, Node, ScrollView, Sprite, SpriteFrame, UITransform, Vec2 } from "cc";
import { CalendarMath } from "./CalendarMath";

interface AwardCard
{
    background: Sprite;
    award: Sprite;
}

/** 每日挑战内的独立页面。只切换页面可见性，保留选中日期和月份。 */
export class TrophyRoom
{
    private static readonly YEAR_HEIGHT = 1496;
    private static readonly FOOTER_HEIGHT = 215;
    private viewHeight: number;
    private trackHeight: number;
    private contentHeight = 0;

    private readonly viewport: Node;
    private readonly scroll: ScrollView;
    private readonly list: Node;
    private readonly template: Node;
    private readonly normal: SpriteFrame;
    private readonly gold: SpriteFrame;
    private readonly track: Node;
    private readonly thumb: Node;
    private readonly footer: Node;
    private readonly years = new Map<number, {root: Node, cards: AwardCard[]}>();
    private thumbHeight = 0;

    /** 四格图标与奖杯共用一个点击区域。 */
    public static addEntryBadge(parent: Node): void
    {
        const badge = new Node("collection");
        badge.layer = parent.layer;
        badge.addComponent(UITransform).setContentSize(78, 68);
        badge.setScale(parent.worldScale.y / parent.worldScale.x, 1, 1);
        badge.setPosition(104, -64);
        parent.addChild(badge);
        const pen = badge.addComponent(Graphics);
        const disc = (y: number, radius: number, color: Color) => {
            pen.fillColor = color;
            pen.circle(0, y, radius);
            pen.fill();
        };
        disc(-3, 35, new Color(192, 110, 42));
        disc(0, 35, new Color(255, 248, 221));
        disc(0, 31, new Color(0, 125, 114));
        disc(2, 29, new Color(0, 174, 153));
        pen.fillColor = Color.WHITE;
        for (const x of [-16, 2])
            for (const y of [-15, 3])
                pen.roundRect(x, y, 14, 14, 3);
        pen.fill();
    }

    public constructor(
        private readonly root: Node,
        private readonly calendar: Node,
        private readonly trophies: Node[][],
        private readonly months: string[],
    )
    {
        this.template = root.getChildByName("card");
        this.normal = this.template.getComponent(Sprite).spriteFrame;
        this.gold = root.getChildByName("card_lit").getComponent(Sprite).spriteFrame;
        this.viewport = root.getChildByName("viewport");
        const {width, height} = this.viewport.getComponent(UITransform);
        this.viewHeight = height;
        this.trackHeight = height - 100;
        this.viewport.addComponent(Mask).type = Mask.Type.GRAPHICS_RECT;
        this.list = this.makeNode(this.viewport, "years", width, height);
        this.list.getComponent(UITransform).setAnchorPoint(0.5, 1);
        this.list.setPosition(0, height / 2);
        this.scroll = this.viewport.addComponent(ScrollView);
        this.scroll.horizontal = false;
        this.scroll.vertical = true;
        this.scroll.brake = 0.64;
        this.scroll.content = this.list;

        this.footer = this.makeNode(this.list, "instructions", 1130, TrophyRoom.FOOTER_HEIGHT);
        this.text(this.footer, "Complete every daily challenge", 31, 54);
        this.text(this.footer, "in a month to earn its trophy.", -30, 54);

        this.track = this.makeNode(this.root, "scroll_track", 10, this.trackHeight);
        this.track.addComponent(Graphics);
        this.thumb = this.makeNode(this.track, "thumb", 10, 1);
        this.thumb.addComponent(Graphics);
        this.viewport.on(ScrollView.EventType.SCROLLING, this.updateThumb, this);
    }

    public get isOpen(): boolean { return this.root.active; }

    public layout(left: number, right: number, top: number, bottom: number): void
    {
        const offset = this.isOpen ? this.scroll.getScrollOffset().y : 0;
        const size = this.viewport.getComponent(UITransform);
        const scale = Math.min(1, (right - left) / size.width);
        const x = (left + right) / 2;
        const y = (top + bottom) / 2;
        this.viewHeight = Math.max(1, (top - bottom) / scale);
        this.viewport.setScale(scale, scale, 1);
        this.viewport.setPosition(x, y);
        size.setContentSize(size.width, this.viewHeight);

        this.trackHeight = Math.max(10, this.viewHeight - 100);
        this.track.setScale(scale, scale, 1);
        this.track.setPosition(x + 594 * scale, y);
        this.track.getComponent(UITransform).setContentSize(10, this.trackHeight);
        const base = this.track.getComponent(Graphics);
        base.clear();
        base.fillColor = new Color(210, 145, 71, 60);
        base.roundRect(-5, -this.trackHeight / 2, 10, this.trackHeight, 5);
        base.fill();
        if (this.isOpen) this.layoutList(offset);
    }

    public open(selectedYear: number, today: Date, done: Set<string>): void
    {
        const latest = CalendarMath.fromIndex(CalendarMath.indexOfDate(today)).year;
        const count = latest - CalendarMath.START_YEAR + 1;
        for (const [year, section] of this.years) section.root.active = year <= latest;
        this.contentHeight = count * TrophyRoom.YEAR_HEIGHT + TrophyRoom.FOOTER_HEIGHT;

        // 最新年份排在前面。每次从日历进入时按同一份完成记录刷新两态。
        for (let year = latest; year >= CalendarMath.START_YEAR; --year)
        {
            const {root, cards} = this.years.get(year) ?? this.buildYear(year);
            root.setPosition(0, -(latest - year) * TrophyRoom.YEAR_HEIGHT);
            cards.forEach(({ background, award }, index) => {
                const lit = CalendarMath.monthDone(year, index + 1, today, done);
                background.spriteFrame = lit ? this.gold : this.normal;
                award.spriteFrame = this.trophies[index][lit ? 1 : 0].getComponent(Sprite).spriteFrame;
            });
        }
        this.calendar.active = false;
        this.root.active = true;
        this.layoutList((latest - selectedYear) * TrophyRoom.YEAR_HEIGHT);
    }

    private layoutList(offset: number): void
    {
        // 单年能完整放下时，说明文字贴近安全区下沿。其余情况跟随最后一排奖杯滚动。
        this.scroll.stopAutoScroll();
        const height = Math.max(this.contentHeight, this.viewHeight);
        const maxOffset = height - this.viewHeight;
        this.list.getComponent(UITransform).setContentSize(this.viewport.getComponent(UITransform).width, height);
        this.list.setPosition(0, this.viewHeight / 2);
        this.footer.setPosition(0, -height + TrophyRoom.FOOTER_HEIGHT / 2);
        this.track.active = maxOffset > 0;
        if (!this.track.active) return;

        this.thumbHeight = Math.min(this.trackHeight, Math.max(100, this.trackHeight * this.viewHeight / height));
        const bar = this.thumb.getComponent(Graphics);
        bar.clear();
        bar.fillColor = new Color(207, 128, 44, 185);
        bar.roundRect(-5, -this.thumbHeight / 2, 10, this.thumbHeight, 5);
        bar.fill();

        this.scroll.scrollToOffset(new Vec2(0, Math.max(0, Math.min(maxOffset, offset))), 0);
        this.updateThumb();
    }

    public close(): void
    {
        if (!this.isOpen) return;
        this.scroll.stopAutoScroll();
        this.root.active = false;
        this.calendar.active = true;
    }

    private buildYear(year: number)
    {
        const section = this.makeNode(this.list, String(year), 1160, TrophyRoom.YEAR_HEIGHT);
        section.getComponent(UITransform).setAnchorPoint(0.5, 1);
        const heading = this.text(section, String(year), -53, 82);
        heading.color = new Color(142, 64, 20);
        const rule = section.addComponent(Graphics);
        rule.fillColor = new Color(225, 155, 77, 190);
        for (const side of [-1, 1])
        {
            rule.roundRect(side * 231 - 72, -55, 144, 5, 2.5);
            rule.circle(side * 139, -52.5, 7);
        }
        rule.fill();

        const cards: AwardCard[] = [];
        for (let i = 0; i < 12; i++)
        {
            const card = instantiate(this.template);
            const month = this.months[i];
            card.name = month;
            card.setPosition((i % 3 - 1) * 382, -274 - Math.floor(i / 3) * 342);
            const caption = card.getChildByName("month").getComponent(Label);
            caption.string = month[0] + month.slice(1).toLowerCase();
            const award = card.getChildByName("award").getComponent(Sprite);
            award.trim = false;
            const background = card.getComponent(Sprite);
            cards.push({ background, award });
            section.addChild(card);
            card.active = true;
        }
        const block = {root: section, cards};
        this.years.set(year, block);
        return block;
    }

    private updateThumb(): void
    {
        const max = this.scroll.getMaxScrollOffset().y;
        const progress = max > 0 ? Math.max(0, Math.min(1, this.scroll.getScrollOffset().y / max)) : 0;
        this.thumb.setPosition(0, (0.5 - progress) * (this.trackHeight - this.thumbHeight));
    }

    private text(parent: Node, value: string, y: number, size: number): Label
    {
        const line = instantiate(this.template.getChildByName("month"));
        line.name = "text";
        line.setPosition(0, y);
        line.getComponent(UITransform).setContentSize(1130, size * 1.4);
        const label = line.getComponent(Label);
        label.fontSize = size;
        label.lineHeight = Math.round(size * 1.16);
        label.string = value;
        parent.addChild(line);
        return label;
    }

    private makeNode(parent: Node, name: string, width: number, height: number): Node
    {
        const node = new Node(name);
        node.layer = parent.layer;
        node.addComponent(UITransform).setContentSize(width, height);
        parent.addChild(node);
        return node;
    }
}
