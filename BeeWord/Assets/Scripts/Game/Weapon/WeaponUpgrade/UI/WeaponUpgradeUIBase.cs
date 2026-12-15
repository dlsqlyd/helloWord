//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class WeaponUpgradeUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/e_title_txt
		public UIClickEvent e_leftBtn; //root/content/e_left_btn
		public UIClickEvent e_rightBtn; //root/content/e_right_btn
		public TextMeshProUGUI e_attrTitleTxt; //root/content/e_attr_title_txt
		public ScrollRect e_uscroll; //root/content/e_uscroll
		public TextMeshProUGUI e_fullLevelTxt; //root/content/e_full_level_txt
		public TextMeshProUGUI e_lockTipsTxt; //root/content/e_lock_tips_txt
		public UIClickEvent e_upgradeBtn; //root/content/e_upgrade_btn
		public TextMeshProUGUI e_upgradeBtnTxt; //root/content/e_upgrade_btn/e_upgrade_btn_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_leftBtn.AddClickListener(OnLeftBtn);
			e_rightBtn.AddClickListener(OnRightBtn);
			e_upgradeBtn.AddClickListener(OnUpgradeBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnLeftBtn()
		{
		}
		protected virtual void OnRightBtn()
		{
		}
		protected virtual void OnUpgradeBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
