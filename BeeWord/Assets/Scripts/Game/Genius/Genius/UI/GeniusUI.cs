using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Data;

namespace Slot.Game
{
	public class GeniusUI : GeniusUIBase
	{
		IReadOnlyList<TalentAttributesCfg> list = null;
		// private bool isCloseSelf = false;
		public override void Init()
        {
			base.Init();
        }

        public override void Refresh()
        {
			// isCloseSelf = false;
			list = ConfigCenter.TalentAttributesCfgColl.DataItems;
			int count = list.Count;	
			e_geniusScroll.RefillCells(count);
			RefreshLan();
        }

        protected override void OnCloseBtn()
        {
			CloseUI();
			DataCenter.GeniusData.ClearCopyData();
        }

		protected override void OnSaveBtn()
		{
			// CloseUI();
			// isCloseSelf = true;
			GeniusController.Instance.SendReqTalentAttrSetting(DataCenter.GeniusData.GetCopyData(), false);
		}

		protected override void OnRefreshBtn()
		{
			// var tipsData = new CommonTipsPopUI.TipsData()
			// {
			// 	Title = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips),
			// 	Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalent12),
			// 	OkCall = () =>
			// 	{
			// 		DataCenter.GeniusData.ClearCopyData();
			// 		GeniusController.Instance.SendReqTalentAttrSetting(DataCenter.GeniusData.GetCopyData(), true);
			// 	},
			// 	CancelCall = () =>
			// 	{
			// 	},
			// };
			// CommonPopUIController.Instance.OpenTips(tipsData);

		}

		protected override void OnGeniusScrollInit(BaseCell baseCell)
		{
			var cell = baseCell as GeniusUIGeniusCell;
			cell.SetParentUI(this);
			cell.Init();
		}

		protected override void OnGeniusScrollRefresh(int idx, BaseCell baseCell)
		{
			TalentAttributesCfg cfg = list[idx];	
			var cell = baseCell as GeniusUIGeniusCell;
			cell.Refresh(cfg, idx, this);
		}

		public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTalentAttrSetting, HandleRspTalentAttrSetting);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTalentAttrSetting, HandleRspTalentAttrSetting);
        }

        private void HandleRspTalentAttrSetting(IMessage message)
        {
            var data = message as RspTalentAttrSetting;
            if (data.Status != 0)
            {
                return;
            }
			// if (!isCloseSelf)
				RefreshAllGenius();
        }

		public void RefreshAllGenius()
		{

			REScrollRectCommon scroll = e_geniusScroll as REScrollRectCommon;
			if (scroll != null)
			{
				List<BaseCell> list = scroll.GetAllCells();
				foreach (BaseCell baseCell in list)
				{
					var cell = baseCell as GeniusUIGeniusCell;
					cell.RefreshSelf();
				}
			}
			RefreshLan();
		}

		public void RefreshLan()
		{
			// e_curGeniusTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalent1), DataCenter.GeniusData.GetTotalGeniusNum() - DataCenter.GeniusData.GetUsedGeniusNumInCopy(), DataCenter.GeniusData.GetTotalGeniusNum());
			
			var levelCfg = ConfigCenter.PlayerLevelCfgColl.GetDataById(DataCenter.RoleData.RoleLv + 1);
			if (levelCfg == null)
			{
				e_tipsTxt.gameObject.SetActive(false);
			}
			else
			{
				/*e_tipsTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalent3), DataCenter.RoleData.RoleLv + 1, levelCfg.Reward);*/
			}
			// e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain4);
			// e_saveTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalent4);
			e_refreshBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalent2);
		}

	}
}
