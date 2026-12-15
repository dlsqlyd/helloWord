using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Google.Protobuf;
using Qd.Proto;
using Slot.Data;
using Slot.Config;
using SP.Base;

namespace Slot.Game
{
	public class DungeonSelectUIInvasionObj : DungeonSelectUIInvasionObjBase
	{
        public UIPreRewardsObj RewardsObj;
        private InvasionDataHub dataHub => DataCenter.InvasionData;
        private GameObject boosSpineGo;
        private MonsterCfg monsterCfg;
        private bool openRankUI;

        public override void Init()
        {
            base.Init();
            RewardsObj.baseUI = baseUI;
            RewardsObj.Init();
        }

        public override void Refresh()
        {
            RefreshTexts();
            RefreshTime();
            RefreshMonsterSpine();
            RefreshSelfRankInfo();
            RefreshHighDmg();
            RefreshRewards();
            RefreshChallengeTime();
            RefreshAdRemainTime();
            RefreshBtns();
            openRankUI = false;
            InvasionController.Instance.SendInvasionRank();
            if (PayController.Instance.IsIOSExamine)
			{
				e_adBtn.gameObject.SetActive(false);
			}
        }

        private void RefreshTexts()
        {
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText1);
            // // e_rankTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaText11);
            // e_rankBtnNameTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter2);
            // e_powerTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText9);
            // e_rewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommonReward);
            // e_challengeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText3);
            // e_sweepBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText4);
            // e_skillBtnNameTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText17);
        }

        private void OnEnable()
        {
            dataHub.SetSeen(true);
        }

        protected override void OnHelpBtn()
        {
           
        }

        private void RefreshMonsterSpine()
        {
            if (boosSpineGo != null)
            {
                baseUI.ReleaseGameObject(boosSpineGo);
                boosSpineGo = null;
            }

            var invasionMonsterCfg = ConfigCenter.BossInvasionMonsterCfgColl.GetDataById(dataHub.BossId);
            int monsterId = invasionMonsterCfg.MonsterId;
            monsterCfg = ConfigCenter.MonsterCfgColl.GetDataById(monsterId);
            if (monsterCfg == null)
            {
                RELog.LogError($"怪物配置表为空，monsterId = {monsterId}");
                return;
            }

            var language = ConfigCenter.MonsterLanguageCfgColl.GetDataById(monsterId);
            if (language != null)
            {
                // e_bossNameTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText2, language.Name);
            }
            else
            {
                e_bossNameTxt.text = null;
            }

            baseUI.InstantiateGameObjectAsync(string.Format(GameConst.MonsterUISpinesPath, monsterCfg.Model), (RectTransform)e_monsterGo.transform, (go) =>
            {
                if (boosSpineGo != null)
                {
                    baseUI.ReleaseGameObject(boosSpineGo);
                    boosSpineGo = null;
                }

                boosSpineGo = go;
                boosSpineGo.name = monsterCfg.Model;
            });
        }

        private void RefreshTime()
        {
            string time = $"<color={GameConst.Green2Golor}>{GameUtils.FormatTime(DataCenter.DayTimeData.crossDayRefreshCd)}</color>";
            // string strTime = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText12, time);
            // e_timeTxt.text = strTime;
        }

        private void RefreshSelfRankInfo()
        {
            int rank = dataHub.RankSelfInfo.Index;
            if (rank == 0)
            {
                e_rankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter4);
            }
            else
            {
                e_rankTxt.text = rank.ToString();
            }
        }

        private void RefreshHighDmg()
        { 
            e_powerTxt.text = GameUtils.Num2Str(dataHub.HighDmg);
        }

        private void RefreshRewards()
        {
            RewardsObj.RefreshRewards(dataHub.BossInvasionCfg.ShowReward);
        }

        private void RefreshChallengeTime()
        {
            int remainTime = dataHub.GetRemainChallengeTimes();
            int curRemainTime = remainTime;
            int totalTime = dataHub.DailyChallengeTimes;
            // e_challengeTimeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText5, curRemainTime, totalTime);
        }

        private void RefreshAdRemainTime()
        {
            int remainTime = dataHub.GetRemainAdCanChallengeTimes();
            int totalTime = dataHub.DailySeeAdTimes;
            // e_adBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText6, remainTime, totalTime);
        }

        private void RefreshBtns()
        { 
            int remainChallengeTimes = dataHub.GetRemainChallengeTimes();
            bool grey = remainChallengeTimes == 0;
            bool haveChallenged = dataHub.HighDmg > 0;
            GameUtils.SetGrey(e_challengeBtn.transform, grey);
            GameUtils.SetGrey(e_sweepBtn.transform, grey || !haveChallenged);
            GameUtils.SetGreyText(e_challengeBtnTxt, grey);
            GameUtils.SetGreyText(e_sweepBtnTxt, grey || !haveChallenged);
        }

        protected override void OnRankBtn()
        {
            if (dataHub.CanRewardRankReward)
            {
                InvasionController.Instance.SendDrawRankInvasion();
                return;
            }
            openRankUI = true;
            InvasionController.Instance.SendInvasionRank();
        }

        protected override void OnSkillBtn()
        {
            var skillGroup = monsterCfg.SkillGroup;
            if (skillGroup.Count == 0) return;

            int skillId = skillGroup[0];
            int skillLevel = monsterCfg.SpriteSkillLv[0];
            var skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(skillId, skillLevel);
            var language = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id);

            var pos = e_skillBtn.transform.position;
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


        protected override void OnSweepBtn()
        {
            bool haveChallenged = dataHub.HighDmg > 0;
            if (!haveChallenged)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText16));
                return; // 当天还没挑战过
            }

            int remainChallengeTimes = dataHub.GetRemainChallengeTimes();
            int adRemainTime = dataHub.GetRemainAdCanChallengeTimes();
            if (remainChallengeTimes == 0)
            {
                // if (adRemainTime > 0)
                // {
                //     GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText14)); // 还有广告次数
                // }
                // else
                // {
                //     GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText15)); // 没有广告次数
                // }
                return;
            }

            long highDmg = dataHub.HighDmg;
            var cfgs = ConfigCenter.BossInvasionDmgRewardCfgColl.DataItems;
            int totalBox = 0;
            for (int i = 0; i < cfgs.Count; i++)
            { 
                var cfg = cfgs[i];
                int boxNum = cfg.ChestNum;
                long maxNum = cfg.Num[1];
                if (highDmg >= maxNum) totalBox += boxNum;
            }

            // 直接扫荡
            var tipsData = new CommonRewardTipsUI.CommonRewardTipUIData();
            // tipsData.Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText7, GameUtils.Num2Str(dataHub.HighDmg));
            tipsData.RewardItemId = 1;
            tipsData.RewardNum = totalBox;
            tipsData.TipsType = CommonTipsType.InvasionSweepTips;
            CommonPopUIController.Instance.OpenSecondTips(tipsData);
            tipsData.OkCallBack = () =>
            {
                InvasionController.Instance.SendInvasionBattle(true, dataHub.HighDmg);
            };
        }

        protected override void OnChallengeBtn()
        {
            int remainChallengeTimes = dataHub.GetRemainChallengeTimes();
            int adRemainTime = dataHub.GetRemainAdCanChallengeTimes();
            if (remainChallengeTimes == 0)
            {
                if (adRemainTime > 0)
                {
                    // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText14)); // 还有广告次数
                }
                else
                {
                    // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText15)); // 没有广告次数
                }
                return;
            }
            InvasionController.Instance.StartInvasionChallenge();
        }


        protected override void OnAdBtn()
        {
            int remainTime = dataHub.GetRemainAdCanChallengeTimes();
            if (remainTime == 0) return; // 观看次数不足
            var tipsData = new CommonRewardTipsUI.CommonRewardTipUIData();
            tipsData.Content = "";//ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText8, remainTime);
            tipsData.TipsType = CommonTipsType.NormalTip;
            CommonPopUIController.Instance.OpenSecondTips(tipsData);
            tipsData.OkCallBack = () =>
            {
                // 判断是否有免广告特权
                if (DataCenter.MonthCardData.AdCardIsBuy)
                {
                    InvasionController.Instance.SendLookAdvInvasion();
                }
                else
                {
                    AdsController.Instance.ShowRewardAds("ads_invasion_challenge_time", () =>
                    {
                        InvasionController.Instance.SendLookAdvInvasion();
                    });
                }
            };
        }


        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspActInvasionBattle, HandleRspActInvasionBattle);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspActInvasionRank, HandleRspActInvasionRank);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLookAdvInvasion, HandleRspLookAdvInvasion);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawRankInvasion, HandleRspDrawRankInvasion);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspActInvasionBattle, HandleRspActInvasionBattle);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspActInvasionRank, HandleRspActInvasionRank);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLookAdvInvasion, HandleRspLookAdvInvasion);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawRankInvasion, HandleRspDrawRankInvasion);
        }

        private void HandleTimeTick()
        {
            RefreshTime();
        }

        private void HandleCrossDay()
        {
            if (!gameObject.activeSelf) return;

            // 二次弹窗
            var tipsData = new CommonTipsPopUI.TipsData()
            {
                ShowBtnState = 2,
                Title = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips),
                Content = "",//ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText18),
                OkCall = () =>
                {
                    InvasionController.Instance.CloseAllUI();
                    baseUI.CloseUI();
                },
                CancelCall = ()=>
                {
                    InvasionController.Instance.CloseAllUI();
                    baseUI.CloseUI();
                },
            };
            CommonPopUIController.Instance.OpenTips(tipsData);
        }


        private void HandleRspActInvasionBattle(IMessage message)
        {
            var data = message as RspActInvasionBattle;
            if (data.Status != 0) return;
            Refresh();
            InvasionController.Instance.SendInvasionRank();
        }

        private void HandleRspActInvasionRank(IMessage message)
        {
            var data = message as RspActInvasionRank;
            if (data.Status != 0) return;
            RefreshSelfRankInfo();
            RefreshHighDmg();

            if (openRankUI)
            {
                openRankUI = false;
                InvasionController.Instance.OpenInvasionRankUI(0, data);
            }
        }

        private void HandleRspLookAdvInvasion(IMessage message)
        {
            var data = message as RspLookAdvInvasion;
            if (data.Status != 0) return;
            RefreshAdRemainTime();
            RefreshChallengeTime();
            RefreshBtns();
        }


        private void HandleRspDrawRankInvasion(IMessage message)
        {
            var data = message as RspDrawRankInvasion;
            if (data.Status != 0) return;

        }

    }
}
