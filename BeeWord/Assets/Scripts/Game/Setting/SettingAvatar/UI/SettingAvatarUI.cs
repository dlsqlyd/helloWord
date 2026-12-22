#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Framework;
namespace Slot.Game
{
	public class SettingAvatarUI : SettingAvatarUIBase
	{
		public override bool FullScreen => false;

		public AvatarObj avatarObj;

		private AvatarDataHub avatarData => DataCenter.AvatarData;

		private int curHeadId;
		private List<AvatarDataEntity> avatarEntityInfos;
		private SettingAvatarUIAvatarCell lastCell;

		public override void Init()
		{
			base.Init();
			avatarObj.SetBaseUI(this);
		}

		public override void Refresh()
		{
			base.Refresh();
			RefreshText();

			curHeadId = DataCenter.RoleData.CurRole.Logo;
			RefreshAvatar();
		}

		public override void OnClose()
		{
			base.OnClose();
			
			DataCenter.AvatarData.ResetAvatarNewFlag();
		}

		private void RefreshText()
		{
			e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips15);
			e_confirmTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfOk);
			e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips22);
		}

		private void RefreshAvatar()
		{
			avatarEntityInfos = avatarData.GetAllEntities();
			e_avatarScroll.RefillCells(avatarEntityInfos.Count, 10);
			e_avatarScroll.MoveToIndex(0);
			
			var entity = avatarEntityInfos.Find(e => e.AvatarId == curHeadId);
			OnCellClick(entity);
		}
		
		private void OnCellClick(AvatarDataEntity entity) 
		{
			var cfg = entity.Cfg;
			int id = cfg.Id;
			curHeadId = id;

			avatarObj.Refresh(entity);
			e_confirmBtn.gameObject.SetActive(entity.IsUnLock() && curHeadId != DataCenter.RoleData.CurRole.Logo);
			e_tipsTxt.gameObject.SetActive(!entity.IsUnLock());
		}

		protected override void OnAvatarScrollInit(BaseCell baseCell)
		{
			var cell = baseCell as SettingAvatarUIAvatarCell;
			cell.SetParentUI(this);
			cell.Init();
			cell.e_selectBtn.AddClickListener(() =>
			{
				if (lastCell != null)
				{
					lastCell.e_selectedGo.SetActive(false);
				}
				cell.e_selectedGo.SetActive(true);
				int dataIndex = cell.dataIndex;
				int idx = dataIndex >= avatarEntityInfos.Count ? avatarEntityInfos.Count - 1 : dataIndex;
				var entity = avatarEntityInfos[idx];
				OnCellClick(entity);
				lastCell = cell;
			});
		}

		protected override void OnAvatarScrollRefresh(int dataIndex, BaseCell baseCell)
		{
			var cell = baseCell as SettingAvatarUIAvatarCell;
			int idx = dataIndex >= avatarEntityInfos.Count ? avatarEntityInfos.Count - 1 : dataIndex;
			var entity = avatarEntityInfos[idx];
			cell.Refresh(entity);
			cell.e_selectedGo.SetActive(curHeadId == entity.AvatarId);
			if (curHeadId == entity.AvatarId) lastCell = cell;
		}

		public override void InitEventListener()
		{
			avatarObj.InitEventListener();
			// DataEvent.AvatarContainer.AddListener<int>(AvatarEventType.TimeEnd, OnAvatarTimeEnd);
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspChangeAvatar, HandleRspChangeAvatar);
		}

		public override void RemoveEventListener()
		{
			avatarObj.RemoveEventListener();
			// DataEvent.AvatarContainer.RemoveListener<int>(AvatarEventType.TimeEnd, OnAvatarTimeEnd);
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspChangeAvatar, HandleRspChangeAvatar);
		}
		
		// private void OnAvatarTimeEnd(int avatarId)
		// {
		// 	if (avatarId == curHeadId)
		// 	{
		// 		e_avatarScroll.RefreshAll();
		// 	}
		// }
		
		private void HandleRspChangeAvatar(IMessage message) 
		{
			var data = message as RspChangeAvatar;
			if (data.Status == 0) 
			{
				avatarEntityInfos = avatarData.GetAllEntities();
				curHeadId = DataCenter.RoleData.CurRole.Logo;
				var entity = avatarEntityInfos.Find(e => e.AvatarId == curHeadId);
				e_avatarScroll.RefreshAll();
				OnCellClick(entity);
			} 
			else 
			{
				GameUtils.ShowServerCode(RspGameMsg.RspChangeAvatar, data.Status);
			}
		}

		protected override void OnConfirmBtn()
		{
			if (curHeadId == DataCenter.RoleData.CurRole.Logo) 
			{
				CloseUI();
				return;
			}

			SettingController.Instance.SendChangeHead(curHeadId);
			CloseUI();
		}

		protected override void OnCloseBtn()
		{
			CloseUI();
		}
	}
}

#endif  // [disabled]
