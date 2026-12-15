using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using BGame.Battle;
using Slot.Config;
using Slot.Data;
using DG.Tweening;

namespace Slot.Game
{
    public class MainBossBattleUI : MainBossBattleUIBase
    {
        public List<CommonArenaSkillObj> SkillObjs;
        public CommonPartnerHpObj LeftParter1;
        public CommonPartnerHpObj LeftParter2;
        public CommonMainHpObj MainHpObj;
        public UIEffect AutoEffect;
        public MainBossBattleUIBuffsObj BossBuffObj;
        public CommonFloorHpObj BossHp;

        private EntityWorld world;
        private MapList<int, PartnerData> selfPartners;

        private EntityBase bossEntity;

        private int chapterId;
        private int boxNum;

        private BattleMode battleMode;

        public override void Init()
        {
            base.Init();
            for (int i = 0; i < SkillObjs.Count; i++)
            {
                var obj = SkillObjs[i];
                obj.SetBaseUI(this);
                obj.Init();
            }
            //BossBuffObj.SetBaseUI(this);
            //BossBuffObj.Init();

#if UNITY_WEBGL || WECHAT_MINI
            float offset = GameUtils.GetWechatCapsualOffsetHeight(130);
            e_safeGo.transform.localPosition = new Vector3(e_safeGo.transform.localPosition.x, e_safeGo.transform.localPosition.y - offset, e_safeGo.transform.localPosition.z);
#endif
        }

        public override void Refresh()
        {
            chapterId = DataCenter.AdventureData.BattleChapter;
            // e_skillsTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain5);
            // e_autoBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter12);

            MainHpObj.Refresh(false);
            BossHp.gameObject.SetActive(false);
            boxNum = 0;
            e_invasionBoxFloorTxt.text = "x0";
            RefreshSpeed();
            RefreshAutoUseSkill();
        }

        public void RefreshUI()
        {
            world = BattleDataManager.Instance.GetWorld();
            battleMode = BattleDataManager.Instance.BattleMode;

            RefreshBattleTime();
            RefreshTipsSkillName();
            RefreshBossName();
            InitBossHpData();
            BossHp.gameObject.SetActive(true);
        }

        private void InitBossHpData()
        {
            int totalLayer = 5;
            BossHp.InitData(battleMode, totalLayer);
        }

        private void Update()
        {
            if (world == null)
            {
                world = BattleDataManager.Instance.GetWorld();
                return;
            }

            bossEntity = BattleDataManager.Instance.GetWorld().DefHeroEntity;
            if (bossEntity != null && bossEntity.CampComponent != null)
            {
                RefreshSkills();
                RefreshInvasionNode();
                int cfgId = bossEntity.CampComponent.CfgId;
                var monsterLangCfg = ConfigCenter.MonsterLanguageCfgColl.GetDataById(cfgId);
                if (monsterLangCfg != null)
                    e_bossNameTxt.text = monsterLangCfg.Name;

                BossHp.UpdateHp(bossEntity);
                BossBuffObj.Refresh(bossEntity, world);
            }

            MainHpObj.UpdateInfo(world);
            UpdatePartnersHp();
            // 刷新战斗时间
            RefreshBattleTime();
        }

        private void UpdatePartnersHp()
        {
            if (selfPartners == null)
            {
                var partnerSingle = world.GetSingletonComp<PartnerSingletonComponent>();
                selfPartners = partnerSingle.AtkPartners;
            }

            int partnerCount = selfPartners.Count;
            LeftParter1.gameObject.SetActive(partnerCount > 0);
            LeftParter2.gameObject.SetActive(partnerCount > 1);
            if (partnerCount > 0)
            {
                int id = selfPartners.Keys[0];
                selfPartners.TryGetValue(id, out var partnerData1);
                LeftParter1.Refresh(world, partnerData1);
                if (partnerCount > 1)
                {
                    id = selfPartners.Keys[1];
                    selfPartners.TryGetValue(id, out var partnerData2);
                    LeftParter2.Refresh(world, partnerData2);
                }
            }
        }

        private void RefreshAutoUseSkill()
        {
            e_autoLockGo.SetActive(false);
            bool isAutoUseSkill = AdventureController.Instance.MainBossAutoUseSkill;
            AutoEffect.gameObject.SetActive(isAutoUseSkill);

            if (AutoEffect.gameObject.activeSelf)
                AutoEffect.Play();
        }

        private void RefreshSpeed()
        {
            int speed = AdventureController.Instance.MainBossBattleSpeed;
            e_speed1BtnGo.SetActive(speed == 1);
            e_speed2BtnGo.SetActive(speed == 2);
            e_speed3BtnGo.SetActive(speed == 3);
        }

        private void RefreshInvasionNode()
        {
          
            {
                e_invasionGo.SetActive(false);
            }
        }

        private void RefreshBattleTime()
        {
           
        }

        private void RefreshSkills()
        {
            EntityWorld world = BattleDataManager.Instance.GetWorld();
            if (world == null)
                return;
            EntityBase entity = world.HeroEntity;
            if (entity == null || !BattleUtils.IsLifeBody(entity))
                return;
            SkillComponent skillComponent = entity.SkillComponent;
            var SkillList = skillComponent.MainSkills;
            int skillGroupCount = SkillList.Count;
            var keys = SkillList.Keys;
            for (int i = 0; i < SkillObjs.Count; i++)
            {
                var obj = SkillObjs[i];
                obj.gameObject.SetActive(i < skillGroupCount);
                if (i < skillGroupCount)
                {
                    obj.Refresh(SkillList[keys[i]]);
                }
            }
        }

        private void RefreshBossName()
        {
            MonsterLanguageCfg monsterLanCfg = null;
           
            {
                var chapterCfg = ConfigCenter.ChapterCfgColl.GetDataById(chapterId);
                var teams = chapterCfg.Team;
                var chapterIds = teams[teams.Count - 1];
                int chapterCfgId = chapterIds[0];
                var chapterMonsterCfg = ConfigCenter.ChapterMonsterCfgColl.GetDataById(chapterCfgId);
                int monsterId = chapterMonsterCfg.MonsterId[0];
                monsterLanCfg = ConfigCenter.MonsterLanguageCfgColl.GetDataById(monsterId);
            }

            if (monsterLanCfg != null)
            {
                {
                    e_bossNameTxt.text = monsterLanCfg.Name;
                }
            }
            else
            {
                e_bossNameTxt.text = null;
            }

        }

        private void RefreshTipsSkillName()
        {
            var battleMode = BattleDataManager.Instance.BattleMode;
            var chapterCfg = ConfigCenter.ChapterCfgColl.GetDataById(chapterId);
            var teams = chapterCfg.Team;
            var chapterIds = teams[teams.Count - 1];
            int chapterCfgId = chapterIds[0];
            var chapterMonsterCfg = ConfigCenter.ChapterMonsterCfgColl.GetDataById(chapterCfgId);
            int monsterId = chapterMonsterCfg.MonsterId[0];
            var monsterCfg = ConfigCenter.MonsterCfgColl.GetDataById(monsterId);

            int skillId = monsterCfg.SkillGroup[0];
            int skillLevel = monsterCfg.SpriteSkillLv[0];
            var skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(skillId, skillLevel);
            var language = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id);
            e_tipsBtnTxt.text = language?.SkillName ?? string.Empty;
        }

        protected override void OnTipsBtn()
        {
            int monsterId = 0;
           
            var monsterCfg = ConfigCenter.MonsterCfgColl.GetDataById(monsterId);
            if (monsterCfg == null) return;

            int skillId = monsterCfg.SkillGroup[0];
            int skillLevel = monsterCfg.SpriteSkillLv[0];
            var skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(skillId, skillLevel);
            var language = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id);

            if (language == null) return;

            var pos = e_tipsBtn.transform.position;
            var tipPos = new Vector3(pos.x, pos.y - 1, pos.z);

            var tipsData = new CommonIconTipsUI.IconTipsData()
            {
                Num = 0,
                Name = language.SkillName,
                Desc = language.SkillDescription,
                Pos = tipPos
            };
            CommonPopUIController.Instance.OpenIconTips(tipsData);
        }


        protected override void OnBackBtn()
        {
            // 判断是否在战斗中
            EntityWorld entityWorld = BattleDataManager.Instance.GetWorld();
            if (entityWorld == null || entityWorld.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
            {
                CloseUI();
                return;
            }
            {
                GameEvent.BattleContainer.TriggerEvent(BattleEventType.StopGame);
                {
                    var tipsData = new CommonTipsPopUI.TipsData()
                    {
                        Title = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips),
                        Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter6),
                        OkCall = () =>
                        {
                            BattleController.Instance.GotoMainBattle(FunctionType.None);
                        },
                        CancelCall = () =>
                        {
                            GameEvent.BattleContainer.TriggerEvent(BattleEventType.PlayGame);
                        },
                    };
                    CommonPopUIController.Instance.OpenTips(tipsData);
                }

                return;
            }
            CloseUI();
        }

        protected override void OnAutoBtn()
        {
            bool isAuto = AdventureController.Instance.MainBossAutoUseSkill;
            DataUtils.SetLocalPrivateIntData(AdventureController.MAIN_BOSS_AUTO_USE_SKILL_KEY, isAuto ? 0 : 1);
            RefreshAutoUseSkill();
            // BattleController.Instance.BattleLogic.SetAutoUseSkill(AdventureController.Instance.MainBossAutoUseSkill);
        }

        protected override void OnSpeedBtn()
        {
            int speed = AdventureController.Instance.MainBossBattleSpeed;
            speed += 1;

            if (speed == 2)
            {
                bool isUnlock = GameUtils.CheckModuleIsOpen(FunctionType.BattleSpeedx2, true);
                if (!isUnlock) speed = 1;
            }

            if (speed == 3)
            {
                bool isUnlock = GameUtils.CheckModuleIsOpen(FunctionType.BattleSpeedx3, true);
                if (!isUnlock) speed = 1;
            }

            if (speed > 3) speed = 1;
            DataUtils.SetLocalPrivateIntData(AdventureController.MAIN_BOSS_BATTLE_SPEED_KEY, speed);
            RefreshSpeed();
            GameEvent.AutoSettingContainer.TriggerEvent(AutoSettingEventType.ChangeBattleSpeed);
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleOnTimeTick); 
            GameEvent.BattleContainer.AddListener<int>(BattleEventType.PickUpItem, OnPickUpBox);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleOnTimeTick);
            GameEvent.BattleContainer.RemoveListener<int>(BattleEventType.PickUpItem, OnPickUpBox);
        }

        private void HandleOnTimeTick()
        {
 
        } 

        public void OnPickUpBox(int rewardId)
        {
            boxNum++;
            e_invasionBoxFloorTxt.text = string.Format("x{0}", boxNum);
        }
    }
}
