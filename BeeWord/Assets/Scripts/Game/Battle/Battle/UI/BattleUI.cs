using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using BGame.Battle;
using Slot.Config;
using Slot.Data;
using SP.Base;
using Qd.Proto;
using Slot.Battle;
using DG.Tweening;
using BGame.Battle.Client;

namespace Slot.Game
{
	public class BattleUI : BattleUIBase
	{
		public JoystickUGUI Joystick;
		public List<BattleUISkillObj> SkillObjs;
		public List<GameObject> warningSkillStarObjs;
		private MonsterGenerateSingletonComponent monsterGenerateComp; 
		public BuffIconObj buffIconObj;
		private int MaxLvNum = 0; //当前章节最大关卡数 
		private EntityBase selfEntity;
		private EntityBase defEntity;
		private EntityWorld world;
		private Dictionary<int,BuffIconObj> buffIconObjs = new Dictionary<int, BuffIconObj>();
		private int tempBossEntityId = -1;
		public GameObject autoBattleEffect;
		public GameObject e_safeGo;
		public ArenaBattleUITopObj ArenaTopObj;
		public GameObject AdventureTopObj;
		public GameObject WorldBossTopObj;
		public GuildBossTopObj GuildBossTopObj;
        public GameObject eAutoGuideEffectGo;
        public GameObject eSpeedGuideEffectGo;
		public GameObject HpLayerGameObject;
		public GameObject TopInfoNode;
		public BattleCommonRelationObj RelationObj;
		public RectTransform BossHpRtf;
		public float effectTime = 1f;
        private int lastLevelId = 0;
        private int lastBossExtraTime = 0;

		private int tipsTimeSid;
		private int battleTimeSid;

		public GameObject skillSelectEffect;

        public override void Init()
		{
			base.Init();
			Joystick.AddMoveCallBack((Vector2 vec) =>
			{
				MoveJoy(vec);
			});
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
            pos = BossHpRtf.localPosition;
            BossHpRtf.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);

        }

		private void MoveJoy(Vector2 vec)
		{
			EntityBase heroEntity = BattleDataManager.Instance.GetWorld().HeroEntity;
			if (heroEntity == null)
				return;
			Simulation sim = BattleDataManager.Instance.GetWorld().Sim;
			MsgCommandBehaviour behaviour = sim.GetBehaviour<MsgCommandBehaviour>();
			InputData data = new InputData(INPUT_TYPE.MOVE, heroEntity.ID, sim.GetEntityWorld().FrameCount, behaviour.GetAutoIdx());
			if (vec.x == 0)
			{
				data.JoyDirX = 0;
			}
			else
				data.JoyDirX = vec.x > 0 ? 1 : -1;
			behaviour.AddMsgCommand(data);
		}
		
		public override void Refresh()
		{
			if (battleTimeSid > 0)
			{
				RETime.Instance.UnSchedule(battleTimeSid);
				battleTimeSid = 0;
			}
			battleTimeSid = RETime.Instance.CreateSchedule(() =>
			{
				HandleTick();
			}, 0.3f, true);
			RefreshLan();
			var battleMode = BattleDataManager.Instance.BattleMode;
			ArenaTopObj.gameObject.SetActive(battleMode == BattleMode.ArenaSingle);
			AdventureTopObj.SetActive(battleMode == BattleMode.PVELineMain || battleMode == BattleMode.TowerBattle);
			WorldBossTopObj.SetActive(battleMode == BattleMode.WorldBoss);
			GuildBossTopObj.gameObject.SetActive(BattleDataManager.Instance.BattleMode == BattleMode.GuildBoss);
			if (BattleDataManager.Instance.BattleMode == BattleMode.ArenaSingle)
			{
				ArenaTopObj.Refresh(ArenaController.Instance.leftPlayer, ArenaController.Instance.rightPlayer);
				SetImageSprite(e_pauseBtn.GetComponent<Image>(), GameConst.ImageCommonPath, "common_btn_exit");
			}
			else if (BattleDataManager.Instance.BattleMode == BattleMode.WorldBoss)
			{
				SetImageSprite(e_pauseBtn.GetComponent<Image>(), GameConst.ImageCommonPath, "common_btn_exit");
			}
			else if (BattleDataManager.Instance.BattleMode == BattleMode.GuildBoss)
			{
				SetImageSprite(e_pauseBtn.GetComponent<Image>(), GameConst.ImageCommonPath, "common_btn_exit");
			}
			else
				SetImageSprite(e_pauseBtn.GetComponent<Image>(), GameConst.ImageCommonPath, "common_btn_exit");

			monsterGenerateComp = null;
			world = BattleDataManager.Instance.GetWorld();
			EntityBase heroEntity = BattleDataManager.Instance.GetWorld().HeroEntity;
			selfEntity = heroEntity;
			SkillComponent skillComponent = heroEntity.SkillComponent;
			
			List<BattleSkillInfo> list = BattleController.Instance.MainBattleSkills;
			for (int i = 1; i < SkillObjs.Count; i++)
			{
				BattleUISkillObj skillObj = SkillObjs[i];
				if (i >= list.Count || list[i] == null)
					skillObj.RefreshContent(null, heroEntity);
				else
				{
					int growId = list[i].Id;
					int skillGroupId = ConfigCenter.SkillGrowCfgColl.GetDataById(growId).Skill1;
					SkillCfg skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(skillGroupId, list[i].Star);
					SkillData skillData = skillComponent.MainSkills[skillCfg.Id];
					skillObj.RefreshContent(skillData, heroEntity);
				}
			}
			if (BattleDataManager.Instance.BattleMode == BattleMode.BattleTest)
			{
				e_safeGo.SetActive(false);
				e_pauseBtn.transform.parent.gameObject.SetActive(false);
				e_buffLayoutRtf.gameObject.SetActive(false);
				return;
			}
			MaxLvNum = ConfigCenter.MainChapterCfgColl.GetDataByChapter(DataCenter.AdventureData.BattleChapter).Count;
			HandleTick();
			RefreshSpeed();
			bool isAuto = AdventureController.Instance.MainBossAutoUseSkill;
			autoBattleEffect.SetActive(isAuto);

            RefreshAutoGuideTips(false);
            RefreshSpeedGuideTips(false);
            e_extraTimeTxt.text = string.Format("+{0}", BattleDataManager.Instance.WorldbossTimeAdd);
            e_extraTimeTxt.gameObject.SetActive(false);

            warningBoss.SetActive(false);
            warningElit.SetActive(false);


			e_stageProgressGo.SetActive(false);
			TopInfoNode.SetActive(false);
			e_pauseBtn.gameObject.SetActive(DataCenter.AdventureData.CurLevel > 101);
        }

		private void RefreshLan()
		{
			warningBossTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText9);
			warningElitTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText8);
		}

		public override void InitEventListener()
		{
			// DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTick);
            GameEvent.BattleContainer.AddListener<int>(BattleEventType.EntityInitObj, OnEntityInitObj);
			GameEvent.BattleContainer.AddListener<int>(BattleEventType.EntityRemoveObj,OnEntityRemoveObj); 
			GameEvent.BattleContainer.AddListener<int>(BattleEventType.SkillUpGradeStar, OnSkillUpGradeStar);
			GameEvent.BattleContainer.AddListener<SkillFactionType, int>(BattleEventType.SkillActiveRelation, OnSkillActiveRelation);
			GameEvent.BattleContainer.AddListener<BuffIconData>(BattleEventType.BuffAdd, OnBuffAdd); 
            GameEvent.BattleContainer.AddListener<int, int>(BattleEventType.BuffRemove, OnBuffRemove); 
            GameEvent.BattleContainer.AddListener(BattleEventType.SkillSelectDirty, OnSkillSelectDirty); 
            GameEvent.BattleContainer.AddListener<int, int, int>(BattleEventType.RefreshChapterPro, RefreshChapterPro);
            GameEvent.BattleContainer.AddListener<Vector2,SkillGrowCfg>(BattleEventType.SelectSkill, OnSkillSelect);

		}

		public override void RemoveEventListener()
		{
			// DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTick);
            GameEvent.BattleContainer.RemoveListener<int>(BattleEventType.EntityInitObj, OnEntityInitObj);
			GameEvent.BattleContainer.RemoveListener<int>(BattleEventType.EntityRemoveObj,OnEntityRemoveObj); 
			GameEvent.BattleContainer.RemoveListener<int>(BattleEventType.SkillUpGradeStar, OnSkillUpGradeStar);
			GameEvent.BattleContainer.RemoveListener<SkillFactionType, int>(BattleEventType.SkillActiveRelation, OnSkillActiveRelation);
			GameEvent.BattleContainer.RemoveListener<BuffIconData>(BattleEventType.BuffAdd, OnBuffAdd); 
            GameEvent.BattleContainer.RemoveListener<int, int>(BattleEventType.BuffRemove, OnBuffRemove);
            GameEvent.BattleContainer.RemoveListener(BattleEventType.SkillSelectDirty, OnSkillSelectDirty); 
            GameEvent.BattleContainer.RemoveListener<int, int, int>(BattleEventType.RefreshChapterPro, RefreshChapterPro);
            GameEvent.BattleContainer.RemoveListener<Vector2,SkillGrowCfg>(BattleEventType.SelectSkill, OnSkillSelect);

		}

		private void RefreshChapterPro(int ChapterId, int levelId, int waveId)
		{
			MONSTER_TYPE monsterType = MONSTER_TYPE.Normal;
			if (BattleDataManager.Instance.BattleMode == BattleMode.PVELineMain)
			{
				MainChapterCfg cfg = ConfigCenter.MainChapterCfgColl.GetDataById(ChapterId);
				if (cfg?.WaveType == null || waveId < 0 || waveId >= cfg.WaveType.Count)
					return;
				monsterType = (MONSTER_TYPE)cfg.WaveType[waveId];
			}
			else if (BattleDataManager.Instance.BattleMode == BattleMode.TowerBattle)
			{
				TowerFloorCfg cfg2 = ConfigCenter.TowerFloorCfgColl.GetDataById(ChapterId);
				if (cfg2 == null)
					return;
				monsterType = (MONSTER_TYPE)cfg2.Type[waveId];
			}
			else if (BattleDataManager.Instance.BattleMode == BattleMode.WorldBoss)
			{
				monsterType = MONSTER_TYPE.Boss;
			}
			else
				return;

			if (monsterType == MONSTER_TYPE.Boss)
			{

                e_stageProgressGo.SetActive(false);
				warningElit.SetActive(false);
				bossFeatureTxt.text = "";
                bossFeatureTxt.gameObject.SetActive(false);
                MainChapterCfg cfg = ConfigCenter.MainChapterCfgColl.GetDataById(ChapterId);
				// if (cfg != null && cfg.BossFeature != null && cfg.BossFeature != "")
				// {
				// 	bossFeatureTxt.text = string.Format(
				// 		ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText10),
				// 		ConfigCenter.GetGlobalString(cfg.BossFeature));
    //                 bossFeatureTxt.gameObject.SetActive(true);
    //             }

				warningBoss.SetActive(true);
                LayoutRebuilder.ForceRebuildLayoutImmediate(warningBoss.GetComponent<RectTransform>());
                RETime.Instance.CreateSchedule(() =>
				{
					warningBoss.SetActive(false);
				}, 2, false);
			}
			else if (monsterType == MONSTER_TYPE.Elite)
			{
				warningBoss.SetActive(false);
				warningElit.SetActive(true);
				RETime.Instance.CreateSchedule(() =>
				{
					warningElit.SetActive(false);
				}, 2, false);
			}
			else if (lastLevelId != levelId && BattleDataManager.Instance.BattleMode == BattleMode.PVELineMain)
			{
				warningChapter.SetActive(true);
				RETime.Instance.CreateSchedule(() =>
				{
					warningChapter.SetActive(false);
				}, 2, false);
				warningChapterTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfStage), waveId + 1);
			}
			else if (lastLevelId != ChapterId && BattleDataManager.Instance.BattleMode == BattleMode.TowerBattle)
			{
				warningChapter.SetActive(true);
				RETime.Instance.CreateSchedule(() =>
				{
					warningChapter.SetActive(false);
				}, 2, false);
				TowerFloorCfg cfg = ConfigCenter.TowerFloorCfgColl.GetDataById(ChapterId);
				if (cfg != null)
					warningChapterTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTowerTips7), cfg.Floor);
			}
			if (BattleDataManager.Instance.BattleMode == BattleMode.PVELineMain)
			{
				lastLevelId = waveId;
			}
			else if (BattleDataManager.Instance.BattleMode == BattleMode.TowerBattle)
			{
				lastLevelId = ChapterId;
			}
		}

		private void OnSkillSelectDirty()
		{
			EntityBase heroEntity = BattleDataManager.Instance.GetWorld().HeroEntity;
			SkillComponent skillComponent = heroEntity.SkillComponent;
			List<BattleSkillInfo> list = BattleController.Instance.MainBattleSkills;
			for (int i = 1; i < SkillObjs.Count; i++)
			{
				BattleUISkillObj skillObj = SkillObjs[i];
				if (i >= list.Count || list[i] == null)
					skillObj.RefreshContent(null, heroEntity);
				else
				{
					int growId = list[i].Id;
					int skillGroupId = ConfigCenter.SkillGrowCfgColl.GetDataById(growId).Skill1;
					SkillCfg skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(skillGroupId, list[i].Star);
					if (skillComponent.MainSkills.ContainsKey(skillCfg.Id))
					{
						SkillData skillData = skillComponent.MainSkills[skillCfg.Id];
						skillObj.RefreshContent(skillData, heroEntity);
					}
				}
			}
		}

		private void OnBuffRemove(int entityId, int cfgId)
        {
			if (BattleDataManager.Instance.BattleMode == BattleMode.BattleTest)
				return;
			if (selfEntity == null)
				return;
			if (selfEntity.ID == entityId)
			{
				RemoveBuffIcon(cfgId);
			}
			if (GetDefHeroEntity() != null && GetDefHeroEntity().ID == entityId)
			{
				GuildBossTopObj.RemoveBuffIcon(cfgId);
			}
        }

		private EntityBase GetDefHeroEntity()
		{
			if (defEntity == null)
				defEntity = BattleDataManager.Instance.GetWorld().DefHeroEntity;
			return defEntity;
		}

		private void OnBuffAdd(BuffIconData iconData)
        {
			if (BattleDataManager.Instance.BattleMode == BattleMode.BattleTest)
				return;
            int entityId = iconData.EntityId;
            int cfgId = iconData.CfgId;
            long endTime = iconData.EndTime;
            SkillStatusCfg statusCfg = ConfigCenter.SkillStatusCfgColl.GetDataById(cfgId);
            if (statusCfg == null || string.IsNullOrEmpty(statusCfg.Icon))
	            return;
            if (string.IsNullOrEmpty(statusCfg.Icon))
	            return;
            if (selfEntity.ID == entityId)
            {
	            AddBuffIcon(cfgId, endTime, iconData.AddNum);
            }

            if (GetDefHeroEntity() != null && GetDefHeroEntity().ID == entityId)
            {
	            GuildBossTopObj.AddBuffIcon(cfgId, endTime, iconData.AddNum);
            }
        }   

		public void AddBuffIcon(int buffId,long endTime,int addBuffNum)
		{
			if(!buffIconObjs.TryGetValue(buffId,out var buffObj))
			{
				buffObj = GameObject.Instantiate(buffIconObj, e_buffLayoutRtf,false);
				buffObj.gameObject.SetActive(true);
				buffObj.SetBaseUI(this);
				buffIconObjs.Add(buffId,buffObj);
			}
			buffObj.SetData(buffId,addBuffNum,endTime);
		}

		public void RemoveBuffIcon(int buffId)
		{
			if(buffIconObjs.TryGetValue(buffId,out var buffObj))
			{
				buffObj.buffInex -= 1;
				if(buffObj.buffInex<=0)
				{
					GameObject.Destroy(buffObj.gameObject);
					buffIconObjs.Remove(buffId);
				}
			}
		}


		private void OnSkillUpGradeStar(int id)
		{
			warningSkill.SetActive(true);
			var list = BattleController.Instance.AllBattleSkills;
			BattleSkillInfo bingoSkillInfo = null;
			for (int i = 0; i < list.Count; i++)
			{
				if (list[i].Id == id)
				{
					bingoSkillInfo = list[i];
					break;
				}
			}
			for (int i = 0; i < warningSkillStarObjs.Count; i++)
			{
				warningSkillStarObjs[i].SetActive(i < bingoSkillInfo.Star);
			}

			SkillEntity skillEntity = DataCenter.SkillData.GetSkillEntity(bingoSkillInfo.Id);
			e_skillName.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText7), skillEntity.SkillName);
			LayoutRebuilder.ForceRebuildLayoutImmediate(e_skillName.transform.parent.GetComponent<RectTransform>());
			RETime.Instance.CreateSchedule(() =>
			{
				warningSkill.SetActive(false);
			}, 3, false);
		}

		private void OnSkillActiveRelation(SkillFactionType skillFactionType, int count)
		{
			warningRelation.SetActive(true);

			e_relationName.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText6), GameUtils.GetSkillFactionName(skillFactionType), count);
			RETime.Instance.CreateSchedule(() =>
			{
				warningRelation.SetActive(false);
			}, 3, false);
		}

		private void OnEntityRemoveObj(int id)
        {
            if (tempBossEntityId == id)
            {
	            tempBossEntityId = -1;
                var battleMode = BattleDataManager.Instance.BattleMode;
                if (battleMode != BattleMode.PVELineMain)
					e_stageProgressGo.SetActive(true);

				if (battleMode == BattleMode.WorldBoss)
				{
                    var monsterGenerateComp = world.GetSingletonComp<MonsterGenerateSingletonComponent>();
                    if (monsterGenerateComp == null || monsterGenerateComp.DefGenerate == null) return;
                    int killLayer = monsterGenerateComp.DefGenerate.ChapterId + monsterGenerateComp.DefGenerate.TotallKillNum;
					var cfgs = BattleCfgManager.WorldBossColl.DataItems;
                    //Debug.LogError($"-->>>  id:{id}   tempBossEntityId:{tempBossEntityId}    killLayer:{killLayer}    monsterGenerateComp.DefGenerate.ChapterId:{monsterGenerateComp.DefGenerate.ChapterId}     monsterGenerateComp.DefGenerate.TotallKillNum:{monsterGenerateComp.DefGenerate.TotallKillNum}");
					if (killLayer >= cfgs.Count) // 最后一个boss就不飘boss来袭了
					{
						return;
					}

					HpLayerGameObject.SetActive(false);
                    tipsTimeSid = RETime.Instance.CreateSchedule(() =>
					{
                        ShowWorldBossTips();
                    }, 1.0f);
                }
            }
        }

		private void OnEntityInitObj(int id)
		{ 
			EntityBase entity = BattleDataManager.Instance.GetEntity(BattleDataManager.Instance.GetWorld(), id);
			if(!BattleUtils.IsLifeBodyEx(entity))
				return;
			CampComponent campComp = entity.CampComponent;
			var battleMode = BattleDataManager.Instance.BattleMode;

            if (battleMode == BattleMode.GuildBoss)
				return;
			if (BattleUtils.IsBoss(entity))
			{
				tempBossEntityId = id;
			}

			if (battleMode == BattleMode.WorldBoss)
			{
                HpLayerGameObject.SetActive(true); // 等待boss创建出来之后显示血条
            }
		}


		private void HandleTick()
		{
			EntityWorld world = BattleDataManager.Instance.GetWorld();
			BattleMode battleMode = BattleDataManager.Instance.BattleMode;
            e_stageProgressGo.SetActive(battleMode == BattleMode.PVELineMain || battleMode == BattleMode.TowerBattle);
            e_releationTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText22);
            if (battleMode == BattleMode.WorldBoss)
			{
                e_stageTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips1);

                if (world.Sim.IsBattleEnd == BattleUtils.GetBoolFalseValue())
					e_worldBosstimeTxt.text =  GameUtils.FormatTime((BattleDataManager.Instance.GetWorldBossFinishTime() * 1000 - world.CurTime) / 1000f, false);
				int extraTime = BattleDataManager.Instance.ExtraTime;
				if (lastBossExtraTime != extraTime)
				{
					lastBossExtraTime = extraTime;
					e_extraTimeTxt.gameObject.SetActive(false);
					e_extraTimeTxt.gameObject.SetActive(true);
					// RETime.Instance.CreateSchedule(() =>
					// {
					// 	e_extraTimeTxt.gameObject.SetActive(false);
					// }, 0.5f);
				}

                var monsterGenerateComp = world.GetSingletonComp<MonsterGenerateSingletonComponent>();
                if (monsterGenerateComp == null || monsterGenerateComp.DefGenerate == null) return;
                int killLayer = monsterGenerateComp.DefGenerate.ChapterId + monsterGenerateComp.DefGenerate.TotallKillNum;
                var cfg = BattleCfgManager.WorldBossColl.GetDataById(killLayer);
                int monsterId = cfg.MonsterId;
                var monsterLanguageCfg = ConfigCenter.MonsterLanguageCfgColl.GetDataById(monsterId);
                e_stageValueTxt.text = monsterLanguageCfg?.Name ?? string.Empty;
                TopInfoNode.SetActive(true);
                return;
			}
			else if (battleMode == BattleMode.GuildBoss)
			{
                var monsterId = DataCenter.GuildData.SelfGuild.BossMonsterId;
                var language = ConfigCenter.MonsterLanguageCfgColl.GetDataById(monsterId);
                e_stageTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild27);
                e_stageValueTxt.text = language?.Name ?? string.Empty;
                GuildBossTopObj.HandleTick(GetDefHeroEntity());
                TopInfoNode.SetActive(true);
                return;
			}

			if (monsterGenerateComp == null)
				monsterGenerateComp = world.GetSingletonComp<MonsterGenerateSingletonComponent>();
			MonsterGenerateData DefGenerate = monsterGenerateComp.DefGenerate;
			if (battleMode == BattleMode.PVELineMain)
			{
				if (DefGenerate != null)
				{
					int cfgId = DefGenerate.ChapterId;
					var cfg = ConfigCenter.MainChapterCfgColl.GetDataById(cfgId);
					string chapterName = ConfigCenter.GetGlobalString(cfg.ChapterName);

					e_stageTitleTxt.text = string.Format("{0} {1}-{2}", chapterName, DefGenerate.ChapterId / 100, DefGenerate.ChapterId % 100);
					// string strLevel = string.Format("{0}/{1}", DefGenerate.Wave + 1, cfg.Team.Count);
					// if (DefGenerate.Wave + 1 > cfg.Team.Count)
					// {
					// 	strLevel = string.Format("{0}/{1}", cfg.Team.Count, cfg.Team.Count);
					// }
					// e_stageValueTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfStage, strLevel);

                    if (world.Sim.IsBattleEnd == BattleUtils.GetBoolFalseValue())
						e_timeTxt.text = GameUtils.FormatTime((DefGenerate.LevelEndTime - world.CurTime) / 1000f, false);

					int remainMonster = DefGenerate.LevelTotalNum - DefGenerate.LevelKillNum;
					if (remainMonster < 0) remainMonster = 0;
					e_stageProgressValueTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips37, remainMonster);
                    TopInfoNode.SetActive(true);
                    //e_stageValueTxt.text = string.Format("{0}/{1}", DefGenerate.LevelId, MaxLvNum);
                    //e_stageProgressValueTxt.text =
                    //	string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText2),
                    //		DefGenerate.LevelKillNum, DefGenerate.LevelTotalNum);
                    //e_stageProgressValueImg.fillAmount = DefGenerate.LevelKillNum * 1.0f / DefGenerate.LevelTotalNum;
                }
				else
				{
					e_timeTxt.text = "";
					e_stageValueTxt.text = "";
					e_stageProgressValueTxt.text = "";
					//e_stageProgressValueImg.fillAmount = 0;
				}
			}
			else if (battleMode == BattleMode.TowerBattle)
			{
				e_stageTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTowerTips1);
                if (DefGenerate != null)
				{
					int layerId = DefGenerate.ChapterId;
					TowerFloorCfg cfg = ConfigCenter.TowerFloorCfgColl.GetDataById(layerId);
					if (cfg == null)
						return;
					//e_stageTitleTxt.text = GameUtils.GetTowerDifficultName(cfg.Chapter); 
					if (world.Sim.IsBattleEnd == BattleUtils.GetBoolFalseValue())
						e_timeTxt.text = GameUtils.FormatTime((DefGenerate.LevelEndTime - world.CurTime) / 1000f, false);
					e_stageValueTxt.text = string.Format("{0}/{1}", cfg.Floor, DataCenter.TowerData.GetFloorCountByDiff(cfg.Chapter));

                    int remainMonster = DefGenerate.LevelTotalNum - DefGenerate.LevelKillNum;
                    if (remainMonster < 0) remainMonster = 0;
                    e_stageProgressValueTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips37, remainMonster);

                    //e_stageProgressValueTxt.text =
                    //	string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText2),
                    //		DefGenerate.LevelKillNum, DefGenerate.LevelTotalNum);
                    //e_stageProgressValueImg.fillAmount = DefGenerate.LevelKillNum * 1.0f / DefGenerate.LevelTotalNum;
                    TopInfoNode.SetActive(true);
                }
				else
				{
					e_stageTitleTxt.text = "";
					e_timeTxt.text = "";
					e_stageValueTxt.text = "";
					e_stageProgressValueTxt.text = "";
					//	string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText2),
					//		0, 0);
					//e_stageProgressValueImg.fillAmount = 0;
				}
			}
		}

        protected override void OnPauseBtn()
		{
			EntityWorld world = BattleDataManager.Instance.GetWorld();
			if (!world.IsStart)
				return;
			if (world.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
				return;
			if (BattleDataManager.Instance.BattleMode == BattleMode.ArenaSingle)
			{
				GameEvent.BattleContainer.TriggerEvent(BattleEventType.StopGame);
				var tipsData = new CommonRewardTipsUI.CommonRewardTipUIData();
				tipsData.Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText24);
				tipsData.TipsType = CommonTipsType.NormalTip;
				tipsData.OkCallBack = () =>
				{
					BattleStatComponent battleStatComponent = BattleDataManager.Instance.GetWorld().HeroEntity.BattleStatComponent;
					BattleController.Instance.CreateOverGameCommand();
					BattleController.Instance.AddStatisticsToBattleVerifyData(BattleDataManager.Instance.GetWorld(), battleStatComponent);
					ArenaController.Instance.SendSettleSingleArena(false);
					CloseUI();			
				};
				tipsData.CancelCallBack = () =>
				{
					GameEvent.BattleContainer.TriggerEvent(BattleEventType.PlayGame);
				};
				CommonPopUIController.Instance.OpenSecondTips(tipsData);
				return;
			}
			else if (BattleDataManager.Instance.BattleMode == BattleMode.WorldBoss)
			{
				GameEvent.BattleContainer.TriggerEvent(BattleEventType.StopGame);
				var tipsData = new CommonRewardTipsUI.CommonRewardTipUIData();
				tipsData.Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText24);
				tipsData.TipsType = CommonTipsType.NormalTip;
				tipsData.OkCallBack = () =>
				{
					BattleController.Instance.CreateOverGameCommand();
					BattleStatComponent battleStatComponent = BattleDataManager.Instance.GetWorld().HeroEntity.BattleStatComponent;
					BattleController.Instance.AddStatisticsToBattleVerifyData(BattleDataManager.Instance.GetWorld(), battleStatComponent);
					WorldBossController.Instance.SendWorldBossSettle(false, world);
					CloseUI();			
				};
				tipsData.CancelCallBack = () =>
				{
					GameEvent.BattleContainer.TriggerEvent(BattleEventType.PlayGame);
				};
				CommonPopUIController.Instance.OpenSecondTips(tipsData);
				return;
			}

			else if (BattleDataManager.Instance.BattleMode == BattleMode.GuildBoss)
			{
				GameEvent.BattleContainer.TriggerEvent(BattleEventType.StopGame);
				var tipsData = new CommonRewardTipsUI.CommonRewardTipUIData();
				tipsData.Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText24);
				tipsData.TipsType = CommonTipsType.NormalTip;
				tipsData.OkCallBack = () =>
				{
					BattleController.Instance.CreateOverGameCommand();
					BattleStatComponent battleStatComponent = BattleDataManager.Instance.GetWorld().HeroEntity.BattleStatComponent;
					BattleController.Instance.AddStatisticsToBattleVerifyData(BattleDataManager.Instance.GetWorld(), battleStatComponent);
					GuildController.Instance.SendGuildBossBattle(world);
					CloseUI();			
				};
				tipsData.CancelCallBack = () =>
				{
					GameEvent.BattleContainer.TriggerEvent(BattleEventType.PlayGame);
				};
				CommonPopUIController.Instance.OpenSecondTips(tipsData);
				return;
			}
			else if (BattleDataManager.Instance.BattleMode == BattleMode.PVELineMain)
			{
				var tipsData = new CommonRewardTipsUI.CommonRewardTipUIData();
				tipsData.Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText24);
				tipsData.TipsType = CommonTipsType.NormalTip;
				tipsData.OkCallBack = () =>
				{
					BattleController.Instance.CreateOverGameCommand();
					BattleStatComponent battleStatComponent = BattleDataManager.Instance.GetWorld().HeroEntity.BattleStatComponent;
					BattleController.Instance.AddStatisticsToBattleVerifyData(BattleDataManager.Instance.GetWorld(), battleStatComponent);
					MonsterGenerateSingletonComponent generate = BattleDataManager.Instance.GetWorld()
							.GetSingletonComp<MonsterGenerateSingletonComponent>();
					AdventureController.Instance.SendSettleMainLevel(generate.DefGenerate.ChapterId, false, false);
					CloseUI();			
				};
				CommonPopUIController.Instance.OpenSecondTips(tipsData);
				return;
			}
			GameEvent.BattleContainer.TriggerEvent(BattleEventType.StopGame);
			BattleUIController.Instance.OpenPauseUI();
		}
		
		protected override void OnSpeedBtn()
		{
			RefreshSpeedGuideTips(true);

            int speed = AdventureController.Instance.MainBossBattleSpeed;
            speed += 1;

            if (speed == 2)
            {
                bool isUnlock =  GameUtils.CheckModuleIsOpen(FunctionType.BattleSpeedx2, true);
                if (!isUnlock) speed = 1;
            }

            if (speed == 3)
            {
                bool isUnlock =  GameUtils.CheckModuleIsOpen(FunctionType.BattleSpeedx3, true);
                if (!isUnlock) speed = 1;
            }

            if (speed > 3) speed = 1;
            DataUtils.SetLocalPrivateIntData(AdventureController.MAIN_BOSS_BATTLE_SPEED_KEY, speed);
            RefreshSpeed();
            GameEvent.AutoSettingContainer.TriggerEvent(AutoSettingEventType.ChangeBattleSpeed);
		}

		private void RefreshSpeed()
        {
            int speed = AdventureController.Instance.MainBossBattleSpeed;
            e_speed2BtnGo.SetActive(speed == 2);
            e_speed3BtnGo.SetActive(speed == 3);
        }

		protected override void OnAutoBtn()
		{
			bool isUnlock =  GameUtils.CheckModuleIsOpen(FunctionType.AutoBattle, true);
			if (!isUnlock)
			{
				return;
			}

            RefreshAutoGuideTips(true);

            bool isAuto = AdventureController.Instance.MainBossAutoUseSkill;
			DataUtils.SetLocalPrivateIntData(AdventureController.MAIN_BOSS_AUTO_USE_SKILL_KEY, isAuto ? 0 : 1);
			isAuto = AdventureController.Instance.MainBossAutoUseSkill;
			autoBattleEffect.SetActive(isAuto);
			EntityBase heroEntity = BattleDataManager.Instance.GetWorld().HeroEntity;
			Simulation sim = BattleDataManager.Instance.GetWorld().Sim;
			MsgCommandBehaviour behaviour = sim.GetBehaviour<MsgCommandBehaviour>();
			InputData data = new InputData(INPUT_TYPE.AUTOBATTLE, heroEntity.ID, sim.GetEntityWorld().FrameCount, behaviour.GetAutoIdx());
			data.IsAuto = isAuto;
			behaviour.AddMsgCommand(data);
		}

        private void RefreshAutoGuideTips(bool save)
        {
            eAutoGuideEffectGo.SetActive(false);
            if (BattleDataManager.Instance.BattleMode != BattleMode.PVELineMain) return;

			int curBattleLevel = DataCenter.AdventureData.BattleLevel;
            bool autoGuided = GuideController.Instance.GetNotForcedHaveGuided(GuideTriggerType.BattleAutoTips, curBattleLevel);
            eAutoGuideEffectGo.SetActive(!autoGuided);

            if (save && !autoGuided)
            {
                GuideController.Instance.SaveNotForcedGuide(GuideTriggerType.BattleAutoTips, curBattleLevel);
                eAutoGuideEffectGo.SetActive(false);
            }
        }

        private void RefreshSpeedGuideTips(bool save)
        {
            eSpeedGuideEffectGo.SetActive(false);
            if (BattleDataManager.Instance.BattleMode != BattleMode.PVELineMain) return;
			// 判断自动战斗是否引导过, 如果自动引导没有引导过，则需要等自动战斗引导结束再执行
			int curBattleLevel = DataCenter.AdventureData.BattleLevel;
            bool speedGuided = GuideController.Instance.GetNotForcedHaveGuided(GuideTriggerType.BattleSpeed, curBattleLevel);
            eSpeedGuideEffectGo.SetActive(!speedGuided);

			if (save && !speedGuided)
			{
                GuideController.Instance.SaveNotForcedGuide(GuideTriggerType.BattleSpeed, curBattleLevel);
                eSpeedGuideEffectGo.SetActive(false);
            }
        }

        // 世界boss显示boss来袭提示
        private void ShowWorldBossTips()
        {
            e_stageProgressGo.SetActive(false);
            bossFeatureTxt.gameObject.SetActive(false);

            //强制停止英雄轨道动画
            var world = BattleDataManager.Instance.GetWorld();
            var heroObj = world.HeroEntity.PrefabComponent?.BattleObj;
            if (heroObj != null)
            {
                BattleHero battleHero = heroObj as BattleHero;
                battleHero.SetAimaBoolean(battleHero.IdleAnim, 0, true);
            }
            // 显示boss来袭
            warningBossTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText9);
            warningBoss.SetActive(true);
            LayoutRebuilder.ForceRebuildLayoutImmediate(warningBoss.GetComponent<RectTransform>());
            tipsTimeSid = RETime.Instance.CreateSchedule(() =>
            {
                warningBoss.SetActive(false);
                bossFeatureTxt.gameObject.SetActive(true);
            }, 2, false);
        }

        private void Update()
		{
			int buffEndId = 0;
			foreach(int buffId in buffIconObjs.Keys)
			{
				BuffIconObj buffIcon = buffIconObjs[buffId];
				buffIcon.SetProgress(world.CurTime);
				if(buffIcon.IsFInish())
				{
					buffEndId = buffId;
					GameObject.Destroy(buffIcon.gameObject);
					break;
				}
			}
			buffIconObjs.Remove(buffEndId);
		}

		public override void OnClose()
		{
			foreach(var buffIcon in buffIconObjs.Values)
				GameObject.Destroy(buffIcon.gameObject);
			buffIconObjs.Clear();

			if (tipsTimeSid > 0)
			{
				RETime.Instance.UnSchedule(tipsTimeSid);
				tipsTimeSid = 0;
            }
			if (battleTimeSid > 0)
			{
				RETime.Instance.UnSchedule(battleTimeSid);
				battleTimeSid = 0;
			}
		}
		private void OnSkillSelect(Vector2 position,SkillGrowCfg skillGrowCfg)
		{
			if (skillSelectEffect==null)
			{
				InstantiateGameObjectAsync(GameConst.UIBattleSelectRelationEffectPath, (RectTransform)transform,
					(go) =>
					{
						skillSelectEffect = go;
						GetComponent<UIResContainer>().uiEffectList.Add(skillSelectEffect.GetComponent<UIEffect>());
						Play();
					});
			}
			else
			{
				Play();
			}

			void Play()
			{
				skillSelectEffect.transform.position = position;
				skillSelectEffect.gameObject.SetActive(true);
				foreach (var battleUIReleationIconObj in RelationObj.iconObjs)
				{
					if (battleUIReleationIconObj.curFactionType == (SkillFactionType)skillGrowCfg.Group)
					{
						skillSelectEffect.transform.DOKill();
						//先设置成1秒
						skillSelectEffect.transform.DOMove(battleUIReleationIconObj.transform.position, effectTime).OnComplete(() =>
						{
							skillSelectEffect.gameObject.SetActive(false);
							
							GameEvent.BattleContainer.TriggerEvent(BattleEventType.SelectSkillEffectEnd);
						});
						break;
					}
				}
			}
		}
	}
}
