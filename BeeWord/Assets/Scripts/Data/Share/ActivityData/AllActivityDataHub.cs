using Qd.Proto;
using Slot.Config;
using System.Collections.Generic;
using SP.Framework;

namespace Slot.Data
{
    public class AllActivityDataHub : BaseData
    {
        public List<BaseActivityDataHub> activityData { get; private set; }
        private Dictionary<ActivityType, BaseActivityDataHub> baseDataDic;

        protected override void InitData()
        {
            activityData = new List<BaseActivityDataHub>();
            baseDataDic = new Dictionary<ActivityType, BaseActivityDataHub>();
        }

        protected override void ClearData()
        {
            activityData.Clear();
            baseDataDic.Clear();
        }

        public bool RegisterBaseActivityData(BaseActivityDataHub data)
        {
            if (baseDataDic.ContainsKey(data.ActType))
            {
                return false;
            }

            baseDataDic.Add(data.ActType, data);

            if (data.Open)
            {
                data.SetActivityCfg(data.ActId);
                activityData.Add(data);
                activityData.Sort((BaseActivityDataHub a, BaseActivityDataHub b) => 
                { 
                    if(a.ActivityCfg.Sort == b.ActivityCfg.Sort) return a.ActivityCfg.Id.CompareTo(b.ActivityCfg.Id);
                    return a.ActivityCfg.Sort - b.ActivityCfg.Sort;
                });
            }

            return true;
        }

        public Dictionary<ActivityType, BaseActivityDataHub> GetAllActivityData()
        {
            return baseDataDic;
        }

        public BaseActivityDataHub GetBaseActivityData(ActivityType actType)
        {
            baseDataDic.TryGetValue(actType, out var data);
            return data;
        }

        protected override void InitEventListener()
        {
            DataEvent.AllActivityContainer.AddListener(AllActivityEventType.Refresh, HandleRefresh);
            DataEvent.AllActivityContainer.AddListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.AllActivityContainer.RemoveListener(AllActivityEventType.Refresh, HandleRefresh);
            DataEvent.AllActivityContainer.RemoveListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
        }

        private void HandleRefresh()
        {
            activityData.Clear();
            foreach (var dic in baseDataDic)
            {
                if (dic.Value.Open)
                {
                    activityData.Add(dic.Value);
                }
            }
            activityData.Sort((BaseActivityDataHub a, BaseActivityDataHub b) => { return a.ActivityCfg.Sort - b.ActivityCfg.Sort; });
            DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.RefreshLevelRedPoint);
        }

        private void HandleActivityEnd(int actId)
        {
            HandleRefresh();
        }
    }
}