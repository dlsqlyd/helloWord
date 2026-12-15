//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class WeaponMainObjBase : UIObject
	{
		public TextMeshProUGUI e_totalLevelTitleTxt; //root/content/total_level_node/e_total_level_title_txt
		public UIClickEvent e_totalLevelDetailBtn; //root/content/total_level_node/e_total_level_detail_btn
		public Image e_totalLevelSliderImg; //root/content/total_level_node/total_level_slider_bg/e_total_level_slider_img
		public TextMeshProUGUI e_totalLevelSliderValueTxt; //root/content/total_level_node/total_level_slider_bg/e_total_level_slider_value_txt
		public TextMeshProUGUI e_totalLevelTxt; //root/content/total_level_node/total_level_slider_bg/level_bg/e_total_level_txt
		public TextMeshProUGUI e_weaponWearAttrTitleTxt; //root/content/weapon_detail_node/e_weapon_wear_attr_title_txt
		public ScrollRect e_wearAttrUscroll; //root/content/weapon_detail_node/e_wear_attr_uscroll
		public UIClickEvent e_combineBtn; //root/content/weapon_detail_node/e_combine_btn
		public TextMeshProUGUI e_combineBtnTxt; //root/content/weapon_detail_node/e_combine_btn/e_combine_btn_txt
		public UIClickEvent e_upgradeBtn; //root/content/weapon_detail_node/e_upgrade_btn
		public TextMeshProUGUI e_upgradeBtnTxt; //root/content/weapon_detail_node/e_upgrade_btn/e_upgrade_btn_txt
		public UIClickEvent e_wearBtn; //root/content/weapon_detail_node/e_wear_btn
		public TextMeshProUGUI e_wearBtnTxt; //root/content/weapon_detail_node/e_wear_btn/e_wear_btn_txt
		public TextMeshProUGUI e_weaponListTitleTxt; //root/content/weapon_list_node/title_bg/e_weapon_list_title_txt
		public REScrollRectBase e_weaponScroll; //root/content/weapon_list_node/e_weapon_scroll
		public BaseCell e_cell; //root/content/weapon_list_node/e_weapon_scroll/viewport/content/e_cell
		public UIClickEvent e_oneKeyCombineBtn; //root/content/e_one_key_combine_btn
		public TextMeshProUGUI e_oneKeyCombineBtnTxt; //root/content/e_one_key_combine_btn/e_one_key_combine_btn_txt
		public GameObject e_safeGo; //root/content/e_safe_go
		public UIClickEvent e_infoBtn; //root/content/e_safe_go/e_info_btn
		public TextMeshProUGUI e_titleTxt; //root/content/e_safe_go/title_bg/e_title_txt
		public GameObject e_oneKeyCombineEffectGo; //root/content/e_one_key_combine_effect_go
		public override void Init()
		{
			e_totalLevelDetailBtn.AddClickListener(OnTotalLevelDetailBtn);
			e_combineBtn.AddClickListener(OnCombineBtn);
			e_upgradeBtn.AddClickListener(OnUpgradeBtn);
			e_wearBtn.AddClickListener(OnWearBtn);
			e_oneKeyCombineBtn.AddClickListener(OnOneKeyCombineBtn);
			e_infoBtn.AddClickListener(OnInfoBtn);
			e_weaponScroll.SetOnInstantiateCellAction(OnWeaponScrollInit);
			e_weaponScroll.SetRefreshAction(OnWeaponScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnTotalLevelDetailBtn()
		{
		}
		protected virtual void OnCombineBtn()
		{
		}
		protected virtual void OnUpgradeBtn()
		{
		}
		protected virtual void OnWearBtn()
		{
		}
		protected virtual void OnOneKeyCombineBtn()
		{
		}
		protected virtual void OnInfoBtn()
		{
		}
		protected virtual void OnWeaponScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnWeaponScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class WeaponMainObjCellBase : BaseCell
	{
		public Image e_sliderImg; //root/weapon_main_obj/content/weapon_list_node/e_weapon_scroll/viewport/content/e_cell/slider_bg/e_slider_img
		public TextMeshProUGUI e_sliderValueTxt; //root/weapon_main_obj/content/weapon_list_node/e_weapon_scroll/viewport/content/e_cell/slider_bg/e_slider_value_txt
		public GameObject e_lockGo; //root/weapon_main_obj/content/weapon_list_node/e_weapon_scroll/viewport/content/e_cell/e_lock_go
		public GameObject e_wearedGo; //root/weapon_main_obj/content/weapon_list_node/e_weapon_scroll/viewport/content/e_cell/e_weared_go
		public GameObject e_chooseGo; //root/weapon_main_obj/content/weapon_list_node/e_weapon_scroll/viewport/content/e_cell/e_choose_go
		public GameObject e_redPointGo; //root/weapon_main_obj/content/weapon_list_node/e_weapon_scroll/viewport/content/e_cell/e_red_point_go
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
