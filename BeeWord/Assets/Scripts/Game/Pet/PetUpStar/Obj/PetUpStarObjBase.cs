//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PetUpStarObjBase : UIObject
	{
		public TextMeshProUGUI e_appedTxt; //root/inherita_bg/e_apped_txt
		public TextMeshProUGUI e_appedHpTxt; //root/inherita_bg/e_apped_hp_txt
		public TextMeshProUGUI e_appedAtkTxt; //root/inherita_bg/e_apped_atk_txt
		public TextMeshProUGUI e_appedDefTxt; //root/inherita_bg/e_apped_def_txt
		public TextMeshProUGUI e_addTxt; //root/inherita_bg/e_add_txt
		public TextMeshProUGUI e_atk3Txt; //root/inherita_bg/e_atk3_txt
		public TextMeshProUGUI e_def3Txt; //root/inherita_bg/e_def3_txt
		public TextMeshProUGUI e_hp3Txt; //root/inherita_bg/e_hp3_txt
		public GameObject e_starGo; //root/limit_bg/e_star_go
		public TextMeshProUGUI e_unlockLvTxt; //root/limit_bg/e_unlock_lv_txt
		public TextMeshProUGUI e_limit1LvTxt; //root/limit_bg/lv/e_limit1_lv_txt
		public TextMeshProUGUI e_naturalAttrTxt; //root/attr_bg/e_natural_attr_txt
		public UIClickEvent e_allAttrBtn; //root/attr_bg/e_all_attr_btn
		public TextMeshProUGUI e_attrTipsTxt; //root/attr_bg/e_attr_tips_txt
		public TextMeshProUGUI e_maxStarTxt; //root/e_max_star_txt
		public GameObject e_upStarGo; //root/e_up_star_go
		public UIClickEvent e_upStarBtn; //root/e_up_star_go/e_up_star_btn
		public TextMeshProUGUI e_upStarTxt; //root/e_up_star_go/e_up_star_btn/e_up_star_txt
		public override void Init()
		{
			e_allAttrBtn.AddClickListener(OnAllAttrBtn);
			e_upStarBtn.AddClickListener(OnUpStarBtn);
		}
		protected virtual void OnAllAttrBtn()
		{
		}
		protected virtual void OnUpStarBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
