using BGame.Battle.TrueSync;

namespace BGame.Battle
{
    /// <summary>
    /// 逻辑棋盘区域类型
    /// </summary>
    public enum BattleGridRegion
    {
        None = 0, //无效区域
        Spawn = 1, //刷怪区域
        Transition = 2, //刷怪区与战斗区之间的分隔区域
        Combat = 3, //战斗区域
        Hero = 4, //英雄区域
    }

    /// <summary>
    /// Row 从上到下递增，Column 从左到右递增
    /// </summary>
    public readonly struct BattleGridCoord
    {
        public int Row { get; } //从棋盘顶部开始计算的行索引
        public int Column { get; } //从棋盘左侧开始计算的列索引

        /// <summary>
        /// 创建逻辑格坐标
        /// </summary>
        public BattleGridCoord(int row, int column)
        {
            Row = row;
            Column = column;
        }
    }

    /// <summary>
    /// 全部战斗共用的逻辑棋盘，客户端和服务器必须调用同一套确定性换算
    /// </summary>
    public static class BattleGridUtils
    {
        public const int ColumnCount = 5; //棋盘总列数
        public const int SpawnRowCount = 1; //刷怪区域行数
        public const int TransitionRowCount = 1; //分隔区域行数
        public const int CombatRowCount = 8; //战斗区域行数
        public const int HeroRowCount = 0; //英雄区域行数
        public const int RowCount = SpawnRowCount + TransitionRowCount + CombatRowCount + HeroRowCount; //棋盘总行数
        public const int CellCount = ColumnCount * RowCount; //棋盘格子总数
        public const int TransitionStartRow = SpawnRowCount; //分隔区域起始行
        public const int CombatStartRow = TransitionStartRow + TransitionRowCount; //战斗区域起始行
        public const int HeroStartRow = CombatStartRow + CombatRowCount; //英雄区域起始行

        private static readonly FP BottomRowCenterY = -7; //棋盘最底行的世界坐标中心点 Y
        public static readonly FP CellSize = BattleConst.GRID_WORLD_SIZE; //单个方格的世界单位边长
        public static readonly FP MinX = FP.Zero - CellSize * ColumnCount / 2; //棋盘左边界世界坐标
        public static readonly FP MinY = BottomRowCenterY - CellSize / 2; //棋盘下边界世界坐标
        public static readonly FP MaxX = MinX + CellSize * ColumnCount; //棋盘右边界世界坐标
        public static readonly FP MaxY = MinY + CellSize * RowCount; //棋盘上边界世界坐标

        /// <summary>
        /// 判断逻辑格坐标是否位于棋盘内
        /// </summary>
        public static bool IsValidCell(BattleGridCoord coord)
        {
            return coord.Row >= 0 && coord.Row < RowCount &&
                   coord.Column >= 0 && coord.Column < ColumnCount;
        }

        /// <summary>
        /// 获取按行优先排列的格子唯一编号
        /// </summary>
        public static int GetCellId(BattleGridCoord coord)
        {
            return IsValidCell(coord) ? coord.Row * ColumnCount + coord.Column : -1;
        }

        /// <summary>
        /// 将格子唯一编号转换为逻辑格坐标
        /// </summary>
        public static bool TryCellIdToCoord(int cellId, out BattleGridCoord coord)
        {
            coord = default;
            if (cellId < 0 || cellId >= CellCount)
                return false;

            coord = new BattleGridCoord(cellId / ColumnCount, cellId % ColumnCount);
            return true;
        }

        /// <summary>
        /// 获取逻辑格所属的棋盘区域
        /// </summary>
        public static BattleGridRegion GetRegion(BattleGridCoord coord)
        {
            if (!IsValidCell(coord))
                return BattleGridRegion.None;

            if (coord.Row < TransitionStartRow)
                return BattleGridRegion.Spawn;
            if (coord.Row < CombatStartRow)
                return BattleGridRegion.Transition;
            if (coord.Row < HeroStartRow)
                return BattleGridRegion.Combat;
            return BattleGridRegion.Hero;
        }

        /// <summary>
        /// 判断逻辑格是否可以作为战斗区施法中心
        /// </summary>
        public static bool IsValidCastCenter(BattleGridCoord coord)
        {
            return GetRegion(coord) == BattleGridRegion.Combat;
        }

        /// <summary>
        /// 获取逻辑格中心点的世界坐标
        /// </summary>
        public static bool TryGetCellCenter(BattleGridCoord coord, out FP centerX, out FP centerY)
        {
            centerX = FP.Zero;
            centerY = FP.Zero;
            if (!IsValidCell(coord))
                return false;

            centerX = MinX + CellSize * coord.Column + CellSize / 2;
            int rowFromBottom = RowCount - 1 - coord.Row;
            centerY = MinY + CellSize * rowFromBottom + CellSize / 2;
            return true;
        }

        /// <summary>
        /// 获取棋盘底部向前指定格数的矩形边界
        /// </summary>
        public static bool TryGetBottomRangeBounds(int rangeGridPermille, out FP minX, out FP minY,
            out FP maxX, out FP maxY)
        {
            minX = MinX;
            minY = MinY;
            maxX = MaxX;
            maxY = MinY;
            if (rangeGridPermille <= 0)
                return false;

            FP rangeHeight = rangeGridPermille * CellSize / 1000f;
            FP boardHeight = MaxY - MinY;
            if (rangeHeight > boardHeight)
                rangeHeight = boardHeight;
            maxY = MinY + rangeHeight;
            return true;
        }

        /// <summary>
        /// 将棋盘范围内的世界坐标转换为逻辑格坐标
        /// </summary>
        public static bool TryWorldToCell(FP worldX, FP worldY, out BattleGridCoord coord)
        {
            coord = default;
            if (worldX < MinX || worldX >= MaxX || worldY < MinY || worldY >= MaxY)
                return false;

            int column = ((worldX - MinX) / CellSize).AsInt();
            int rowFromBottom = ((worldY - MinY) / CellSize).AsInt();
            coord = new BattleGridCoord(RowCount - 1 - rowFromBottom, column);
            return IsValidCell(coord);
        }

        /// <summary>
        /// 获取世界坐标 x 所在的棋盘列 越界坐标夹紧到首尾列
        /// </summary>
        public static int GetColumnByWorldX(FP worldX)
        {
            // 只用 x 换算 不校验 y 城墙受击时攻击者已在棋盘下边界之外
            int column = ((worldX - MinX) / CellSize).AsInt();
            if (column < 0)
                return 0;
            if (column >= ColumnCount)
                return ColumnCount - 1;
            return column;
        }
    }
}
