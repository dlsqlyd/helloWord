#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using SP.Base;
using Google.Protobuf;
using Qd.Proto;
using System.Collections.Generic;
using Spine.Unity;

namespace Slot.Game
{
	public class GuildBossUI : GuildBossUIBase
	{
        public List<GuildBossPartDmgObj> PartDmgObjs;
        public UIPreRewardsObj RewardsObj;
        private GuildDataHub dataHub => DataCenter.GuildData;
        private GuildEntity guild;
        private GameObject bossSpineGo;
        private MonsterCfg monsterCfg;
        private bool openRankUI;

        private int syncRankTimeId;

        private int destroyedPart = 0;

        public override void Init()
        {
            base.Init();
            RewardsObj.baseUI = this;
            RewardsObj.Init();
            for (int i = 0; i < PartDmgObjs.Count; i++)
            {
                var obj = PartDmgObjs[i];
                obj.SetBaseUI(this);
                obj.Init();
            }
        }

        public override void Refresh()
        {
            guild = DataCenter.GuildData.SelfGuild;
            RefreshTexts();
            RefreshTime();
            RefreshRankPanel();
            RefreshChallengeTime();
            RefreshAdRemainTime();
            RefreshBtns();
            RefreshBossInfo();
            openRankUI = false;

            RemoveTime();
            GuildController.Instance.SendGuildBossRank();
            syncRankTimeId = RETime.Instance.CreateSchedule(() =>
            {
                GuildController.Instance.SendGuildBossRank();
            }, 10);
        }

        private void RefreshTexts()
        {
            e_rankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild77);
            e_damageTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild75);
            e_rankListBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild68);
            e_preRewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild69);
            e_challengeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfChallenge);
            e_dmgPartTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild64);
        }

        public override void OnClose()
        {
            RemoveTime();
        }

        private void RemoveTime()
        {
            if (syncRankTimeId > 0)
            {
                RETime.Instance.UnSchedule(syncRankTimeId);
                syncRankTimeId = 0;
            }
        }

        private void RefreshBossInfo()
        {
            var monsterId = guild.BossMonsterId;
            monsterCfg = ConfigCenter.MonsterCfgColl.GetDataById(monsterId);
            if (monsterCfg == null)
            {
                RELog.LogError($"怪物配置表为空，monsterId = {monsterId}");
                return;
            }

            var language = ConfigCenter.MonsterLanguageCfgColl.GetDataById(monsterId);
            if (language != null)
            {
                string strLevel = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, guild.BossLevel);
                e_bossNameTxt.text = $"{strLevel} {language.Name}";
            }
            else
            {
                RELog.LogError($"怪物多语言配置表缺失，monsterId = {monsterId}");
                e_bossNameTxt.text = null;
            }

            RefreshPartDmg();
            RefreshBossRewards();
            RefreshMonsterSpine();
        }

        private void RefreshMonsterSpine()
        {
            if (bossSpineGo != null)
            {
                ReleaseGameObject(bossSpineGo);
                bossSpineGo = null;
            }

            InstantiateGameObjectAsync(string.Format(GameConst.MonsterUISpinesPath, monsterCfg.Model), e_bossSpineRtf, (go) =>
            {
                if (bossSpineGo != null)
                {
                    ReleaseGameObject(bossSpineGo);
                    bossSpineGo = null;
                }

                if (go == null) return;
                bossSpineGo = go;
                bossSpineGo.name = monsterCfg.Model;
                GameUtils.ChangeSpineSkin(go.GetComponentInChildren<SkeletonGraphic>(), destroyedPart.ToString());
            });
        }

        private void RefreshBossRewards()
        {
            var cfg = ConfigCenter.GuildBossCfgColl.GetDataById(guild.BossLevel);
            RewardsObj.ShowNum(false);
            RewardsObj.RefreshRewards(cfg.Reward);
        }

        private void RefreshTime()
        {
            string time = $"<color={GameConst.Green1Golor}>{GameUtils.FormatTime(DataCenter.DayTimeData.crossDayRefreshCd)}</color>";
            e_timeTxt.text = time;
        }

        private void RefreshRankPanel()
        {
            long guildTotalDmg = dataHub.GuildBossSelfGuildRankInfo?.Score ?? 0;
            long selfDmg = dataHub.GuildBossSelfRoleRankInfo?.Score ?? 0;
            int guildRank = dataHub.GuildBossSelfGuildRankInfo?.Index ?? 0;
            int selfRank = dataHub.GuildBossSelfRoleRankInfo?.Index ?? 0;

            e_rankNumTxt.text = guildRank > 0 ? guildRank.ToString() : ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips21);
            e_damageNumTxt.text = GameUtils.Num2Str(selfDmg);

            //e_totalDmgTxt.text = GameUtils.Num2Str(guildTotalDmg);
            //e_selfDmgTxt.text = GameUtils.Num2Str(selfDmg);
            //e_guildRankTxt.text = guildRank > 0 ? guildRank.ToString() : ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS100);
            //e_selfRankTxt.text = selfRank > 0 ? selfRank.ToString() : ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS100);
        }

        private void RefreshChallengeTime()
        {
            int remainTime = dataHub.GetAllRemainChallengeTimes();
            int curRemainTime = remainTime;
            int totalTime = dataHub.GuildBossTimesFree;
            e_challengeRemainTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips10, curRemainTime);
        }

        private void RefreshAdRemainTime()
        {
            int remainTime = dataHub.GetRemainLookAdTimes();
            int totalTime = dataHub.GuildBossADTimesFree;
            e_adBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips11, remainTime, totalTime);
        }

        private void RefreshBtns()
        {
            int remainChallengeTimes = dataHub.GetAllRemainChallengeTimes();
            bool grey = remainChallengeTimes == 0;
            GameUtils.SetGrey(e_challengeBtn.transform, grey);
            GameUtils.SetGreyText(e_challengeBtnTxt, grey);
        }

        private void RefreshPartDmg()
        {
            var cfg = ConfigCenter.GuildBossCfgColl.GetDataById(guild.BossLevel);
            long allTotalDmg = cfg.Goal;
            int count = PartDmgObjs.Count;
            long[] partNums = SplitIntoFourPartNums(allTotalDmg, count);
            long remainingDmg = guild.BossDailyDmg;
            destroyedPart = 0;
            double lastPartProgress = 0;
            for (int i = 0; i < count; i++)
            {
                var obj = PartDmgObjs[i];
                long partTotalDmg = partNums[i];
                long fillAmount = remainingDmg >= partTotalDmg ? partTotalDmg : remainingDmg;
                remainingDmg -= fillAmount;
                if (remainingDmg < 0) remainingDmg = 0;
                double r = (double)fillAmount / partTotalDmg;
                if (r > 1) r = 1;
                if (r < 0) r = 0;
                r = 1 - r; // 进度需要反转一下
                obj.Refresh(r, lastPartProgress);
                lastPartProgress = r;
                if (r == 0) // 已经摧毁的部位
                {
                    destroyedPart = i + 1;
                }
            }
        }

        private static long[] SplitIntoFourPartNums(long total, int count)
        {
            long baseValue = total / count; 
            long remainder = total % count; 

            // 构造结果数组
            long[] partNums = new long[count];
            int len = count - 1;
            for (int i = 0; i < len; i++)
            {
                partNums[i] = baseValue;
            }
            partNums[len] = baseValue + remainder; // 最后一份加上余数

            return partNums;
        }

        protected override void OnPreRewardBtn()
        {
            GuildController.Instance.OpenGuildBossDailyRewardUI();
        }

        protected override void OnRankListBtn()
        {
            openRankUI = true;
            GuildController.Instance.SendGuildBossRank();
        }

        protected override void OnHelpBtn()
        {
            InformController.Instance.OpenInformUI(HelpInfoType.GuildBoss);
        }

        protected override void OnChallengeBtn()
        {
            bool settlementTime = dataHub.IsBossSettementState;
            if (settlementTime)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaSettlementTips));
                return;
            }

            int remainChallengeTimes = dataHub.GetAllRemainChallengeTimes();
            if (remainChallengeTimes == 0)
            {
                int adRemainTime = dataHub.GetRemainAdCanChallengeTimes();
                if (adRemainTime > 0)
                {
                    GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText42)); // 还有广告次数
                }
                else
                {
                    GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText42)); // 没有广告次数
                }
                return;
            }

            // 打开布阵界面
            var atkForm = GuildController.Instance.GetGuildBossAtkForm(DataCenter.RoleData.CurHeroId);
            FormationUIData uiData = new FormationUIData(FormationUIType.GuildBoss, ArenaFormModeType.ATK_Mode);
            uiData.SelfFormInfo = atkForm;
            uiData.GuildBossDestroyedPart = destroyedPart;
            ArenaController.Instance.OpenArenaFormationUI(uiData);
        }

        protected override void OnAdBtn()
        {
            int remainTime = dataHub.GetRemainLookAdTimes();
            if (remainTime == 0)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText42));
                return; // 观看次数不足
            }

            if (DataCenter.MonthCardData.AdCardIsBuy) // 判断是否有免广告特权
            {
                GuildController.Instance.SendGuildBossLookAdv();
            }
            else
            {
                AdsController.Instance.ShowRewardAds("ads_guild_boss_challenge_time", () =>
                {
                    GuildController.Instance.SendGuildBossLookAdv();
                });
            }
        }

        protected override void OnBackBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);

            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildSync, HandleRspGuildSync);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildBossRank, HandleRspGuildBossRank);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildBossLookAdv, HandleRspGuildBossLookAdv);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);

            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildSync, HandleRspGuildSync);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildBossRank, HandleRspGuildBossRank);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildBossLookAdv, HandleRspGuildBossLookAdv);
        }

        private void HandleTimeTick()
        {
            RefreshTime();
        }

        private void HandleCrossDay()
        {
            //// 二次弹窗
            //var tipsData = new CommonTipsPopUI.TipsData()
            //{
            //    ShowBtnState = 2,
            //    Title = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips),
            //    Content = "",//ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText18),
            //    OkCall = () =>
            //    {
            //        CloseUI();
            //    },
            //    CancelCall = () =>
            //    {
            //        CloseUI();
            //    },
            //};
            //CommonPopUIController.Instance.OpenTips(tipsData);
        }

        private void HandleRspGuildSync(IMessage message)
        {
            var data = message as RspGuildSync;
            if (data.Status != 0)
            {
                return;
            }

            Refresh();
        }

        private void HandleRspGuildBossRank(IMessage message)
        {
            var data = message as RspGuildBossRank;
            if (data.Status != 0) return;
            RefreshRankPanel();

            if (openRankUI)
            {
                openRankUI = false;
                // 打开排行榜
                GuildController.Instance.OpenGuildBossRankUI();
            }
        }

        private void HandleRspGuildBossLookAdv(IMessage message)
        {
              var data = message as RspGuildBossLookAdv;
              if (data.Status != 0) return;
              RefreshAdRemainTime();
              RefreshChallengeTime();
              RefreshBtns();
        }
    }
}

#endif  // [disabled]
