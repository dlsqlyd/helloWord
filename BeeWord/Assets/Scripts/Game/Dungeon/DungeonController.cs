using System;
using System.Collections.Generic;
using BGame.Battle;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Base;
using SP.Framework;
using UnityEngine.Scripting;
using UnityEngine.UIElements;


namespace Slot.Game
{
    public class DungeonController : BaseController<DungeonController>
    {
        [Preserve]
        public DungeonController() { }
        //主UI
        private const string uiPath = "prefabs/ui/dungeon/dungeon_select_ui.prefab";
        private const string infoPath = "prefabs/ui/dungeon/dungeon_info_ui.prefab";
        private const string towerPath = "prefabs/ui/dungeon/tower_info_ui.prefab";
        private const string battleSettlePath = "prefabs/ui/battle/battle_settle_ui.prefab";
        private const float battleReturnDelayTime = 4.5f;
        private float nowReturnDelayTime = 4.5f;
        private bool isClickBattle = false;



        private List<RewardData> passRewardCache = new List<RewardData>();
        private int curOpenIndex = 0;//(int)FunctionType.TowerBattle1;
        public void OpenUI(int index = 0,Action<BaseUI> call = null)
        {
            ManagerCenter.UiMgr.OpenUI<DungeonSelectUI>(uiPath,call,index);
        }
        public void OpenInfoUI(int id)
        {
            ManagerCenter.UiMgr.OpenUI<DungeonInfoUI>(infoPath,id);
        }
        
        public void OpenTowerUI(int idx)
        {
            ManagerCenter.UiMgr.OpenUI<TowerInfoUI>(towerPath,idx);
        }
        public void OpenSettleUI(string title,string topTips,List<RewardData> rewards, bool isGotoMain = true)
        {
            ManagerCenter.UiMgr.OpenUI<BattleSettleUI>(battleSettlePath,title,topTips,rewards, isGotoMain);
        }

        public void SendStartBattle(int id)
        {
            ReqDungeonChallenge req = new ReqDungeonChallenge();
            req.StageId = id;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqDungeonChallenge, req);
        }

        public void SendTowerChallenge(int type,int layer,JInt isWin)
        {
            ReqBattleTrialTower req = new ReqBattleTrialTower();
            req.TowerType = type;
            req.IsWin = isWin == BattleUtils.GetBoolTrueValue();
            req.LayerNum = layer;
            req.StartTime = GameUtils.GetClientUTCTime();
            // RELog.Log("ReqBattleTrialTower:" + layer);
            // RELog.Log("ReqBattleTrialTowerTime:" + GameUtils.GetClientUTCTime());
            req.Signature = ProgramHash.Hash($"layerNum={layer}&iswin={(isWin == BattleUtils.GetBoolTrueValue()).ToString().ToLower()}");
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqBattleTrialTower, req);
        }

        public void SendSweepTower(int type, int count)
        {
            var towerInfo = DataCenter.DungeonData.GetTowerInfo(type);
            ReqSweepTrialTower req = new ReqSweepTrialTower();
            req.TowerType = type;
            req.SweepNum = count;
            //10连是付费。
            if(count  == 10)
                req.SweepType = 2;
            else
                req.SweepType = towerInfo.IsDaySweep ? 2 : 1;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSweepTrialTower, req);
        }

        public void SendReqTrialTowerSync()
        {
            ReqTrialTowerSync data = new ReqTrialTowerSync();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqTrialTowerSync, data);
        }

        public override void InitEventListener()
        {
            base.InitEventListener();
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossyDay);
            GameEvent.BattleContainer.AddListener<List<RewardData>,int>(BattleEventType.MonsterDrop,OnMonsterDrop);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDungeonChallenge, HandleChallenge);
            GameEvent.BattleContainer.AddListener<BattleMode, JInt>(BattleEventType.BattleEnd,OnBattleEnd);
            GameEvent.BattleContainer.AddListener<BattleMode,CampComponent>(BattleEventType.ClickMonster,OnMonsterClick);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBattleTrialTower, HandleTowerSettle);

        }

        public override void RemoveEventListener()
        {
            base.RemoveEventListener();
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossyDay);
            GameEvent.BattleContainer.RemoveListener<List<RewardData>,int>(BattleEventType.MonsterDrop,OnMonsterDrop);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDungeonChallenge, HandleChallenge);
            GameEvent.BattleContainer.RemoveListener<BattleMode, JInt>(BattleEventType.BattleEnd,OnBattleEnd);
            GameEvent.BattleContainer.RemoveListener<BattleMode,CampComponent>(BattleEventType.ClickMonster,OnMonsterClick);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBattleTrialTower, HandleTowerSettle);
        }

        private void HandleCrossyDay()
        {
            SendReqTrialTowerSync();
        }

        void HandleChallenge(IMessage msg)
        {
            RspDungeonChallenge rsp = msg as RspDungeonChallenge;
            if (rsp?.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspDungeonChallenge,rsp.Status);
                return;
            }
            passRewardCache.Clear();
            //GameEvent.GeneralContainer.TriggerEvent(GeneralType.MapChange,FunctionType.Instance,rsp.StageId);
        }
        void OnMonsterDrop(List<RewardData> rewardL, int entityId)
        {
            foreach (var reward in rewardL)
            {
                if (reward.Type == RewardType.Equip)
                {
                     passRewardCache.Add(reward);
                }
                else
                {
                    passRewardCache.Add(reward);
                }
            }
        }

        void OnBattleEnd(BattleMode mode, JInt isWin)
        {
            nowReturnDelayTime = battleReturnDelayTime;
           
        }

        void OnMonsterClick(BattleMode mode, CampComponent comp)
        {
            var monsterId = comp.CfgId;
            if (BattleUtils.IsPartner(comp))
            {
                //PetController.Instance.OpenPetInfoUI(comp.CfgId);
                return;
            }
            var waveData = BattleDataManager.Instance.GetWorld().HeroEntity.World.GetSingletonComp<MonsterGenerateSingletonComponent>().DefGenerate;
        }

        void HandleTowerSettle(IMessage msg)
        {
            RspBattleTrialTower rsp = msg as RspBattleTrialTower;
            if (rsp?.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspBattleTrialTower,rsp.Status);
                return;
            } 
            curOpenIndex = rsp.TowerType;
            if (rsp.IsWin)
            {
                var rewardData = DataUtils.ServerRewardsConvertReward(rsp.Rewards);
                // OpenSettleUI(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTower4),
                //     string.Empty, rewardData);
            }
            else
            {
              /*  MainBossController.Instance.OpenBattleFailUI(false, FunctionType.TowerBattle1);*/
            }
        }

        public void GotoMainBattle()
        {
            BattleController.Instance.GotoMainBattle(FunctionType.None, false, ()=> {

                GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainTagType.Adventure, 0, 0);
                OpenUI(0);
                OpenTowerUI(GetTowerIdxByType(curOpenIndex));
            });
        }

        int GetTowerIdxByType(int type)
        {
            int idx = 0;
           /* int[] towerTypeL = new int[2] { (int)FunctionType.TowerBattle1, (int)FunctionType.AutoSlot };
            for (int i = 0; i < towerTypeL.Length; i++)
            {
                if (towerTypeL[i] == type)
                {
                    idx = i;
                    break;
                }
            }*/

            return idx;
        }

        public void StartTowerChallenge(TowerCfg cfg)
        { 
            if (isClickBattle)
                return;
        }
    }
}