using System;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PetResetConfirmUI : PetResetConfirmUIBase
	{
		public override bool FullScreen => false;
		public CommonRes1Obj commonRes1Obj;
		public CommonItemObj commonItemObj;
		private PetEntity _petEntity;
		public override void Refresh()
		{
			base.Refresh();
			_petEntity = (PetEntity)uiParams[0]; 
		}

		public override void LanguageChange()
		{
			// e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPartner18);
			// e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPartner19); 
			e_confirmTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfOk);
			e_cancelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCancel);
			int count = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_reset_cost).Value;
			int lvCount = 0;
			for(int i=1;i<=_petEntity.Lv;i++)
			{
				PartnerUpgradeCfg upgradeCfg = ConfigCenter.PartnerUpgradeCfgColl.GetDataById(i);
				lvCount += upgradeCfg.PartnerLvupCost;
			}
			commonItemObj.SetParentUI(this);
			commonRes1Obj.SetData(ItemConst.DiamondId,count);
			commonItemObj.SetData(RewardType.Item,ItemConst.TrainPoint,lvCount);
		}

		protected override void OnConfirmBtn()
		{
			int count = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_reset_cost).Value;
			long nowCount = DataCenter.BagData.GetItemNum(ItemConst.DiamondId);
			if(nowCount < count)
			{
				ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfEquip29"));
				return;
			}
			PetController.Instance.SendResetPet(_petEntity.CfgId);
			CloseUI();
		}

		protected override void OnCancelBtn()
		{
			
			CloseUI();
		}

		protected override void OnCloseBtn()
		{
			CloseUI();
		}
	}
}
