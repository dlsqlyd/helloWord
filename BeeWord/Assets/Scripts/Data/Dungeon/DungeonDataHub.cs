using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using SP.Base;

namespace Slot.Data
{
    public class DungeonDataHub : BaseData
    {
        //public DungeonMgr data;
        public TrialTowerMgr towerData;

        public static int[] towerTypeL = new int[] { }; //new int[2] { (int)FunctionType.TowerBattle1, (int)FunctionType.AutoSlot*/ };

        public int chapterCount = 1;
        public TowerCfg CurFightFloor;


        public override void HandleSync(RspSync syncData)
        {
            ////data = syncData.DungeonMgr;
            //towerData = syncData.TrialTowerMgr;
            //if (towerData == null)
            //    towerData = new TrialTowerMgr();
            //SetChapterCount();
            //RefreshTowerRed();
        }

        void SetChapterCount()
        {
            chapterCount = 1;
            for (int i = 0; i < ConfigCenter.DungeonCfgColl.Count; i++)
            {
                var cfgL = ConfigCenter.DungeonCfgColl.GetDataByChapter(chapterCount);
                if (cfgL != null && cfgL.Count > 0)
                {
                    chapterCount++;
                }
                else
                {
                    break;
                }
            }
        }

        void RefreshTowerRed()
        {
           
        }

        public TowerCfg GetTowerCfg(int type, int layer)
        {
            var list = ConfigCenter.TowerCfgColl.DataItems;
            for (int i = 0; i < list.Count; i++)
            {
                var cfg = list[i];
                if (cfg.Type == type && cfg.Floor == layer)
                {
                    return cfg;
                }
            }
            return null;
        }

        public TrialTowerInfo GetTowerInfo(int type)
        {
            towerData.Info.TryGetValue(type, out TrialTowerInfo infoData);
            if (infoData == null)
            {
                infoData = new TrialTowerInfo();
            }

            return infoData;
        }

        // 总共通过了多少关卡
        public int GetAllTowerTotalPassLayer()
        {
            /*var tower1Data = GetTowerInfo((int)FunctionType.TowerBattle1);
            var tower2Data = GetTowerInfo((int)FunctionType.AutoSlot);
            return tower1Data.MaxLayers + tower2Data.MaxLayers;*/
            return 0;
        }

        protected override void InitEventListener()
        {
            base.InitEventListener();
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBattleTrialTower, HandleTowerBattle);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSweepTrialTower, HandleTowerSweep);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDungeonChallenge, HandleDungeonChallenge);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTrialTowerSync, HandleRspTrialTowerSync);
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, OnCrossDay);
            DataEvent.MainContainer.AddListener<int>(MainDataType.PlayerUP, HandleRoleLvUp);
        }

        protected override void RemoveEventListener()
        {
            base.RemoveEventListener();
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBattleTrialTower, HandleTowerBattle);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSweepTrialTower, HandleTowerSweep);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDungeonChallenge, HandleDungeonChallenge);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTrialTowerSync, HandleRspTrialTowerSync);
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, OnCrossDay);
            DataEvent.MainContainer.RemoveListener<int>(MainDataType.PlayerUP, HandleRoleLvUp);
        }

        void HandleRoleLvUp(int lv)
        {
            RefreshTowerRed();
        }

        void OnCrossDay()
        {
            /*
            foreach (var kv in towerData.Info)
            {
                kv.Value.IsDaySweep = false;
                kv.Value.DailySweep = 0;
            }
          */
          /*  foreach (var kv in data.FreeClgTime)
            {
                data.FreeClgTime[kv.Key] = 0;
            }*/
            RefreshTowerRed();
        }

        void HandleTowerBattle(IMessage msg)
        {
            RspBattleTrialTower rsp = msg as RspBattleTrialTower;
            if (rsp?.Status != 0)
            {
                return;
            }
            RELog.Log("RspBattleTrialTower:" + rsp.LayerNum);
            RELog.Log("RspBattleTrialTower:IsWin:" + rsp.IsWin);
            if (rsp.IsWin)
            {
                DataUtils.AddReward(rsp.Rewards);
                if (!towerData.Info.ContainsKey(rsp.TowerType))
                {
                    towerData.Info[rsp.TowerType] = new TrialTowerInfo();
                }
                towerData.Info[rsp.TowerType].MaxLayers = rsp.LayerNum;
            }


            // DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.TowerChallengeTimesTask, 1);
            DataEvent.ActivityAgencyTaskContainer.TriggerEvent(ActivityAgencyEventType.DoTask, ActivityAgencyTaskType.TowerChallengeTimesTask, 1);
            DataEvent.FossilTaskContainer.TriggerEvent(FossilEventType.DoTask, FossilTaskType.TowerChallengeTask, 1);
            

        }
        void HandleTowerSweep(IMessage msg)
        {
            RspSweepTrialTower rsp = msg as RspSweepTrialTower;
            if (rsp?.Status != 0)
            {
                return;
            }
            DataUtils.AddReward(rsp.Rewards);
            var cfg = ConfigCenter.TowerCfgColl.GetDataByType(rsp.TowerType)[0];
            //如果是免费，把免费扫荡状态同步为服务器状态。
            if(rsp.SweepType == 1)
            {
                towerData.Info[rsp.TowerType].IsDaySweep = rsp.IsDaySweep;
            }
            else
            {
                //直接扣除数量
                int DailySweep = (int)rsp.DailySweep;
                DailySweep = DailySweep < 1 ? 1 : DailySweep;
			    int cost = cfg.Sweep[(int)rsp.DailySweep - 1];
                DataCenter.BagData.ReduceItem(ItemConst.DiamondId, cost);
            }
            towerData.Info[rsp.TowerType].DailySweep = rsp.DailySweep;
            RefreshTowerRed();
            /*     DataEvent.MainTaskContainer.TriggerEvent(TaskEventType.AccrueProgress, TaskType.ChallengeOrSwapTower, 1);*/
            // DataEvent.ActivityTaskContainer.TriggerEvent(ActivityEventType.DoTask, ActivityTaskType.TowerChallengeTimesTask, 1);
            DataEvent.ActivityAgencyTaskContainer.TriggerEvent(ActivityAgencyEventType.DoTask, ActivityAgencyTaskType.TowerChallengeTimesTask, 1);
            DataEvent.FossilTaskContainer.TriggerEvent(FossilEventType.DoTask, FossilTaskType.TowerChallengeTask, 1);
        }

        void HandleDungeonChallenge(IMessage msg)
        {
          /*  RspDungeonChallenge rsp = msg as RspDungeonChallenge;
            if (rsp?.Status != 0)
            {
                return;
            }
            if (!data.FreeClgTime.ContainsKey(rsp.StageId))
            {
                data.FreeClgTime[rsp.StageId] = 0;
            }
            var cfg = ConfigCenter.DungeonCfgColl.GetDataById(rsp.StageId);
            if (cfg.FreeTimes <= data.FreeClgTime[rsp.StageId])
            {
                DataCenter.BagData.ReduceItem(ItemConst.DungeonItem, cfg.Cost);
            }
            else
            {
                data.FreeClgTime[rsp.StageId]++;
            }*/
        }

        private void HandleRspTrialTowerSync(IMessage msg)
        {
            RspTrialTowerSync data = msg as RspTrialTowerSync;
            if (data.Status != 0)
            {
                return;
            }

            var towerType = data.TowerType;
            if (towerData.Info.ContainsKey(towerType))
            {
                var info = data.Info;
                var towerInfo = towerData.Info[towerType];
                towerInfo.MaxLayers = info.MaxLayers;
                towerInfo.LastChallengeTime = info.LastChallengeTime;
                towerInfo.IsDaySweep = info.IsDaySweep;
                towerInfo.DailySweep = info.DailySweep;
            }
        }

    }
}