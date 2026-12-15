using Qd.Proto;
using Slot.Config;

namespace Slot.Data
{
    public abstract class BaseActivityDataHub : BaseData
    {
        public bool Open => CheckOpen();

        public abstract ActivityType ActType { get; }
        public int ActId { get; protected set; }
        public ActivityCfg ActivityCfg { get; protected set; }
        public long Cd { get; protected set; }

        public int HelpId => ActivityCfg == null ? 0 : ActivityCfg.Help; // 帮助文本Id，有关联到活动表的才有

        protected ActState actState;

        protected readonly int cdOffset = 1; // 活动结束跨天延迟一秒钟请求

        // 检测活动是否开放，可重写
        protected virtual bool CheckOpen()
        {
            int characterLv = DataCenter.RoleData.RoleLv;
            int chapterId = DataCenter.AdventureData.PassLevel;
            return Cd > 0 && actState == ActState.ActStarted && ActivityCfg != null && characterLv >= ActivityCfg.FunctionOpen && chapterId >= ActivityCfg.FunctionOpenStage;
        }

        protected virtual void OnDataChanged() { }

        /// <summary>活动结束</summary>
        protected virtual void OnActivityEnd() { }

        public void SetActivityCfg(int actId)
        {
            ActivityCfg = ConfigCenter.ActivityCfgColl.GetDataById(actId);
        }


    }
}