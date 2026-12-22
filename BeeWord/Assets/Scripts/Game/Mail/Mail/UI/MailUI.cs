#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class MailUI : MailUIBase
	{
		public override bool FullScreen => false;

		private MailDataHub dataHub => DataCenter.MailData;
		
		private List<MailMgr> mailList;
		private int curDataIndex;

		public override void Init()
		{
			base.Init();
			e_mailScroll.SetSelectedAction(OnSelectedCell);
		}

		public override void OnClose()
		{
			base.OnClose();
			DataCenter.MailData.SeenNewMail();
			GameEvent.SettingContainer.TriggerEvent(SettingEventType.CloseNewMailBtn);
		}

		public override void Refresh()
		{
			base.Refresh();
			RefreshTexts();
			RefreshScroll();
		}
		
		private void RefreshTexts()
		{
			e_noDataTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMailTips3);
			e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMail);
			e_deleteReadTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMailTips2);
			e_claimAllTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMailTips1);
		}
		
		private void RefreshScroll()
		{
			mailList = dataHub.MailDataList;
			int num = mailList.Count;
			if (e_mailScroll.GetTotalCount() == num)
				e_mailScroll.RefreshAll();
			else
				e_mailScroll.RefillCells(num, 0);
			e_mailScroll.gameObject.SetActive(num > 0);
			e_noDataIconGo.SetActive(num <= 0);
			e_claimAllBtn.gameObject.SetActive(num > 0);
			e_deleteReadBtn.gameObject.SetActive(num > 0);
		}

		protected override void OnMailScrollInit(BaseCell baseCell)
		{
			var mailCell = baseCell as MailUIMailCell;
			mailCell.e_contentBtn.AddClickListener(() => { OnMailCellClick(mailCell.dataIndex); });
		}

		protected override void OnMailScrollRefresh(int idx, BaseCell baseCell)
		{
			var mailCell = baseCell as MailUIMailCell;
			var curMailData = DataCenter.MailData.GetMailDataByIndex(idx);
			mailCell.Refresh(curMailData);
			mailCell.ShowSelect((idx == e_mailScroll.selectedIndex));
		}
		
		private void OnSelectedCell(bool isSelected, BaseCell baseCell)
		{
			var mailCell = baseCell as MailUIMailCell;
			mailCell.ShowSelect(isSelected);
		}
		
		private void OnMailCellClick(int dataIndex)
		{
			e_mailScroll.SetSelected(dataIndex);
			curDataIndex = dataIndex;
			var curMailData = DataCenter.MailData.GetMailDataByIndex(curDataIndex);
			MailController.Instance.OpenMailContentUI(curDataIndex);
			if (!GameUtils.IsNull(curMailData))
			{
				MailController.Instance.SendMailRead((int)curMailData.Id);
			}
		}

		protected override void OnClaimAllBtn()
		{
			var mailList = DataCenter.MailData.GetRewardMailIdList();
			if (mailList.Count > 0)
			{
				MailController.Instance.SendMailReward(mailList);
			}
			else
			{
				GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMailTips5));
			}
		}

		protected override void OnDeleteReadBtn()
		{
			var mailList = DataCenter.MailData.GetCanDelMailIdList();
			if (mailList.Count > 0)
			{
				MailController.Instance.SendMailDel(mailList);
			}
			else
			{
				GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMailTips4));
			}
		}

		protected override void OnCloseBtn()
		{
			CloseUI();
		}

		public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMailRead, HandleMailRead);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMailReward, HandleMailReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMailDel, HandleMailDel);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspNewMail, HandleNewMail);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMailSync, HandleRspMailSync);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMailRead, HandleMailRead);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMailReward, HandleMailReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMailDel, HandleMailDel);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspNewMail, HandleNewMail);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMailSync, HandleRspMailSync);
        }

        private void HandleRspMailSync(IMessage message)
        {
            var data = message as RspMailSync;
            if (data.Status == 0)
            {
                RefreshScroll();
            }
        }

        private void HandleMailRead(IMessage message)
        {
            var data = message as RspMailRead;

            if (data.Status == 0)
            {
                RefreshScroll();
                GameEvent.SettingContainer.TriggerEvent(SettingEventType.RefreshMailRedPoint);
            }
            else
            {
                GameUtils.ShowServerCode(RspGameMsg.RspMailRead, data.Status);
            }
        }

        private void HandleMailReward(IMessage message)
        {
            var data = message as RspMailReward;

            if (data.Status == 0)
            {
                RefreshScroll();
                GameUtils.ShowServerRewards(data.Rewards);
                GameEvent.SettingContainer.TriggerEvent(SettingEventType.RefreshMailRedPoint);
            }
            else
            {
                GameUtils.ShowServerCode(RspGameMsg.RspMailReward, data.Status);
            }
        }

        private void HandleMailDel(IMessage message)
        {
            var data = message as RspMailDel;

            if (data.Status == 0)
            {
                GameEvent.SettingContainer.TriggerEvent(SettingEventType.RefreshMailRedPoint);
                RefreshScroll();
                e_mailScroll.MoveToIndex(0);
            }
            else
            {
                GameUtils.ShowServerCode(RspGameMsg.RspMailReward, data.Status);
            }
        }

        private void HandleNewMail(IMessage message)
        {
            var data = message as RspNewMail;
            RefreshScroll();
            e_mailScroll.MoveToIndex(0);
            GameEvent.SettingContainer.TriggerEvent(SettingEventType.RefreshMailRedPoint);
        }
	}
}

#endif  // [disabled]
