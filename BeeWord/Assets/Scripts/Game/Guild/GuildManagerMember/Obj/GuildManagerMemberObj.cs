#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using System.Collections.Generic;
#if BEEWORD_DH_ONLINE
using DH.NativeCore.Platform;
#endif
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class GuildManagerMemberObj : GuildManagerMemberObjBase
	{
        public GuildFlagObj FlagObj;

        private GuildDataHub dataHub => DataCenter.GuildData;
        private GuildEntity guild;
        private GuildContributionType contributionType;
        private List<GuildRoleEntity> memberList = new List<GuildRoleEntity>();

        public override void Init()
        {
            base.Init();
            FlagObj.SetBaseUI(baseUI);
            FlagObj.Init();
            e_memberScroll.baseUI = baseUI;
            AdaptUI();
        }

        public override void Refresh()
        {
            RefreshLanguage();
        }

        public override void RefreshContent()
        {
            guild = DataCenter.GuildData.SelfGuild;
            contributionType = GuildContributionType.Day;
            RefreshGuildInfo();
            RefreshMemberInfo();

            // 同步一下公会数据
            GuildController.Instance.SendGuildSync(false);
        }

        private void AdaptUI()
        {
            var scrollRect = e_memberScroll.GetComponent<ScrollRect>();
            var rectScroll = e_memberScroll.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
        }

        public void RefreshLanguage()
        {
            e_guildNameTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild28);
            e_guildIdTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild29);
            e_noticeTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild30);
            e_memberNameTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild32);
            e_memberStateTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild35);
            e_disbandBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild86);
            e_noticeNoneTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild87);
        }

        public void RefreshGuildInfo()
        {
            var selfPos = dataHub.SelfPos;
            string notice = guild.Notice;
            FlagObj.Refresh(guild.Logo, selfPos == GuildPos.President);
            e_guildNameTxt.text = guild.Name;
            e_guildIdTxt.text = guild.Id.ToString();
            e_noticeValueTxt.text = notice;
            e_disbandBtn.gameObject.SetActive(selfPos == GuildPos.President);
            e_nameEditBtn.gameObject.SetActive(selfPos == GuildPos.President);
            e_exitGuildBtn.gameObject.SetActive(selfPos != GuildPos.President);
            e_noticeEditBtn.gameObject.SetActive(selfPos != GuildPos.Member);
            e_noticeEditMarkBtn.SetActive(selfPos != GuildPos.Member);

            bool haveNotice = string.IsNullOrEmpty(notice);
            e_noneNoticeGo.SetActive(haveNotice);

            RefreshGuildLevel();
        }

        private void RefreshGuildLevel()
        {
            int guildLevel = guild.Level;
            long guildExp = guild.Exp;
            e_levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, guildLevel);
            var expCfgs = ConfigCenter.GuildExpCfgColl.DataItems;
            int cfgCount = expCfgs.Count;
            if (cfgCount == 0) return;

            // If at max level, show full
            if (guildLevel >= cfgCount)
            {
                e_expSliderImg.fillAmount = 1f;
                long maxTotal = ConfigCenter.GuildExpCfgColl.GetDataById(cfgCount).Exp;
                e_expValueTxt.text = $"{guildExp}/{maxTotal}";
                return;
            }

            // exp values in config are total (cumulative) required to reach that level.
            // Compute progress within current level as: currentTotal - totalRequiredAtCurrentLevel
            long currentTotal = guildExp;
            long baseTotal = ConfigCenter.GuildExpCfgColl.GetDataById(guildLevel).Exp; // total required to reach current level
            long nextTotal = ConfigCenter.GuildExpCfgColl.GetDataById(guildLevel + 1).Exp; // total required to reach next level

            long currentInExp = currentTotal - baseTotal;
            long needForExp = nextTotal - baseTotal;

            // Safety clamps
            if (needForExp <= 0) needForExp = 1;
            if (currentInExp < 0) currentInExp = 0;
            if (currentInExp > needForExp) currentInExp = needForExp;

            float r = (float)currentInExp / (float)needForExp;
            e_expSliderImg.fillAmount = Mathf.Clamp01(r);
            e_expValueTxt.text = $"{currentInExp}/{needForExp}";
        }

        private void RefreshMemberInfo()
        {
            int onlineCount = guild.GetOnLineMemberCount();
            e_memberTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild31, onlineCount, guild.MaxMemberCount);
            RefreshContribution();
            SetMembersData();
            RefreshScroll();
        }

        private void RefreshContribution()
        {
            if (contributionType == GuildContributionType.Day)
            {
                e_memberContributeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild33);  
            }
            else
            {
                e_memberContributeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild34);
            }
        }

        protected override void OnNameEditBtn()
        {
            GuildController.Instance.OpenGuildNameUI();
        }

        protected override void OnNoticeEditBtn()
        {
            GuildController.Instance.OpenGuildNoticeUI();
        }

        protected override void OnNoticeEditMarkBtn()
        {
            GuildController.Instance.OpenGuildNoticeUI();
        }

        protected override void OnExitGuildBtn()
        {
            var tipsData = new CommonRewardTipsUI.CommonRewardTipUIData();
            tipsData.Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild84);
            tipsData.TipsType = CommonTipsType.NormalTip;
            CommonPopUIController.Instance.OpenSecondTips(tipsData);
            tipsData.OkCallBack = () =>
            {
                GuildController.Instance.SendGuildQuit();
            };
        }

        protected override void OnCopyBtn()
        {
#if BEEWORD_DH_ONLINE
            DeviceUtility.CopyToClipboard(guild.Id.ToString());
#else
            UnityEngine.GUIUtility.systemCopyBuffer = guild.Id.ToString();
#endif
            GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfChat10));
        }

        protected override void OnDisbandBtn()
        {
            int memberCount = guild.Members.Count;
            if (memberCount == 1)
            {
                var tipsData = new CommonRewardTipsUI.CommonRewardTipUIData();
                tipsData.Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild82);
                tipsData.TipsType = CommonTipsType.NormalTip;
                CommonPopUIController.Instance.OpenSecondTips(tipsData);
                tipsData.OkCallBack = () =>
                {
                    GuildController.Instance.SendGuildQuit();
                };
            }
            else
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild83));
            }
        }

        protected override void OnContributeExchangeBtn()
        {
            if (contributionType == GuildContributionType.Day)
            {
                contributionType = GuildContributionType.Week;
            }
            else
            {
                contributionType = GuildContributionType.Day;
            }
            RefreshMemberInfo();
        }

        protected override void OnMemberScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as GuildManagerMemberObjMemberCell;
            cell.Init();
            cell.SetParentUI(baseUI);
        }

        protected override void OnMemberScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as GuildManagerMemberObjMemberCell;
            cell.Refresh(memberList[idx], contributionType);
        }

        private void RefreshScroll()
        {
            if (e_memberScroll.GetTotalCount() == memberList.Count)
                e_memberScroll.RefreshAll();
            else
                e_memberScroll.RefillCells(memberList.Count);
        }

        private void SetMembersData()
        {
            memberList.Clear();
            memberList.AddRange(guild.Members);
            memberList.Sort((a, b) =>
            {
                int aTribute = contributionType == GuildContributionType.Day ? a.DailyContrib : a.WeeklyContrib;
                int bTribute = contributionType == GuildContributionType.Day ? b.DailyContrib : b.WeeklyContrib;
                if (aTribute != bTribute)
                {
                    return bTribute - aTribute; //贡献大的在前面
                }

                if (a.State != b.State)
                {
                    return a.State - b.State; //0为在线，1为离线，离线在后面
                }

                return (int)(b.OfflineTime - a.OfflineTime);
            });
        }

        public override void InitEventListener()
        {
            GameEvent.GuildContainer.AddListener<int>(GuildEventType.ChangeLogo, HandleChangeLogo);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildModify, HandleRspGuildModify);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildPush, HandleRspGuildPush);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildSync, HandleRspGuildSync);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GuildContainer.RemoveListener<int>(GuildEventType.ChangeLogo, HandleChangeLogo);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildModify, HandleRspGuildModify);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildPush, HandleRspGuildPush);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildSync, HandleRspGuildSync);
        }

        private void HandleChangeLogo(int logoId)
        {
            var guild = dataHub.SelfGuild;
            if (guild.Logo == logoId) return;
            GuildController.Instance.SendGuildModify(guild.Name, guild.Notice, logoId, guild.JoinType, GuildModifyType.Icon);
        }

        private void HandleRspGuildModify(IMessage message)
        {
            var data = message as RspGuildModify;
            if (data.Status != 0 || !gameObject.activeSelf) return;
            RefreshGuildInfo();
        }

        private void HandleRspGuildPush(IMessage message)
        {
            var data = message as RspGuildPush;
            if (data.Type == GuildNotifyType.Join) return;
            if (guild == null || !gameObject.activeSelf) return;
            RefreshGuildInfo();
            RefreshMemberInfo();
        }

        private void HandleRspGuildSync(IMessage message)
        {
            var data = message as RspGuildSync;
            if (data.Status != 0 || !gameObject.activeSelf) return;
            RefreshGuildInfo();
            RefreshMemberInfo();
        }
    }
}

#endif  // [disabled]
