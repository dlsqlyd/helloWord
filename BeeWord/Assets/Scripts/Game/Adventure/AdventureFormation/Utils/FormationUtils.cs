using BGame.Battle;
using Slot.Config;
using Slot.Data;
using UnityEngine;

namespace Slot.Game
{
    /// <summary>
    /// 上阵位解锁通用判定 同时服务三消布阵界面与冒险战斗内的站位显示
    /// </summary>
    public static class FormationUtils
    {
        // 上阵位数量 与布阵数据长度数组长度保持一致
        public const int PositionCount = BattleConst.AdventureFormationSlotCount;

        // Const表中初始上阵状态的行 0表示需要功能开放才解锁
        private const int InitFightPositionConstId = (int)ConstCfgId.InitFightPosition;

        // 101关引导完成上阵前强制锁定的城墙站位下标
        private const int GuideLockedPositionIndex = 3;

        // 引导强制锁定生效的关卡
        private const int GuideLockedLevelId = 101;

        // 上阵位解锁类型优先级表 依次分配给初始状态为0的站位 下标越小解锁越早
        private static readonly FunctionType[] PositionFunctionTypePriority =
        {
            FunctionType.FormationSlot1,
            FunctionType.FormationSlot2,
        };

        // 各上阵位对应的解锁类型 None表示该站位不需要功能开放
        private static readonly FunctionType[] _positionFunctionTypes = new FunctionType[PositionCount];

        // 上阵位解锁类型映射是否已构建
        private static bool _positionFunctionTypesBuilt;

        // 构建映射时的Const行实例 实例被替换说明导表热更过 需要重建映射
        private static ConstCfg _positionFunctionTypesSourceCfg;

        /// <summary>
        /// 获取Const表中配置的上阵位数量 策划可在Const里自由扩展站位
        /// </summary>
        public static int GetConfiguredPositionCount()
        {
            ConstCfg cfg = ConfigCenter.ConstCfgColl?.GetDataById(InitFightPositionConstId);
            if (cfg?.ValueList == null || cfg.ValueList.Count <= 0)
            {
                Debug.LogError($"Const配置初始上阵状态缺失 已回退为当前支持的站位数量 Id={InitFightPositionConstId}");
                return PositionCount;
            }

            return cfg.ValueList.Count;
        }

        /// <summary>
        /// 获取指定上阵位的解锁状态
        /// </summary>
        /// <param name="positionIndex">城墙站位下标</param>
        /// <param name="lockTips">输出解锁条件提示文本 已解锁或没有条件时为空</param>
        public static bool GetPositionLockState(int positionIndex, out string lockTips)
        {
            lockTips = null;
            // 引导锁定的站位没有解锁条件
            if (IsGuideLockedPosition(positionIndex))
                return true;

            if (IsPositionUnlocked(positionIndex))
                return false;

            lockTips = GetPositionLockTips(positionIndex);
            // 未配置解锁条件时直接视为未锁定 避免出现无法解锁的死位
            return !string.IsNullOrEmpty(lockTips);
        }

        /// <summary>
        /// 判断指定站位是否因101关新手引导被强制锁定 只影响显示与布阵交互 不改动布阵数据合法性判定
        /// </summary>
        /// <param name="positionIndex">城墙站位下标</param>
        public static bool IsGuideLockedPosition(int positionIndex)
        {
            if (positionIndex != GuideLockedPositionIndex)
                return false;

            return DataCenter.AdventureData.CurLevel == GuideLockedLevelId;
        }

        /// <summary>
        /// 判断指定站位是否允许战前布阵
        /// </summary>
        /// <param name="positionIndex">城墙站位下标</param>
        public static bool IsFormationPositionUnlocked(int positionIndex)
        {
            return IsPositionUnlocked(positionIndex) && !IsGuideLockedPosition(positionIndex);
        }

        /// <summary>
        /// 根据当前冒险通关进度与引导限制重新计算所有上阵位的可用状态
        /// </summary>
        /// <param name="isUnlocked">输出长度等于PositionCount的解锁状态</param>
        public static void FillPositionUnlockStates(bool[] isUnlocked)
        {
            if (isUnlocked == null || isUnlocked.Length < PositionCount)
            {
                Debug.LogError($"上阵位解锁状态容器非法 Length={(isUnlocked == null ? 0 : isUnlocked.Length)} Expected={PositionCount}");
                return;
            }

            for (int i = 0; i < PositionCount; i++)
                isUnlocked[i] = IsFormationPositionUnlocked(i);
        }

        /// <summary>
        /// 判断指定上阵位是否已经解锁 初始状态为1或功能开放条件已满足时解锁
        /// </summary>
        /// <param name="positionIndex">城墙站位下标</param>
        public static bool IsPositionUnlocked(int positionIndex)
        {
            if (positionIndex < 0 || positionIndex >= PositionCount)
                return false;

            RebuildPositionFunctionTypesIfNeeded();
            FunctionType functionType = _positionFunctionTypes[positionIndex];
            // None表示该站位初始就是解锁状态
            if (functionType == FunctionType.None)
                return true;

            FunctionOpenCfg cfg = GetPositionFunctionCfg(functionType);
            // 未配置解锁条件的站位直接视为解锁 避免出现无法解锁的死位
            if (cfg == null)
                return true;

            return GameUtils.CheckModuleIsOpen(functionType);
        }

        /// <summary>
        /// 获取指定上阵位的解锁条件提示文本 无需解锁条件时返回空
        /// </summary>
        /// <param name="positionIndex">城墙站位下标</param>
        public static string GetPositionLockTips(int positionIndex)
        {
            FunctionOpenCfg cfg = GetPositionFunctionCfg(GetPositionFunctionType(positionIndex));
            if (cfg == null)
                return null;
            if (cfg.Stage > 0)
            {
                //{0}-{1}解锁
                return string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMatch3CodeText16), cfg.Stage / 100, cfg.Stage % 100 + 1);
            }
            if (cfg.ForgeLevel > 0)
                return $"锻造台{cfg.ForgeLevel}级解锁";
            if (cfg.MainTask > 0)
                return $"主线任务{cfg.MainTask}解锁";

            return null;
        }

        /// <summary>
        /// 弹出指定上阵位的解锁条件提示 复用通用功能开放提示
        /// </summary>
        /// <param name="positionIndex">城墙站位下标</param>
        public static void ShowPositionLockTips(int positionIndex)
        {
            // 引导锁定的站位没有解锁条件
            if (IsGuideLockedPosition(positionIndex))
                return;

            GameUtils.CheckModuleIsOpen(GetPositionFunctionType(positionIndex), true);
        }

        /// <summary>
        /// 获取指定上阵位对应的功能开放配置
        /// </summary>
        /// <param name="functionType">解锁类型</param>
        private static FunctionOpenCfg GetPositionFunctionCfg(FunctionType functionType)
        {
            if (functionType == FunctionType.None)
                return null;

            return ConfigCenter.FunctionOpenCfgColl?.GetDataById((int)functionType);
        }

        /// <summary>
        /// 获取指定上阵位对应的功能开放类型 无需功能开放时为None
        /// </summary>
        /// <param name="positionIndex">城墙站位下标</param>
        private static FunctionType GetPositionFunctionType(int positionIndex)
        {
            if (positionIndex < 0 || positionIndex >= PositionCount)
                return FunctionType.None;

            RebuildPositionFunctionTypesIfNeeded();
            return _positionFunctionTypes[positionIndex];
        }

        /// <summary>
        /// 按Const表配置重建各上阵位与解锁类型的映射 配置未变化时直接复用缓存
        /// </summary>
        private static void RebuildPositionFunctionTypesIfNeeded()
        {
            ConstCfg cfg = ConfigCenter.ConstCfgColl?.GetDataById(InitFightPositionConstId);
            if (_positionFunctionTypesBuilt && ReferenceEquals(_positionFunctionTypesSourceCfg, cfg))
                return;

            // 先置构建标记 配置异常时GetInitFightPosition的报错只输出一次 不会被高频判定刷屏
            _positionFunctionTypesBuilt = true;
            _positionFunctionTypesSourceCfg = cfg;

            int[] initFightPosition = GetInitFightPosition();
            if (initFightPosition == null)
            {
                for (int i = 0; i < PositionCount; i++)
                    _positionFunctionTypes[i] = FunctionType.None;

                return;
            }

            // 策划在Const里自由配置哪几个站位需要功能开放 这里按下标从小到大依次分配解锁类型            
            int needFunctionOpenCount = 0;
            for (int i = 0; i < PositionCount; i++)
            {
                if (initFightPosition[i] != 0)
                {
                    _positionFunctionTypes[i] = FunctionType.None;
                    continue;
                }

                _positionFunctionTypes[i] = needFunctionOpenCount < PositionFunctionTypePriority.Length
                    ? PositionFunctionTypePriority[needFunctionOpenCount]
                    : FunctionType.None;
                needFunctionOpenCount++;
            }

            // 需要功能开放的站位多于可用解锁类型时 多出的站位没有解锁条件 必须报错暴露配置问题
            if (needFunctionOpenCount > PositionFunctionTypePriority.Length)
            {
                Debug.LogError($"Const配置初始上阵状态需要功能开放的站位过多 Id={InitFightPositionConstId} Count={needFunctionOpenCount} Support={PositionFunctionTypePriority.Length} 多出的站位将直接解锁");
            }
        }

        /// <summary>
        /// 读取Const表中配置的初始上阵状态
        /// </summary>
        private static int[] GetInitFightPosition()
        {
            ConstCfg cfg = ConfigCenter.ConstCfgColl?.GetDataById(InitFightPositionConstId);
            int[] positions = GetInitFightPositionArray(cfg);
            if (positions == null || positions.Length != PositionCount)
            {
                Debug.LogError($"Const配置初始上阵状态缺失或长度错误 Id={InitFightPositionConstId} Length={(positions == null ? 0 : positions.Length)} Expected={PositionCount}");
                return null;
            }

            return positions;
        }

        /// <summary>
        /// 收集任意返回长度达到上阵位数量的初始上阵状态
        /// </summary>
        /// <param name="cfg">Const配置行</param>
        private static int[] GetInitFightPositionArray(ConstCfg cfg)
        {
            if (cfg == null)
                return null;
            if (cfg.ValueList != null && cfg.ValueList.Count >= PositionCount)
                return cfg.ValueList.ToArray();

            return null;
        }
    }
}
