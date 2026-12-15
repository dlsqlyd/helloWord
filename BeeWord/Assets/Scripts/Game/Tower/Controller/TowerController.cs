using System;
using System.Collections.Generic;
using System.Linq;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using SP.Framework;
using BGame.Battle;
using Google.Protobuf.Collections;
using Slot.Data;
using Slot.Game;
using SP.Base;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public class TowerController : BaseController<TowerController>
    {
        [Preserve]
        public TowerController() { }

        private const string TowerMainUIPath = "prefabs/ui/tower/tower_main_ui.prefab";
        private const string TowerRankUIPath = "prefabs/ui/tower/tower_rank_ui.prefab";
        private const string TowerRewardUIPath = "prefabs/ui/tower/tower_reward_ui.prefab";
        private const string TowerSweepUIPath = "prefabs/ui/tower/tower_sweep_ui.prefab";
        private const string TowerBattleSettlementUIPath = "prefabs/ui/tower/tower_battle_settlement_ui.prefab";

        public const string TOWER_ATK_FORMATION = "tower_atk_formation_";

        private bool isClickBattle = false;

        public override void InitController()
        {
            base.InitController();
        }

        public void OpenTowerMainUI()
        {
            ManagerCenter.UiMgr.OpenUI<TowerMainUI>(TowerMainUIPath);
        }

        public void OpenTowerRankUI()
        {
            ManagerCenter.UiMgr.OpenUI<TowerRankUI>(TowerRankUIPath);
        }

        public void OpenTowerRewardUI()
        {
            ManagerCenter.UiMgr.OpenUI<TowerRewardUI>(TowerRewardUIPath);
        }

        public void OpenTowerSweepUI()
        {
            ManagerCenter.UiMgr.OpenUI<TowerSweepUI>(TowerSweepUIPath);
        }

        // 打开战斗结算界面
        public void OpenTowerBattleSettleUI(bool isWin, List<RewardData> list, int floorId)
        {
            ManagerCenter.UiMgr.OpenUI<TowerBattleSettlementUI>(TowerBattleSettlementUIPath, isWin, list, floorId);
        }


        // 扫荡
        public void SendQuickFightTowerFloor()
        {
            var data = new ReqQuickFightTowerFloor();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqQuickFightTowerFloor, data);
        }

        // 刷新技能
        public void SendRefreshSkillTowerFloor(BattleSkillRefreshTyp refreshType)
        {
            var data = new ReqRefreshSkillTowerFloor();
            data.FreshTyp = (int)refreshType;
            data.FloorId = DataCenter.TowerData.CurFightFloorId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqRefreshSkillTowerFloor, data);
        }

        // 查看排行榜
        public void SendRankTowerFloor()
        {
            var data = new ReqRankTowerFloor();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqRankTowerFloor, data);
        }

        // 看广告增加挑战次数
        public void SendAddFightTimesByAdvTowerFloor()
        {
            var data = new ReqAddFightTimesByAdvTowerFloor();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqAddFightTimesByAdvTowerFloor, data);
        }

        // 选择技能
        public void SendSelectSkillTowerFloor(int position, int skillId, int replSkillId)
        {
            var data = new ReqSelectSkillTowerFloor();
            data.Position = position;
            data.SkillId = skillId;
            data.ReplSkillId = replSkillId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSelectSkillTowerFloor, data);
        }

        // 战斗前同步
        public void SendBeforeFightSyncTowerFloor(int floorId)
        {
            var data = new ReqBeforeFightSyncTowerFloor();
            data.FloorId = floorId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqBeforeFightSyncTowerFloor, data);
        }

        /// <summary>
        /// 战斗结算
        /// </summary>
        /// <param name="floorId">对应towerfloor的Id</param>
        /// <param name="isWin">是否胜利</param>
        public void SendPassFightTowerFloor(bool isWin, int floorId, bool isBattleEnd = false)
        { 
            var data = new ReqPassFightTowerFloor();
            data.Signature = ProgramHash.Hash($"FloorId={floorId}&iswin={isWin.ToString().ToLower()}");
            data.FloorId = floorId;
            data.IsWin = isWin;
            data.VerifyData = BattleController.Instance.GetBattleVerifyData();
            data.VerifyData.IsSettle = isBattleEnd;
            UnityEngine.Debug.Log(" IsWin = " + isWin + " / floorId="+floorId + " / IsSettle：" + isBattleEnd);
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqPassFightTowerFloor, data);
        }

        // 设置进攻阵容
        public void SetAtkForm(int heroId, List<int> skillIds)
        {
            if (skillIds == null || skillIds.Count == 0) return;
            string key = $"{TOWER_ATK_FORMATION}{heroId}";
            string skillIdsString = string.Join(",", skillIds);
            DataUtils.SetLocalPrivateStrData(key, skillIdsString);
        }

        // 获取进攻阵容
        public FormInfo GetAtkForm(int heroId)
        {
            string key = $"{TOWER_ATK_FORMATION}{heroId}";
            string skillIdsString = DataUtils.GetLocalPrivateStrData(key, "");
            if (string.IsNullOrEmpty(skillIdsString)) return null;

            List<int> skillIds = new List<int>();
            string[] idArray = skillIdsString.Split(',');
            foreach (string idStr in idArray)
            {
                if (int.TryParse(idStr, out int skillId))  // 安全转换
                {
                    skillIds.Add(skillId);
                }
            }

            FormInfo formInfo = new FormInfo();
            formInfo.LeaderId = heroId;
            formInfo.SkillIds.AddRange(skillIds);
            return formInfo;
        }


        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspQuickFightTowerFloor, HandleRspQuickFightTowerFloor);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBeforeFightSyncTowerFloor, HandleRspBeforeFightSyncTowerFloor);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPassFightTowerFloor, HandleRspPassFightTowerFloor);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRefreshSkillTowerFloor, HandleRspRefreshSkillTowerFloor);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRankTowerFloor, HandleRspRankTowerFloor);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspAddFightTimesByAdvTowerFloor, HandleRspAddFightTimesByAdvTowerFloor);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSelectSkillTowerFloor, HandleRspSelectSkillTowerFloor);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRefreshSkillTowerFloor, HandleRefreshSkillTowerFloor);
            GameEvent.BattleContainer.AddListener<BattleMode, JInt>(BattleEventType.BattleEnd, OnBattleEnd);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspQuickFightTowerFloor, HandleRspQuickFightTowerFloor);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBeforeFightSyncTowerFloor, HandleRspBeforeFightSyncTowerFloor);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPassFightTowerFloor, HandleRspPassFightTowerFloor);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRefreshSkillTowerFloor, HandleRspRefreshSkillTowerFloor);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRankTowerFloor, HandleRspRankTowerFloor);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspAddFightTimesByAdvTowerFloor, HandleRspAddFightTimesByAdvTowerFloor);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSelectSkillTowerFloor, HandleRspSelectSkillTowerFloor);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRefreshSkillTowerFloor, HandleRefreshSkillTowerFloor);
            GameEvent.BattleContainer.RemoveListener<BattleMode, JInt>(BattleEventType.BattleEnd, OnBattleEnd);
        }


        private void HandleRefreshSkillTowerFloor(IMessage message)
        {
            var data = message as RspRefreshSkillTowerFloor;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspRefreshSkillTowerFloor, data.Status);
                return;
            }

            BattleController.Instance.RefreshBattleInfo(data.Data.BattleInfo);
		  
            if (data.FreshTyp == (int)BattleSkillRefreshTyp.Item)
            {
                DataCenter.BagData.ReduceItem(ItemConst.BattleSkillRefreshItemId, 1);
            }
        }
        
        
        private void OnBattleEnd(BattleMode battleMode, JInt isWin)
        {
            if (battleMode != BattleMode.TowerBattle)
                return;
            MonsterGenerateSingletonComponent generate = BattleDataManager.Instance.GetWorld()
                .GetSingletonComp<MonsterGenerateSingletonComponent>();
            BattleStatComponent battleStatComponent = BattleDataManager.Instance.GetWorld().HeroEntity.BattleStatComponent;
            BattleController.Instance.AddStatisticsToBattleVerifyData(BattleDataManager.Instance.GetWorld(), battleStatComponent);
            SendPassFightTowerFloor(isWin == BattleUtils.GetBoolTrueValue(), generate.DefGenerate.ChapterId, true);
        }

        private void HandleRspQuickFightTowerFloor(IMessage message)
        {
            RspQuickFightTowerFloor data = message as RspQuickFightTowerFloor;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspQuickFightTowerFloor, data.Status);
                return;
            }
            GameUtils.ShowServerRewards(data.Rewards);
        }

        private void HandleRspBeforeFightSyncTowerFloor(IMessage message)
        {
            RspBeforeFightSyncTowerFloor data = message as RspBeforeFightSyncTowerFloor;
            if (data.Status != 0 && data.Status != 101) //;101 重复发送请求
            {
                GameUtils.ShowServerCode(RspGameMsg.RspBeforeFightSyncTowerFloor, data.Status);
                return;
            }
            
            BattleController.Instance.FreeRefreshSkillTimes = data.Data.BattleInfo.FreeRefreshSkillTimes;
            int max = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.MainChapterPowerADRefresh).Value;
            BattleController.Instance.AdRefreshSkillTimes = max - data.Data.BattleInfo.AdRefreshSkillTimes;
            if (ManagerCenter.SceneMgr.IsInScene("battle_scene.unity"))
            {
                SendPassFightTowerFloor(true, data.FloorId);
                return;
            }

            GoTowerBattle(data.AtkCamp, () =>
            {
                UnityEngine.Debug.Log(" === data.FloorId " +data.FloorId + " CurPassedFloorCfgId = " + DataCenter.TowerData.GetCurCanFightId(out bool isRealMax));
                int CanFightId = DataCenter.TowerData.GetCurCanFightId(out isRealMax);
                if ((isRealMax && data.FloorId <= CanFightId) || (!isRealMax && data.FloorId < CanFightId))
                {
                    SendPassFightTowerFloor(true, data.FloorId);
                }
                else
                {
                    RETime.Instance.CreateSchedule(() =>
                    {
                        EntityWorld entityWorld = BattleDataManager.Instance.GetWorld();
                        entityWorld.IsStart = true;
                    }, 2f);
                }
            });  // 进入战斗场景
        }
        
        public void GoTowerBattle(CampDigestDetail digest, Action callback)
        {
            if (isClickBattle)
                return;
            isClickBattle = true;
            RETime.Instance.CreateSchedule(() =>
            {
                isClickBattle = false;
            }, 2.55f);
            BattleController.Instance.OpenSceneTransUI();
            EntityWorld world = BattleDataManager.Instance.GetWorld();
            if (world != null)
            {
                world.IsStart = false;
                world.CurTime = 0;
            }
            BattleDataManager.Instance.BattleMode = BattleMode.TowerBattle;
            BattleController.Instance.InitBattleSkill(1);
            DataCenter.AdventureData.DropRewardDatas.Clear();
            ManagerCenter.SceneMgr.ChangeScene<BattleScene>("battle_scene.unity", (scene) =>
            {
                ManagerCenter.UiMgr.CloseAllUI();
                EntityWorld entityWorld = BattleDataManager.Instance.GetWorld();
                Simulation Sim = entityWorld.Sim;
                PlayerInfoEntity atkinfo = new PlayerInfoEntity(digest.RoleId);
                atkinfo.SetDetailInfo(digest);
                entityWorld.HeroEntity = BattleController.Instance.CreateHero(Sim, atkinfo, CAMP_TYPE.CampAttack, 1);
                MonsterGenerateSingletonComponent monsterGenerateComp = entityWorld.GetSingletonComp<MonsterGenerateSingletonComponent>();
                bool isRealMax = false;
                int lastId = DataCenter.TowerData.GetCurCanFightId(out isRealMax);
                {
                    monsterGenerateComp.DataLevelId = DataCenter.TowerData.GetCurCanFightId(out isRealMax);
                    if (isRealMax)
                        monsterGenerateComp.DataLevelId++;
                    TowerFloorCfg cfg = ConfigCenter.TowerFloorCfgColl.GetDataById(monsterGenerateComp.DataLevelId);
                    if (cfg == null)
                    {
                        var lastcfg = ConfigCenter.TowerFloorCfgColl.GetDataById(lastId);
                        var list = BattleCfgManager.TowerFloorColl.DataItems;
                        for (int i = 0; i < list.Count; i++)
                        {
                            if (list[i].Chapter == lastcfg.Chapter + 1 && list[i].Floor == 1)
                            {
                                cfg = list[i];
                                monsterGenerateComp.DataLevelId = cfg.Id;
                                break;
                            }
                        }
                    }
                }
                bool isAuto = AdventureController.Instance.MainBossAutoUseSkill;
                BattleController.Instance.CreateBattleVerifyData(isAuto, BattleDataManager.Instance.BattleMode, monsterGenerateComp.DataLevelId);
                BattleUIController.Instance.OpenBattleUI();
                entityWorld.IsStart = false;
                callback.Invoke();
                // RETime.Instance.CreateSchedule(() =>
                // {
                //     GameEvent.BattleContainer.TriggerEvent(BattleEventType.GoOutTransDoor);
                // }, 0.92f);
            });
            // RETime.Instance.CreateSchedule(() =>
            // {
            //     EntityWorld entityWorld = BattleDataManager.Instance.GetWorld();
            //     entityWorld.IsStart = true;
            // }, 3.32f);
        }

        private void HandleRspPassFightTowerFloor(IMessage message)
        {
            RspPassFightTowerFloor data = message as RspPassFightTowerFloor;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspPassFightTowerFloor, data.Status, () =>
                {
                    BattleController.Instance.BackMainScene(()=>
                    {
                        //WorldBossController.Instance.OpenWorldBossMainUI();
                    });
                }, () =>
                {
                    BattleController.Instance.BackMainScene(()=>
                    {
                        //WorldBossController.Instance.OpenWorldBossMainUI();
                    });
                });
                return;
            }
            List<RewardData> list = DataUtils.ServerRewardsConvertReward( data.Rewards);
            if (!DataUtils.IsNull(data.Rewards))
            {
                DataCenter.AdventureData.DropRewardDatas.AddRange(list);
            }
            UnityEngine.Debug.Log(" UnselectedSkills count =  " + data.Data.BattleInfo.UnselectedSkills.Count);
            var monsterGenerateComp = BattleDataManager.Instance.GetWorld().GetSingletonComp<MonsterGenerateSingletonComponent>();
            TowerFloorCfg towerFloorCfg = null;
            if (monsterGenerateComp == null || monsterGenerateComp.DefGenerate == null) 
                towerFloorCfg = DataCenter.TowerData.GetFirstFloorInCurDiff();
            else
            {
                towerFloorCfg = BattleCfgManager.TowerFloorColl.GetDataById(data.FloorId);
            }
            if (!data.IsWin || (towerFloorCfg != null && towerFloorCfg.LastFloor == 1))
            {
                List<RewardData> dropRewardDatas = DataCenter.AdventureData.GetSortDropRewards();
                OpenTowerBattleSettleUI(data.IsWin, dropRewardDatas, data.FloorId);
            }
            else if (data.Data.BattleInfo.UnselectedSkills.Count > 0)
            {
                BattleController.Instance.RefreshBattleInfo(data.Data.BattleInfo);
                BattleUIController.Instance.OpenSkillSelectUI(BattleController.Instance.SelectedSkills);
            }
            else
            {
                MonsterGenerateData generateData = monsterGenerateComp.DefGenerate;
                if (generateData != null)
                    GameEvent.BattleContainer.TriggerEvent<int, int, int>(BattleEventType.RefreshChapterPro, generateData.ChapterId, generateData.LevelId, generateData.Wave);
                if (DataCenter.TowerData.CurFightFloorId < DataCenter.TowerData.GetCurCanFightId(out bool isRealMax))
                {
                    TowerController.Instance.SendPassFightTowerFloor(true, DataCenter.TowerData.CurFightFloorId + 1);
                }
            }

        }

        private void HandleRspRefreshSkillTowerFloor(IMessage message)
        {
            RspRefreshSkillTowerFloor data = message as RspRefreshSkillTowerFloor;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspRefreshSkillTowerFloor, data.Status);
                return;
            }
            BattleController.Instance.FreeRefreshSkillTimes = data.Data.BattleInfo.FreeRefreshSkillTimes;
            int max = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.MainChapterPowerADRefresh).Value;
            BattleController.Instance.AdRefreshSkillTimes = max - data.Data.BattleInfo.AdRefreshSkillTimes;
        }

        // 世界boss排行榜
        private void HandleRspRankTowerFloor(IMessage message)
        {
            RspRankTowerFloor data = message as RspRankTowerFloor;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspRankTowerFloor, data.Status);
                return;
            }
        }

        private void HandleRspAddFightTimesByAdvTowerFloor(IMessage message)
        {
            RspAddFightTimesByAdvTowerFloor data = message as RspAddFightTimesByAdvTowerFloor;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspAddFightTimesByAdvTowerFloor, data.Status);
                return;
            }
        }

        private void HandleRspSelectSkillTowerFloor(IMessage message)
        {
            RspSelectSkillTowerFloor data = message as RspSelectSkillTowerFloor;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspSelectSkillTowerFloor, data.Status);
                return;
            }
            if (DataCenter.TowerData.CurFightFloorId < DataCenter.TowerData.GetCurCanFightId(out bool isRealMax))
            {
                TowerController.Instance.SendPassFightTowerFloor(true, DataCenter.TowerData.CurFightFloorId + 1);
            }
            AdventureController.instance.ReFreshBattleSkill(data.SkillId, data.Data.BattleInfo);
        }
        
    }
}
