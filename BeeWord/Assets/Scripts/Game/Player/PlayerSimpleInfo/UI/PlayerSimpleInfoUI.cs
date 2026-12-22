#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
#if BEEWORD_DH_ONLINE
using DH.NativeCore.Platform;
#endif
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class PlayerSimpleInfoUI : PlayerSimpleInfoUIBase
	{
        public override bool FullScreen => false;

        public CommonHeadRObj HeadObj;
        private PlayerInfoEntity playerInfoEntity;
        private PlayerInfoType playerInfoType;
        private int roleId;
        private bool isSelf;

        private GuildRoleEntity memberRoleEntity; // 公会成员，只对公会类型打开有效

        public override void Init()
        {
            base.Init();
            HeadObj.SetBaseUI(this);
            HeadObj.Init();
        }

        public override void Refresh()
        {
            playerInfoEntity = uiParams[0] as PlayerInfoEntity;
            playerInfoType = (PlayerInfoType)uiParams[1];
            roleId = playerInfoEntity.roleId;
            isSelf = roleId == DataCenter.RoleData.CurRole.Id;
            RefreshTexts();
            RefreshPlayerInfo();
            RefreshBtns();
        }

        private void RefreshTexts()
        {
            e_kickOutBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild42);
            e_appointBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild43);
            e_transferBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild44);
            e_revokeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild45);
            e_blockBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfChat30);
            e_unBlockBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfChat32);
        }

        private void RefreshPlayerInfo()
        {
            var roleInfo = playerInfoEntity.roleInfo;
            HeadObj.Refresh(roleInfo.Avatar, 0, false);
            e_nameTxt.text = roleInfo.Name;
            e_levelTxt.text = roleInfo.LeaderLv.ToString();
            var idStr = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips2);
            e_idTxt.text = $"{idStr}{roleId}";
            var serverStr = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips3);
            e_serverTxt.text = $"{serverStr}{roleInfo.Sid}";
            e_titleTxt.text = GameUtils.GetTitleName(roleInfo.Title, true, true, true);
            string guildTitleName = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips30);
            string guildName = roleInfo.GuildName;
            e_guildNameTxt.text = string.IsNullOrEmpty(guildName) ? $"{guildTitleName}{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText25)}" :
            $"{guildTitleName}{guildName}";

            e_powerTxt.text = GameUtils.Num2Str(playerInfoEntity.Power);
        }

        private void RefreshBtns()
        {
            e_kickOutBtn.gameObject.SetActive(false);
            e_appointBtn.gameObject.SetActive(false);
            e_revokeBtn.gameObject.SetActive(false);
            e_transferBtn.gameObject.SetActive(false);
            e_blockBtn.gameObject.SetActive(false);
            e_unBlockBtn.gameObject.SetActive(false);

            if (isSelf) return; // 如果查看的是自己，所有按钮都不显示

            RefreshChatBtns();
            if (playerInfoType == PlayerInfoType.Guild)
            {
                memberRoleEntity = DataCenter.GuildData.GetMember(roleId);
                var viewMemberPos = memberRoleEntity.Position;
                var selfPos = DataCenter.GuildData.SelfPos;
                bool isLowThanSelf = (int)selfPos < viewMemberPos;
                //bool isOfficer = viewMemberPos == (int)GuildPos.President || viewMemberPos == (int)GuildPos.VicePresident;
                e_transferBtn.gameObject.SetActive(selfPos == GuildPos.President);
                e_appointBtn.gameObject.SetActive(selfPos == GuildPos.President && viewMemberPos != (int)GuildPos.VicePresident);
                e_revokeBtn.gameObject.SetActive(selfPos == GuildPos.President && viewMemberPos == (int)GuildPos.VicePresident);
                e_kickOutBtn.gameObject.SetActive(isLowThanSelf);
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(e_btnsLayoutRtf);
        }

        private void RefreshChatBtns()
        {
#if BEEWORD_DH_ONLINE
            var isBlocked = DH.UChat.UChat.Instance.IsPlayerBlocked(roleId);
            e_blockBtn.gameObject.SetActive(!isBlocked);
            e_unBlockBtn.gameObject.SetActive(isBlocked);
#else
            e_blockBtn.gameObject.SetActive(false);
            e_unBlockBtn.gameObject.SetActive(false);
#endif
        }

        protected override void OnCopyBtn()
        {
#if BEEWORD_DH_ONLINE
            DeviceUtility.CopyToClipboard($"{roleId}");
#else
            UnityEngine.GUIUtility.systemCopyBuffer = $"{roleId}";
#endif
            GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfChat10));
        }

        protected override void OnKickOutBtn()
        {
            string memberName = memberRoleEntity.Name;
            var tipsData = new CommonRewardTipsUI.CommonRewardTipUIData();
            tipsData.Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild48, memberName);
            tipsData.TipsType = CommonTipsType.NormalTip;
            CommonPopUIController.Instance.OpenSecondTips(tipsData);
            tipsData.OkCallBack = () =>
            {
                GuildController.Instance.SendGuildKick(roleId);
            };
        }

        protected override void OnTransferBtn()
        {
            string memberName = memberRoleEntity.Name;
            var tipsData = new CommonRewardTipsUI.CommonRewardTipUIData();
            tipsData.Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild47, memberName);
            tipsData.TipsType = CommonTipsType.NormalTip;
            CommonPopUIController.Instance.OpenSecondTips(tipsData);
            tipsData.OkCallBack = () =>
            {
                GuildController.Instance.SendGuildPos(roleId, GuildPos.President);
            };
        }

        protected override void OnRevokeBtn()
        {
            GuildController.Instance.SendGuildPos(roleId, GuildPos.Member);
        }

        protected override void OnAppointBtn()
        {
            GuildController.Instance.SendGuildPos(roleId, GuildPos.VicePresident);
        }

        protected override void OnBlockBtn()
        {
#if BEEWORD_DH_ONLINE
            DH.UChat.UChat.Instance.BlockPlayer(roleId, (code, errStr) =>
            {
                if (code == 0)
                {
                    RefreshChatBtns();
                }
            });
#endif
        }

        protected override void OnUnBlockBtn()
        {
#if BEEWORD_DH_ONLINE
            DH.UChat.UChat.Instance.UnBlockPlayer(roleId, (code, errStr) =>
            {
                if (code == 0)
                {
                    RefreshChatBtns();
                }
            });
#endif
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }


        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildPos, HandleRspGuildPos);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildKick, HandleRspGuildKick);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildPos, HandleRspGuildPos);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildKick, HandleRspGuildKick);
        }

        private void HandleRspGuildPos(IMessage message)
        {
            var data = message as RspGuildPos;
            if (data.Status != 0) return;

            CloseUI();
        }

        private void HandleRspGuildKick(IMessage message)
        {
            var data = message as RspGuildKick;
            if (data.Status != 0) return;

            CloseUI();
        }

    }
}

#endif  // [disabled]
