using Slot.Config;
using Qd.Proto;
using SP.Base;

namespace Slot.Data
{
    /// <summary>
    /// 循环类活动基类
    /// </summary>
    public class BaseCircleActivityDataHub : BaseActivityDataHub
    {
        public override ActivityType ActType => ActivityType.None;

        protected override bool CheckOpen()
        {
            int characterLv = DataCenter.RoleData.RoleLv;
            if (ActType == ActivityType.SeasonBattlePass)
            {
                characterLv = (int)DataCenter.BagData.GetItemNum(ItemConst.SeasonBattlePassScoreId);
            }

            int chapterId = DataCenter.AdventureData.PassLevel;
            return ActivityCfg != null && characterLv >= ActivityCfg.FunctionOpen && chapterId >= ActivityCfg.FunctionOpenStage;
        }
    }
}