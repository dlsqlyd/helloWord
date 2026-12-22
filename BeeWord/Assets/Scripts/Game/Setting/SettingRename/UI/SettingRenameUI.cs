#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
 using System.Text;
using Slot.Config;
using Slot.Data;
using SP.Framework;
using TMPro;
using UnityEngine.UIElements;

namespace Slot.Game
{
	public class SettingRenameUI : SettingRenameUIBase
	{
		public override bool FullScreen => false;

		public TMP_InputField inputField;
		public CommonRes2Obj costObj;

		private int renameConsume;

		public override void Init()
		{
			base.Init();
			renameConsume = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.rename_consume).Value;
		}

		public override void Refresh()
		{
			base.Refresh();
			RefreshText();
			RefreshCost();
		}

		private void RefreshText()
		{
			e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips16);
			e_confirmBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips17);
			e_placeHolderTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfHerolist29);
			e_cancelBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCancel);
			e_freeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConSettingTips18);
		}

		private void RefreshCost()
		{
			inputField.text = string.Empty;
			e_confirmBtn.gameObject.SetActive(!DataCenter.RoleData.FirstRename);
			e_freeBtn.gameObject.SetActive(DataCenter.RoleData.FirstRename);
			costObj.gameObject.SetActive(!DataCenter.RoleData.FirstRename);
			if (!DataCenter.RoleData.FirstRename)
			{
				var ownCount = DataCenter.BagData.GetItemNum(ItemConst.DiamondId); 
				costObj.SetData(ItemConst.DiamondId,ownCount, renameConsume, false);
			}
		}

		protected override void OnFreeBtn()
		{
			if (!DataCenter.RoleData.FirstRename && DataCenter.BagData.GetItemNum(ItemConst.DiamondId) < renameConsume)
			{
				// GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquip29));
				return;
			}

			string newName = inputField.text;
			if (string.IsNullOrEmpty(newName))
			{
				GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSettingTips3));
				return;
			}

			int length = Encoding.Default.GetByteCount(newName);
			if (length < 3)
			{
				GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSettingTips3));
				return;
			}

			if (length > 18)
			{
				GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSettingTips3));
				return;
			}

			if (GameUtils.IsRichText(newName))
			{
				GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfChat22));
				return;
			}
			SettingController.Instance.SendChangeName(newName);
			CloseUI();
		}

		protected override void OnConfirmBtn()
		{
			if (!DataCenter.RoleData.FirstRename && DataCenter.BagData.GetItemNum(ItemConst.DiamondId) < renameConsume)
			{
				GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon4));
				return;
			}

			string newName = inputField.text;
			if (string.IsNullOrEmpty(newName))
			{
				GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSettingTips3));
				return;
			}

			int length = Encoding.Default.GetByteCount(newName);
			if (length < 3)
			{
				GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSettingTips3));
				return;
			}

			if (length > 18)
			{
				GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSettingTips3));
				return;
			}

			if (GameUtils.IsRichText(newName))
			{
				GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfChat22));
				return;
			}
			SettingController.Instance.SendChangeName(newName);
			CloseUI();
		}

		protected override void OnCloseBtn()
		{
			CloseUI();
		}

		protected override void OnCancelBtn()
		{
			CloseUI();
		}
	}
}

#endif  // [disabled]
