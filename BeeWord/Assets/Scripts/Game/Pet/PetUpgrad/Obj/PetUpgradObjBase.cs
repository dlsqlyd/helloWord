//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PetUpgradObjBase : UIObject
	{
		public TextMeshProUGUI e_maxLvBtnTxt; //root/e_max_lv_btn_txt
		public GameObject e_upgradGo; //root/e_upgrad_go
		public UIClickEvent e_upgradBtn; //root/e_upgrad_go/e_upgrad_btn
		public TextMeshProUGUI e_upgradTxt; //root/e_upgrad_go/e_upgrad_btn/e_upgrad_txt
		public TextMeshProUGUI e_appedTxt; //root/content/inherita_bg/e_apped_txt
		public TextMeshProUGUI e_appedHpTxt; //root/content/inherita_bg/e_apped_hp_txt
		public TextMeshProUGUI e_appedAtkTxt; //root/content/inherita_bg/e_apped_atk_txt
		public TextMeshProUGUI e_appedDefTxt; //root/content/inherita_bg/e_apped_def_txt
		public TextMeshProUGUI e_addTxt; //root/content/inherita_bg/e_add_txt
		public TextMeshProUGUI e_atk3Txt; //root/content/inherita_bg/e_atk3_txt
		public TextMeshProUGUI e_def3Txt; //root/content/inherita_bg/e_def3_txt
		public TextMeshProUGUI e_hp3Txt; //root/content/inherita_bg/e_hp3_txt
		public TextMeshProUGUI e_maxLvTxt; //root/content/lv_bg/content/e_max_lv_txt
		public TextMeshProUGUI e_attendTxt; //root/content/desc_bg/desc_bg/e_attend_txt
		public override void Init()
		{
			e_upgradBtn.AddClickListener(OnUpgradBtn);
		}
		protected virtual void OnUpgradBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
