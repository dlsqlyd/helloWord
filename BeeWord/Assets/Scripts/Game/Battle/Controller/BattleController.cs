using System;
using System.Collections.Generic;
using Google.Protobuf;
using Slot.Config;
using Slot.Data;
using Qd.Proto; 
using SP.Framework;
using BGame.Battle;
using UnityEngine;
using Google.Protobuf.Collections;
using BGame.Battle.Client;
using UnityEngine.Scripting;
using SP.Base;
using BattleLog = Qd.Proto.BattleLog;

namespace Slot.Game
{
    public enum AttrPartType
    {
        Hero = 4,       //主角
        Pet = 5,        //宠物
        Skill = 6,      //技能！//这个在mode里面是没有的
        PetCol = 13,    //宠物星级收集
        Gem = 14,       //宝石
        Shell = 15,     //化石
        SKillAdd = 16,  //技能附加的值
        Talent = 17,    //天赋加成。
        PetSKill = 18,  //宠物技能加成
    }
    public partial class BattleController : BaseController<BattleController>
    {
        [Preserve]
        public BattleController() { }
        public List<EntityBase> OnLineRoles = new List<EntityBase>();
        //记录服务器发送的数据
        // public RepeatedField<WorldBossTeamRoleInfo> Roles { get; private set; }
        public Dictionary<int, StatisticsData> Statistics = new Dictionary<int, StatisticsData>();
        public bool IsHeroAttack = true;
        private CameraLayer BLCamera;
        public Vector3 CameraUIPos = Vector3.zero;
        private int Spd2Percent;
        private int Spd3Percent;
        private bool isClickBattle = false;
        private int heatCount = 0;
        Dictionary<string, int> FrameCountDic;

        //局内非战斗数据 bengin
        public List<BattleSkillInfo> SelectedSkills = new List<BattleSkillInfo>();
        public int FreeRefreshSkillTimes = 0;
        public int AdRefreshSkillTimes = 0;
        public List<BattleSkillInfo> MainBattleSkills = new List<BattleSkillInfo>();
        public List<BattleSkillInfo> AllBattleSkills = new List<BattleSkillInfo>();

        private BattleVerifyData battleVerifyData; //战斗校验数据
        // 当前冒险战斗使用的客户端三消布阵快照
        private IReadOnlyList<AdventureFormationHeroData> currentAdventureFormation = Array.Empty<AdventureFormationHeroData>();

        // 获取当前冒险战斗使用的只读布阵快照
        public IReadOnlyList<AdventureFormationHeroData> GetCurrentAdventureFormation()
        {
            return currentAdventureFormation;
        }

        private PlayerInfoEntity TempAtkinfo;
        //局内非战斗数据 end
        public Simulation Sim;

        public bool IsTriggerFail;

        public override void InitController()
        {
            InitHero();
            Spd2Percent = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.battle_speed2).Value;
            Spd3Percent = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.battle_speed3).Value;
            _ = BattleControllerSoulGear.Instance;
            heatCount = 0;
        }

        public CameraLayer GetCameraLayer()
        {
            if (BLCamera == null)
            {
                var list = GameObject.FindObjectsOfType<CameraLayer>();
                if (list.Length > 0)
                    BLCamera = list[0];
            }
            return BLCamera;
        }


        public void ReadFrameCountDicFromLocal()
        {
            if (FrameCountDic != null)
            {
                return;
            }
            FrameCountDic = new Dictionary<string, int>();
            string path = "Assets/GameRes/frames/FrameCount.json";
            var configFile = ManagerCenter.ResMgr.LoadAssetSync<TextAsset>(path);
            FrameCountDic = Newtonsoft.Json.JsonConvert.DeserializeObject<Dictionary<string, int>>(configFile.text);
        }

        public int GetFrameCount(string name)
        {
            // if (FrameCountDic == null)
            // {
            //     ReadFrameCountDicFromLocal();
            // }
            // if (!FrameCountDic.TryGetValue(name, out int count))
            // {
            //     return 0;
            // }
            // return count;
            return 0;
        }


        public float GetBattleSpeed()
        {
            int lv = GetBattleSpeedLevel();
            if (lv == 1)
                return BattleConst.INIT_GAME_SPEED;
            else if (lv == 2)
                return BattleConst.INIT_GAME_SPEED * (Spd2Percent / 100f);
            else
                return BattleConst.INIT_GAME_SPEED * (Spd3Percent / 100f);
        }

        public int GetBattleSpeedLevel()
        {
            BattleMode battleMode = BattleDataManager.Instance.BattleMode;
            if (battleMode == BattleMode.BattleTest || battleMode == BattleMode.PilingBattle)
				return 1;
            return AdventureController.Instance.MainBossBattleSpeed;
        }

        public override void ClearController()
        {
            DestroyBattle();
            heatCount = 0;
        }

        public void SendMainLevelUseSkill(int skillId, int consume)
        {
            //var data = new ReqMainLevelUseSkill();
            //data.SkillId = skillId;
            //data.ConsumeNum = consume;
            //ManagerCenter.NetMgr.Send(ReqGameMsg.ReqMainLevelUseSkill, data);
        }

        public bool SendStartBattleEvent()
        {
            // EntityWorld world = BattleDataManager.Instance.GetWorld();
            // if (world == null)
            //     return false;
            // if (world.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
            //     return false;

            // // if (heatCount > 0)
            // // {
            // //     ShowBattleErrorMessageBox();
            // //     return true;
            // // }
            // ForceSendStartBattleEvent(world);
            return true;
        }

        public void ForceSendStartBattleEvent(EntityWorld world)
        {
            // var data = new ReqStartBattleEvent();
            // data.Init = new ReqInitBattle();
            // data.BtType = (Qd.Proto.BattleType)world.Sim.SimBattleMode;
            // if (world.HeroEntity != null)
            //     data.Init.AtkObj.Add(EntityToBtObject(world.HeroEntity));
            // var partnerSingle = world.GetSingletonComp<PartnerSingletonComponent>();
            // foreach (var key in partnerSingle.AtkPartners.Keys)
            // {
            //     PartnerData partner = partnerSingle.AtkPartners[key];
            //     EntityBase entity = world.GetEntity(partner.EntityId);
            //     if (entity != null)
            //         data.Init.AtkObj.Add(EntityToBtObject(entity));
            // }

            // int count = world.m_entityList.Count;
            // for (int i = 0; i < count; i++)
            // {
            //     EntityBase entity = world.m_entityList[i];
            //     CampComponent camp = entity.CampComponent;
            //     if (camp.CampType == CAMP_TYPE.CampAttack)
            //         continue;
            //     if (entity.AttrComponent == null)
            //         continue;
            //     data.Init.MonsterObj.Add(MonsterToBtObject(entity));
            // }
            // ManagerCenter.NetMgr.Send(ReqGameMsg.ReqStartBattleEvent, data);
            // heatCount++;
        }

        private BattleMonsterObject MonsterToBtObject(EntityBase entity)
        {
            BattleMonsterObject btObject = new BattleMonsterObject();
            btObject.Id = entity.CampComponent.CfgId;
            for (int i = 1; i < 5; i++)
            {
                AttributeType attrType = (AttributeType)i;
                long val = BattleCalcUtils.GetAllAttrVal(entity, attrType, false);
                BattleAttribute attr = new BattleAttribute();
                attr.Id = i * 10;
                attr.Val = val;
                btObject.Attr.Add(attr);   
            }
            return btObject;
        }


        private BattleObject EntityToBtObject(EntityBase entity)
        {
            BattleObject btObject = new BattleObject();
            btObject.Id = 1;
            if (entity.CampComponent.ObjectType == OBJECT_TYPE.Hero)
                btObject.Type = BattleTargetType.BttHero;
            else if (entity.CampComponent.ObjectType == OBJECT_TYPE.Partner)
                btObject.Type = BattleTargetType.BttPet;
            else if (entity.CampComponent.ObjectType == OBJECT_TYPE.Monster || BattleUtils.IsBoss(entity))
                btObject.Type = BattleTargetType.BttMonster;
            else
                UnityEngine.Debug.LogError(" error OBJECT_TYPE type = " + entity.CampComponent.ObjectType);
            btObject.Id = entity.CampComponent.CfgId;
            if (entity.LevelComponent != null)
                btObject.Lv = entity.LevelComponent.Lv;
            foreach (AttributeType attrType in Enum.GetValues(typeof(AttributeType)))
            {
                long val = BattleCalcUtils.GetAllAttrVal(entity, attrType, false);
                if (val > 0)
                {
                    BattleAttribute attr = new BattleAttribute();
                    attr.Id = (int)attrType * 10;
                    attr.Val = val;
                    btObject.Attr.Add(attr);
                }
            }
            return btObject;
        }


        public void SendKillRewardMainLevel(int levelId, int waveId, int teamId, int monsterId, int entityId, bool isBoss)
        {
            // if (BattleDataManager.Instance.BattleMode != BattleMode.PVELineMain)
            //     return;
            // MonsterGenerateSingletonComponent generate = BattleDataManager.Instance.GetWorld().GetSingletonComp<MonsterGenerateSingletonComponent>();
            // var data = new ReqKillRewardMainLevel();
            // data.MonsterId = monsterId;
            // data.LevelId = levelId;
            // data.WaveId = waveId;
            // data.IsBoss = isBoss;
            // data.SkillId = 0;
            // data.EntityId = entityId;
            // data.IsAuto = AdventureController.Instance.MainBossAutoUseSkill;
            // data.Signature = ProgramHash.Hash($"levelId={levelId}&monsterId={monsterId}");
            // RELog.LogWarning($"=======SendKillRewardMainLevel levelId:{levelId}, waveId:{waveId}, teamId:{teamId}, monsterId:{monsterId}, entityId:{entityId}");
            // ManagerCenter.NetMgr.Send(ReqGameMsg.ReqKillRewardMainLevel, data);
        }

        public void SendUseSkillMainLevel(int skillId)
        {
            // var data = new ReqUseSkillMainLevel();
            // data.SkillId = skillId;
            // ManagerCenter.NetMgr.Send(ReqGameMsg.ReqUseSkillMainLevel, data);
        }

        public override void InitEventListener()
        {

            GameEvent.BattleContainer.AddListener<BattleMode, JInt>(BattleEventType.BattleEnd, OnBattleEnd);
            // GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUseSkillMainLevel, OnRspUseSkillMainLevel);
            // GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspKillRewardMainLevel, OnRspKillRewardMainLevel);
            DataEvent.GMContainer.AddListener<GmSkinEntity>(GMEventDataType.UseLocalSkin, UseLocalSkill);
        }

        public override void RemoveEventListener()
        {
     
            GameEvent.BattleContainer.RemoveListener<BattleMode, JInt>(BattleEventType.BattleEnd, OnBattleEnd);
            // GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUseSkillMainLevel, OnRspUseSkillMainLevel);
            // GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspKillRewardMainLevel, OnRspKillRewardMainLevel);
            DataEvent.GMContainer.RemoveListener<GmSkinEntity>(GMEventDataType.UseLocalSkin, UseLocalSkill);
            BLCamera = null;
        }

        private void HandleStartBattleEvent(IMessage message)
        {
            // RspStartBattleEvent data = message as RspStartBattleEvent;
            // heatCount--;
            // if (data?.Status != 0)
            // {
            //     EntityWorld world2 = BattleDataManager.Instance.GetWorld();
            //     world2.IsValid = false;
            //     ShowBattleErrorMessageBox();
            //     return;
            // }
            // EntityWorld world = BattleDataManager.Instance.GetWorld();
            // world.IsValid = true;
            // if (world.Sim.IsWaitingValid)
            // {
            //     BGame.Battle.BattleLog.LogError("===waiting battle end attr check ok " + world.Sim.IsWaitingWin + " / " + world.Sim.WaitingMode);
            //     world.Sim.IsWaitingValid = false;
            //     GameEvent.BattleContainer.TriggerEvent(BattleEventType.BattleEnd, world.Sim.WaitingMode, world.Sim.IsWaitingWin);
            // }
        }

        private void UseLocalSkill(GmSkinEntity data)
        {
            // EntityWorld world = BattleDataManager.Instance.GetWorld();
            // if (world == null)
            //     return;
            // EntityBase entity = world.HeroEntity;
            // if (entity == null)
            //     return;
            // BattleHero obj = entity.PrefabComponent.BattleObj as BattleHero;
            // if (data.animation != "")
            //     obj.SetAimaBoolean(data.animation);
        }

        private void OnRspUseSkillMainLevel(IMessage message)
        {
            // RspUseSkillMainLevel msg = message as RspUseSkillMainLevel;
            //
            // if (msg.Status != 0)
            // {
            //     GameUtils.ShowServerCode(RspGameMsg.RspUseSkillMainLevel, msg.Status);
            //     return;
            // }
        }

        public void RefreshBattleInfo(BattleInfo battleInfo)
        {
            if (battleInfo != null)
            {
                SelectedSkills.Clear();
                if (battleInfo.UnselectedSkills.Count < 3)
                {
                    Debug.Log("battleControl RefreshBattleInfo count = " + battleInfo.UnselectedSkills.Count);
                }
                for (int j = 0; j < battleInfo.UnselectedSkills.Count; j++)
                {
                    BattleSkillInfo skillInfo = new BattleSkillInfo();
                    skillInfo.Id = battleInfo.UnselectedSkills[j];
                    skillInfo.Count = 0;
                    SkillEntity skillEntity = DataCenter.SkillData.GetSkillEntity(skillInfo.Id);
                    skillInfo.Star = skillEntity.GetStarLv();
                    SelectedSkills.Add(skillInfo);
                }
                
                FreeRefreshSkillTimes = battleInfo.FreeRefreshSkillTimes;
                if (BattleDataManager.Instance.BattleMode == BattleMode.TowerBattle)
                {
                    int max = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.MainChapterPowerADRefresh).Value;
                    AdRefreshSkillTimes = max - battleInfo.AdRefreshSkillTimes;
                }
                else
                    AdRefreshSkillTimes = battleInfo.AdRefreshSkillTimes;

                var normalSkill = AllBattleSkills[0];
                AllBattleSkills.Clear();
                AllBattleSkills.Add(normalSkill);
                MainBattleSkills.Clear();
                MainBattleSkills.Add(normalSkill);
                foreach (var item in battleInfo.SelectedSkills)
                {
                    SkillEntity skillEntity = DataCenter.SkillData.GetSkillEntity(item.Value.Id);
                    item.Value.Star = skillEntity.GetStarLv();
                    AllBattleSkills.Add(item.Value);
                    SkillGrowCfg cfg = skillEntity.skillGrowCfg;
                    if (cfg.HeroId > 0)
                        MainBattleSkills.Add(item.Value);
                }
                MainBattleSkills.Sort((a, b) => a.AddAt.CompareTo(b.AddAt));
            }
        }

        public void RefreshBattleInfo(Dictionary<int, int> skillLvs, Dictionary<int, int> starLvs)
        {
            var normalSkill = AllBattleSkills[0];
            AllBattleSkills.Clear();
            AllBattleSkills.Add(normalSkill);
            MainBattleSkills.Clear();
            MainBattleSkills.Add(normalSkill);
            foreach (var item in skillLvs)
            {
                var mainSkill = new BattleSkillInfo();
                mainSkill.Id = item.Key;
                mainSkill.Count = 0;
                mainSkill.Star = starLvs[item.Key];

                AllBattleSkills.Add(mainSkill);
                SkillGrowCfg cfg = ConfigCenter.SkillGrowCfgColl.GetDataById(item.Key);
                if (cfg.HeroId > 0)
                    MainBattleSkills.Add(mainSkill);
            }
        }

        private void OnRspKillRewardMainLevel(IMessage message)
        {
            // RspKillRewardMainLevel msg = message as RspKillRewardMainLevel;
            // if (msg.Status != 0)
            // {
            //     GameUtils.ShowServerCode(RspGameMsg.RspKillRewardMainLevel, msg.Status);
            //     return;
            // }
            // // try
            // {
            //     List<RewardData> list = DataUtils.ServerRewardsConvertReward(msg.Rewards);
            //     GameEvent.BattleContainer.TriggerEvent(BattleEventType.MonsterDrop, list, msg.EntityId);
            //
            //     if (BattleDataManager.Instance.BattleMode == BattleMode.PVELineMain)
            //     {
            //         DataEvent.ActivityAgencyTaskContainer.TriggerEvent(ActivityAgencyEventType.DoTask, ActivityAgencyTaskType.KillMonsterTask, 1);
            //         DataEvent.DailyTaskContainer.TriggerEvent(DailyTaskEventType.DoTask, DailyTaskType.MainChapterKillTask, 1);
            //         DataEvent.MainTaskContainer.TriggerEvent(MainTaskEventType.DoTask,MainTaskType.KillMonsterTask,1);
            //     }
            // }
            // catch(Exception e)
            // {
            //     BGame.Battle.BattleLog.LogError(e.Message);
            // }
            // finally
            //{
            //    RETime.Instance.CreateSchedule(() =>
            //    {
            //        DataUtils.AddReward(msg.Rewards);
            //    }, 0.66f);
            //}
        }

        //战斗结束
        private void OnBattleEnd(BattleMode battleMode, JInt isWin)
        {
            if (battleMode != BattleMode.PVELineMain)
                return;
            EntityWorld world = BattleDataManager.Instance.GetWorld();
            if (world == null || world.Sim == null || world.Sim.SimBattleMode != battleMode)
                return;
            MonsterGenerateSingletonComponent generate = world.GetSingletonComp<MonsterGenerateSingletonComponent>();
            if (generate?.DefGenerate == null)
                return;
            AddAdventureStatisticsToBattleVerifyData(world);
            AdventureController.Instance.SendSettleMainLevel(generate.DefGenerate.ChapterId,
                isWin == BattleUtils.GetBoolTrueValue(), false);
        }
        
        public void DestroyBattle()
        {
            OnLineRoles.Clear();
            Statistics.Clear();
            FreeRefreshSkillTimes = 0;
            AdRefreshSkillTimes = 0;
            SelectedSkills.Clear();
            MainBattleSkills.Clear();
            AllBattleSkills.Clear();
            currentAdventureFormation = Array.Empty<AdventureFormationHeroData>();
        }

        public void ClearCurrentAdventureFormation()
        {
            currentAdventureFormation = Array.Empty<AdventureFormationHeroData>();
        }

        public void ClearLastBattledata()
        {
            EntityWorld world = BattleDataManager.Instance.GetWorld();
            if (world != null)
            {
                Simulation curSim = world.Sim;
                curSim.Quit();
                curSim.Dispose();
            }
        }

        //添加统计数据
        public void AddstatisticsData(int roleId, long atkVal, long hurtVal, long healVal)
        {
            if (Statistics.TryGetValue(roleId, out var data))
            {
                data.AttackVal += atkVal;
                data.HurtVal += hurtVal;
                data.HealVal += healVal;
            }
        }

        public void AddstatisticsAtkData(EntityBase entity, long val)
        {
           
        }

        public void AddstatisticsHurtData(EntityBase entity, long val)
        {
            
        }

        public void AddstatisticsHealData(EntityBase entity, long val)
        {
            
        }

        public int GetstatisticsRoleId(EntityBase entity)
        {
            CampComponent campComp = entity.CampComponent;
            int roleId = 0;
            return roleId;
        }

        //获取下一次要释放的技能 
        private int nextSkillId;
        //获取下一次使用的技能
        public int GetNextSKill()
        {
            if (nextSkillId != 0)
                return nextSkillId;
            EntityBase heroEntity = BattleDataManager.Instance.GetWorld().HeroEntity;
            if (heroEntity == null)
                return 0;
            nextSkillId = SkillUtils.GetNextUseSkill(heroEntity);
            if (nextSkillId != 0)
            {
                //设置技能的距离
                SkillCfg cfg = BattleCfgManager.SkillColl.GetDataById(nextSkillId);
                AttackComponent attackComp = heroEntity.AttackComponent;
                attackComp.AttackDis = BattleUtils.GridToWorld(cfg.AtkDistance + attackComp.OffAtkDis);
                attackComp.AttackRange = BattleUtils.GridToWorld(cfg.AtkRange + attackComp.OffAtkDis);
            }
            return nextSkillId;
        }

        public void ClearNextSkill()
        {
            nextSkillId = 0;
        }

        //使用下一次获取的技能
        public void UseNowSKill(int consume)
        {
            if (nextSkillId == 0)
                return;
            EntityWorld world = BattleDataManager.Instance.GetWorld();
            EntityBase heroEntity = BattleDataManager.Instance.GetWorld().HeroEntity;
            SkillCfg skillCfg = ConfigCenter.SkillCfgColl.GetDataById(nextSkillId);
            SkillUtils.DoAttackSkill(world.EntityList, heroEntity, skillCfg);
            BattleController.Instance.SendMainLevelUseSkill(nextSkillId, consume);
            nextSkillId = 0;

        }
        
        public void InitBattleSkill(int heroId)
        {
            HeroCfg hero = ConfigCenter.HeroCfgColl.GetDataById(heroId);
            SkillCfg skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(hero.SkillGroup, 1);
            
            // MainBattleSkills.Clear();
            // AllBattleSkills.Clear();
            // BattleSkillInfo skillInfo = new BattleSkillInfo();
            // skillInfo.Id = skillCfg.Id;
            // skillInfo.Count = 0;
            // skillInfo.Star = 1;
            // skillInfo.AddAt = 0;
            // MainBattleSkills.Add(skillInfo);
            // MainBattleSkills.Add(null);
            // MainBattleSkills.Add(null);
            // MainBattleSkills.Add(null); //占位
            // AllBattleSkills.Add(skillInfo);
        }

        public void GoPVEBattle(CampDigestDetail digest, int levelId, IReadOnlyList<AdventureFormationHeroData> matchFormation = null)
        {
            ManagerCenter.SoundMgr.PlayBattleBgm();
            currentAdventureFormation = matchFormation ?? Array.Empty<AdventureFormationHeroData>();
            BattleDataManager.Instance.BattleMode = BattleMode.PVELineMain;
            Simulation sim = CreateClientSimulation(BattleDataManager.Instance.BattleMode); 
            EntityWorld entityWorld = BattleDataManager.Instance.GetWorld();
            MonsterGenerateSingletonComponent monsterGenerateComp = entityWorld.GetSingletonComp<MonsterGenerateSingletonComponent>();
            monsterGenerateComp.DataLevelId = levelId;//DataCenter.AdventureData.BattleChapter;
            if (digest.Leader?.Attrs != null)
            {
                string logstr = "";
                foreach (var item in digest.Leader.Attrs)
                {
                    logstr += string.Format("k:{0},v:{1} / ", item.Key, item.Value);
                }
                BGame.Battle.BattleLog.LogWarning("========CampDigestDetail attr : " + logstr);
            }
            // InitBattleSkill(1);
            DataCenter.AdventureData.DropRewardDatas.Clear();
            PlayerInfoEntity atkinfo = DataCenter.PlayerInfoData.Get(digest.RoleId);
            if (atkinfo == null)
            {
                atkinfo = new PlayerInfoEntity(digest.RoleId);
                DataCenter.PlayerInfoData.Add(atkinfo);
            }
            atkinfo.SetDetailInfo(DataCenter.EquipData.BuildMatchBattleCamp(digest));
            // Dictionary<int, int> skills = atkinfo.skillLvs;
            // BattleController.Instance.RefreshBattleInfo(skills);
            bool isAuto = AdventureController.Instance.MainBossAutoUseSkill;
            CreateBattleVerifyData(isAuto, BattleDataManager.Instance.BattleMode, levelId);
            TempAtkinfo = atkinfo;
            InitializeAdventureSurvivalBattle(entityWorld, atkinfo, isAuto, levelId, currentAdventureFormation);
            entityWorld.IsStart = false;
            GameEvent.BattleContainer.TriggerEvent(BattleEventType.BeginGame);
        }

        public void GotoMainBattle(FunctionType funcId, bool isShowNewChapter = false, Action callback = null, int subType = 0)
        {
            BackMainScene(callback); 
        }

        //转场动画
        public void OpenSceneTransUI(Action<SceneTransUI> call = null)
        {
            string path = "prefabs/ui/ui_transcene.prefab";
            ManagerCenter.UiMgr.OpenUI<SceneTransUI>(path, call);
        }

        public EntityBase CreateHero(Simulation Sim, PlayerInfoEntity playerEntity, CAMP_TYPE campType, int quality)
        {
            bool isAuto = AdventureController.Instance.MainBossAutoUseSkill;
            if (campType == CAMP_TYPE.CampDef)
                isAuto = true;    
            
            return _CreateHero(Sim, playerEntity, campType, isAuto, quality);
        }

        private EntityBase _CreateHero(Simulation Sim, PlayerInfoEntity playerEntity, CAMP_TYPE campType, bool isAuto,
            int quality, int heroIdOverride = 0, int star = 0)
        {
            int heroId = heroIdOverride > 0 ? heroIdOverride : playerEntity.HeroId;
            int roleId = playerEntity.roleId;
            int heroLv = playerEntity.campDigestDetail.Leader.LeaderLv;
            int weaponId = playerEntity.WeaponId;
            var extraAttrs = playerEntity.campDigestDetail.Leader.Attrs;
            playerEntity.campDigestDetail.Heroes.TryGetValue(heroId, out var hero);
            var entity = BornManager.Instance.CreateMainHero(Sim.GetEntityWorld(), campType, heroId, heroLv, roleId,
                extraAttrs, isAuto, quality, star, hero?.EquipAttrs);
            return entity;
        }

        /// <summary>
        /// PVELineMain 唯一的生存战初始化入口。可视战斗与校验战斗必须共同使用该方法。
        /// </summary>
        private void InitializeAdventureSurvivalBattle(EntityWorld world, PlayerInfoEntity atkInfo, bool isAuto,
            int levelId, IReadOnlyList<AdventureFormationHeroData> matchFormation = null)
        {
            if (world == null || atkInfo == null)
                return;

            world.Sim.FormationHeroes = atkInfo.campDigestDetail.Heroes;
            MonsterGenerateSingletonComponent generate = world.GetSingletonComp<MonsterGenerateSingletonComponent>();
            generate.DataLevelId = levelId;
            generate.IsInit = true;
            generate.IsEndByNoMonster = false;
            generate.MonsterNum = 0;
            MainChapterCfg cfg = BattleCfgManager.MainChapterColl.GetDataById(levelId);            
            long levelDuration = cfg != null && cfg.Time > 0 ? cfg.Time : 0;
            if (levelDuration <= 0)
                BGame.Battle.BattleLog.LogError($"MainChapter 挑战时间配置无效 levelId={levelId} time={cfg?.Time}");
            generate.DefGenerate = new MonsterGenerateData
            {
                ChapterId = levelId,
                LevelId = levelId,
                LevelStartTime = world.CurTime,
                LevelEndTime = world.CurTime + levelDuration,
                WaveEndTime = world.CurTime,
                Wave = 0,
                WaveMonsterIndex = 0,
                TotallKillNum = 0,
            };
            
            // long heroMaxHpSum = 0;
            int heroPositionCount = Math.Min(BattleConst.ADVENTURE_HERO_POS_X.Length, BattleConst.ADVENTURE_HERO_POS_Y.Length);
            bool[] occupiedPositions = new bool[heroPositionCount];
            // int createdHeroCount = 0;
            if (matchFormation != null)
            {
                for (int i = 0; i < matchFormation.Count; i++)
                {
                    AdventureFormationHeroData heroData = matchFormation[i];
                    if (heroData == null
                        || heroData.PositionIndex < 0
                        || heroData.PositionIndex >= heroPositionCount
                        || occupiedPositions[heroData.PositionIndex])
                        continue;

                    HeroMergeCfg heroMergeCfg = BattleCfgManager.HeroMergeColl?.GetDataById(heroData.HeroMergeId);
                    if (heroMergeCfg == null)
                    {
                        BGame.Battle.BattleLog.LogError($"Match3 HeroMergeCfg is null, heroMergeId={heroData.HeroMergeId}");
                        continue;
                    }

                    EntityBase hero = CreateAdventureFormationHero(world, atkInfo, isAuto, heroMergeCfg,
                        heroData.PositionIndex, heroData.Star);
                    if (hero == null)
                        continue;

                    occupiedPositions[heroData.PositionIndex] = true;
                    // createdHeroCount++;
                    // heroMaxHpSum += hero.LifeComponent.LifeMaxHP;
                }
            }

            var defenseWallHp = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.defenseWallHp);
            if (defenseWallHp == null)
            {
                Debug.LogError($"城墙血量配置无效 {ConstCfgId.defenseWallHp}");
                return;
            }
            long wallMaxHp = defenseWallHp.Value;
            world.DefHeroEntity = BornManager.Instance.CreateAdventureWall(world, wallMaxHp);
        }

        // 按指定城墙站位创建冒险英雄
        private EntityBase CreateAdventureFormationHero(EntityWorld world, PlayerInfoEntity atkInfo, bool isAuto,
            HeroMergeCfg heroMergeCfg, int positionIndex, int star)
        {
            EntityBase hero = _CreateHero(world.Sim, atkInfo, CAMP_TYPE.CampAttack, isAuto,
                heroMergeCfg.Quality, heroMergeCfg.HeroId, star);
            if (hero == null)
                return null;

            if (world.HeroEntity == null)
                world.HeroEntity = hero;

            hero.MoveComponent.PosX = BattleConst.ADVENTURE_HERO_POS_X[positionIndex];
            hero.MoveComponent.PosY = BattleConst.ADVENTURE_HERO_POS_Y[positionIndex];
            hero.MoveComponent.DirX = 0;
            hero.MoveComponent.DirY = 0;
            return hero;
        }

        // GM强制修改冒险战斗运行时的城墙布阵 改为下发正式上阵命令 与引导助战共用同一条确定性链路
        public bool GmSetAdventureFormationHero(int positionIndex, int heroMergeId, int star)
        {
            EntityWorld world = BattleDataManager.Instance.GetWorld();
            if (world?.Sim == null || world.Sim.SimBattleMode != BattleMode.PVELineMain)
                return false;

            // 站位与配置合法性由BattleUtils.AddFormationHero在逻辑帧内校验 这里只保证命令能进入校验数据
            MsgCommandBehaviour behaviour = world.Sim.GetBehaviour<MsgCommandBehaviour>();
            InputData data = new InputData(INPUT_TYPE.ADDFORMATIONHERO, positionIndex, world.FrameCount, behaviour.GetAutoIdx());
            data.SkillId = heroMergeId;
            data.JoyDirX = star;
            behaviour.AddMsgCommand(data);
            return true;
        }

        // 使用正式属性公式计算战前三消布阵关卡战力
        public long GetAdventureFormationLevelPower(IReadOnlyList<AdventureFormationHeroData> matchFormation)
        {
            if (matchFormation == null || matchFormation.Count == 0)
                return 0;

            AttrComponent previewAttrComponent = new AttrComponent();
            try
            {
                BattleCfgManager.InitConfigs();
                ConstCfg starRateCfg = BattleCfgManager.ConstColl?.GetDataById((int)ConstCfgId.starRate);
                if (starRateCfg == null || starRateCfg.Value <= 0)
                {
                    BGame.Battle.BattleLog.LogError($"Match3关卡战力星级攻击倍率配置无效 ConstId={ConstCfgId.starRate}");
                    return 0;
                }

                long totalPower = 0;
                for (int i = 0; i < matchFormation.Count; i++)
                {
                    AdventureFormationHeroData heroData = matchFormation[i];
                    if (heroData == null)
                        continue;

                    HeroMergeCfg heroMergeCfg = BattleCfgManager.HeroMergeColl.GetDataById(heroData.HeroMergeId);
                    if (heroMergeCfg == null)
                    {
                        BGame.Battle.BattleLog.LogError($"Match3关卡战力缺少HeroMerge配置 heroMergeId={heroData.HeroMergeId}");
                        continue;
                    }

                    HeroCfg heroCfg = BattleCfgManager.HeroColl.GetDataById(heroMergeCfg.HeroId);
                    if (heroCfg == null)
                    {
                        BGame.Battle.BattleLog.LogError($"Match3关卡战力缺少Hero配置 heroId={heroMergeCfg.HeroId}");
                        continue;
                    }

                    if (heroMergeCfg.AttributeRate <= 0)
                    {
                        BGame.Battle.BattleLog.LogError($"Match3关卡战力HeroMerge基础属性倍率无效 heroMergeId={heroMergeCfg.Id} attributeRate={heroMergeCfg.AttributeRate}");
                        continue;
                    }

                    if (!AdventureController.Instance.TryBuildMatchHeroPreviewAttributes(heroCfg, previewAttrComponent))
                        continue;
                    totalPower += BattleCalcUtils.GetLevelPower(previewAttrComponent, heroMergeCfg.Quality,
                        (PROFESSION_TYPE)heroCfg.Class, heroMergeCfg.AttributeRate, heroData.Star,
                        starRateCfg.Value);
                    previewAttrComponent.Clear();
                }

                return totalPower;
            }
            catch (Exception exception)
            {
                BGame.Battle.BattleLog.LogError($"Match3关卡战力计算异常 {exception}");
                return 0;
            }
            finally
            {
                previewAttrComponent.Clear();
            }
        }
        
        public void CreateOfflineHero(Simulation Sim, int heroId, int weaponId)
        {
            
        }
        
        public Simulation CreateNoShowSimulation(BattleMode battleMode)
        {
            BattleCfgManager.InitConfigs();
            BattleDataManager.Instance.InitConfig();
            Simulation sim = new Simulation(BattleConst.CLIENT_SIMULATION_ID, false, battleMode);
            EntityWorld entityWorld = new EntityWorld();
            entityWorld.Init(false, sim);
            entityWorld.autoIdSingletonCom = entityWorld.GetSingletonComp<AutoIdSingletonComponent>();
            sim.SetEntityWorld(entityWorld); 
            sim.AddBehaviour(new MsgCommandBehaviour());
            sim.Start();
            return sim;
        }

        public void BackMainScene(Action callback = null)
        {
            if (isClickBattle)
                return;
            isClickBattle = true;
            RETime.Instance.CreateSchedule(() =>
            {
                isClickBattle = false;
            }, 2.55f);
            ManagerCenter.SceneMgr.ChangeScene<MainScene>("main_scene.unity", (scene) =>
            {
                ManagerCenter.UiMgr.CloseAllUI();
                MainController.Instance.Open(false, isLogin: false, (ui) =>
                {
                    callback?.Invoke();
                });
            }); 
        }

        public List<BattleSkillInfo> GetSkillsByFactionType(SkillFactionType factionType)
        {
            int ifactionType = (int)factionType;
            List<BattleSkillInfo> newList = new List<BattleSkillInfo>();
            var list = AllBattleSkills;
            for (int i = 1; i < list.Count; i++)
            {
                SkillGrowCfg skillGrowCfg = ConfigCenter.SkillGrowCfgColl.GetDataById(list[i].Id);
                if (skillGrowCfg.Group == ifactionType)
                {
                    newList.Add(list[i]);
                }
            }

            return newList;
        }

        public void CreateBattleVerifyData(bool isAuto, BattleMode battleMode, int levelProgress)
        {
            battleVerifyData = new BattleVerifyData();
            battleVerifyData.IsAuto = isAuto;
            battleVerifyData.BattleMode = (int)battleMode;
            battleVerifyData.LevelProgress = levelProgress;
            battleVerifyData.LogicVersion = BattleVersion.LOGIC_VERSION;
            battleVerifyData.TableVersion  = BattleVersion.TABLE_VERSION;
        }
        
        public void AddCommandToBattleVerifyData(List<InputData> RunedCommands)
        {
            RunedCommands.Sort((a, b) =>
            {
                return a.Idx - b.Idx;
            });
            for (int i = 0; i < RunedCommands.Count; i++)
            {
                InputData inputData = RunedCommands[i];
                InputCommand cmd = new InputCommand();
                cmd.EntityId = inputData.EntityId;
                cmd.InputType = (int)inputData.InputType;
                cmd.FrameIndx = inputData.FrameIndx;
                cmd.JoyDirX = inputData.JoyDirX; 
                cmd.SkillId = inputData.SkillId;
                cmd.IsAuto = inputData.IsAuto; 
                cmd.Idx = inputData.Idx;
                if (inputData.selectSkills != null)
                {
                    for (int j = 0; j < inputData.selectSkills.Length; j++)
                    {
                        InputSkillPbData inputSkillPbData = new InputSkillPbData();
                        inputSkillPbData.GrowId = inputData.selectSkills[j].GrowId;
                        inputSkillPbData.StarLv = inputData.selectSkills[j].StarLv;
                        inputSkillPbData.SkillLv = (int)inputData.selectSkills[j].SkillLv;
                        cmd.SelectSkills.Add(inputSkillPbData);
                    }
                }
                
                if (inputData.selectBooks != null)
                {
                    for (int j = 0; j < inputData.selectBooks.Length; j++)
                    {
                        InputBookPbData inputBookPbData = new InputBookPbData();
                        inputBookPbData.BookId = inputData.selectBooks[j].BookId;
                        inputBookPbData.BookLv = inputData.selectBooks[j].BookLv;
                        cmd.SelectBooks.Add(inputBookPbData);
                    }
                }
                battleVerifyData.Commands.Add(cmd);
            }

        }
        
        public void AddStatisticsToBattleVerifyData(WorldBase world, BattleStatComponent BattleStatComponent)
        {
            MsgCommandBehaviour msgCommandBehaviour = world.Sim.GetBehaviour<MsgCommandBehaviour>();
            AddCommandToBattleVerifyData(msgCommandBehaviour.RunedCommands);
            battleVerifyData.BattleTime = world.CurTime / 1000;
            battleVerifyData.TotalDamageDealt = BattleStatComponent.TotalDamageDealt;
            battleVerifyData.TotalDamageReceived = BattleStatComponent.TotalDamageReceived;
            battleVerifyData.TotalHealAmount = BattleStatComponent.TotalHealAmount;
            battleVerifyData.TotalShieldAbsorbed = BattleStatComponent.TotalShieldAbsorbed;
            battleVerifyData.KillCount = BattleStatComponent.KillCount;
            BattleStatComponent bStat = BattleStatComponent;
            BGame.Battle.BattleLog.LogWarning($"isWin:########### 战斗时长{world.CurTime/1000}秒 累计造成伤害{bStat.TotalDamageDealt} 累计受到伤害{bStat.TotalDamageReceived} "+
                                       $"累计回血量 {bStat.TotalHealAmount} 累计护盾吸收{bStat.TotalShieldAbsorbed} 击杀数{bStat.KillCount}");
        }

        private void CollectAdventureStatistics(EntityWorld world, out long damageDealt, out long damageReceived,
            out long healAmount, out long shieldAbsorbed, out int heroKillCount)
        {
            damageDealt = 0;
            damageReceived = 0;
            healAmount = 0;
            shieldAbsorbed = 0;
            heroKillCount = 0;
            if (world == null)
                return;

            // EntityList 即确定性的创建顺序，只汇总攻击方 Hero，排除城墙、召唤物和复制体。
            for (int i = 0; i < world.EntityList.Count; i++)
            {
                EntityBase entity = world.EntityList[i];
                CampComponent camp = entity.CampComponent;
                BattleStatComponent stat = entity.BattleStatComponent;
                if (camp == null || stat == null || camp.IsCopy || camp.CampType != CAMP_TYPE.CampAttack ||
                    !BattleUtils.IsHero(camp))
                    continue;

                damageDealt += stat.TotalDamageDealt;
                damageReceived += stat.TotalDamageReceived;
                healAmount += stat.TotalHealAmount;
                shieldAbsorbed += stat.TotalShieldAbsorbed;
                heroKillCount += stat.KillCount;
            }
        }

        private void AddAdventureStatisticsToBattleVerifyData(EntityWorld world)
        {
            CollectAdventureStatistics(world, out long damageDealt, out long damageReceived,
                out long healAmount, out long shieldAbsorbed, out int heroKillCount);
            MonsterGenerateSingletonComponent generate = world.GetSingletonComp<MonsterGenerateSingletonComponent>();
            int generatedKillCount = generate?.DefGenerate == null ? heroKillCount : generate.DefGenerate.TotallKillNum;
            if (heroKillCount != generatedKillCount)
                BGame.Battle.BattleLog.LogWarning($"Adventure kill count mismatch: hero={heroKillCount}, generate={generatedKillCount}");

            MsgCommandBehaviour msgCommandBehaviour = world.Sim.GetBehaviour<MsgCommandBehaviour>();
            AddCommandToBattleVerifyData(msgCommandBehaviour.RunedCommands);
            battleVerifyData.BattleTime = world.CurTime / 1000;
            battleVerifyData.TotalDamageDealt = damageDealt;
            battleVerifyData.TotalDamageReceived = damageReceived;
            battleVerifyData.TotalHealAmount = healAmount;
            battleVerifyData.TotalShieldAbsorbed = shieldAbsorbed;
            battleVerifyData.KillCount = generatedKillCount;
        }
        
        public BattleVerifyData GetBattleVerifyData()
        {
            return battleVerifyData;
        }
        
        
        public void ReBattleVerify(BattleVerifyData msg, CampDigestDetail AtkCamp, CampDigestDetail DefCamp)
        {
            int oldTime = msg.BattleTime;
            long oldTotalDamageDealt = msg.TotalDamageDealt;
            long oldTotalDamageReceived = msg.TotalDamageReceived;
            long oldTotalHealAmount = msg.TotalHealAmount;
            long oldTotalShieldAbsorbed = msg.TotalShieldAbsorbed;
            long oldKillCount = msg.KillCount;
            var rsp = new RspVerifyBattle();
            PlayerInfoEntity atkinfo = new PlayerInfoEntity();
            atkinfo.SetDetailInfo(AtkCamp);
            PlayerInfoEntity definfo = null;
            if (DefCamp != null)
            {
                definfo = new PlayerInfoEntity();
                definfo.SetDetailInfo(DefCamp);
            }

            Simulation sim = CreateClientSimulation((BattleMode)msg.BattleMode);
            MsgCommandBehaviour behaviour = sim.GetBehaviour<MsgCommandBehaviour>();
            for (int i = 0; i < msg.Commands.Count; i++)
            {
                InputData data = new InputData(msg.Commands[i]);
                behaviour.AddMsgCommand(data);
            }

            EntityWorld world = sim.GetEntityWorld();
            GoBattle(world, atkinfo, definfo, msg.IsAuto, (BattleMode)msg.BattleMode, msg.LevelProgress);
            world.IsStart = true;
            float interval = 1.0f / BattleConst.USE_FRAME_SPEED;
            JInt isWin = 0;
            while (sim.IsBattleEnd == 0)
            {
                sim.Run(interval, out isWin);
            }
            CollectAdventureStatistics(world, out long damageDealt, out long damageReceived,
                out long healAmount, out long shieldAbsorbed, out int heroKillCount);
            MonsterGenerateSingletonComponent verifyGenerate = world.GetSingletonComp<MonsterGenerateSingletonComponent>();
            int killCount = verifyGenerate?.DefGenerate == null ? heroKillCount : verifyGenerate.DefGenerate.TotallKillNum;
            BGame.Battle.BattleLog.LogWarning($"isWin:{isWin} 战斗时长{world.CurTime/1000}秒 累计造成伤害{damageDealt} 累计受到伤害{damageReceived} "+
                            $"累计回血量 {healAmount} 累计护盾吸收{shieldAbsorbed} 击杀数{killCount}");
            if (oldTime != world.CurTime / 1000 || oldTotalDamageDealt != damageDealt ||
                oldTotalDamageReceived != damageReceived ||
                oldTotalHealAmount != healAmount || oldTotalShieldAbsorbed != shieldAbsorbed ||
                oldKillCount != killCount)
            {
                var tipsData = new CommonRewardTipsUI.CommonRewardTipUIData();
                tipsData.Content = string.Format("战斗出现不一致 请截图通知前端程序 Time:{0}/{1} dmg:{2}/{3} hurt:{4}/{5} heal:{6}/{7} ShieldHp:{8}/{9} killcount:{10}/{11}", 
                    oldTime, world.CurTime / 1000, oldTotalDamageDealt, damageDealt.ToString(),
                    oldTotalDamageReceived, damageReceived.ToString(),oldTotalHealAmount, healAmount.ToString(),
                    oldTotalShieldAbsorbed, shieldAbsorbed.ToString(), oldKillCount, killCount.ToString());
                tipsData.TipsType = CommonTipsType.NormalTip;
                tipsData.OkCallBack = () =>
                {
                    GotoMainBattle(0);	
                };
                RETime.Instance.CreateSchedule(() =>
                {
                    CommonPopUIController.Instance.OpenSecondTips(tipsData);
                }, 3);
            }
        }
        
        public Simulation CreateClientSimulation(BattleMode battleMode)
        {
            BattleCfgManager.InitConfigs();
            BattleDataManager.Instance.InitConfig();
            Simulation sim = new Simulation(BattleConst.CLIENT_SIMULATION_ID, false, battleMode);
            EntityWorld entityWorld = new EntityWorld();
            BattleDataManager.Instance.SetEntityWorld(entityWorld);
            entityWorld.Init(true, sim);
            sim.SetEntityWorld(entityWorld);
            sim.AddBehaviour(new MsgCommandBehaviour());
            sim.Start();
            Sim = sim;
            return sim;
        }
        
        public void GoBattle(EntityWorld world, PlayerInfoEntity atkinfo, PlayerInfoEntity definfo, bool isAuto, BattleMode mode, int level)
        {
            BattleDataManager.Instance.BattleMode = mode;
            if (mode == BattleMode.PVELineMain)
            {
                InitializeAdventureSurvivalBattle(world, atkinfo, isAuto, level, currentAdventureFormation);
                return;
            }

            Simulation Sim = world.Sim;
            world.GetSingletonComp<MonsterGenerateSingletonComponent>().DataLevelId = level;
            world.HeroEntity = _CreateHero(Sim, atkinfo, CAMP_TYPE.CampAttack, isAuto, 1);
            if (definfo != null)
                world.DefHeroEntity = _CreateHero(Sim, definfo, CAMP_TYPE.CampDef, isAuto, 1);
        }
        
        public void CreateOverGameCommand()
        {
            EntityBase heroEntity = BattleDataManager.Instance.GetWorld().HeroEntity;
            Simulation sim = BattleDataManager.Instance.GetWorld().Sim;
            MsgCommandBehaviour behaviour = sim.GetBehaviour<MsgCommandBehaviour>();
            InputData data = new InputData(INPUT_TYPE.OverGame, heroEntity.ID, sim.GetEntityWorld().FrameCount, behaviour.GetAutoIdx());
            behaviour.AddMsgRunnedCommand(data);
            // if (sim.GetEntityWorld().IsClient)
            //     behaviour.AddMsgCommand(data);
        }
    }

    public class StatisticsData
    {
        public int RoleId;
        public long AttackVal;
        public long HurtVal;
        public long HealVal;
    }
}
