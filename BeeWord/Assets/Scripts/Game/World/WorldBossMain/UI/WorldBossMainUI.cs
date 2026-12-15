using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;
using SP.Base;

namespace Slot.Game
{
	public class WorldBossMainUI : WorldBossMainUIBase
	{
        public override bool FullScreen => false;

        public UIPreRewardsObj RewardsObj;
        private WorldBossDataHub dataHub => DataCenter.WorldBossData;

        private bool isSweep;

        public override void Init()
        {
            base.Init();
            RewardsObj.baseUI = this;
            RewardsObj.Init();
        }

        public override void Refresh()
        {
            isSweep = false;
            RefreshLanguage();
            RefreshPanel();

            // 需要刷新一下最新数据
            WorldBossController.Instance.SendWorldBossSync();
        }

        private void RefreshLanguage()
        {
            e_todayWordTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips3);
            e_damageTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips5);
            e_rankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaRewardText1);
            e_rankListBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips6);
            e_preRewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaReward);
            e_challengeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfChallenge);
            e_sweepBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips7);
        }

        private void RefreshPanel()
        {
            RefreshPreRewards();
            RefreshTime();
            RefreshBtns();
            RefreshBossInfo();

            WorldBossController.Instance.SendWorldBossRank();
        }

        private void RefreshBossInfo()
        {
            var languageCfg = ConfigCenter.SkillLanguageCfgColl.GetDataById(dataHub.AffixId);
            e_todayWordTxt.text = languageCfg?.SkillDescription ?? string.Empty;

            var cfg = dataHub.GetCurWorldBossCfg();
            int monsterId = cfg.MonsterId;
            var monsterLanguageCfg = ConfigCenter.MonsterLanguageCfgColl.GetDataById(monsterId);
            e_bossNameTxt.text = monsterLanguageCfg?.Name ?? string.Empty;
            RefreshBossSpine(monsterId);
        }

        private void RefreshRankInfo()
        {
            int rank = dataHub.SelfRank.Index;
            e_rankNumTxt.text = rank > 0 ? rank.ToString() : ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips21);
            e_damageNumTxt.text = GameUtils.Num2Str(dataHub.MaxDmg);
        }

        private void RefreshPreRewards()
        {
            var cfg = dataHub.GetCurWorldBossCfg();
            var rewards = cfg.RewardShow;
            RewardsObj.RefreshRewards(rewards, false, true);
        }

        private void RefreshBtns()
        {
            int remainTimes = dataHub.GetAllRemainChallengeTime(); // 今日总的剩余次数，包含广告获得的次数
            int remainFreeTimes = dataHub.GetRemainFreeChallengeTime(); // 今日剩余免费可挑战次数
            e_challengeRemainTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips10, remainTimes);
            bool canSweep = dataHub.TotalChallengeCount > 0 && dataHub.CurMaxKillLayer > 1;
            e_sweepBtn.gameObject.SetActive(canSweep);

            bool showGrey = remainTimes == 0;
            GameUtils.SetGrey(e_challengeBtn.transform, showGrey);
            GameUtils.SetGreyText(e_challengeBtnTxt, showGrey);
            GameUtils.SetGrey(e_sweepBtn.transform, showGrey);
            GameUtils.SetGreyText(e_sweepBtnTxt, showGrey);

            RefreshAdBtn();

            LayoutRebuilder.ForceRebuildLayoutImmediate(e_btnsLayoutRtf);
        }

        private void RefreshAdBtn()
        {
            int totalAdTime = dataHub.ConstWorldbossChallengeAdTimes;
            int remainAdTimes = dataHub.GetRemainLookAdTimes();
            e_adBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips11, remainAdTimes, totalAdTime);
        }

        private void RefreshBossSpine(int monsterId)
        {
            var monsterCfg = ConfigCenter.MonsterCfgColl.GetDataById(monsterId);
            if (monsterCfg == null)
            {
                RELog.LogError($"monster配置表为空  monsterId = {monsterId}");
                return;
            }
            string model = monsterCfg.Model;
            var cacheSpine = e_bossSpineRtf.Find(model);
            if (cacheSpine != null)
            {
                cacheSpine.gameObject.SetActive(true);
                return;
            }

            GameUtils.RemoveAllChildren(e_bossSpineRtf);
            LoadAssetAsync<GameObject>(string.Format(GameConst.MonsterUISpinesPath, model), (obj) =>
            {
                if (obj == null) return;

                obj = Instantiate(obj, e_bossSpineRtf, false);
                obj.transform.localScale = Vector3.one;
                obj.transform.localPosition = Vector3.zero;
                obj.name = model;
            });
        }

        private void RefreshTime()
        {
            string time = GameUtils.FormatTime(DataCenter.DayTimeData.crossDayRefreshCd);
            e_timeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips2, time);
        }

        protected override void OnChallengeBtn()
        {
            int remainTotalTimes = dataHub.GetAllRemainChallengeTime();
            if (remainTotalTimes == 0)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText42));
                return;
            }

            // 打开布阵界面
            var atkForm = WorldBossController.Instance.GetWorldBossAtkForm(DataCenter.RoleData.CurHeroId);
            FormationUIData uiData = new FormationUIData(FormationUIType.WorldBoss, ArenaFormModeType.ATK_Mode);
            uiData.SelfFormInfo = atkForm;
            ArenaController.Instance.OpenArenaFormationUI(uiData);
        }

        protected override void OnSweepBtn()
        {
            int remainTotalTimes = dataHub.GetAllRemainChallengeTime();
            if (remainTotalTimes == 0)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText42));
                return;
            }

            if (isSweep) return;
            isSweep = true;
            int remainFreeTimes = dataHub.GetRemainFreeChallengeTime();
            WorldBossController.Instance.SendWorldBossSweep(remainFreeTimes > 0 ? 1 : 2);
        }

        protected override void OnAdBtn()
        {
            int remainAdTimes = dataHub.GetRemainLookAdTimes();
            if (remainAdTimes == 0)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText42));
                return;
            }

            // 判断是否有免广告特权
            if (DataCenter.MonthCardData.AdNormalCardIsBuy || DataCenter.MonthCardData.AdCardIsBuy)
            {
                WorldBossController.Instance.SendWorldBossLookAdv();
                return;
            }

            AdsController.Instance.ShowRewardAds("world_boss_challenge_ads_count", () =>
            {
                WorldBossController.Instance.SendWorldBossLookAdv();
            });
        }

        protected override void OnRankListBtn()
        {
            // 打开排行榜
            WorldBossController.Instance.OpenWorldBossRankUI();
        }

        protected override void OnHelpBtn()
        {
            InformController.Instance.OpenInformUI(HelpInfoType.WorldBoss);
        }

        protected override void OnBackBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWorldBossSync, HandleRspWorldBossSync);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWorldBossChallenge, HandleRspWorldBossChallenge);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWorldBossSettle, HandleRspWorldBossSettle);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWorldBossSweep, HandleRspWorldBossSweep);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWorldBossRank, HandleRspWorldBossRank);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWorldBossLookAdv, HandleRspWorldBossLookAdv);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWorldBossSync, HandleRspWorldBossSync);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWorldBossChallenge, HandleRspWorldBossChallenge);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWorldBossSettle, HandleRspWorldBossSettle);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWorldBossSweep, HandleRspWorldBossSweep);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWorldBossRank, HandleRspWorldBossRank);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWorldBossLookAdv, HandleRspWorldBossLookAdv);
        }

        private void HandleTimeTick()
        {
            RefreshTime();
        }

        private void HandleCrossDay()
        {
            RefreshPanel();
        }

        private void HandleRspWorldBossSync(IMessage message)
        {
            RspWorldBossSync data = message as RspWorldBossSync;
            if (data.Status != 0) return;
            RefreshPanel();
        }

        private void HandleRspWorldBossChallenge(IMessage message)
        {
            RspWorldBossChallenge data = message as RspWorldBossChallenge;
            if (data.Status != 0) return;
        }

        private void HandleRspWorldBossSettle(IMessage message)
        {
            RspWorldBossSettle data = message as RspWorldBossSettle;
            if (data.Status != 0) return;
        }

        private void HandleRspWorldBossSweep(IMessage message)
        {
            isSweep = false;
            RspWorldBossSweep data = message as RspWorldBossSweep;
            if (data.Status != 0) return;
            RefreshPanel();
        }

        // 世界boss排行榜
        private void HandleRspWorldBossRank(IMessage message)
        {
            RspWorldBossRank data = message as RspWorldBossRank;
            if (data.Status != 0) return;
            RefreshRankInfo();
        }

        private void HandleRspWorldBossLookAdv(IMessage message)
        {
            RspWorldBossLookAdv data = message as RspWorldBossLookAdv;
            if (data.Status != 0) return;
            RefreshBtns();
        }
    }
}
