import { Button, Color, Label, Node, Sprite, UITransform } from "cc";
import { UIFit } from "../../../Module/UI/UIFit";
import { IOnCreate } from "../../../Module/UI/IOnCreate";
import { IOnDisable } from "../../../Module/UI/IOnDisable";
import { IOnEnable } from "../../../Module/UI/IOnEnable";
import { UIBaseView, UIView } from "../../../Module/UI/UIBaseView";
import { UIManager } from "../../../Module/UI/UIManager";
import { UIGameMainView } from "../UIGameMain/UIGameMainView";
import { UIToast } from "../UICommon/UIToast";
import { TrophyRoom } from "./TrophyRoom";
import { CalendarMath, DayState } from "./CalendarMath";
import { BattleMode, GameDataManager } from "../../GameDataManager";
import { SoundManager } from "../../../Module/Resource/SoundManager";
import { I18NKey } from "../../../Module/Const/I18NKey";
import { LangType } from "../../../Module/Const/LangType";
import { I18NManager } from "../../../Module/I18N/I18NManager";
import { I18nLabelBinder } from "../../../Module/I18N/I18nLabelBinder";

// ---------------------------------------------------------------------------
// 日历界面（每日挑战日历）
// ---------------------------------------------------------------------------
// 版式来自原生 1080x1920 的效果图（`screens/07-daily-challenge.png`），
// 预制体由 `uicalendar_src/gen_prefab2.py` 生成，
// 结构校验 + 离线渲染见 `uicalendar_src/preview_prefab2.py`，
// 量测口径见 `uicalendar_src/cal2_lib.py` 文件头。
//
// ## 结构
//
//   整屏页，根下 `bg` + `content` —— 和设置界面（mask + panel，命中 PopupAnim 判据）
//   不一样，本界面**故意不挂 PopupAnim**。
//   ⚠️ 名字是 `bg` 而不是 `mask`：以后真要加弹出动画，PopupAnim 的 dimNames 里有 `bg`，
//      会先命中它，把整屏底色当成底板去缩放，内容反而不动。要加就先把 `bg` 改名。
//
//   标题牌和开始按钮是**美术字**（资源包里就是烘好文字的整图），所以那两处没有 Label。
//   月份/星期/日期必须是 Label —— 内容随翻页变。
//
// ## 42 个格子是常驻的
//
//   翻页范围从首个活动月到当月。翻页只改数字/颜色/尺寸/位置/active，
//   不 destroy/instantiate —— 每翻一次建 42 个节点在低端机上有可感知的卡顿，
//   而且节点一换，上一页挂的监听很容易残留。
//
// ## 5 行 / 6 行两档几何
//
//   预制体按 6 行（格高 98 / 行距 106）烘，`applyGridLayout()` 在每次 render 时
//   按 `CalendarMath.usedRows()` 选档：5 行及以下切回 roomy（106 / 121.5，和效果图 1:1）。
//   **第 0 行位置固定**，只改行距和格高 —— 否则翻页时数字会整体跳。
//
// ## 五种状态
//
//   用户要的五种：选中 / 未到期 / 到期未完成 / 到期可以完成 / 到期已经完成。
//   实现上拆成**两层**（理由见 CalendarMath.ts 里 DayState 的注释）：
//
//     底板（四选一，由 CalendarMath.stateOf 决定）
//       Locked  未到期      薄荷白底 + 灰字
//       Missed  到期未完成  薄荷白底 + 近黑字
//       Ready   到期可以完成 绿色块 + 白字（字号大一档 55 vs 46，效果图就是这样）
//       Done    到期已经完成 浅绿块 + 深绿对勾（贴图自带，格子里没有数字）
//
//     叠加层（与底板正交）
//       Selected 选中       金色描边环，叠在任意底板之上
//
//   这样"选中的已完成日"仍然是浅绿底 + 对勾 + 金环，不会因为被选中就丢掉完成的样子。
//
// ## 月度奖杯
//
//   `content/banner/trophy` 下常驻 24 个节点（12 个月 x lit/unlit），同时只亮一个。
//   点不点亮由 `CalendarMath.monthDone()` 决定：整月过完 + 每天都做过。
//   ⚠️ 24 个节点是**预制体里就有**的，不是运行时 load —— 图集在 bundle
//      `ui_uicalendar` 里，运行时按路径加载要先 loadBundle，翻页时异步换图会闪。
//
// ## 哪些是真接通的
//
//   返回        关掉自己（closeSelf）
//   左右箭头    当月隐藏下一月，首月禁用上一月。翻月会清掉选中（见 syncSelectionToMonth）
//   日期格      单选，**不能取消**（点同一格不生效）—— 选中即 `GameDataManager.curSelectDate`
//   开始今日挑战 校验选中日状态后打开关卡界面（工程里没有"每日挑战"玩法，走的是普通关卡）
//
// ## 数据归属
//
//   完成数据**不在本界面**：`GameDataManager` 持有 `_dailyDone`，
//   打开本界面时 `LoadDailyProgress()` 从 `CacheKeys.DailyDone` 解析一次，
//   打赢后由 `GameDataManager.FinishLevel()` → `MarkDailyDone()` 落盘。
//   这里只通过 `GetDailyDone()` 读来渲染，**不写**。
//
//   以前这里自己也 parse 一份 `_done`，还在 onEnable 里 `setDayDone(today, true)`
//   —— 打开一次日历就把今天记成已完成，存档直接被污染。
//
// ## 待定
//
//   · 选中之后做什么：工程里没有"每日挑战内容"，所以选中只记在 `curSelectDate`
//     上（`onClickStart` 用它开一局），对外留了 `onDaySelected` 回调。
//   · 要不要"回到今天"：`jumpToToday()` 已经写好，但**没有挂按钮**（产品决策）。
export class UICalendarView extends UIBaseView implements IOnCreate, IOnEnable, IOnDisable
{
    public static readonly PrefabPath: string = "ui/uicalendar/prefabs/uiCalendarView";

    /** 已完成的格子里要不要保留日期数字。效果图里是不保留（只有对勾） */
    public static readonly SHOW_NUMERAL_WHEN_DONE: boolean = false;

    private static readonly PATH_MONTH: string = "content/month_label/Text";
    private static readonly PATH_ARROW_PREV: string = "content/panel/arrow_prev";
    private static readonly PATH_ARROW_NEXT: string = "content/panel/arrow_next";
    private static readonly PATH_BACK: string = "content/btn_back";
    private static readonly PATH_START: string = "content/btn_start";
    private static readonly PATH_TROPHY: string = "content/banner/trophy";

    /** `content/panel/grid/cell_{i}` 和它下面四个子节点 */
    private static readonly PATH_CELL: string = "content/panel/grid/cell_";
    private static readonly PATH_NUMERAL: string = "/Text";
    private static readonly PATH_PLATE_TODAY: string = "/today";
    private static readonly PATH_PLATE_DONE: string = "/done";
    private static readonly PATH_SEL: string = "/sel";

    // ---- 版面常量（和 gen_prefab2.py / cal2_lib.py 一致）----
    /** 日期格容器 `grid` 节点的中心（屏幕 px）。预制体里烘死的，运行时不改 */
    private static readonly GRID_CY: number = CalendarMath.ROW0_CY
        + CalendarMath.PITCH_ROOMY * 2.5;
    private static readonly COL0: number = 125.4;
    private static readonly COL_PITCH: number = 138.9;
    private static readonly PANEL_CX: number = 540;

    private static readonly CELL_W: number = 123.4;
    private static readonly SEL_W: number = 131;
    private static readonly SEL_H: number = 93;

    /** 横幅上方使用三字母英文月份，如 DEC 2026。 */
    private static readonly MONTH_NAMES_EN: string[] = [
        "JAN", "FEB", "MAR", "APR", "MAY", "JUN",
        "JUL", "AUG", "SEP", "OCT", "NOV", "DEC",
    ];

    /** 字号：设计稿量测（数字高 10mock px -> 52） */
    private static readonly FONT_DAY: number = 52;
    private static readonly FONT_TODAY: number = 52;

    // 文字颜色，和 gen_prefab2.py / preview_prefab2.py 保持一致
    private static readonly C_READY: Color = new Color(255, 255, 255, 255);
    private static readonly C_LOCKED: Color = new Color(137, 109, 83, 255);
    private static readonly C_MISSED: Color = new Color(96, 44, 20, 255);
    /** 今天格的数字描边。⚠️ 只比底色深一档 —— 效果图外沿最暗 (41,159,46)，底色 (48,176,53)。
     *  原来是 (4,110,20)，一圈近黑绿，55 号字下会把「0」的内孔糊死。 */
    private static readonly C_OL_TODAY: Color = new Color(38, 155, 44, 255);
    /** 普通日期数字的奶油描边 */
    private static readonly C_OL_DAY: Color = new Color(255, 247, 232, 255);
    private static readonly C_ARROW_ON: Color = new Color(255, 255, 255, 255);
    private static readonly C_ARROW_OFF: Color = new Color(150, 150, 150, 255);

    // ---- 节点 ----
    private _monthLabel: Label = null;
    private _arrowPrev: Button = null;
    private _arrowNext: Button = null;
    private _btnBack: Button = null;
    private _btnStart: Button = null;
    private _calendarParts: { node: Node, x: number, y: number }[];

    /** 星期表头 7 个 Label 的静态文案绑定（预制体由 gen_prefab.py 生成，不能塞组件） */
    private _i18n: I18nLabelBinder = null;

    private _cellNodes: Node[] = null;          // 42
    private _cellButtons: Button[] = null;      // 42
    private _cellNumerals: Label[] = null;      // 42
    private _cellToday: Node[] = null;          // 42
    private _cellDone: Node[] = null;           // 42
    private _cellSel: Node[] = null;            // 42

    /** 布局要改尺寸的四个 UITransform（cell / today / done / sel），和 _cellNodes 同序 */
    private _cellTrans: UITransform[] = null;
    private _todayTrans: UITransform[] = null;
    private _doneTrans: UITransform[] = null;
    private _selTrans: UITransform[] = null;

    /** [月份 0..11][0=unlit, 1=lit] */
    private _trophyNodes: Node[][] = [];
    private _room: TrophyRoom;
    private _btnTrophy: Button;
    private _btnRoomBack: Button;

    // ---- 监听（onDisable 要用同一份引用摘掉，所以存起来而不是现场 new）----
    private _cellHandlers: (() => void)[] = null;
    private _arrowHandlers: (() => void)[] = null;
    private _btnHandlers: (() => void)[] = null;

    // ---- 数据 ----
    private _monthIndex: number = 0;
    private _today: Date = null;
    private _selectedKey: string = null;
    /** 当前月 42 个格子里的日期（null = 不属于本月） */
    private _gridDays: (number | null)[] = null;

    /**
     * 完成集合**不在这里存**。
     *
     * 它归 `GameDataManager` 所有（`LoadDailyProgress` / `GetDailyDone` / `MarkDailyDone`），
     * 这里每次用到时现取。原先界面自己也 parse 一份 `_done`，于是「缓存 / 界面副本 /
     * GameDataManager 里再 parse 的一份」三份数据互相覆盖 —— 再加上 onEnable 里那句
     * `setDayDone(today, true)`，每开一次日历就把今天记成已完成。
     */
    private get dailyDone(): Set<string>
    {
        return GameDataManager.instance.GetDailyDone();
    }

    private _openingGame: boolean = false;

    /**
     * 选中某一天时触发。没有消费方（工程里没有每日挑战内容），
     * 留给以后接"选中后显示当天任务"用。
     */
    public onDaySelected: (date: Date, state: DayState) => void = null;

    public getConstructor()
    {
        return UICalendarView;
    }

    // -----------------------------------------------------------------------
    // 生命周期
    // -----------------------------------------------------------------------

    public onCreate()
    {
        this._monthLabel = this.findLabel(UICalendarView.PATH_MONTH);
        this._arrowPrev = this.findButton(UICalendarView.PATH_ARROW_PREV);
        this._arrowNext = this.findButton(UICalendarView.PATH_ARROW_NEXT);
        this._btnBack = this.findButton(UICalendarView.PATH_BACK);
        this._btnStart = this.findButton(UICalendarView.PATH_START);
        // 保留预制体原始坐标，反复调整窗口大小时不累积位移或缩放。
        this._calendarParts = ["month_label", "banner", "panel"].map(name => {
            const node = this.findNode("content/" + name);
            return { node, x: node.position.x, y: node.position.y };
        });

        this._cellNodes = [];
        this._cellButtons = [];
        this._cellNumerals = [];
        this._cellToday = [];
        this._cellDone = [];
        this._cellSel = [];
        this._cellTrans = [];
        this._todayTrans = [];
        this._doneTrans = [];
        this._selTrans = [];
        this._cellHandlers = [];
        this._gridDays = new Array(CalendarMath.CELL_COUNT);

        for (let i = 0; i < CalendarMath.CELL_COUNT; i++)
        {
            const base = `${UICalendarView.PATH_CELL}${i}`;
            const cell = this.findNode(base);
            const today = this.findNode(base + UICalendarView.PATH_PLATE_TODAY);
            const done = this.findNode(base + UICalendarView.PATH_PLATE_DONE);
            const sel = this.findNode(base + UICalendarView.PATH_SEL);

            this._cellNodes.push(cell);
            this._cellButtons.push(cell != null ? cell.getComponent(Button) : null);
            this._cellNumerals.push(this.findLabel(base + UICalendarView.PATH_NUMERAL));
            this._cellToday.push(today);
            this._cellDone.push(done);
            this._cellSel.push(sel);

            this._cellTrans.push(cell != null ? cell.getComponent(UITransform) : null);
            this._todayTrans.push(today != null ? today.getComponent(UITransform) : null);
            this._doneTrans.push(done != null ? done.getComponent(UITransform) : null);
            this._selTrans.push(sel != null ? sel.getComponent(UITransform) : null);

            // 闭包捕获 i，不能直接用循环变量
            this._cellHandlers.push(() => this.onClickCell(i));
            this._gridDays[i] = null;
        }

        const trophyRoot = this.findNode(UICalendarView.PATH_TROPHY);
        for (let month = 1; month <= 12; month++)
        {
            const prefix = `m${this.pad2(month)}`;
            this._trophyNodes.push([
                this.findChild(trophyRoot, `${prefix}_unlit`),
                this.findChild(trophyRoot, `${prefix}_lit`),
            ]);
        }

        this._btnTrophy = trophyRoot.getComponent(Button);
        TrophyRoom.addEntryBadge(trophyRoot);
        this._btnRoomBack = this.findButton("trophy_room/btn_back");
        this._room = new TrophyRoom(this.findNode("trophy_room"), this.findNode("content"),
            this._trophyNodes, UICalendarView.MONTH_NAMES_EN);

        this._arrowHandlers = [
            () => this.onClickPrevMonth(),
            () => this.onClickNextMonth(),
        ];
        this._btnHandlers = [
            () => this.onClickBack(),
            () => this.onClickStart(),
        ];

        // 星期表头：中文「日一二三四五六」/ 英文单字母 S M T W T F S
        this._i18n = new I18nLabelBinder(this.node, [
            { path: "content/panel/week/chip_0/Text", key: I18NKey.Calendar_Week_Sun },
            { path: "content/panel/week/chip_1/Text", key: I18NKey.Calendar_Week_Mon },
            { path: "content/panel/week/chip_2/Text", key: I18NKey.Calendar_Week_Tue },
            { path: "content/panel/week/chip_3/Text", key: I18NKey.Calendar_Week_Wed },
            { path: "content/panel/week/chip_4/Text", key: I18NKey.Calendar_Week_Thu },
            { path: "content/panel/week/chip_5/Text", key: I18NKey.Calendar_Week_Fri },
            { path: "content/panel/week/chip_6/Text", key: I18NKey.Calendar_Week_Sat },
        ], () => this.render());
    }

    public onEnable()
    {
        this._openingGame = false;

        // ⚠️ 每次打开都重新取"今天"：游戏挂后台过了零点再回来，
        //    缓存里的旧日期会让今天还停在昨天，整页状态全错。
        this._today = CalendarMath.startOfDay(new Date());

        // 每日进度**只在打开界面时解析一次**，数据放在 GameDataManager 里，界面不留副本。
        //
        // ⚠️ 这里**绝对不能**再顺手把今天标成已完成。原来有一句
        //    `this.setDayDone(this._today, true)`：玩家只是打开看了一眼日历，
        //    今天就永久变成"已完成"—— 存档被污染，月度全勤判定也永远差一天。
        const gd = GameDataManager.instance;
        gd.LoadDailyProgress();

        this._monthIndex = CalendarMath.indexOfDate(this._today);

        // 默认选中今天（需求：第一次进来就选中今天，而不是整页没有选中项）
        this._selectedKey = CalendarMath.dateKey(this._today);
        gd.curSelectDate = this._today;

        this._i18n?.enable();
        this.render();
        this.bindButtons();
    }

    public onLayout(): void
    {
        UIFit.fitBg(this.node, "bg");
        const title = this.findNode("content/title_plaque");
        const { left, right, headerY, playY, bottom, margin } = UIFit.header(this.node, this._btnBack.node, title);
        UIFit.header(this.node, this._btnRoomBack.node, this.findNode("trophy_room/title"));
        const width = right - left;
        const center = (left + right) / 2;
        const bodyTop = headerY - title.getComponent(UITransform).height / 2 - margin;
        this._room.layout(left, right, bodyTop, bottom);

        const play = this._btnStart.node;
        play.setPosition(center, playY);
        const bodyBottom = playY + play.getComponent(UITransform).height / 2 + margin;
        const available = Math.max(1, bodyTop - bodyBottom);

        // 日期、横幅和月份等比缩放。宽度计入两侧翻页按钮的完整热区，保留与日期格的间隔。
        const [month, , panel] = this._calendarParts;
        const arrow = this._arrowPrev.node;
        const boardWidth = 2 * Math.abs(arrow.position.x) + arrow.getComponent(UITransform).width;
        const top = month.y + month.node.getComponent(UITransform).height / 2;
        const height = top - panel.y + panel.node.getComponent(UITransform).height / 2;
        const scale = Math.min(1, width / boardWidth, available / height);
        const boardTop = bodyTop - (available - height * scale) * 0.4;
        for (const part of this._calendarParts)
        {
            part.node.setScale(scale, scale, 1);
            part.node.setPosition(center + part.x * scale, boardTop - (top - part.y) * scale);
        }
    }

    public onDisable()
    {
        this._room.close();
        this.unbindButtons();
        this._i18n?.disable();
        this._openingGame = false;
    }

    // -----------------------------------------------------------------------
    // 对外
    // -----------------------------------------------------------------------

    /** 当前显示的年 / 月 */
    public get year(): number
    {
        return CalendarMath.fromIndex(this._monthIndex).year;
    }

    public get month(): number
    {
        return CalendarMath.fromIndex(this._monthIndex).month;
    }

    /** 当前选中日，没选中返回 null */
    public getSelectedDate(): Date
    {
        if (this._selectedKey == null) return null;
        const p = this._selectedKey.split("-");
        return new Date(Number(p[0]), Number(p[1]) - 1, Number(p[2]));
    }

    public isSelected(date: Date): boolean
    {
        return date != null && this._selectedKey === CalendarMath.dateKey(date);
    }

    /**
     * 某一天的底板状态（Locked / Missed / Ready / Done）。
     * 「选中」是叠在上面的环，用 `isSelected()` 查，不在这里返回。
     */
    public getCellState(date: Date): DayState
    {
        if (date == null) return DayState.Empty;
        // onEnable 之前 `_today` 还是 null，直接传进 stateOf 会在 startOfDay 里崩
        const today = this._today != null ? this._today : CalendarMath.startOfDay(new Date());
        return CalendarMath.stateOf(date.getFullYear(), date.getMonth() + 1, date.getDate(),
                                    today, this.dailyDone);
    }

    /** 当前显示月份的月度奖杯是否已点亮 */
    public isTrophyLit(): boolean
    {
        const today = this._today != null ? this._today : CalendarMath.startOfDay(new Date());
        return CalendarMath.monthDone(this.year, this.month, today, this.dailyDone);
    }

    /** 翻页与选日共用本次打开日历时的本地日期。 */
    private get latestMonthIndex(): number
    {
        return CalendarMath.indexOfDate(this._today ?? new Date());
    }

    /** 跳到指定月份（超出区间会被夹到边界） */
    public jumpToMonth(year: number, month: number): void
    {
        const idx = Math.min(this.latestMonthIndex, CalendarMath.clampIndex(CalendarMath.monthIndex(year, month)));
        if (idx === this._monthIndex) return;
        this._monthIndex = idx;
        this.syncSelectionToMonth();
        this.render();
    }

    /** 回到"今天"所在的月份并选中今天。目前没有按钮入口（产品决策，见文件头） */
    public jumpToToday(): void
    {
        this._today = CalendarMath.startOfDay(new Date());
        this._monthIndex = CalendarMath.indexOfDate(this._today);
        this._selectedKey = CalendarMath.dateKey(this._today);
        GameDataManager.instance.curSelectDate = this._today;
        this.render();
    }

    /**
     * 翻月之后校正选中项。
     *
     * ⚠️ 不校正的话，选中环会跟着上一页的日期一起消失，但 `_selectedKey` /
     *    `curSelectDate` 还停在**另一个月**那一天 —— 玩家看着 12 月、按「开始挑战」，
     *    实际开的是 11 月 4 日那局，赢了还会把 11-04 记成已完成。界面上一格都没选中，
     *    数据却动了，这是最难查的一类问题。
     *
     * 所以：选中日不在当前月就清空，让「开始挑战」走"请先选择日期"那条分支。
     */
    private syncSelectionToMonth(): void
    {
        if (this._selectedKey == null) return;

        const y = this.year;
        const m = this.month;
        const prefix = `${y}-${this.pad2(m)}-`;
        if (this._selectedKey.indexOf(prefix) === 0) return;

        this._selectedKey = null;
        GameDataManager.instance.curSelectDate = null;
    }

    // -----------------------------------------------------------------------
    // 渲染
    // -----------------------------------------------------------------------

    private render(): void
    {
        const year = this.year;
        const month = this.month;

        // 年月位于狗头上方，箭头在日历两侧。
        if (this._monthLabel != null)
        {
            const i18n = I18NManager.instance;
            if (i18n != null && i18n.curLangType === LangType.English)
            {
                this._monthLabel.string = `${UICalendarView.MONTH_NAMES_EN[month - 1]} ${year}`;
            }
            else
            {
                this._monthLabel.string = i18n != null
                    ? i18n.tf(I18NKey.Calendar_Month_Format, year, month)
                    : `${year}年${month}月`;
            }
        }

        this._gridDays = CalendarMath.buildMonth(year, month);
        this.applyGridLayout(CalendarMath.usedRows(year, month));
        this.renderCells();
        this.refreshTrophy();
        this.refreshArrows();
    }

    /**
     * 按行数重排 42 个格子。
     *
     * 只改位置和高度，不改结构 —— 42 个格子和它们的四个子节点永远是同一批。
     * 第 0 行固定在 `CalendarMath.ROW0_CY`，所以 5 行 / 6 行翻页时数字不会上下跳。
     *
     * 格子的父节点是 `grid`，它的中心烘在 `GRID_CY`（按 roomy 算的），运行时不移动；
     * 所以这里用"屏幕 y -> grid 局部 y"换算，而不是直接写死局部坐标。
     */
    private applyGridLayout(rows: number): void
    {
        const layout = CalendarMath.gridLayout(rows);
        const selH = Math.round(UICalendarView.SEL_H * layout.cellH / CalendarMath.CELL_H_ROOMY);

        for (let i = 0; i < CalendarMath.CELL_COUNT; i++)
        {
            const r = Math.floor(i / CalendarMath.COLS);
            const c = i % CalendarMath.COLS;

            const cell = this._cellNodes[i];
            if (cell != null)
            {
                cell.setPosition(UICalendarView.COL0 + UICalendarView.COL_PITCH * c
                                 - UICalendarView.PANEL_CX,
                                 UICalendarView.GRID_CY
                                 - (CalendarMath.ROW0_CY + layout.pitch * r));
            }

            this.setSize(this._cellTrans[i], UICalendarView.CELL_W, layout.cellH);
            this.setSize(this._todayTrans[i], UICalendarView.CELL_W, layout.cellH);
            this.setSize(this._doneTrans[i], UICalendarView.CELL_W, layout.cellH);
            this.setSize(this._selTrans[i], UICalendarView.SEL_W, selH);
        }
    }

    private setSize(t: UITransform, w: number, h: number): void
    {
        if (t == null) return;
        if (t.width === w && t.height === h) return;
        t.setContentSize(w, h);
    }

    private renderCells(): void
    {
        for (let i = 0; i < CalendarMath.CELL_COUNT; i++)
        {
            this.renderCell(i);
        }
    }

    private renderCell(index: number): void
    {
        const cell = this._cellNodes[index];
        if (cell == null) return;

        const year = this.year;
        const month = this.month;

        // 整行都没有日期的行（5 行月份的第 6 行）整行藏掉；
        // 行内的留白格（月初那几个空格）保留 —— 效果图里它们是画着的。
        const row = Math.floor(index / CalendarMath.COLS);
        if (row >= CalendarMath.usedRows(year, month))
        {
            cell.active = false;
            return;
        }
        cell.active = true;

        const numeral = this._cellNumerals[index];
        const plateToday = this._cellToday[index];
        const plateDone = this._cellDone[index];
        const sel = this._cellSel[index];

        const day = this._gridDays[index];
        if (day == null)
        {
            // 月末的留白格不画（设计稿 31 号后面的 SAT/SUN 是空的），月初的留白格保留。
            const lastIndex = CalendarMath.firstWeekday(year, month)
                + CalendarMath.daysInMonth(year, month) - 1;
            if (index > lastIndex)
            {
                cell.active = false;
                return;
            }
            if (numeral != null) numeral.node.active = false;
            if (plateToday != null) plateToday.active = false;
            if (plateDone != null) plateDone.active = false;
            if (sel != null) sel.active = false;
            return;
        }

        const state = CalendarMath.stateOf(year, month, day, this._today, this.dailyDone);

        if (plateToday != null) plateToday.active = state === DayState.Ready;
        if (plateDone != null) plateDone.active = state === DayState.Done;

        if (numeral != null)
        {
            numeral.string = `${day}`;
            // Done 的贴图自带对勾，数字要让位；想保留数字改 SHOW_NUMERAL_WHEN_DONE
            numeral.node.active = state !== DayState.Done
                || UICalendarView.SHOW_NUMERAL_WHEN_DONE;

            const ready = state === DayState.Ready;
            numeral.fontSize = ready ? UICalendarView.FONT_TODAY : UICalendarView.FONT_DAY;
            numeral.color = ready ? UICalendarView.C_READY
                : state === DayState.Locked ? UICalendarView.C_LOCKED
                    : UICalendarView.C_MISSED;

            // 今天的白字带深绿描边（效果图就是这样，否则压在绿块上边缘发糊）。
            // ⚠️ 预制体里是关着的，只有 Ready 打开 —— 灰字/黑字加绿描边会很脏。
            // 深色数字带奶油描边（设计稿就是这样）；今天的白字压在青绿块上，不要描边。
            numeral.enableOutline = !ready;
            if (!ready)
            {
                numeral.outlineColor = UICalendarView.C_OL_DAY;
                numeral.outlineWidth = 3;
            }
        }

        if (sel != null)
        {
            // 设计稿里今天格就是一块青绿 + 白字，没有选中环；
            // 选中环只在玩家点了别的日期时出现。
            sel.active = this._selectedKey != null
                && this._selectedKey === CalendarMath.dayKey(year, month, day)
                && state !== DayState.Ready;
        }
    }

    /** 24 个奖杯节点里只点亮当前月、对应状态的那一个 */
    private refreshTrophy(): void
    {
        const month = this.month - 1;
        const state = this.isTrophyLit() ? 1 : 0;
        this._trophyNodes.forEach((pair, index) => {
            pair.forEach((trophy, trophyState) => {
                if (trophy != null)
                {
                    trophy.active = index === month && trophyState === state;
                }
            });
        });
    }

    private refreshArrows(): void
    {
        this.setArrowEnabled(this._arrowPrev, this._monthIndex > CalendarMath.START_INDEX);
        if (this._arrowNext != null)
        {
            this._arrowNext.node.active = this._monthIndex < this.latestMonthIndex;
        }
    }

    /** 首个活动月保留左箭头并置灰，避免翻出有效日期范围。 */
    private setArrowEnabled(btn: Button, on: boolean): void
    {
        if (btn == null) return;
        btn.interactable = on;
        // 图标比点击区域小，置灰作用于按钮的显示目标。
        const sp = btn.target.getComponent(Sprite);
        if (sp != null) sp.color = on ? UICalendarView.C_ARROW_ON : UICalendarView.C_ARROW_OFF;
    }

    // -----------------------------------------------------------------------
    // 按钮
    // -----------------------------------------------------------------------

    private bindButtons()
    {
        this.unbindButtons();

        for (let i = 0; i < this._cellButtons.length; i++)
        {
            const btn = this._cellButtons[i];
            if (btn == null) continue;
            btn.node.on(Button.EventType.CLICK, this._cellHandlers[i], this);
        }
        this.bindOne(this._arrowPrev, this._arrowHandlers[0]);
        this.bindOne(this._arrowNext, this._arrowHandlers[1]);
        this.bindOne(this._btnBack, this._btnHandlers[0]);
        this.bindOne(this._btnStart, this._btnHandlers[1]);
        this.bindOne(this._btnTrophy, this.openTrophyRoom);
        this.bindOne(this._btnRoomBack, this.onClickBack);
    }

    private unbindButtons()
    {
        if (this._cellButtons == null) return;

        for (let i = 0; i < this._cellButtons.length; i++)
        {
            const btn = this._cellButtons[i];
            if (btn == null) continue;
            btn.node.off(Button.EventType.CLICK, this._cellHandlers[i], this);
        }
        this.unbindOne(this._arrowPrev, this._arrowHandlers != null ? this._arrowHandlers[0] : null);
        this.unbindOne(this._arrowNext, this._arrowHandlers != null ? this._arrowHandlers[1] : null);
        this.unbindOne(this._btnBack, this._btnHandlers != null ? this._btnHandlers[0] : null);
        this.unbindOne(this._btnStart, this._btnHandlers != null ? this._btnHandlers[1] : null);
        this.unbindOne(this._btnTrophy, this.openTrophyRoom);
        this.unbindOne(this._btnRoomBack, this.onClickBack);
    }

    private bindOne(btn: Button, handler: () => void)
    {
        if (btn == null || handler == null) return;
        btn.node.on(Button.EventType.CLICK, handler, this);
    }

    private unbindOne(btn: Button, handler: () => void)
    {
        if (btn == null || handler == null) return;
        btn.node.off(Button.EventType.CLICK, handler, this);
    }

    private onClickCell(index: number): void
    {
        const day = this._gridDays[index];
        if (day == null) return;

        const year = this.year;
        const month = this.month;
        const key = CalendarMath.dayKey(year, month, day);

        // 选中是**单选、且必须有一个**：再点同一格不取消。
        // 取消之后「开始挑战」就没有目标了，而每日玩法本身就是"选一天去打"，
        // 留一个空选中态只会多出"没选日期怎么办"这个分支。
        if (this._selectedKey === key) return;

        this._selectedKey = key;
        this.renderCells();

        const date = new Date(year, month - 1, day);
        GameDataManager.instance.curSelectDate = date;
        if (this.onDaySelected != null)
        {
            this.onDaySelected(date,
                               CalendarMath.stateOf(year, month, day, this._today, this.dailyDone));
        }
    }

    private onClickPrevMonth(): void
    {
        if (this._monthIndex <= CalendarMath.START_INDEX) return;
        if (SoundManager.instance != null)
            SoundManager.instance.playSound(SoundManager.SFX_CLICK);
        this._monthIndex--;
        this.syncSelectionToMonth();
        this.render();
    }

    private onClickNextMonth(): void
    {
        if (this._monthIndex >= this.latestMonthIndex) return;
        if (SoundManager.instance != null)
            SoundManager.instance.playSound(SoundManager.SFX_CLICK);
        this._monthIndex++;
        this.syncSelectionToMonth();
        this.render();
    }

    private openTrophyRoom(): void
    {
        if (this._openingGame || this._room.isOpen) return;
        SoundManager.instance?.playSound(SoundManager.SFX_CLICK);
        this._room.open(this.year, this._today, this.dailyDone);
    }

    public async onInputKeyBack(): Promise<void>
    {
        if (this._room.isOpen)
        {
            this._room.close();
            return;
        }
        await super.onInputKeyBack();
    }

    private onClickBack(): void
    {
        if (SoundManager.instance != null) 
            SoundManager.instance.playSound(SoundManager.SFX_CLICK);
        void this.onInputKeyBack();
    }

    private async onClickStart(): Promise<void>
    {
        // 工程里没有"每日挑战"这套玩法（没有每日任务表、没有次数、没有奖励），
        // 唯一真能玩的是普通关卡，所以这里打开关卡界面 —— 和门口「开始游戏」一致。
        // ⚠️ 以后真有每日挑战了，这里要换成打开当天挑战，别让它继续走普通关卡。
        if (SoundManager.instance != null) 
            SoundManager.instance.playSound(SoundManager.SFX_CLICK);
        if (this._openingGame) return;

        const gd = GameDataManager.instance;
        const date = this.getSelectedDate();
        if (date == null)
        {
            UIToast.showToast(I18NManager.instance.t(I18NKey.Calendar_Toast_Select));
            return;
        }

        // 拦截已完成的日期。需求原话：「如果选中的天数已经玩过了，点击挑战按钮
        // 要拦截并且提示"已经完成挑战"」。
        // 不拦的后果不只是重复打：`MarkDailyDone` 是幂等的，打完不会重复记，
        // 玩家会以为"打了没反应"。
        const state = gd.GetDailyState(date);
        if (state === DayState.Done)
        {
            UIToast.showToast(I18NManager.instance.t(I18NKey.Calendar_Toast_Done));
            return;
        }

        // 未到期也拦。放进去打赢了会往一个**未来**日期写完成记录，
        // 等那天真到了，格子直接显示"已完成"（stateOf 里 Locked 判在 Done 之前，
        // 当天之前看不出来，一到那天就穿帮）。
        if (state === DayState.Locked)
        {
            UIToast.showToast(I18NManager.instance.t(I18NKey.Calendar_Toast_Future));
            return;
        }

        this._openingGame = true;
        try
        {
            gd.curSelectDate = date;
            await gd.SetGameMode(BattleMode.Calendar);
            await UIManager.instance.openWindow(UIGameMainView, UIGameMainView.PrefabPath);
            gd.OnResultButton(false);
        }
        finally
        {
            this._openingGame = false;
        }
    }

    // -----------------------------------------------------------------------
    // 解析
    // -----------------------------------------------------------------------

    private pad2(v: number): string
    {
        return v < 10 ? `0${v}` : `${v}`;
    }

    /**
     * ⚠️ 不用 `addComponent<Label>(Label, "path")`：路径解析失败时它只打一条 Log
     *    然后返回 null，界面看起来就是"文字永远是预制体里那个值"。
     *    自己取 + 显式判空，改预制体时能立刻发现。
     */
    private findNode(path: string): Node
    {
        if (this.node == null) return null;
        const n = this.node.getChildByPath(path);
        if (n == null)
        {
            console.warn(`[UICalendarView] 找不到节点: ${path}（预制体改过层级？）`);
        }
        return n;
    }

    private findChild(parent: Node, name: string): Node
    {
        if (parent == null) return null;
        const n = parent.getChildByName(name);
        if (n == null)
        {
            console.warn(`[UICalendarView] 找不到子节点: ${parent.name}/${name}`);
        }
        return n;
    }

    private findLabel(path: string): Label
    {
        const n = this.findNode(path);
        return n != null ? n.getComponent(Label) : null;
    }

    private findButton(path: string): Button
    {
        const n = this.findNode(path);
        return n != null ? n.getComponent(Button) : null;
    }
}
