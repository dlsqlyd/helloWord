using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;
using SP.Base;

namespace Slot.Game
{
	public class ActivityTurkeyBossObj : ActivityTurkeyBossObjBase
	{
        public UIPreRewardsObj PreRewardsObj;

        public CommonResObj ResCellTicket;

        private ActivityTurkeyDataHub dataHub => DataCenter.ActivityTurkeyData;

        private ActivityTurkeyCfg turkeyCfg;
        private ActivityTurkeyMonsterCfg bossMonsterCfg;
        private MonsterCfg monsterCfg;
        private GameObject bossTemp;

        private int lastTurkeyCfgId;

        private bool openRankUI;

        public override void Init()
        {
            base.Init();
            ResCellTicket.SetBaseUI(baseUI);
            PreRewardsObj.baseUI = baseUI;
            ResCellTicket.Init();
            PreRewardsObj.Init();
            ResCellTicket.e_itemAddBtn.AddClickListener(OnClickTicketAdd);
        }

        public override void RefreshContent()
        {
            openRankUI = false;
            RefreshTexts();
            SetTurkeyCfg();
            ResCellTicket.Refresh();
            RefreshTime();
            RefreshBuffInfo();
            RefreshRewardInfo();
            RefreshBtnInfo();
            RefreshBossInfo();
        }

        private void RefreshTexts()
        {
            // e_buffTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityTurkeyText1);
            // e_rewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityTurkeyText21);
            // e_challengeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText3);
            // e_buffBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityTurkeyText16);
            // e_killedTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips18);
            // e_rankBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter2);
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityTurkey);
            //GameUtils.SetLanImage(e_titleImg, "");
        }

        public override void OnClose()
        {
            if (bossTemp != null)
            {
                baseUI.ReleaseGameObject(bossTemp);
                bossTemp = null;
            }
        }

        private void SetTurkeyCfg()
        {
            turkeyCfg = dataHub.turkeyCfg;
            lastTurkeyCfgId = turkeyCfg.Id;
        }

        private void RefreshBtnInfo()
        {
            int remainFreeTime = dataHub.GetRemainFreeTime();
            e_freeChallengeTxt.gameObject.SetActive(remainFreeTime > 0);
            e_costGo.SetActive(remainFreeTime <= 0);
            if (remainFreeTime > 0)
            {
                // e_freeChallengeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS86, remainFreeTime, dataHub.TurkeyFreeChallengeTimes);
            }
            else
            {
                long ownNum = DataCenter.BagData.GetItemNum(ItemConst.ActTurkeyTicket);
                int needCost = dataHub.needCostChallenegTicket;
                string color = ownNum < needCost ? GameConst.Red1Color : GameConst.Green1Golor;
                e_challengeCostTxt.text = $"<color={color}>{needCost}</color>";
            }
        }

        private void RefreshRewardInfo()
        {
            PreRewardsObj.RefreshRewards(turkeyCfg.RewardKill);
        }

        private void RefreshBuffInfo()
        {
            int showAddEffectNum = dataHub.buffIds.Count;
            if (showAddEffectNum == 0) showAddEffectNum = 1;

            int buffId = dataHub.TurkeyBuffId;
            var skillStatusCfg = ConfigCenter.SkillStatusCfgColl.GetDataById(buffId);
            var attr = skillStatusCfg.Attrib[0];

            int attrId = attr.Id;
            int attrValue = attr.Count;
            var attrCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
            var attrLanguageCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId);

            float value = attrValue * showAddEffectNum;
            string strBuffValue = GameUtils.FormatAttrValue(attrCfg.AttribType, (long)value, false); // attrCfg.AttribType == (int)AttrValueType.Thousandths ? $"{(float)value / 10}%" : value.ToString();
            strBuffValue = $"{attrLanguageCfg.AttribName}+{strBuffValue}";
            // e_additionEffectTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityTurkeyText2, strBuffValue);
            RefreshBuffEffectTime();
        }

        private void RefreshBuffEffectTime()
        {
            int buffCount = dataHub.buffIds.Count;
            // string subStr = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityTurkeyText4);
            e_activiedEffectGo.SetActive(buffCount > 0);
            if (buffCount > 0)
            {
                string formatTime = GameUtils.FormatTime(DataCenter.DayTimeData.crossDayRefreshCd);
                // subStr = string.Format("<color={0}>{1}</color>", GameConst.Green1Golor, formatTime);
                //buffActivedEffect?.Play();
            }
            else
            {
                //buffActivedEffect?.Pause();
            }

            // e_activeTimeTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityTurkeyText3, subStr);
        }

        private void RefreshBossInfo()
        {
            CreateMonsterConfigs();
            RefreshBossHp();
            RefreshBossSpine();
        }

        private void CreateMonsterConfigs()
        {
            bossMonsterCfg = ConfigCenter.ActivityTurkeyMonsterCfgColl.GetDataById(turkeyCfg.TurkeyMonsterId);
            monsterCfg = ConfigCenter.MonsterCfgColl.GetDataById(bossMonsterCfg.MonsterId);
        }

        private void RefreshBossHp()
        {
            e_killedGo.SetActive(dataHub.bossInfo.IsKill);

            var templeteCfg = ConfigCenter.TemplateCfgColl.GetDataById(monsterCfg.AttrbTemp);
            string monsterName = ConfigCenter.GetGlobalString(turkeyCfg.MonsterName);
            string level = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, turkeyCfg.MonsterLevel);
            e_bossNameTxt.text = $"{monsterName} {level}";

            long hp = dataHub.bossInfo?.BossHp ?? 0;
            var longVal = (double)hp / templeteCfg.HpBasic;
            float hpVal = Mathf.Clamp((float)longVal, 0, 1);
            e_bossHpSlider.value = hpVal;
            e_bossHpTxt.text = string.Format("{0:P1}", hpVal);
        }


        private void RefreshBossSpine()
        {
            if (bossTemp != null)
            {
                baseUI.ReleaseGameObject(bossTemp);
                bossTemp = null;
            }

            if (monsterCfg == null)
            {
                RELog.LogError($"怪物配置表为空，bossMonsterCfg.MonsterId = {bossMonsterCfg.MonsterId}");
                return;
            }

            baseUI.InstantiateGameObjectAsync(string.Format(GameConst.MonsterUISpinesPath, monsterCfg.Model), e_spineNodeRtf, (go) =>
            {
                if (bossTemp != null)
                {
                    baseUI.ReleaseGameObject(bossTemp);
                    bossTemp = null;
                }

                bossTemp = go;
                bossTemp.name = monsterCfg.Model;
            });
        }

        private void RefreshTime()
        {
            string formatTime = GameUtils.FormatTime(DataCenter.ActivityTurkeyData.Cd);
            string time = string.Format("<color={0}>{1}</color>", GameConst.Green1Golor, formatTime);
            // e_timeTxt.text = $"{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS135)}{time}";
        }

        private void OnClickTicketAdd()
        {
            var mainUI = baseUI as ActivityTurkeyMainUI;
            if (GameUtils.IsNull(mainUI)) return;
            mainUI.SkipToTab(ActivityTurkeyMainUI.TabType.Gift);
        }

        protected override void OnHelpBtn()
        {
        }

        protected override void OnRankBtn()
        {
            openRankUI = true;
            ActivityController.Instance.SendLookRankActTurkey();
        }

        protected override void OnDetailBtn()
        {
            ActivityController.Instance.OpenActTurkeyRewardUI();
        }

        protected override void OnChallengeBtn()
        {
            if (dataHub.bossInfo.IsKill)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityTurkeyText19));
                return;
            }

            int remainFreeTime = dataHub.GetRemainFreeTime();
            if (remainFreeTime <= 0)
            {
                var itemNum = DataCenter.BagData.GetItemNum(ItemConst.ActTurkeyTicket);
                if (itemNum < dataHub.needCostChallenegTicket)
                {
                    GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon3));
                    return;
                }
            }

            var ui = baseUI as ActivityTurkeyMainUI;
            ui?.RemoveScheduleTime(); // 开始战斗就停止间隔刷新数据
            ActivityController.Instance.SendSyncFightActTurkey();
        }

        protected override void OnBuffBtn()
        {
            // buff次数是否已全部用完
            if (dataHub.IsAllBuffActived())
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityTurkeyText14));
                return;
            }

            ActivityController.Instance.OpenActTurkeyBuffTipsUI();
        }

        public override void InitEventListener()
        {
            ResCellTicket.InitEventListener();
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, RefreshRemainTime);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncFightActTurkey, HandleRspSyncFightActTurkey);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncActTurkey, HandleRspSyncActTurkey);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspActiveBuffActTurkey, HandleRspActiveBuffActTurkey);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLookRankActTurkey, HandleRspLookRankCastle);
        }

        public override void RemoveEventListener()
        {
            ResCellTicket.RemoveEventListener();
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, RefreshRemainTime);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncFightActTurkey, HandleRspSyncFightActTurkey);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncActTurkey, HandleRspSyncActTurkey);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspActiveBuffActTurkey, HandleRspActiveBuffActTurkey);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLookRankActTurkey, HandleRspLookRankCastle);
        }

        private void RefreshRemainTime()
        {
            RefreshBuffEffectTime();
            RefreshTime();
        }

        private void HandleRspSyncFightActTurkey(IMessage message)
        {
            var data = message as RspSyncFightActTurkey;
            if (data.Status == 0)
            {
                // 开始挑战
                //TurkeyPVEBattleController.Instance.EnterBattle(dataHub.turkeyCfg.Id);
            }
        }

        private void HandleRspSyncActTurkey(IMessage message)
        {
            var data = message as RspSyncActTurkey;
            if (data.Status != 0) return;
            if (!gameObject.activeSelf) return;

            if (lastTurkeyCfgId == dataHub.turkeyCfg.Id)
            {
                RefreshBtnInfo();
                RefreshBossHp();
            }
            else
            {
                RefreshContent();
            }
        }

        private void HandleRspActiveBuffActTurkey(IMessage message)
        {
            var data = message as RspActiveBuffActTurkey;
            if (data.Status == 0)
            {
                RefreshBuffInfo();
            }
        }

        private void HandleRspLookRankCastle(IMessage message)
        {
            var data = message as RspLookRankActTurkey;
            if (data.Status != 0) return;

            if (openRankUI)
            {
                ActivityController.Instance.OpenActTurkeyRankUI();
                openRankUI = false;
            }

        }
    }
}
