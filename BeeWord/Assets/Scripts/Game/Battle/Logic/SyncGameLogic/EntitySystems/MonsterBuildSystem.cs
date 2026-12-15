using System;
using System.Collections.Generic;
using Slot.Config;
using SP.Base;
using UnityEngine;

namespace BGame.Battle
{
    public class MonsterBuildSystem : SystemBase
    {
        private MonsterGenerateSingletonComponent monsterGenerateComp;
        private int[] PilingMonsterIds = { 101, 102, 103 };
        public override Type[] GetFilter()
        {
            return new Type[] { };
        }

        public override void Init()
        {
            BattleLog.Log("MonsterBuildSystem Init");
            BattleMode battleMode = (m_world as EntityWorld).Sim.SimBattleMode;
            monsterGenerateComp = m_world.GetSingletonComp<MonsterGenerateSingletonComponent>();
            if (battleMode == BattleMode.BattleTest)
                return;
            AddEntityCreaterLisnter();
            AddEntityDestroyLisnter();
            AddEntityCompAddLisenter();
            AddEntityCompRemoveLisenter();
        }

        public override void Dispose()
        {
            RemoveEntityCreaterLisnter();
            RemoveEntityDestroyLisnter();
            RemoveEntityCompAddLisenter();
            RemoveEntityCompRemoveLisenter();
        }

        public override void FixedUpdate(int deltaTime)
        {
            if (m_world.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
                return;
            if (m_world.Sim.SimBattleMode == BattleMode.PVELineMain)
            {
                FixedUpdateAdventureSurvival();
                return;
            }
            if (!monsterGenerateComp.IsInit)
            {
                refreshGenerateData();
            }
            //创建新的怪物
            if (m_world.FrameCount % 20 != 0) //降低检查频率
                return;
            if (m_world.IsInRest)
                return;
            // BattleMode battleMode = (m_world as EntityWorld).Sim.SimBattleMode;
            // if (battleMode == BattleMode.BattleTest || battleMode == BattleMode.ArenaSingle)
            //     return;
            // if (battleMode == BattleMode.PilingBattle)
            // {
            //     if (monsterGenerateComp.MonsterNum <= 0)
            //         GeneratePilingMonster();
            //     return;
            // }
            // else if (battleMode == BattleMode.WorldBoss)
            // {
            //     MonsterGenerateData generateData = monsterGenerateComp.DefGenerate;
            //     if (generateData.IsDelayCreate)
            //     {
            //         if (generateData.DelayTime < m_world.CurTime)
            //         {
            //             monsterGenerateComp.DefGenerate.IsDelayCreate = false;
            //             GenerateBoss(m_world as EntityWorld, monsterGenerateComp.DefGenerate);
            //         }
            //     }
            //     else if (monsterGenerateComp.MonsterNum <= 0)
            //         GenerateWorldBoss();
            //     return;
            // }
            // else if (battleMode == BattleMode.GuildBoss)
            // {
            //     if (monsterGenerateComp.MonsterNum <= 0)
            //         GenerateGuildBoss();
            //     return;
            // }
            // else if (battleMode == BattleMode.PVELineMain)
            // {
            //     MonsterGenerateData generateData = monsterGenerateComp.DefGenerate;
            //     if (generateData.IsDelayCreate)
            //     {
            //         monsterGenerateComp.DefGenerate.IsDelayCreate = false;
            //         MainChapterCfg cfg =
            //             BattleCfgManager.MainChapterColl.GetDataById(
            //                 generateData.ChapterId);
            //         // List<int> monsterIds = cfg.Team[generateData.Wave];
            //         // _GenerateMonster(CAMP_TYPE.CampDef, generateData.ChapterId, generateData.Wave, generateData.LevelId,
            //         //     monsterIds);
            //     }

            //     GenerateMonster(CAMP_TYPE.CampDef, generateData);
            // }
            // else if (battleMode == BattleMode.TowerBattle)
            // {
            //     MonsterGenerateData generateData = monsterGenerateComp.DefGenerate;
            //     if (generateData.IsDelayCreate)
            //     {
            //         monsterGenerateComp.DefGenerate.IsDelayCreate = false;
            //         TowerFloorCfg cfg =
            //             BattleCfgManager.TowerFloorColl.GetDataById(
            //                 generateData.ChapterId);
            //         if (cfg == null)
            //             return;
            //         List<int> monsterIds = cfg.Team[generateData.Wave];
            //         _GenerateMonster(CAMP_TYPE.CampDef, generateData.ChapterId, generateData.Wave, generateData.LevelId,
            //             monsterIds);
            //     }
            //     GenerateTowerMonster(CAMP_TYPE.CampDef, generateData);
            // }
        }

        // Adventure 生存战按 MainChapter 配置的绝对毫秒时间逐只生成怪物
        private void FixedUpdateAdventureSurvival()
        {
            MonsterGenerateData data = monsterGenerateComp.DefGenerate;
            if (data == null)
                return;

            EntityWorld world = m_world as EntityWorld;
            monsterGenerateComp.MonsterNum = BattleDataManager.Instance.CountLiveAdventureMonsters(world);
            if (monsterGenerateComp.IsEndByNoMonster || data.Wave < 0)
                return;

            MainChapterCfg cfg = BattleCfgManager.MainChapterColl.GetDataById(data.ChapterId);
            if (cfg == null || cfg.WaveType == null || cfg.Monster == null || cfg.MonsterBornTime == null ||
                cfg.WaveType.Count != cfg.Monster.Count || cfg.Monster.Count != cfg.MonsterBornTime.Count)
            {
                StopAdventureGeneration(data, "MainChapter 波次配置长度不一致");
                return;
            }

            while (data.Wave < cfg.Monster.Count)
            {
                int waveIndex = data.Wave;
                List<int> monsterIds = cfg.Monster[waveIndex];
                List<int> bornTimes = cfg.MonsterBornTime[waveIndex];
                if (monsterIds == null || bornTimes == null || monsterIds.Count != bornTimes.Count)
                {
                    StopAdventureGeneration(data, "MainChapter 波次内怪物与出生时间长度不一致");
                    return;
                }

                if (data.WaveMonsterIndex >= monsterIds.Count)
                {
                    data.Wave++;
                    data.WaveMonsterIndex = 0;
                    data.WaveKillNum = 0;
                    data.IsBossWave = false;
                    data.IsBossKilled = false;
                    continue;
                }

                int monsterIndex = data.WaveMonsterIndex;
                int bornDelay = bornTimes[monsterIndex];
                if (bornDelay < 0)
                    bornDelay = 0;
                data.WaveEndTime = data.LevelStartTime + bornDelay;
                if (m_world.CurTime < data.WaveEndTime)
                    return;

                int monsterId = monsterIds[monsterIndex];
                MonsterCfg monsterCfg = BattleCfgManager.MonsterColl.GetDataById(monsterId);
                if (monsterId <= 0 || monsterCfg == null)
                {
                    StopAdventureGeneration(data, "MainChapter 配置了无效怪物");
                    return;
                }

                int spawnSerial = data.LevelTotalNum;
                // 小怪按出生顺序循环取点，只有精英怪使用战斗确定性随机选点
                int spawnIndex = spawnSerial % BattleConst.ADVENTURE_MONSTER_SPAWN_X.Length;
                int spawnYIndex = spawnSerial % BattleConst.ADVENTURE_MONSTER_SPAWN_Y.Length;
                MONSTER_TYPE monsterType = (MONSTER_TYPE)monsterCfg.Qlt;
                if (monsterType == MONSTER_TYPE.Elite)
                {
                    spawnIndex = BattleCalcUtils.GetRandom(world, spawnSerial * 17L, spawnSerial + 7L)
                        % BattleConst.ADVENTURE_MONSTER_SPAWN_X.Length;
                    spawnYIndex = BattleCalcUtils.GetRandom(world, spawnSerial * 31L, spawnSerial + 13L)
                        % BattleConst.ADVENTURE_MONSTER_SPAWN_Y.Length;
                }
                else if (monsterType == MONSTER_TYPE.Boss)
                {
                    // Boss 保持横向居中，纵向仍按出生顺序循环取点
                    spawnIndex = BattleConst.ADVENTURE_MONSTER_SPAWN_X.Length / 2;
                }
                float spawnX = BattleConst.ADVENTURE_MONSTER_SPAWN_X[spawnIndex].AsFloat();
                float spawnY = BattleConst.ADVENTURE_MONSTER_SPAWN_Y[spawnYIndex].AsFloat();
                EntityBase monster = BornManager.Instance.CreateMonster(
                    world, CAMP_TYPE.CampDef, monsterId, spawnX, spawnY, data.LevelId);
                if (monster == null)
                {
                    StopAdventureGeneration(data, "MainChapter 怪物创建失败");
                    return;
                }

                monster.MoveComponent.PosX = spawnX;
                monster.MoveComponent.PosY = spawnY;
                monster.MoveComponent.DirX = 0;
                monster.MoveComponent.DirY = -BattleCalcUtils.GetMoveSpeed(monster.AttrComponent);
                monster.MoveComponent.LookDir = LOOK_DIR.LookLeft;
                monster.AutoWalkComponent.IsAutoWalk = true;

                data.IsBossWave = cfg.WaveType[waveIndex] == (int)MONSTER_TYPE.Boss;
                data.WaveTotalNum = monsterIds.Count;
                data.LevelTotalNum++;
                data.WaveMonsterIndex++;

#if !SERVERMODE
                if (monsterIndex == 0 && m_world.IsClient)
                {
                    Slot.Game.GameEvent.BattleContainer.TriggerEvent<int, int, int>(
                        Slot.Game.BattleEventType.RefreshChapterPro, data.ChapterId, data.LevelId, waveIndex);
                }
#endif
            }

            monsterGenerateComp.IsEndByNoMonster = true;
        }

        private void StopAdventureGeneration(MonsterGenerateData data, string reason)
        {
            BattleLog.LogError($"{reason} levelId={data.ChapterId} wave={data.Wave} index={data.WaveMonsterIndex}");
            data.Wave = -1;
            data.LevelEndTime = m_world.CurTime;
        }

        public void refreshGenerateData()
        {
            monsterGenerateComp.IsInit = true;
            EntityWorld world = (m_world as EntityWorld);
            BattleMode battleMode = world.Sim.SimBattleMode;
            if (battleMode == BattleMode.TowerBattle)
            {
                monsterGenerateComp.DefGenerate = InitGenerateTowerData(monsterGenerateComp.DataLevelId);
                var list = BattleCfgManager.TowerFloorColl.DataItems;
                for (int i = 0; i < list.Count; i++)
                {
                    EntityBase attackEntity = world.HeroEntity;
                    if (attackEntity.BondComponent == null)
                        break;
                    int key = (int)BondType.Greed;
                    if (!attackEntity.BondComponent.BondDatas.ContainsKey(key))
                    {
                        attackEntity.BondComponent.BondDatas.Add(key, new BondData(0));
                    }
                    TowerFloorCfg towerFloorCfg = list[i];
                    if (towerFloorCfg.Id < monsterGenerateComp.DataLevelId)
                    {
                        int addNum = 0;
                        for (int j = 0; j < towerFloorCfg.Team.Count; j++)
                        {
                            addNum += towerFloorCfg.Team[j].Count;
                        }
                        int number = attackEntity.BondComponent.BondDatas[key].AccumulateCount;
                        attackEntity.BondComponent.BondDatas[(int)BondType.Greed].AccumulateCount = number + addNum;
                    }
                }
                //累计羁绊 重新计算
                return;
            }
            monsterGenerateComp.DefGenerate = InitGenerateData(monsterGenerateComp.DataLevelId);
        }

        private MonsterGenerateData InitGenerateData(int dataLevelId)
        {
            MonsterGenerateData generateData = new MonsterGenerateData();
            BattleMode battleMode = (m_world as EntityWorld).Sim.SimBattleMode;
            generateData.ChapterId = dataLevelId;
            if (battleMode == BattleMode.BattleTest || battleMode == BattleMode.ArenaSingle ||
                battleMode == BattleMode.PilingBattle
                || battleMode == BattleMode.WorldBoss || battleMode == BattleMode.GuildBoss)
                return generateData;
            generateData.LevelId = dataLevelId;
            MainChapterCfg cfg = BattleCfgManager.MainChapterColl.GetDataById(generateData.ChapterId);
            generateData.Wave = 0;
            if (cfg == null || cfg.Time <= 0)
            {
                StopAdventureGeneration(generateData, "MainChapter 挑战时间配置无效");
                return generateData;
            }
            // MainChapter.Time 与战斗逻辑时间均使用毫秒
            generateData.LevelEndTime = m_world.CurTime + cfg.Time;
            return generateData;
        }

        private MonsterGenerateData InitGenerateTowerData(int dataLevelId)
        {
            MonsterGenerateData generateData = new MonsterGenerateData();
            BattleMode battleMode = (m_world as EntityWorld).Sim.SimBattleMode;
            generateData.ChapterId = dataLevelId;
            generateData.LevelId = 1;
            TowerFloorCfg cfg = BattleCfgManager.TowerFloorColl.GetDataById(generateData.ChapterId);
            generateData.Wave = 0;
            generateData.LevelEndTime = m_world.CurTime + cfg.Time * 1000;
            int time = cfg.Cd[generateData.Wave];
            generateData.WaveEndTime = m_world.CurTime + time * 1000;
            generateData.LevelKillNum = 0;
            generateData.WaveKillNum = 0;
            generateData.LevelTotalNum = 0;
            foreach (var list in cfg.Team)
            {
                generateData.LevelTotalNum += list.Count;
            }
            generateData.WaveTotalNum = cfg.Team[generateData.Wave].Count;
            generateData.IsBossWave = false;
            generateData.IsBossKilled = false;
            return generateData;
        }

        private void GenerateTowerMonster(CAMP_TYPE campType, MonsterGenerateData generateData)
        {
            TowerFloorCfg cfg = BattleCfgManager.TowerFloorColl.GetDataById(generateData.ChapterId);
            bool isdirty = false;
            if (generateData.Wave == 0 && monsterGenerateComp.MonsterNum == 0)
                isdirty = true;
            if (generateData.IsBossWave && generateData.IsBossKilled)
            {
                generateData.Wave = cfg.Team.Count;
            }
            if (generateData.WaveKillNum >= generateData.WaveTotalNum)
            {
                generateData.Wave++;
                isdirty = true;
            }
            if (generateData.Wave >= cfg.Team.Count)
            {
                int lastId = generateData.ChapterId;
                generateData.ChapterId++;
                generateData.Wave = 0;
                generateData.IsBossWave = false;
                generateData.IsDelayCreate = false;
                generateData.IsBossKilled = false;
                isdirty = true;
                cfg = BattleCfgManager.TowerFloorColl.GetDataById(generateData.ChapterId);
                if (cfg == null)
                {
                    generateData.ChapterId = lastId;
                    // var lastcfg = BattleCfgManager.TowerFloorColl.GetDataById(lastId);
                    // var list = BattleCfgManager.TowerFloorColl.DataItems;
                    // for (int i = 0; i < list.Count; i++)
                    // {
                    //     if (list[i].Chapter == lastcfg.Chapter + 1 && list[i].Floor == 1)
                    //     {
                    //         cfg = list[i];
                    //         generateData.ChapterId = cfg.Id;
                    //         break;
                    //     }
                    // }
                    return;
                }

                TowerFloorCfg lastCfg = BattleCfgManager.TowerFloorColl.GetDataById(lastId);
                if (lastCfg.LastFloor != 1)
                {
                    if (lastCfg.SkillChoose <= 0)
                    {
                        EntityBase entity = (m_world as EntityWorld).HeroEntity;
                        long maxHp = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.Hp);
                        long curHp = entity.LifeComponent.LifeHP;
                        BuffUtils.AddHP(maxHp - curHp, entity);
                    }
#if !SERVERMODE
                    Slot.Game.TowerController.Instance.SendPassFightTowerFloor(true, lastId);
#endif
                }

                if (cfg == null)
                    return;
                generateData.LevelEndTime = m_world.CurTime + cfg.Time * 1000;
                generateData.LevelKillNum = 0;
                generateData.LevelTotalNum = 0;
                foreach (var list in cfg.Team)
                {
                    generateData.LevelTotalNum += list.Count;
                }
            }

            if (!isdirty)
                return;

            int time = cfg.Cd[generateData.Wave];
            generateData.WaveEndTime = m_world.CurTime + time * 1000;
            if (time == 1 || generateData.Wave == cfg.Cd.Count - 1)
                generateData.WaveEndTime = 0;
            generateData.WaveKillNum = 0;
            generateData.WaveTotalNum = cfg.Team[generateData.Wave].Count;
            if (cfg.Type[generateData.Wave] == (int)MONSTER_TYPE.Boss)
                generateData.IsBossWave = true;
            generateData.IsDelayCreate = true;
            generateData.DelayTime = m_world.CurTime + 1000;
        }

        private void GenerateMonster(CAMP_TYPE campType, MonsterGenerateData generateData)
        {
            if (generateData.IsBossWave && generateData.IsBossKilled)
                return;
            MainChapterCfg cfg = BattleCfgManager.MainChapterColl.GetDataById(generateData.ChapterId);
            bool isdirty = false;
            if (generateData.Wave == 0 && monsterGenerateComp.MonsterNum == 0)
                isdirty = true;
//             if (generateData.WaveKillNum >= generateData.WaveTotalNum)
//             {
//                 generateData.Wave++;
//                 isdirty = true;
// #if !SERVERMODE
//                 if (m_world.IsClient && generateData.Wave < cfg.Team.Count)
//                     Slot.Game.GameEvent.BattleContainer.TriggerEvent<int, int, int>(Slot.Game.BattleEventType.RefreshChapterPro, generateData.ChapterId, generateData.LevelId, generateData.Wave);
// #endif
//             }
//              
//             if (generateData.Wave >= cfg.Team.Count)
            // {
            //     if (generateData.LevelKillNum < generateData.LevelTotalNum)
            //         return;
            //     monsterGenerateComp.IsEndByNoMonster = true;
            //     return;
//                 generateData.LevelId++;
//                 generateData.Wave = 0;
//                 generateData.IsBossWave = false;
//                 generateData.IsDelayCreate = false;
//                 generateData.IsBossKilled = false;
//                 isdirty = true;
//                 cfg = BattleCfgManager.MainChapterColl.GetDataById(generateData.ChapterId);
//                 if (cfg == null)
//                 {
//                     generateData.LevelId--;
//                     return;
//                 }
//
//                 generateData.LevelEndTime = m_world.CurTime + cfg.Time * 1000;
//                 generateData.LevelKillNum = 0;
//                 generateData.LevelTotalNum = 0;
//                 foreach (var list in cfg.Team)
//                 {
//                     generateData.LevelTotalNum += list.Count;
//                 }
// #if !SERVERMODE
//                 if (m_world.IsClient)
//                 {
//                     m_world.IsStart = false;
//                     int passLv = generateData.ChapterId * 100 + generateData.LevelId - 1;
//                     RETime.Instance.CreateSchedule(() =>
//                     {
//                         m_world.IsStart = true;
//                         Slot.Game.AdventureController.Instance.SendSettleMainLevel(passLv, true, true);
//                     }, 1f);
//                 }
// #endif
            // }

            // if (!isdirty)
            //     return;
            //
            // // int time = cfg.Cd[generateData.Wave];
            // // generateData.WaveEndTime = m_world.CurTime + time * 1000;
            // // if (time == 1 || generateData.Wave == cfg.Cd.Count - 1)
            // //     generateData.WaveEndTime = 0;
            // generateData.WaveKillNum = 0;
            // generateData.WaveTotalNum = cfg.Team[generateData.Wave].Count;
            // if (cfg.Type[generateData.Wave] == (int)MONSTER_TYPE.Boss)
            //     generateData.IsBossWave = true;
            // generateData.IsDelayCreate = true;
            // generateData.DelayTime = m_world.CurTime + 1000;
        }

        //一次性创建一组
        private void _GenerateMonster(CAMP_TYPE campType, JInt chapterId, JInt waveId, JInt levelId, List<int> monsterIds)
        {
            EntityWorld entityWorld = m_world as EntityWorld;
            for (int i = 0; i < monsterIds.Count; i++)
            {
                JInt clock = m_world.CurTime + i;
                MoveComponent heroMove = entityWorld.HeroEntity.MoveComponent;
                int flag = clock % 2;
                float offecX = (10 + i * BattleConst.MONSTER_CREATE_OFFEC_X) * (flag == 1 ? 1 : -1);
                EntityBase entity = BornManager.Instance.CreateMonster(entityWorld, campType, monsterIds[i], heroMove.PosX + offecX, BattleConst.MONSTER_POS[1], levelId);
            }
        }

        private void GeneratePilingMonster()
        {
            EntityWorld entityWorld = m_world as EntityWorld;
            MonsterGenerateData data = monsterGenerateComp.DefGenerate;
            int index = data.TotallKillNum % PilingMonsterIds.Length;
            int monsterId = PilingMonsterIds[index];
            EntityBase entity = BornManager.Instance.CreateMonster(entityWorld, CAMP_TYPE.CampDef, monsterId, 1.8f, BattleConst.MONSTER_POS[1], 0, 0);
            entity.MoveComponent.IsExecutable = false;
            BattleUtils.CreateInvincibleComponent(entity, 0, 400);
        }


        private void GenerateWorldBoss()
        {
            EntityWorld world = m_world as EntityWorld;
            MonsterGenerateData data = monsterGenerateComp.DefGenerate;
            var cfg = BattleCfgManager.WorldBossColl.GetDataById(data.ChapterId + data.TotallKillNum);
            if (cfg == null)
            {
                Debug.Log("no monster in GenerateWorldBoss");
                monsterGenerateComp.IsEndByNoMonster = true;
                return;
            }
            data.IsDelayCreate = true;
            if (data.TotallKillNum == 0)
                data.DelayTime = m_world.CurTime + 1000;
            else
                data.DelayTime = m_world.CurTime + 2500;
        }
        
        private void GenerateBoss(EntityWorld entityWorld, MonsterGenerateData data)
        {
            var cfg = BattleCfgManager.WorldBossColl.GetDataById(data.ChapterId + data.TotallKillNum);
            if (cfg == null)
            {
                return;
            }
            int monsterId = cfg.MonsterId;
            EntityBase hero = entityWorld.HeroEntity;
            float posx = hero.MoveComponent.PosX.AsFloat();
            posx = posx + 3;//(cfg.Id % 2 == 1 ? 3f : -3f);
            EntityBase entity = BornManager.Instance.CreateMonster(entityWorld, CAMP_TYPE.CampDef, monsterId, posx, BattleConst.MONSTER_POS[1], 0, 0);

            // HeroComponent heroComp = entityWorld.componentPool.GetObject<HeroComponent>();
            // entity.AddComp<HeroComponent>(heroComp);
        }

        private void GenerateGuildBoss()
        {
            
            EntityWorld entityWorld = m_world as EntityWorld;
            var cfg = BattleCfgManager.GuildBossColl.GetDataById(monsterGenerateComp.DataLevelId);
            if (cfg == null)
            {
                Debug.LogError("no monster in GenerateGuildBoss");
                return;
            }
            int monsterId = cfg.MonsterId;
            EntityBase hero = entityWorld.HeroEntity;
            float posx = hero.MoveComponent.PosX.AsFloat();
            posx = posx + 3;//(cfg.Id % 2 == 1 ? 3f : -3f);
            EntityBase entity = BornManager.Instance.CreateMonster(entityWorld, CAMP_TYPE.CampDef, monsterId, posx, BattleConst.MONSTER_POS[1], 0, 0);
            // HeroComponent heroComp = entityWorld.componentPool.GetObject<HeroComponent>();
            entity.MonsterComponent.SkinId = monsterGenerateComp.ExtraParam;
            // entity.AddComp<HeroComponent>(heroComp);
            entityWorld.DefHeroEntity = entity;
        }


        public override void OnEntityCompAdd(EntityBase entity, int compIndex, ComponentBase component)
        {
            if (m_world.Sim.SimBattleMode != BattleMode.PVELineMain || !(component is DeadComponent))
                return;

            CampComponent camp = entity.CampComponent;
            if (camp != null && !camp.IsCopy && BattleUtils.IsMonster(camp) && camp.CampType == CAMP_TYPE.CampDef)
            {
                MonsterGenerateData data = monsterGenerateComp.DefGenerate;
                if (data != null)
                {
                    data.TotallKillNum++;
                    data.LevelKillNum++;
                    data.WaveKillNum++;
                }
                if (monsterGenerateComp.MonsterNum > 0)
                    monsterGenerateComp.MonsterNum--;
                RemoveWallAttackHistory(entity.ID);
            }
        }

        public override void OnEntityCompRemove(EntityBase entity, int compIndex, ComponentBase component)
        {
            CampComponent campCom = entity.CampComponent;
            if (campCom == null)
                return;
            if (component is LifeComponent && BattleUtils.IsMonster(campCom))
            {
                if (entity.World.Sim.SimBattleMode == BattleMode.PVELineMain)
                {
                    RemoveWallAttackHistory(entity.ID);
                    return;
                }
                if (entity.World.Sim.SimBattleMode == BattleMode.PilingBattle)
                {
                    entity.World.Sim.battleTime.CreateSchedule(() =>
                    {
                        monsterGenerateComp.MonsterNum--;
                    }, 2f);
                }
                else if (entity.World.Sim.SimBattleMode == BattleMode.WorldBoss)
                {
                    if (!campCom.IsCopy)
                        BattleDataManager.Instance.AddWorldBossFinishTime(entity.World as EntityWorld, 1);
                    entity.World.Sim.battleTime.CreateSchedule(() =>
                    {
                        monsterGenerateComp.MonsterNum--;
                    }, 1f);
                }
                else
                    monsterGenerateComp.MonsterNum--;
                if (campCom.CampType == CAMP_TYPE.CampDef)
                {
                    MonsterComponent monsterCom = entity.MonsterComponent;
                    StatisticsMonsterNum(false, monsterCom);
                }
            }
        }

        /// <summary>
        /// 怪物创建
        /// </summary> 
        public override void OnEntityCreate(EntityBase entity)
        {
            //默认所有实例 都有对应的prefabs
            CampComponent campComponent = entity.CampComponent;
            if (campComponent == null)
                return;
            if (campComponent.IsCopy)
                return;
            if (BattleUtils.IsMonster(campComponent))
            {
                monsterGenerateComp.MonsterNum++;
                if (m_world.Sim.SimBattleMode == BattleMode.PVELineMain)
                    return;
                if (campComponent.CampType == CAMP_TYPE.CampDef)
                {
                    MonsterComponent monsterCom = entity.MonsterComponent;
                    StatisticsMonsterNum(true, monsterCom);
                }
            }
        }

        /// <summary>
        /// 怪物死亡数量减少。
        /// </summary> 
        public override void OnEntityDestroy(EntityBase entity)
        {
            CampComponent campCom = entity.CampComponent;
            if (campCom == null)
                return;
            if (campCom.IsCopy)
                return;
            if (entity.LifeComponent != null && BattleUtils.IsMonster(campCom))
            {
                if (entity.World.Sim.SimBattleMode == BattleMode.PVELineMain)
                {
                    RemoveWallAttackHistory(entity.ID);
                    return;
                }
                if (entity.World.Sim.SimBattleMode == BattleMode.PilingBattle)
                {
                    entity.World.Sim.battleTime.CreateSchedule(() =>
                    {
                        monsterGenerateComp.MonsterNum--;
                    }, 2f);
                }
                else if (entity.World.Sim.SimBattleMode == BattleMode.WorldBoss)
                {
                    if (!campCom.IsCopy)
                        BattleDataManager.Instance.AddWorldBossFinishTime(entity.World as EntityWorld, 1);
                    entity.World.Sim.battleTime.CreateSchedule(() =>
                    {
                        monsterGenerateComp.MonsterNum--;
                    }, 1f);
                }
                else
                    monsterGenerateComp.MonsterNum--;
                if (campCom.CampType == CAMP_TYPE.CampDef)
                {
                    MonsterComponent monsterCom = entity.MonsterComponent;
                    StatisticsMonsterNum(false, monsterCom);
                }
            }
        }

        private void StatisticsMonsterNum(bool isAdd, MonsterComponent monsterCom)
        {
            if (monsterCom.Entity.CampComponent.IsCopy)
                return;
            MonsterGenerateData data = monsterGenerateComp.DefGenerate;
            if (data == null)
            {
                data = InitGenerateData(monsterGenerateComp.DataLevelId);
                monsterGenerateComp.DefGenerate = data;
            }
            if (!isAdd)
            {
                data.TotallKillNum++;
            }
            BattleMode battleMode = (m_world as EntityWorld).Sim.SimBattleMode;

            if (!isAdd)
            {
                if (monsterCom.LevelId == data.LevelId)
                    data.LevelKillNum++;
                if (monsterCom.MonsterType == MONSTER_TYPE.Boss)
                {
                    data.IsBossKilled = true;
                    if (battleMode == BattleMode.TowerBattle)
                    {
                        DeadAllDefEntity(m_world);
                    }
                }
            }
            
        }

        private void RemoveWallAttackHistory(int monsterEntityId)
        {
            EntityBase wall = (m_world as EntityWorld)?.DefHeroEntity;
            wall?.AttackComponent?.BeAtkHistory?.Remove(monsterEntityId);
        }

        private void DeadAllDefEntity(WorldBase world)
        {
            //清理屏幕 所有敌方单位
            for (int i = 0; i < m_world.EntityList.Count; i++)
            {
                EntityBase entityBase = world.EntityList[i];
                if (entityBase.CampComponent.CampType == CAMP_TYPE.CampAttack)
                    continue;
                if (!BattleUtils.IsLifeBodyEx(entityBase))
                    continue;
                if (entityBase.LifeComponent == null)
                    continue;
                BattleUtils.SetEntityDead(entityBase);
            }
        }
    }
}
