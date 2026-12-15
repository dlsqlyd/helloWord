/*
 * 召唤达标活动数据模块
 */

using System.Collections.Generic;
using Google.Protobuf;
using SP.Base;
using Slot.Config;
using Qd.Proto;
using SP.Framework;

namespace Slot.Data
{
    public class ActivitySummonStandardDataHub : BaseCircleActivityDataHub
    {
        public override ActivityType ActType => ActivityType.SummonStandard;

        public int Times { get; private set; } // 召唤次数
        public int CurRound { get; private set; } // 当前领取任务轮数
        public List<int> GotTaskList { get; private set; } // 当前轮次已经领取过的活动任务id列表
        public Dictionary<int, int> GotShopDic { get; private set; } // 当前轮次已经购买过的商店列表
        /// <summary>最大任务轮数</summary>
        public int MaxTaskTurn { get; private set; }
        public List<ActivityPartnerSummonCfg> PetTaskCfgs { get; private set; } // 随从召唤活动任务配置表
        public List<ActivityGlyphsSummonCfg> GlyphsTaskCfgs { get; private set; } // 图腾召唤活动任务配置表
        public List<ActivityFossilSummonCfg> FossilTaskCfgs { get; private set; } // 化石召唤活动任务配置表
        public Dictionary<int, List<PackageCfg>> PackageCfgs { get; private set; } // 化石召唤活动礼包配置表

        public List<int> Seens { get; private set; }

        public ActSummonSubType CurSubType { get; private set; } // 当前活动子类型

        private int timeSid = 0;

        protected override void InitData()
        {
            if (GotTaskList == null) GotTaskList = new List<int>();
            else GotTaskList.Clear();

            if (GotShopDic == null) GotShopDic = new Dictionary<int, int>();
            else GotShopDic.Clear();

            if (PackageCfgs == null) PackageCfgs = new Dictionary<int, List<PackageCfg>>();
            else PackageCfgs.Clear();

            if (Seens == null) Seens = new List<int>();
            else Seens.Clear();

        }

        protected override void ClearData()
        {
            base.ClearData();
            RemoveTimeSchedule();
        }


        public override void HandleSync(RspSync syncData)
        {
            SetData(syncData.ActSummonStandardMgr);
            DataCenter.AllActivityData.RegisterBaseActivityData(this);
        }

        public bool IsOpen(ActSummonSubType subType)
        {
            return ActId == (int)subType && Open;
        }

        private void SetData(ActSummonStandardMgr data)
        {
            GotTaskList.Clear();
            GotShopDic.Clear();
            if (data == null)
            {
                Times = 0;
                CurRound = 1;
                return;
            }

            ActId = data.Typ;
            Cd = data.EndCd;
            UpdateConfigs();
            CurSubType = (ActSummonSubType)ActId;
            Times = data.Times;
            CurRound = data.Round;
            for (int i = 0; i < data.Tasks.Count; i++)
            {
                GotTaskList.Add(data.Tasks[i]);
            }

            foreach (var item in data.Shop)
            {
                GotShopDic.Add(item.Key, item.Value);
            }

            // if (CurSubType == ActSummonSubType.Fossil)
            // {
            //     MaxTaskTurn = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.activity_ActivityFossilSummon_rounds).Value;
            // }
            // else if (CurSubType == ActSummonSubType.Glyphs)
            // {
            //     MaxTaskTurn = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.activity_ActivityGlyphsSummon_rounds).Value;
            // }
            // else if (CurSubType == ActSummonSubType.Pet)
            // {
            //     MaxTaskTurn = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.activity_ActivityPartnerSummon_rounds).Value;
            // }

            StartCreateTime();

            CheckGiftRedPoint();
            CheckTaskRedPoint();
        }

        private void StartCreateTime()
        {
            RemoveTimeSchedule();
            timeSid = RETime.Instance.CreateSchedule(() =>
            {
                Cd--;
                if (Cd <= 0)
                {
                    Cd = 0;
                    RemoveTimeSchedule();
                }
            }, 1, true);
        }

        private void RemoveTimeSchedule()
        {
            if (timeSid > 0)
            {
                RETime.Instance.UnSchedule(timeSid);
                timeSid = 0;
            }
        }

        public int GetShopBuyTimes(int shopId)
        {
            if (GotShopDic.TryGetValue(shopId, out int times))
            {
                return times;
            }
            return 0;
        }

        public void SetSeen()
        {
            if (Seens.Contains(ActId)) return;
            Seens.Add(ActId);
            CheckTaskRedPoint();
        }

        public List<PackageCfg> GetPkgCfgs(int actId)
        {
            if (PackageCfgs.TryGetValue(actId, out var list))
            {
                return list;
            }
            return null;
        }

        private void CheckTaskRedPoint()
        {
         

            bool haveReward = HaveTaskReward();
            bool bSeen = Seens.Contains(ActId);
            bool bOneSeen = GotTaskList.Count < PetTaskCfgs.Count && !bSeen;
            if (haveReward || bOneSeen)
            {
                if (CurSubType == ActSummonSubType.Fossil)
                {
                }
                else if (CurSubType == ActSummonSubType.Glyphs)
                {
                }
                else if (CurSubType == ActSummonSubType.Pet)
                {
                }
            }
        }

        private void CheckGiftRedPoint()
        {
            if (!Open)
            {
               
                return;
            }


            bool haveFreeReward = HaveGiftReward();
            if (haveFreeReward)
            {
                if (CurSubType == ActSummonSubType.Fossil)
                {
                }
                else if (CurSubType == ActSummonSubType.Glyphs)
                {
                }
                else if (CurSubType == ActSummonSubType.Pet)
                {
                }
            }
        }

        public bool HaveGiftReward()
        {
            var pkgCfgs = GetPkgCfgs(ActId);
            var freePackages = pkgCfgs.FindAll(p => p.RechargeId == 0);
            bool haveFreeReward = false;
            for (int i = 0; i < freePackages.Count; i++)
            {
                var packageCfg = freePackages[i];
                GotShopDic.TryGetValue(packageCfg.Id, out int buyTimes);
                if (buyTimes < packageCfg.BuyLimit) haveFreeReward = true;
                if (haveFreeReward) break;
            }

            return haveFreeReward;
        }


        public bool HaveTaskReward()
        {
            bool haveReward = false;
            if (CurSubType == ActSummonSubType.Fossil)
            {
                for (int i = 0; i < FossilTaskCfgs.Count; i++)
                {
                    var taskCfg = FossilTaskCfgs[i];
                    haveReward = Times >= FossilTaskCfgs[i].Times && !GotTaskList.Contains(taskCfg.Id);
                    if (haveReward) break;
                }
            }
            else if (CurSubType == ActSummonSubType.Glyphs)
            {
                for (int i = 0; i <GlyphsTaskCfgs.Count; i++)
                {
                    var taskCfg = GlyphsTaskCfgs[i];
                    haveReward = Times >= GlyphsTaskCfgs[i].Times && !GotTaskList.Contains(taskCfg.Id);
                    if (haveReward) break;
                }
            }
            else if (CurSubType == ActSummonSubType.Pet)
            {
                for (int i = 0; i < PetTaskCfgs.Count; i++)
                {
                    var taskCfg = PetTaskCfgs[i];
                    haveReward = Times >= PetTaskCfgs[i].Times && !GotTaskList.Contains(taskCfg.Id);
                    if (haveReward) break;
                }
            }
            return haveReward;
        }

        private void UpdateConfigs()
        {
            SetActivityCfg(ActId);

            if (PetTaskCfgs == null)
            {
                PetTaskCfgs = new List<ActivityPartnerSummonCfg>();
                var list = new List<ActivityPartnerSummonCfg>();
                var cfgs = ConfigCenter.ActivityPartnerSummonCfgColl.DataItems;
                for (int i = 0; i < cfgs.Count; i++)
                {
                    PetTaskCfgs.Add(cfgs[i]);
                }
            }

            if (GlyphsTaskCfgs == null)
            {
                GlyphsTaskCfgs = new List<ActivityGlyphsSummonCfg>();
                var list = new List<ActivityGlyphsSummonCfg>();
                var cfgs = ConfigCenter.ActivityGlyphsSummonCfgColl.DataItems;
                for (int i = 0; i < cfgs.Count; i++)
                {
                    GlyphsTaskCfgs.Add(cfgs[i]);
                }
            }

            if (FossilTaskCfgs == null)
            {
                FossilTaskCfgs = new List<ActivityFossilSummonCfg>();
                var list = new List<ActivityFossilSummonCfg>();
                var cfgs = ConfigCenter.ActivityFossilSummonCfgColl.DataItems;
                for (int i = 0; i < cfgs.Count; i++)
                {
                    FossilTaskCfgs.Add(cfgs[i]);
                }
            }

            if (!PackageCfgs.ContainsKey(ActId))
            {
                var pkgCfgs = ConfigCenter.PackageCfgColl.GetDataByRule((int)PackageRuleType.ActSummonStandard);
                var curCfgs = pkgCfgs.FindAll(p => p.ActivityId == ActId);
                curCfgs.Sort((a,b)=>a.Num.CompareTo(b.Num));
                PackageCfgs.Add(ActId, curCfgs);
            }
        }

        private void RecordShopBuyTime(int packageCfgId)
        {
            if (GotShopDic.ContainsKey(packageCfgId))
            {
                GotShopDic[packageCfgId]++;
            }
            else
            {
                GotShopDic.Add(packageCfgId, 1);
            }
            CheckGiftRedPoint();
        }

        private void RecordGetTaskReward(int taskId)
        {
            GotTaskList.Add(taskId);
            CheckRound();
            CheckTaskRedPoint();
        }

        /// <summary>
        /// 记录分数
        /// </summary>
        private void RecordTimes(int time)
        {
            Times += time;
            DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.MasterScoreChanged);
            CheckTaskRedPoint();
        }

        private void CheckRound()
        {
            bool bAllComplete = false;

            if (CurSubType == ActSummonSubType.Fossil)
            {
                for (int i = 0; i < FossilTaskCfgs.Count; i++)
                {
                    bAllComplete = GotTaskList.Contains(FossilTaskCfgs[i].Id);
                    if (!bAllComplete)
                    {
                        break;
                    }
                }
            }
            else if (CurSubType == ActSummonSubType.Glyphs)
            {
                for (int i = 0; i < GlyphsTaskCfgs.Count; i++)
                {
                    bAllComplete = GotTaskList.Contains(GlyphsTaskCfgs[i].Id);
                    if (!bAllComplete)
                    {
                        break;
                    }
                }
            }
            else if (CurSubType == ActSummonSubType.Pet)
            {
                for (int i = 0; i < PetTaskCfgs.Count; i++)
                {
                    bAllComplete = GotTaskList.Contains(PetTaskCfgs[i].Id);
                    if (!bAllComplete)
                    {
                        break;
                    }
                }
            }

            if (bAllComplete)
            {
                AddRound();
            }
        }

        private void AddRound()
        {
            if (CurRound >= MaxTaskTurn) return;
            CurRound++;

            GotTaskList.Clear();

            int lastMaxTaskValue = 0;
            if (CurSubType == ActSummonSubType.Fossil)
            {
                lastMaxTaskValue = FossilTaskCfgs[FossilTaskCfgs.Count - 1].Times;
            }
            else if (CurSubType == ActSummonSubType.Glyphs)
            {
                lastMaxTaskValue = GlyphsTaskCfgs[GlyphsTaskCfgs.Count - 1].Times;
            }
            else if (CurSubType == ActSummonSubType.Pet)
            {
                lastMaxTaskValue = PetTaskCfgs[PetTaskCfgs.Count - 1].Times;
            }

            Times = Times - lastMaxTaskValue;
            if (Times < 0) Times = 0;
            DataEvent.AllActivityContainer.TriggerEvent(AllActivityEventType.ActRoundChanged, ActType);
        }

        protected override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
            DataEvent.PayContainer.AddListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSummonStandardSync, HandleRspSummonStandardSync);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSummonStandardFreePkg, HandleRspSummonStandardFreePkg);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSummonStandardReward, HandleRspSummonStandardReward);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFossilGaCha, HandleRspFossilGaCha); // 化石召唤
            //DataCenter.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGlyphsGaCha, HandleGlyphsGaCha); // 图腾召唤
            DataEvent.ItemContainer.AddListener<int, long>(ItemEventType.ItemNumReduce, HandleItemChange);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
            DataEvent.PayContainer.RemoveListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSummonStandardSync, HandleRspSummonStandardSync);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSummonStandardFreePkg, HandleRspSummonStandardFreePkg);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSummonStandardReward, HandleRspSummonStandardReward);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFossilGaCha, HandleRspFossilGaCha); // 化石召唤
            //DataCenter.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGlyphsGaCha, HandleGlyphsGaCha); // 图腾召唤
            DataEvent.ItemContainer.RemoveListener<int, long>(ItemEventType.ItemNumReduce, HandleItemChange);
        }

        private void HandleCrossDay()
        {
            List<int> freePackageIds = new List<int>();
            foreach (var item in GotShopDic)
            {
                int packageCfgId = item.Key;
                var cfg = ConfigCenter.PackageCfgColl.GetDataById(packageCfgId);
                if (cfg.RechargeId <= 0)
                {
                    freePackageIds.Add(packageCfgId);
                }
            }

            for (int i = 0; i < freePackageIds.Count; i++)
            {
                GotShopDic[freePackageIds[i]] = 0;
            }

            CheckGiftRedPoint();
        }

        private void HandlePayReward(int id, bool isUseCard, Rewards rewards)
        {
            var packageCfgList = ConfigCenter.PackageCfgColl.GetDataByRechargeId(id);
            if (DataUtils.IsNull(packageCfgList))
            {
                return;
            }
            var packageCfg = packageCfgList[0];
            if (packageCfg.Rule == (int)PackageRuleType.ActSummonStandard)
            {
                DataUtils.AddReward(rewards);
                RecordShopBuyTime(packageCfg.Id);
            }
        }

        private void HandleRspSummonStandardSync(IMessage message)
        {
            var data = message as RspSummonStandardSync;
            if (data.Status != 0)
            {
                return;
            }
            SetData(data.SummonStandardMgr);
        }

        private void HandleRspSummonStandardFreePkg(IMessage message)
        {
            var data = message as RspSummonStandardFreePkg;
            if (data.Status != 0 || data.Typ != ActId)
            {
                return;
            }

            DataUtils.AddReward(data.Rewards);
            RecordShopBuyTime(data.PkgId);
        }

        private void HandleRspSummonStandardReward(IMessage message)
        {
            var data = message as RspSummonStandardReward;
            if (data.Status != 0)
            {
                return;
            }

            DataUtils.AddReward(data.Rewards);
            RecordGetTaskReward(data.LevelId);
        }

        private void HandleRspFossilGaCha(IMessage message)
        {
            var data = message as RspFossilGaCha;
            if (data.Status != 0)
            {
                return;
            }

            if (!IsOpen(ActSummonSubType.Fossil)) return;

            int num = data.Typ == (int)SummonType.SummonTen ? 10 : 1;
            RecordTimes(num);
        }

        private void HandleGlyphsGaCha(IMessage message)
        {
            //RspGlyphsGaCha rspGlyphsGaCha = message as RspGlyphsGaCha;
            //if (rspGlyphsGaCha.Status != 0)
            //    return;

            //if (!IsOpen(ActSummonSubType.Glyphs)) return;

            //int times = rspGlyphsGaCha.Typ == 2 ? 10 : 1;
            //RecordTimes(times);
        }

        private void HandleItemChange(int itemId, long num)
        {
            if (itemId != ItemConst.AdvanceSummon) return;
            if (!IsOpen(ActSummonSubType.Pet)) return;
            RecordTimes((int)num);
        }
    }
}