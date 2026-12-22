#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections.Generic;
#if BEEWORD_DH_ONLINE
using DH.NativeCore.Platform;
#endif
using Google.Protobuf;
using Slot.Config;
using Slot.Data;
using Qd.Proto;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildMainGuildObj : GuildMainGuildObjBase
	{
		private GuildDataHub data => DataCenter.GuildData;
        private GuildEntity guild => DataCenter.GuildData.SelfGuild;
        private GuildContributionType contributionType;
        private List<GuildRoleEntity> memberList = new List<GuildRoleEntity>();

        public override void Init()
        {
            base.Init();
            AdaptUI();
        }

        private void AdaptUI()
        {
            float bgPaperSizeY = e_memberBgRtf.sizeDelta.y;
            float y = GameUtils.GetAdaptHeight(bgPaperSizeY);
            e_memberBgRtf.sizeDelta = new Vector2(e_memberBgRtf.sizeDelta.x, y);

            var scrollRect = e_memberScroll.GetComponent<ScrollRect>();
            var rectScroll = e_memberScroll.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
        }

        protected override void OnApplyBtn()
        {
            //GuildController.Instance.OpenApplicationUI();
        }

        protected override void OnExitBtn()
        {
            // var content = ConfigCenter.GlobalLanguageCfgColl.GetDataById(GlobalLanguageId.ConfGuildTIPS30).Name;
            // var box = new MessageBoxParam(content, MessageBoxType.OkCancel, () => { GuildController.Instance.SendGuildQuit(); }, null);
            // ManagerCenter.UiMgr.ShowMessageBox(box);
        }

        protected override void OnDissolveBtn()
        {
            if (guild.Members.Count != 1) //只剩下会长本人时才可以解散公会
            {
                GuildController.Instance.SendGuildQuit();
            }
            else
            {
                // var content = ConfigCenter.GlobalLanguageCfgColl.GetDataById(GlobalLanguageId.ConfGuildTIPS88).Name;
                // var box = new MessageBoxParam(content, MessageBoxType.OkCancel, () => { GuildController.Instance.SendGuildQuit(); }, null);
                // ManagerCenter.UiMgr.ShowMessageBox(box);
            }
        }

        protected override void OnEditorBtn()
        {
            GuildController.Instance.OpenGuildNameUI();
        }

        protected override void OnNoticeBtn()
        {
            GuildController.Instance.SendGuildLogs();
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

        protected override void OnLogBtn()
        {
            GuildController.Instance.OpenGuildNoticeUI();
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

            RefreshContribution();
            OrderMembers();
            e_memberScroll.RefreshAll();
        }

        protected override void OnShopBtn()
        {
            //baseUI.CloseUI();
            GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainUITagType.Shop, (int)BottomPageTag.ShopMain, 1);
        }

        protected override void OnBuildBtn()
        {
            //if (!data.CanCheckIn)
            //{
            //    GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS93));
            //    return;
            //}

            //GuildController.Instance.OpenBuildUI();
        }

        protected override void OnBuildGreyBtn()
        {
            // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS93));
        }

        protected override void OnMemberScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as GuildMainGuildObjMemberCell;
            cell.Init();
            cell.SetParentUI(baseUI);
        }

        protected override void OnMemberScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as GuildMainGuildObjMemberCell;
            cell.Refresh(memberList[idx], contributionType);
        }

        public override void Refresh()
        {
            contributionType = GuildContributionType.Day;
            RefreshLanguage();
            RefreshGuildInfo();
            RefreshContribution();
            RefreshAuthority();
            OrderMembers();
            RefreshScroll();
            if (PayController.Instance.IsIOSExamine)
                e_shopBtn.gameObject.SetActive(false);
        }

        public void RefreshLanguage()
        {
            // e_applyTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS22);
            // e_exitTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS23);
            // e_dissolveTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS21);
            // e_noticeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS19);
            // e_memberListTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS39, guild.Members.Count,
            //     ConfigCenter.GuildExpCfgColl.GetDataById(guild.Level).Member);
            // e_memberNameTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS40);
            // e_memberStateTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS44);
            // e_buildTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS4);
            // e_buildGreyBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS4);
            // e_shopTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS3);
            // e_noticeTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS6);
            //e_logTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS19);
        }

        public void RefreshGuildInfo()
        {
            e_nameTxt.text = guild.Name;
            e_levelTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13), guild.Level);
            // e_idTxt.text = ConfigCenter.GlobalLanguageCfgColl.GetDataById(GlobalLanguageId.ConfGuildTIPS20).Name + guild.Id.ToString();
            e_noticeValueTxt.text = guild.Notice ?? string.Empty;

            e_logMarkGo.SetActive(data.SelfPos != GuildPos.Member);
            e_applyBtn.gameObject.SetActive(data.SelfPos != GuildPos.Member);
            e_editorBtn.gameObject.SetActive(data.SelfPos != GuildPos.Member);
            e_dissolveBtn.gameObject.SetActive(data.SelfPos == GuildPos.President);
            e_exitBtn.gameObject.SetActive(data.SelfPos != GuildPos.President);

            RefreshBuildBtnInfo();

            if (guild.Level == ConfigCenter.GuildExpCfgColl.DataItems.Count)
            {
                e_expSlider.value = 1;
                e_expValueTxt.text = $"{guild.Exp}/{ConfigCenter.GuildExpCfgColl.DataItems[ConfigCenter.GuildExpCfgColl.Count - 1].Exp}";
            }
            else
            {
                float nextLevelExp = ConfigCenter.GuildExpCfgColl.GetDataById(guild.Level + 1).Exp;
                var exp = guild.Exp;
                foreach (var item in ConfigCenter.GuildExpCfgColl.DataItems)
                {
                    if (item.Id <= guild.Level)
                        exp -= item.Exp;
                }

                e_expSlider.value = exp / nextLevelExp;
                e_expValueTxt.text = $"{exp}/{nextLevelExp}";
            }
        }

        private void RefreshBuildBtnInfo()
        {
            //e_buildBtn.gameObject.SetActive(data.CanCheckIn);
            //e_buildGreyBtn.gameObject.SetActive(!data.CanCheckIn);
        }

        private void RefreshContribution()
        {
            if (contributionType == GuildContributionType.Day)
            {
                // e_memberContributeTxt.text = ConfigCenter.GlobalLanguageCfgColl.GetDataById(GlobalLanguageId.ConfGuildTIPS42).Name;
            }
            else
            {
                // e_memberContributeTxt.text = ConfigCenter.GlobalLanguageCfgColl.GetDataById(GlobalLanguageId.ConfGuildTIPS43).Name;
            }
        }

        private void RefreshAuthority() //不同的职位权限不同
        {
            if (data.SelfPos == GuildPos.President)
            {
                e_authorityState.SetState("president");
            }
            else if (data.SelfPos == GuildPos.VicePresident)
            {
                e_authorityState.SetState("vicePresident");
            }
            else
            {
                e_authorityState.SetState("member");
            }
        }

        private void RefreshScroll()
        {
            if (e_memberScroll.GetTotalCount() == memberList.Count)
                e_memberScroll.RefreshAll();
            else
                e_memberScroll.RefillCells(memberList.Count);
        }

        //成员排序
        private void OrderMembers()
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
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildModify, HandleRspGuildModify);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildPush, HandleRspGuildPush);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildCheckIn, HandleRspGuildCheckIn);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildSync, HandleRspGuildSync);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildModify, HandleRspGuildModify);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildPush, HandleRspGuildPush);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildCheckIn, HandleRspGuildCheckIn);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildSync, HandleRspGuildSync);
        }

        private void HandleRspGuildModify(IMessage message)
        {
            var data = message as RspGuildModify;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspGuildModify, data.Status);
                return;
            }

            RefreshGuildInfo();
        }

        private void HandleRspGuildPush(IMessage message)
        {
            var data = message as RspGuildPush;
            if (data.Type == GuildNotifyType.Join)
            {
                return;
            }
            if (guild == null)
                return;
            RefreshGuildInfo();
            OrderMembers();
            RefreshScroll();
        }

        private void HandleRspGuildCheckIn(IMessage message)
        {
            var data = message as RspGuildCheckIn;
            if (data.Status != 0)
            {
                return;
            }

            RefreshGuildInfo();
            OrderMembers();
            RefreshScroll();
        }

        private void HandleRspGuildSync(IMessage message)
        {
            var data = message as RspGuildSync;
            if (data.Status != 0)
            {
                return;
            }

            RefreshGuildInfo();
            OrderMembers();
            RefreshScroll();
        }
	}
}

#endif  // [disabled]
