#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using System.Collections.Generic;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class GuildManagerApplyObj : GuildManagerApplyObjBase
	{
        private List<GuildRoleEntity> applies;
        private GuildEntity guild;

        public override void Init()
        {
            base.Init();
        }

        public override void Refresh()
        {
            RefreshTexts();
        }

        public override void RefreshContent()
        {
            guild = DataCenter.GuildData.SelfGuild;
            applies = guild.JoinType == GuildJoinType.Direct ? new List<GuildRoleEntity>() : guild.Applies;
            SortApplies();
            RefreshBtnColor();
            RefreshVerify();
            RefreshScroll();
        }

        private void RefreshTexts()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild61);
            e_allRefuseBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild62);
            e_allAgreeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild63);
            e_noDataTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild85);
        }

        private void SortApplies()
        {
            applies.Sort((a, b) => a.ApplyTime.CompareTo(b.ApplyTime));
        }

        private void RefreshScroll()
        {
            int count = applies.Count;
            e_noDataGo.SetActive(count == 0);
            e_scroll.gameObject.SetActive(count > 0);
            e_scroll.RefillCells(count);
        }

        private void RefreshVerify()
        {
            if (guild.JoinType == GuildJoinType.Direct)
            {
                e_verifyBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild11);
            }
            else
            {
                e_verifyBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild12);
            }
        }

        private void RefreshBtnColor()
        {
            int applyCount = applies.Count;
            bool grey = applyCount == 0;
            GameUtils.SetGrey(e_allAgreeBtn.transform, grey);
            GameUtils.SetGrey(e_allRefuseBtn.transform, grey);
            GameUtils.SetGreyText(e_allAgreeBtnTxt, grey);
            GameUtils.SetGreyText(e_allRefuseBtnTxt, grey);
        }

        protected override void OnScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as GuildManagerApplyObjCell;
            cell.SetParentUI(baseUI);
            cell.Init();
        }

        protected override void OnScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as GuildManagerApplyObjCell;
            var data = applies[idx];
            cell.Refresh(data);
        }

        protected override void OnVerifyBtn()
        {
            if (DataCenter.GuildData.SelfPos == GuildPos.Member)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild98));
                return;
            }

            if (guild.JoinType == GuildJoinType.Direct)
            {
                GuildController.Instance.SendGuildModify(guild.Name, guild.Notice, guild.Logo, GuildJoinType.Apply, GuildModifyType.Type);
            }
            else
            {
                GuildController.Instance.SendGuildModify(guild.Name, guild.Notice, guild.Logo, GuildJoinType.Direct, GuildModifyType.Type);
            }
        }

        protected override void OnAllAgreeBtn()
        {
            if (DataCenter.GuildData.SelfPos == GuildPos.Member)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild98));
                return;
            }

            if (applies.Count == 0)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild85));
                return;
            }

            GuildController.Instance.SendGuildApplyCheck(0, 1);
        }

        protected override void OnAllRefuseBtn()
        {
            if (DataCenter.GuildData.SelfPos == GuildPos.Member)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild98));
                return;
            }

            if (applies.Count == 0)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild85));
                return;
            }

            GuildController.Instance.SendGuildApplyCheck(0, 2);
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildModify, HandleRspGuildModify);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildSync, HandleRspGuildSync);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildPush, HandleRspGuildPush);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildModify, HandleRspGuildModify);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildSync, HandleRspGuildSync);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildPush, HandleRspGuildPush);
        }

        private void HandleRspGuildModify(IMessage message)
        {
            var data = message as RspGuildModify;
            if (data.Status != 0 || !gameObject.activeSelf) return;
            RefreshVerify();
        }

        private void HandleRspGuildSync(IMessage message)
        {
            var data = message as RspGuildSync;
            if (data.Status != 0 || !gameObject.activeSelf) return;
            RefreshContent();
        }

        private void HandleRspGuildPush(IMessage message)
        {
            var data = message as RspGuildPush;
            if (data.Type == GuildNotifyType.Apply && gameObject.activeSelf)
            {
                RefreshContent();
            }
        }

    }
}

#endif  // [disabled]
