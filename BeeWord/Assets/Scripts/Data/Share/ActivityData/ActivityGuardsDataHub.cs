using System.Collections.Generic;
using Google.Protobuf;
using Google.Protobuf.Collections;
using SP.Base;
using Slot.Config;
using Qd.Proto;

namespace Slot.Data
{
    public class ActivityGuardsDataHub : BaseLimitedActivityDataHub
    {
        public override ActivityType ActType => ActivityType.Guards;

        public MapField<int, long> ExclusiveReward { get; private set; } //首通奖励  -1不可领取，0可领取，>=1已领取
        public MapField<int, long> SharedReward { get; private set; } //全服奖励  -1不可领取，0可领取，>=1已领取
        public Dictionary<int, List<NormalRankInfo>> RankDic { get; private set; } //排行榜
        public int ChallengeTimes { get; private set; } //剩余挑战次数
        public int ChallengeId { get; private set; } //可以挑战的最大关卡id
        public readonly int passNum = 3; //需要的通关人数

        private bool bChallenged; // 当前登录是否挑战过关卡

       /* protected override void InitData()
        {
            if (RankDic == null) RankDic = new Dictionary<int, List<NormalRankInfo>>();
            else RankDic.Clear();
        }*/

        public override void HandleSync(RspSync syncData)
        {
            RemoveTimeSchedule();

            ExclusiveReward = new MapField<int, long>();
            SharedReward = new MapField<int, long>();
            foreach (var item in ConfigCenter.ActGruadsCfgColl.DataItems)
            {
                ExclusiveReward.Add(item.Id, -1);
                SharedReward.Add(item.Id, -1);
            }

            var data = syncData.ActGruadsMgr;
            if (data == null)
                return;
            if (data.FirstPassDraw != null)
            {
                foreach (var item in data.FirstPassDraw)
                {
                    ExclusiveReward[item.Key] = item.Value;
                }
            }

            if (data.ProcessDraw != null)
            {
                foreach (var item in data.ProcessDraw)
                {
                    SharedReward[item.Key] = item.Value;
                }
            }

            bChallenged = false;
            ChallengeTimes = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.activity_gruads_daily_times).Value - data.FightTimes;
            ChallengeId = data.NowLevelId + 1;
            ActId = (int)ActType;
            InitActivityData((int)data.ActCd);
            CheckRedPoint();
            DataCenter.AllActivityData.RegisterBaseActivityData(this);
        }

        protected override void OnActivityEnd()
        {
            CheckRedPoint();
        }


        private bool CheckRedPoint()
        {
            bool bRed = ChallengeRedPoint() || ExclusiveRewardRedPoint() || SharedRewardRedPoint();
            if (Open && bRed)
            {
            }
            else
            {
            }
            return bRed;
        }

        public bool ChallengeRedPoint()
        {
            if (bChallenged)
                return false;
            if (ChallengeTimes <= 0)
                return false;
            if (ChallengeId > ConfigCenter.ActGruadsCfgColl.DataItems[ConfigCenter.ActGruadsCfgColl.Count - 1].Id)
                return false;
            var actGuardsCfg = ConfigCenter.ActGruadsCfgColl.GetDataById(ChallengeId);
            if (actGuardsCfg != null && DataCenter.RoleData.RoleLv < actGuardsCfg.PlayerLevel)
                return false;
            return true;
        }

        public bool ExclusiveRewardRedPoint()
        {
            foreach (var item in ExclusiveReward)
            {
                if (item.Value == 0)
                {
                    return true;
                }
            }

            return false;
        }

        public bool SharedRewardRedPoint()
        {
            foreach (var item in SharedReward)
            {
                if (item.Value == 0)
                {
                    return true;
                }
            }

            return false;
        }

        public void RevertChallengeTime()
        {
            ChallengeTimes = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.activity_gruads_daily_times).Value;
            CheckRedPoint();
        }

        private void RefreshReward()
        {
            var list = new List<int>();
            list.AddRange(ExclusiveReward.Keys);
            foreach (var item in list)
            {
                if (item <= ChallengeId)
                {
                    if (ExclusiveReward[item] == -1 && RankDic.TryGetValue(item, out var value))
                    {
                        if (value.Find((NormalRankInfo info) => info.RoleDigest.RoleId == DataCenter.RoleData.CurRole.Id) != null)
                        {
                            ExclusiveReward[item] = 0;
                        }
                    }
                }
            }

            list.Clear();
            list.AddRange(SharedReward.Keys);
            foreach (var item in list)
            {
                if (item < ChallengeId)
                {
                    if (SharedReward[item] == -1 && RankDic.TryGetValue(item, out var value) && value.Count >= passNum)
                    {
                        SharedReward[item] = 0;
                    }
                }
            }

            CheckRedPoint();
        }

     /*   protected override void InitEventListener()
        {
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawFirstPassReward, HandleRspDrawFirstPassReward);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawProcessReward, HandleRspDrawProcessReward);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSettleActGruads, HandleRspSettleActGruads);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncRankEnterPage, HandleRspSyncRankEnterPage);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawFirstPassReward, HandleRspDrawFirstPassReward);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawProcessReward, HandleRspDrawProcessReward);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSettleActGruads, HandleRspSettleActGruads);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncRankEnterPage, HandleRspSyncRankEnterPage);
        }*/

        private void HandleRspDrawFirstPassReward(IMessage message)
        {
            var data = message as RspDrawFirstPassReward;
            if (data.Status != 0)
            {
                return;
            }

            ExclusiveReward[data.LevelId] = 1;
            DataUtils.AddReward(data.Rewards);
            DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.Refresh);
            DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.RefreshLevelRedPoint);
            CheckRedPoint();
        }

        private void HandleRspDrawProcessReward(IMessage message)
        {
            var data = message as RspDrawProcessReward;
            if (data.Status != 0)
            {
                return;
            }

            SharedReward[data.LevelId] = 1;
            DataUtils.AddReward(data.Rewards);
            CheckRedPoint();
            DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.Refresh);
            DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.RefreshLevelRedPoint);
        }

        private void HandleRspSettleActGruads(IMessage message)
        {
            var data = message as RspSettleActGruads;
            if (data.Status != 0)
            {
                return;
            }
            bChallenged = true;
            ChallengeTimes--;
            DataUtils.AddReward(data.Rewards);
            CheckRedPoint();
        }

        private void HandleRspSyncRankEnterPage(IMessage message)
        {
            var data = message as RspSyncRankEnterPage;
            if (data.Status != 0)
            {
                return;
            }

            ChallengeId = data.NowLevelId + 1;
            if (data.LevelIds != null)
            {
                for (int i = 0; i < data.LevelIds.Count; i++)
                {
                    var levelId = data.LevelIds[i];
                    if (!data.RankList.ContainsKey(levelId) || data.RankList[levelId].RankList == null)
                    {
                        continue;
                    }

                    var list = new List<NormalRankInfo>();
                    list.AddRange(data.RankList[levelId].RankList);
                    RankDic[levelId] = list;
                }
            }

            RefreshReward();
            CheckRedPoint();
            DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.RefreshLevelRedPoint);
        }
    }
}