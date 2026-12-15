using Slot.Config;
using System.Collections.Generic; 
using BattleData;
using Slot.Game; 
using Qd.Proto; 
using SP.Framework;
using Slot.Data;
using System.Diagnostics;

namespace BGame.Battle
{
    /// <summary>
    /// 战斗中间件，用于存储战斗中数据其他模块读取
    /// </summary>
    public class BattleDataManager
    {
        public static BattleDataManager Instance
        {
            get
            {
                if (ins == null)
                {
                    ins = new BattleDataManager();
                    ins.Init();
                }
                return ins;
            }
        }
        public static bool IsInit;
        static BattleDataManager ins;
        public EntityWorld m_EntityWorld;
        public bool lastFightIsRest = false;
        #region 局内数据
        //判断是否自己的阵营
        public CAMP_TYPE CampSelf = CAMP_TYPE.CampAttack;
        //hash值 （对比多方逻辑一致性）
        public Dictionary<int, int> AttckHashCodeMap = new Dictionary<int, int>();
        public Dictionary<int, int> DefHashCodeMap = new Dictionary<int, int>();
        #endregion 局内数据 
        public BattleMode BattleMode = BattleMode.PVELineMain;
        public JInt ArenaPVPTime;
        public JInt WorldbossTime;
        public JInt WorldbossTimeAdd;
        public JInt WorldbossTimeLimit;
        public JInt ExtraTime;
        public JInt GuildbossTime;

      
        public bool IsInSampleBattle { get; private set; } // true:简单模式（当有其他全屏界面挡住，战斗界面时进入简单模式）
        public void Init()
        {
            //初始化游戏视图管理
            _ = BattleViewManager.Instance;           
            Clear();
            IsInit = true;
        }

         public void InitConfig()
        {
            //初始化游戏视图管理
            JInt limit = 60;
            BattleConst.MONSTER_POS[0] = BattleCfgManager.ConstColl.GetDataById((int)ConstCfgId.ChapterWaveTime).Value;
   
            ArenaPVPTime = BattleCfgManager.ConstColl.GetDataById((int)ConstCfgId.solo_arena_fight_time).Value;
            ArenaPVPTime = ArenaPVPTime < limit ? limit : ArenaPVPTime;

            WorldbossTime = BattleCfgManager.ConstColl.GetDataById((int)ConstCfgId.WorldbossTime).Value;
            WorldbossTimeAdd = BattleCfgManager.ConstColl.GetDataById((int)ConstCfgId.WorldbossTimeAdd).Value;
            WorldbossTimeLimit = BattleCfgManager.ConstColl.GetDataById((int)ConstCfgId.WorldbossTimeLimit).Value;
            GuildbossTime = BattleCfgManager.ConstColl.GetDataById((int)ConstCfgId.GuildBossTimeLimit).Value;
        }


        public void SetIsInSampleBattle(bool isIn)
        {
            // BattleLog.LogError("  SetIsInSampleBattle = " + isIn);
            IsInSampleBattle = isIn;
        }

        public void Clear()
        {
            AttckHashCodeMap.Clear();
            DefHashCodeMap.Clear();
            BattleViewManager.Instance.Clear();
            ExtraTime = 0;
            m_EntityWorld = null;
        }

        public void SetEntityWorld(EntityWorld world)
        {
            AttckHashCodeMap.Clear();
            DefHashCodeMap.Clear();
            m_EntityWorld = world;
            world.autoIdSingletonCom = m_EntityWorld.GetSingletonComp<AutoIdSingletonComponent>();
            ExtraTime = 0;
        }
#if !SERVERMODE

        public EntityWorld GetWorld()
        {
            return m_EntityWorld;
        }
#endif

        public JInt GetWorldBossFinishTime()
        {
            return WorldbossTime + ExtraTime;
        }

        public void AddWorldBossFinishTime(EntityWorld world, int count)
        {

            int time = WorldbossTimeAdd * count;
            int hopeTime =(GetWorldBossFinishTime() + time) * 1000;
            if (hopeTime - world.CurTime > WorldbossTimeLimit * 1000)
            {
                time = ((WorldbossTimeLimit * 1000 + world.CurTime) - GetWorldBossFinishTime() * 1000) / 1000;
            }
            ExtraTime += time;
        }

        /// <summary>
        /// 战斗是否结束
        /// </summary> 
        public JInt IsBattleEnd(EntityWorld world, BattleMode btlMode, out JInt isWin)
        {

            isWin = BattleUtils.GetBoolFalseValue();
            var monsterGenerateComp = world.GetSingletonComp<MonsterGenerateSingletonComponent>();
            if (monsterGenerateComp == null || !monsterGenerateComp.IsInit)
                return BattleUtils.GetBoolFalseValue();
            if (btlMode == BattleMode.BattleTest)
                return BattleUtils.GetBoolFalseValue();
            if (btlMode == BattleMode.PVELineMain)
            {
                // 同帧满足多个失败条件时，城墙失败优先。
                EntityBase wall = world.DefHeroEntity;
                if (wall?.LifeComponent != null && wall.LifeComponent.LifeHP <= 0)
                    return BattleUtils.GetBoolTrueValue();

                MonsterGenerateData generateData = monsterGenerateComp.DefGenerate;
                if (generateData == null)
                    return BattleUtils.GetBoolFalseValue();
                int liveMonsterCount = CountLiveAdventureMonsters(world);
                if (monsterGenerateComp.IsEndByNoMonster && liveMonsterCount == 0)
                {
                    isWin = BattleUtils.GetBoolTrueValue();
                    return BattleUtils.GetBoolTrueValue();
                }
                if (world.CurTime >= generateData.LevelEndTime)
                    return BattleUtils.GetBoolTrueValue();

                return BattleUtils.GetBoolFalseValue();
            }
            JLong heroHP, defHeroHp = 1;
            if (world.DefHeroEntity != null)
                defHeroHp = world.DefHeroEntity.LifeComponent.LifeHP;
            if (btlMode == BattleMode.GuildBoss || btlMode == BattleMode.WorldBoss)
                defHeroHp = 100;
            if (world.HeroEntity == null)
                return BattleUtils.GetBoolFalseValue();
            LifeComponent lifeComp = world.HeroEntity.LifeComponent;
            heroHP = lifeComp.LifeHP;
            if (btlMode == BattleMode.ArenaSingle && world.CurTime >= ArenaPVPTime * 1000)
            {
                isWin = BattleUtils.SetBoolValue(heroHP > defHeroHp);
                return BattleUtils.GetBoolTrueValue();
            }
            else if (btlMode == BattleMode.WorldBoss)
            {
                if (world.CurTime >= GetWorldBossFinishTime() * 1000)
                {
                    isWin = BattleUtils.GetBoolFalseValue();
                    return BattleUtils.GetBoolTrueValue();
                }
                else if (monsterGenerateComp.IsEndByNoMonster)
                {
                    isWin = BattleUtils.GetBoolTrueValue();
                    return BattleUtils.GetBoolTrueValue();
                }
            }
            else if (btlMode == BattleMode.GuildBoss)
            {
                if (world.CurTime >= GuildbossTime * 1000)
                {
                    isWin = BattleUtils.GetBoolFalseValue();
                    return BattleUtils.GetBoolTrueValue();
                }
            }
            if (btlMode == BattleMode.TowerBattle)
            {
                if (world.CurTime >= monsterGenerateComp.DefGenerate.LevelEndTime)
                {
                    isWin = BattleUtils.GetBoolFalseValue();
                    return BattleUtils.GetBoolTrueValue();
                }
            }

            bool isFinish = false;
            if (btlMode == BattleMode.TowerBattle)
            {
                TowerFloorCfg towerFloorCfg = BattleCfgManager.TowerFloorColl.GetDataById(monsterGenerateComp.DefGenerate.ChapterId);
                MonsterGenerateData generateData = monsterGenerateComp.DefGenerate;
                if (towerFloorCfg != null && towerFloorCfg.LastFloor == 1 &&
                    generateData.WaveKillNum >= generateData.WaveTotalNum)
                {
                    isFinish = true;
                }
            }
            if (heroHP <= 0 || defHeroHp <= 0 || isFinish)
            {
                if (heroHP <= 0)
                {
                    isWin = BattleUtils.GetBoolFalseValue();
                    return BattleUtils.GetBoolTrueValue();
                }
                else if (defHeroHp <= 0)
                {
                    isWin = BattleUtils.GetBoolTrueValue();
                    return BattleUtils.GetBoolTrueValue();
                }
                isWin = BattleUtils.SetBoolValue(heroHP > 0);
                return BattleUtils.GetBoolTrueValue();
            }
            return BattleUtils.GetBoolFalseValue();
        }

        public int CountLiveAdventureMonsters(EntityWorld world)
        {
            if (world == null)
                return 0;

            int count = 0;
            for (int i = 0; i < world.EntityList.Count; i++)
            {
                EntityBase entity = world.EntityList[i];
                if (BattleUtils.IsLifeBody(entity) && entity.LifeComponent.LifeHP > 0 &&
                    BattleUtils.IsMonster(entity.CampComponent) &&
                    entity.CampComponent.CampType == CAMP_TYPE.CampDef)
                {
                    count++;
                }
            }
            return count;
        }

        public JLong GetEntityHerosHP(EntityWorld world)
        {
            JLong hp = 0;
            JInt count = world.m_entityList.Count;
            for (int i = 0; i < count; i++)
            {
                EntityBase entity = world.m_entityList[i];
                CampComponent camp = entity.CampComponent;
                if (!BattleUtils.IsLifeBody(entity))
                    continue;
                if (camp.CampType == CAMP_TYPE.CampAttack && BattleUtils.IsHero(camp))
                {
                    LifeComponent lifeComp = entity.LifeComponent;
                    JLong hpData = lifeComp.LifeHP;
                    if (hpData < 0)
                        hpData = 0;
                    hp += hpData;
                }
            }
            return hp;
        }

        public EntityBase GetLiveEntityByCfgId(EntityWorld world, int cfgId, CAMP_TYPE campType, OBJECT_TYPE objectType)
        {
            JInt count = world.m_entityList.Count;
            for (int i = 0; i < count; i++)
            {
                EntityBase entity = world.m_entityList[i];
                CampComponent camp = entity.CampComponent;
                if (!BattleUtils.IsLifeBody(entity))
                    continue;
                if (camp.CfgId == cfgId && camp.CampType == campType && camp.ObjectType == objectType)
                {
                    return entity;
                }
            }
            return null;
        }

        public EntityBase GetEntity(EntityWorld world, int entityId)
        {
            // 战斗切换期间允许旧表现查询到空 World，并安全结束迟到回调。
            if (world == null)
                return null;
            if (world.TryGetEntity(entityId, out var entity))
                return entity;
            return null;
        }

        //发送buff添加的事件给UI
        public void SendAddBuffIcon(int entityId, int buffId, long startTime, long endTIme, int addNum)
        {
#if !SERVERMODE
            SkillStatusCfg statusCfg = BattleCfgManager.SkillStatusColl.GetDataById(buffId);
            BuffIconData buffIconData = new BuffIconData();
            buffIconData.EntityId = entityId;
            buffIconData.CfgId = buffId;
            buffIconData.EndTime = endTIme;
            buffIconData.AddNum = addNum;
            buffIconData.StartTime = startTime;
            GameEvent.BattleContainer.TriggerEvent(BattleEventType.BuffAdd, buffIconData);
#endif
        }

        //发送buff被移除的事件给UI
        public void SendRemoveBuffIcon(int entityId, int buffId)
        {
#if !SERVERMODE
            SkillStatusCfg statusCfg = BattleCfgManager.SkillStatusColl.GetDataById(buffId);
            GameEvent.BattleContainer.TriggerEvent(BattleEventType.BuffRemove, entityId, buffId);
#endif
        }

        /// <summary>
        /// 播放技能音效
        /// </summary>
        public void PlaySKillSound(string name)
        {
            if (string.IsNullOrEmpty(name))
                return;
#if !SERVERMODE   
            // BaseUI baseUI = ManagerCenter.UiMgr.GetTopUI();
            // MainScene scene = ManagerCenter.SceneMgr.CurrentScene as MainScene;
            // if (baseUI != null && scene != null)
            // {
            //     //在主页并且在非战斗页面不播放。
            //     if (!(baseUI is MainUI))
            //         return;
            // }
            if (!BattleUIController.Instance.CheckCanOpenSettleUI())
                return;
            string basePath = $"sound/sfx/battle/{name}.mp3";
            SP.Framework.ManagerCenter.SoundMgr.PlayEffect(basePath);
#endif
        }

        /// <summary>
        /// 用于战斗内直接调用
        /// </summary> 
        public EntityBase CreatPartner(EntityWorld world, int cfgId, int lv, int start,int buffLv, EntityBase mainEntity = null, bool isUserMonster = false)
        {
            return BornManager.Instance.CreatePartner(world, cfgId, lv, start, buffLv, mainEntity, isUserMonster);
        }

        public EntityBase GetPartnerEntity(EntityWorld entityWorld, int cfgId, CAMP_TYPE campType)
        {
            if (entityWorld != null)
            {
                foreach (EntityBase entity in entityWorld.EntityList)
                {
                    CampComponent campComp = entity.CampComponent;
                    if (campComp.CfgId == cfgId && campType == campComp.CampType)
                        return entity;
                }
            }
            return null;
        }

        /// <summary>
        /// 召唤随从
        /// </summary> 
        public void SummonPartner(EntityWorld world, int cfgId, int lv, int star,int buffLv ,int entityId, bool lifeTime = false)
        {
           
        }

        /// <summary>
        /// 召唤随从
        /// </summary> 
        public void AddBattlePartner(EntityWorld world, int cfgId, int lv, int star,int buffLv ,CAMP_TYPE campType, int entityId, bool isUserMonster = false)
        {
            var partnerSingle = world.GetSingletonComp<PartnerSingletonComponent>();
            if (campType == CAMP_TYPE.CampAttack && partnerSingle.AtkPartners.Count >= BattleConst.MAX_PARTNER_NUM)
            {
                BattleLog.LogError("进攻方已经达到最大召唤数量！");
                return;
            }
            else if (campType == CAMP_TYPE.CampDef && partnerSingle.DefPartners.Count >= BattleConst.MAX_PARTNER_NUM)
            {
                BattleLog.LogError("防守方已经达到最大召唤数量！");
                return;
            }
            PartnerData partnerData = new PartnerData();
            partnerData.CfgId = cfgId;
            partnerData.Lv = lv;
            partnerData.Star = star;
            partnerData.BuffLv = buffLv;
            partnerData.State = PartnerState.Summon;
            partnerData.CampType = campType;
            partnerData.EndTime = world.CurTime;// + partnerCfg.ReviveTime;
            partnerData.EntityId = entityId;
            partnerData.IsUserMonster = isUserMonster;
            if (campType == CAMP_TYPE.CampAttack)
                partnerSingle.AtkPartners.Add(cfgId, partnerData);
            else
                partnerSingle.DefPartners.Add(cfgId, partnerData);
        }

        //移除随从
        public void RemovePartner(EntityWorld world, int cfgId)
        {
            var partnerSingle = world.GetSingletonComp<PartnerSingletonComponent>();
            partnerSingle.AtkPartners.Remove(cfgId);
            foreach (EntityBase entity in world.EntityList)
            {
                CampComponent campComp = entity.CampComponent;
                if (BattleUtils.IsPartner(campComp) && campComp.CfgId == cfgId)
                {
                    //移除所有技能
                    SkillComponent skillComp = entity.SkillComponent;
                    if (skillComp != null)
                        SkillUtils.RemoveAllSkill(skillComp);
                    world.RemoveEntity(entity);
                    break;
                }
            }
        }

        //获取玩家战力
        public JLong GetBattlePower(EntityBase entity)
        {
            //（生命/10+攻击）*（1+暴击+暴击伤害+抗暴击+抗暴击伤害+招架+抗招架+吸血+抗吸血+闪避+抗闪避+急速+增伤+减伤+精通）
            JLong maxHP = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.Hp, false);
            JLong maxAtk = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.AdDmg, false);
            float maxAdCrit = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.AdCrit, false) / 1000f;
            float maxCritDmg = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.CritDmg, false) / 1000f;
            float maxAdCritRes = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.AdCritRes, false) / 1000f;
            float maxCritDmgRes = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.CritDmgRes, false) / 1000f;
            float maxNoParry = 0;//BattleCalcUtils.GetAllAttrVal(entity,AttributeType.NoParry,false)/1000f;
            float maxMiss = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.Miss, false) / 1000f;
            float maxNoMiss = 0;//BattleCalcUtils.GetAllAttrVal(entity,AttributeType.NoMiss,false)/1000f;
            float maxGeneralSpeed = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.GeneralSpeed, false) / 1000f;
            float maxAdDmgPer = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.AdDmgPer, false) / 1000f;
            float maxAdDmgResist = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.AdDmgResist, false) / 1000f;
            float maxProficien = 0;//BattleCalcUtils.GetAllAttrVal(entity,AttributeType.Proficien,false)/1000f;
            JLong powerVal = GetBattlePower(maxHP, maxAtk, maxAdCrit, maxCritDmg, maxAdCritRes, maxCritDmgRes, maxNoParry,
            maxMiss, maxNoMiss, maxGeneralSpeed, maxAdDmgPer, maxAdDmgResist, maxProficien);
            return powerVal;
        }

        public JLong GetBattlePower(long maxHP, long maxAtk,
            float maxAdCrit, float maxCritDmg, float maxAdCritRes, float maxCritDmgRes, float maxNoParry,
            float maxMiss, float maxNoMiss, float maxGeneralSpeed, float maxAdDmgPer, float maxAdDmgResist,
            float maxProficien)
        {
            JLong powerVal = (long)((maxHP / 10f + maxAtk) * (1f + maxAdCrit + maxCritDmg + maxAdCritRes + maxCritDmgRes
             + maxNoParry + maxMiss + maxNoMiss + maxGeneralSpeed + maxAdDmgPer + maxAdDmgResist + maxProficien));
            return powerVal;
        }

        //移除所有随从
        public void ClearPartner(EntityWorld world)
        {
            var partnerSingle = world.GetSingletonComp<PartnerSingletonComponent>();
            JInt count = partnerSingle.AtkPartners.Keys.Count;
            for (int i = count - 1; i >= 0; i--)
            {
                JInt id = partnerSingle.AtkPartners.Keys[i];
                RemovePartner(world, id);
            }
            partnerSingle.AtkPartners.Clear();
        }

        //重置所有随从
        public void ResetPartner(EntityWorld world)
        {
            var partnerSingle = world.GetSingletonComp<PartnerSingletonComponent>();
            foreach (int key in partnerSingle.AtkPartners.Keys)
            {
                PartnerData partner = partnerSingle.AtkPartners[key];
                partner.State = PartnerState.Reset;
                GameEvent.BattleContainer.TriggerEvent(BattleEventType.Partner, partner.State, partner.CfgId);
            }
        }

        public void SetAutoUseSkill(EntityWorld world, bool autoUse)
        {
            // 同一场战斗存在多名英雄 自动状态必须覆盖全部英雄
            List<EntityBase> entityList = world.EntityList;
            for (int i = 0; i < entityList.Count; i++)
            {
                CampComponent campComponent = entityList[i].CampComponent;
                if (campComponent == null || campComponent.IsCopy ||
                    campComponent.CampType != CAMP_TYPE.CampAttack || !BattleUtils.IsHero(campComponent))
                    continue;

                ApplyAutoUseSkill(entityList[i], autoUse);
            }
        }

        // 同步单个英雄的自动战斗状态并刷新下一次释放技能
        private void ApplyAutoUseSkill(EntityBase entity, bool autoUse)
        {
            SkillComponent skillComp = entity.SkillComponent;
            skillComp.AutoUse = autoUse;
            entity.AutoWalkComponent.IsAutoWalk = true;
            foreach (int keyId in skillComp.MainSkills.Keys)
            {
                skillComp.MainSkills[keyId].IsAuto = autoUse;
            }

            // 切换模式后下一次释放的技能会变化 必须同步攻击距离和范围
            skillComp.NextUseSKill = SkillUtils.GetNextUseSkill(entity);
            if (skillComp.NextUseSKill == 0)
                return;

            AttackComponent attackComp = entity.AttackComponent;
            // 技能可能被SkillReplaceMap替换成射程不同的技能 射程要按实际会释放的技能配置刷新
            SkillCfg nextSkillCfg = SkillUtils.GetNextUseSkillCfg(entity);
            attackComp.AttackDis = BattleUtils.GridToWorld(nextSkillCfg.AtkDistance + attackComp.OffAtkDis);
            attackComp.AttackRange = BattleUtils.GridToWorld(nextSkillCfg.AtkRange + attackComp.OffAtkDis);
        }

        public bool IsNearMonster()
        {
            EntityBase HeroEntity = m_EntityWorld.HeroEntity;
            var list = m_EntityWorld.EntityList;
            bool ret = false;
            for (int i = 0; i < list.Count; i++)
            {
                if (HeroEntity.ID == list[i].ID)
                    continue;
                if (!BattleUtils.IsLifeBodyEx(list[i]))
                    continue;
                if (BattleUtils.IsOther(list[i].CampComponent))
                    continue;
                if (BattleUtils.IsCollision(HeroEntity, list[i], 1))
                    return true;
            }
            return ret;
        }
    }
}
