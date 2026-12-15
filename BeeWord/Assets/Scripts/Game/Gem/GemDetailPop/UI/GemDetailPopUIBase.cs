//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GemDetailPopUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/titleBg/e_title_txt
		public TextMeshProUGUI e_equipingTxt; //root/bg/attr_title/e_equiping_txt
		public UIClickEvent e_upgradeBtn; //root/bg/upgrade_btn/e_upgrade_btn
		public TextMeshProUGUI e_upgradeBtnTxt; //root/bg/upgrade_btn/e_upgrade_btn/e_upgrade_btn_txt
		public UIClickEvent e_upgradeGrayBtn; //root/bg/upgrade_gray_btn /e_upgrade_gray_btn
		public TextMeshProUGUI e_upgradeGrayBtnTxt; //root/bg/upgrade_gray_btn /e_upgrade_gray_btn/e_upgrade_gray_btn_txt
		public UIClickEvent e_equipBtn; //root/bg/equip_btn/e_equip_btn
		public TextMeshProUGUI e_equipBtnTxt; //root/bg/equip_btn/e_equip_btn/e_equip_btn_txt
		public TextMeshProUGUI e_tipsTxt; //root/bg/e_tips_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_upgradeBtn.AddClickListener(OnUpgradeBtn);
			e_upgradeGrayBtn.AddClickListener(OnUpgradeGrayBtn);
			e_equipBtn.AddClickListener(OnEquipBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnUpgradeBtn()
		{
		}
		protected virtual void OnUpgradeGrayBtn()
		{
		}
		protected virtual void OnEquipBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
