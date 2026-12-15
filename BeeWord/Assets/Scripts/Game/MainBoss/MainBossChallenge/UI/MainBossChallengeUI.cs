using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System;
using SP.Base;
using Google.Protobuf;
using Qd.Proto;
using System.Collections.Generic;
using BGame.Battle;
using Slot.Data;
using System.Linq;

namespace Slot.Game
{
	public class MainBossChallengeUI : MainBossChallengeUIBase
	{
        public override bool FullScreen => false;
        public UIPreRewardsObj Rewards;
        public UIPreRewardsObj ProbRewards;
        private int chapterId;
        private ChapterCfg chapterCfg;
        private MonsterCfg monsterCfg;
        private bool lockFlag = false;

        public override void Init()
        {
            base.Init();
            ProbRewards.Init();
            ProbRewards.baseUI = this;
            Rewards.Init();
            Rewards.baseUI = this;
        }

        public override void Refresh()
        {
            RefreshTexts();
            // e_dropTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon18);
            // e_maxBattleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon19);
            chapterId = (int)uiParams[0];
            chapterCfg = ConfigCenter.ChapterCfgColl.GetDataById(chapterId);
            e_bossGo.SetActive(false);
            RefreshTitle();
            SetMonster(); 
            Rewards.RefreshRewards(chapterCfg.BossReward);
            RefreshBg();
            RefreshPower();
            bool isBattleGrey = false;
            GameUtils.SetGrey(e_challengeBtn.GetComponent<Image>(),isBattleGrey);
            GameUtils.SetGreyText(e_challengeBtnTxt, isBattleGrey);
            bool isMaxChapterPassed = false;
            e_challengeBtn.gameObject.SetActive(!isMaxChapterPassed);
            RefresDrop();
        }

        private void RefresDrop()
        {
            // List<RewardData> rewardDatas = GameUtils.GetRewards(chapterCfg.MonsterRewardLimit, chapterCfg.RewardUnlock, DataCenter.ChapterData.DailyItems);
            // ProbRewards.RefreshRewards(rewardDatas,center:true);
        }

        private void RefreshTexts()
        {
            // e_rewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfStageReward1);
            // e_challengeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDungeon2);
            e_rankBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter2);
        }

        private void RefreshTitle()
        {
            e_titleTxt.text = $"{ConfigCenter.GetGlobalString(chapterCfg.NameChapter)} {GameUtils.GetChapter(chapterId)}";
        }

        private void RefreshPower()
        {
            // 刷新战力
            if (monsterCfg == null) return;
            var template = ConfigCenter.TemplateCfgColl.GetDataById(monsterCfg.AttrbTemp);
            if (template == null) return;

            Dictionary<int, long> attrs = new Dictionary<int, long>();
            var AttrConfigs = ConfigCenter.AttributesCfgColl.DataItems;
            int count = AttrConfigs.Count;
            for (int i = 0; i < count; i++)
            {
                AttributesCfg cfg = AttrConfigs[i];
                string attrFieldName = FirstLetterToUpper(cfg.Attrib);
                int attrId = cfg.Id;
                long value = GetConfigAttrValue(template, attrFieldName);
                attrs.Add(attrId, value);
            }

            long power = BattleCalcUtils.GetExtraAttrs(attrs);
            e_bossPowerTxt.text = GameUtils.Num2Str(power);
        }

        private string FirstLetterToUpper(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return string.Empty;
            }

            if (str.Length > 1)
            {
                return char.ToUpper(str[0]) + str.Substring(1);
            }

            return str.ToUpper();
        }

        public long GetConfigAttrValue<T>(T config, string propertyName)
        {
            var type = config.GetType();

            var property = type.GetProperty(propertyName);
            if (ReferenceEquals(null, property))
            {
                return 0;
            }

            var fieldValue = property.GetValue(config, null);
            if (ReferenceEquals(null, fieldValue))
            {
                return 0;
            }

            return long.Parse(fieldValue.ToString());
        }

        private void RefreshBg()
        {
            if (chapterCfg == null) return;

            string imgPath = string.Format(GameConst.LevelBattleBgSpriteName, chapterCfg.Monsterbg);
            LoadAssetAsync<Sprite>(imgPath, (sprite =>
            {
                e_bgImg.sprite = sprite;
            }));
        }

        private void SetMonster()
        {
            var teams = chapterCfg.Team;
            var chapterIds = teams[teams.Count - 1];
            int chapterCfgId = chapterIds[0];
            var chapterMonsterCfg = ConfigCenter.ChapterMonsterCfgColl.GetDataById(chapterCfgId);
            int monsterId = chapterMonsterCfg.MonsterId[0];
            var lanCfg = ConfigCenter.MonsterLanguageCfgColl.GetDataById(monsterId);
            monsterCfg = ConfigCenter.MonsterCfgColl.GetDataById(monsterId);
            //e_monsterLvTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13), monsterCfg.MonsterLv)
            //                      + " " + lanCfg.Name;
            e_bossNameTxt.text = lanCfg.Name;
            SetMonsterSpine(monsterCfg.Model);

            RefreshSkillInfo();
        }

        private void SetMonsterSpine(string model)
        {
            LoadAssetAsync<GameObject>(string.Format(GameConst.MonsterUISpinesPath, model), (obj) =>
            {
                GameUtils.ClearAllChild(e_bossGo.transform);
                obj = Instantiate(obj, e_bossGo.transform, false);
                obj.name = model;
                e_bossGo.SetActive(true);
            });
        }

        private void RefreshSkillInfo()
        {
            int skillId = monsterCfg.SkillGroup[0];
            int skillLevel = monsterCfg.SpriteSkillLv[0];
            var skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(skillId, skillLevel);
            var language = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id);
            if (language == null)
            {
                RELog.LogError($"技能多语言配置为空  技能配置表Id = {skillCfg.Id}");
                return;
            }
            e_bossSkillNameTxt.text = language.SkillName;
            e_skillDescTxt.text = language.SkillDescription;
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnChallengeBtn()
        {
            // 挑战
            if (lockFlag)
				return;
			lockFlag = true;
            RETime.Instance.CreateSchedule(() =>
            {
                lockFlag = false;
            }, 1);
            MainBossController.Instance.StartMainBossChallenge(chapterId);
        }

        protected override void OnRankBtn()
        {
            MainBossController.Instance.SendReqMainLevelRank();
        }

        public override void InitEventListener()
        {
            //GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMainLevelRank, HandleRspMainLevelRank);
            DataEvent.MainContainer.AddListener<int>(MainDataType.ChapterChange, HandleChapterChange);
            // GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspKillRewardMainLevel,HandleRspKillRewardMainLevel);
        }

        public override void RemoveEventListener()
        {
            //GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMainLevelRank, HandleRspMainLevelRank);
            DataEvent.MainContainer.RemoveListener<int>(MainDataType.ChapterChange, HandleChapterChange);
            // GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspKillRewardMainLevel,HandleRspKillRewardMainLevel);
        }
        // private void HandleRspKillRewardMainLevel(IMessage message)
        // {
        //     var data = message as RspKillRewardMainLevel;
        //     if (data.Status != 0) return;
        //     RefresDrop();
        // }

        private void HandleChapterChange(int chapterId)
        {
            Refresh();
        }

        private void HandleRspMainLevelRank(IMessage message)
        {
            //var data = message as RspMainLevelRank;
            //if (data.Status != 0) return;
            //MainBossController.Instance.OpenRankUI(data);
        }
    }
}
