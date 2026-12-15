//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class WeaponCombineUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/e_title_txt
		public TextMeshProUGUI e_curWeaponNameTxt; //root/content/weapons_node/cur_weapon/e_cur_weapon_name_txt
		public Image e_curWeaponSliderImg; //root/content/weapons_node/cur_weapon/slider_bg/e_cur_weapon_slider_img
		public TextMeshProUGUI e_curWeaponSliderValueTxt; //root/content/weapons_node/cur_weapon/slider_bg/e_cur_weapon_slider_value_txt
		public TextMeshProUGUI e_nextWeaponNameTxt; //root/content/weapons_node/next_weapon/e_next_weapon_name_txt
		public Image e_nextWeaponSliderImg; //root/content/weapons_node/next_weapon/slider_bg/e_next_weapon_slider_img
		public TextMeshProUGUI e_nextWeaponSliderValueTxt; //root/content/weapons_node/next_weapon/slider_bg/e_next_weapon_slider_value_txt
		public TextMeshProUGUI e_operateTitleTxt; //root/content/operate_node/e_operate_title_txt
		public TextMeshProUGUI e_operateDescTxt; //root/content/operate_node/e_operate_desc_txt
		public UIClickEvent e_minBtn; //root/content/operate_node/btns_node/e_min_btn
		public UIClickEvent e_reduceBtn; //root/content/operate_node/btns_node/e_reduce_btn
		public UIClickEvent e_addBtn; //root/content/operate_node/btns_node/e_add_btn
		public UIClickEvent e_maxBtn; //root/content/operate_node/btns_node/e_max_btn
		public UIClickEvent e_combineBtn; //root/content/e_combine_btn
		public TextMeshProUGUI e_combineBtnTxt; //root/content/e_combine_btn/e_combine_btn_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_minBtn.AddClickListener(OnMinBtn);
			e_reduceBtn.AddClickListener(OnReduceBtn);
			e_addBtn.AddClickListener(OnAddBtn);
			e_maxBtn.AddClickListener(OnMaxBtn);
			e_combineBtn.AddClickListener(OnCombineBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnMinBtn()
		{
		}
		protected virtual void OnReduceBtn()
		{
		}
		protected virtual void OnAddBtn()
		{
		}
		protected virtual void OnMaxBtn()
		{
		}
		protected virtual void OnCombineBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
