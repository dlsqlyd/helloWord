//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class EquipHeroObjBase : UIObject
	{
		public Image e_bgsImg; //root/content/e_bgs_img
		public GameObject e_bagGo; //root/content/e_bag_go
		public Image e_bottomImg; //root/content/e_bag_go/e_bottom_img
		public GameObject e_filterTabGo; //root/content/e_bag_go/e_filter_tab_go
		public GameObject e_tab1Go; //root/content/e_bag_go/e_filter_tab_go/e_tab1_go
		public UIClickEvent e_normalBtn; //root/content/e_bag_go/e_filter_tab_go/e_tab1_go/e_normal_btn
		public Image e_partImg; //root/content/e_bag_go/e_filter_tab_go/e_tab1_go/e_part_img
		public UIClickEvent e_selectedBtn; //root/content/e_bag_go/e_filter_tab_go/e_tab1_go/e_selected_btn
		public Image e_partSImg; //root/content/e_bag_go/e_filter_tab_go/e_tab1_go/e_part_s_img
		public TextMeshProUGUI e_allTxt; //root/content/e_bag_go/e_filter_tab_go/e_tab1_go/e_all_txt
		public UIClickEvent e_filterPart1Btn; //root/content/e_bag_go/e_filter_tab_go/e_filter_part_1_btn
		public UIClickEvent e_filterPart2Btn; //root/content/e_bag_go/e_filter_tab_go/e_filter_part_2_btn
		public UIClickEvent e_filterPart3Btn; //root/content/e_bag_go/e_filter_tab_go/e_filter_part_3_btn
		public UIClickEvent e_filterPart4Btn; //root/content/e_bag_go/e_filter_tab_go/e_filter_part_4_btn
		public UIClickEvent e_filterPart5Btn; //root/content/e_bag_go/e_filter_tab_go/e_filter_part_5_btn
		public UIClickEvent e_filterPart6Btn; //root/content/e_bag_go/e_filter_tab_go/e_filter_part_6_btn
		public GameObject e_btn3Go; //root/content/e_bag_go/e_btn3_go
		public UIClickEvent e_commonBtnS2Btn; //root/content/e_bag_go/e_btn3_go/e_common_btn_s2_btn
		public TextMeshProUGUI e_btn3Txt; //root/content/e_bag_go/e_btn3_go/e_btn3_txt
		public Image e_mergeRedImg; //root/content/e_bag_go/e_btn3_go/e_merge_red_img
		public TextMeshProUGUI e_bagTxt; //root/content/e_bag_go/e_bag_txt
		public GameObject e_btn2Go; //root/content/e_btn2_go
		public UIClickEvent e_commonBtn1Btn; //root/content/e_btn2_go/e_common_btn_1_btn
		public TextMeshProUGUI e_btn2Txt; //root/content/e_btn2_go/e_btn2_txt
		public GameObject e_btn1Go; //root/content/e_btn1_go
		public UIClickEvent e_commonBtn3Btn; //root/content/e_btn1_go/e_common_btn_3_btn
		public TextMeshProUGUI e_btn1Txt; //root/content/e_btn1_go/e_btn1_txt
		public GameObject e_equipGo; //root/content/e_equip_go
		public GameObject e_equip6Go; //root/content/e_equip_go/e_equip_6_go
		public GameObject e_equip5Go; //root/content/e_equip_go/e_equip_5_go
		public GameObject e_equip4Go; //root/content/e_equip_go/e_equip_4_go
		public GameObject e_equip3Go; //root/content/e_equip_go/e_equip_3_go
		public GameObject e_equip2Go; //root/content/e_equip_go/e_equip_2_go
		public GameObject e_equip1Go; //root/content/e_equip_go/e_equip_1_go
		public GameObject e_heroGo; //root/content/e_hero_go
		public Image e_heroImg; //root/content/e_hero_go/e_hero_img
		public GameObject e_typeGo; //root/content/e_hero_go/e_type_go
		public Image e_typeBgImg; //root/content/e_hero_go/e_type_go/e_type_bg_img
		public Image e_type1Img; //root/content/e_hero_go/e_type_go/e_type1_img
		public TextMeshProUGUI e_type1Txt; //root/content/e_hero_go/e_type_go/e_type1_txt
		public TextMeshProUGUI e_heronameTxt; //root/content/e_hero_go/e_heroname_txt
		public UIClickEvent e_arrow2Btn; //root/content/e_arrow_2_btn
		public Image e_leftRedImg; //root/content/e_arrow_2_btn/e_left_red_img
		public Image e_leftUpImg; //root/content/e_arrow_2_btn/e_left_up_img
		public UIClickEvent e_arrow3Btn; //root/content/e_arrow_3_btn
		public Image e_rightRedImg; //root/content/e_arrow_3_btn/e_right_red_img
		public Image e_rightUpImg; //root/content/e_arrow_3_btn/e_right_up_img
		public override void Init()
		{
			e_normalBtn.AddClickListener(OnNormalBtn);
			e_selectedBtn.AddClickListener(OnSelectedBtn);
			e_filterPart1Btn.AddClickListener(OnFilterPart1Btn);
			e_filterPart2Btn.AddClickListener(OnFilterPart2Btn);
			e_filterPart3Btn.AddClickListener(OnFilterPart3Btn);
			e_filterPart4Btn.AddClickListener(OnFilterPart4Btn);
			e_filterPart5Btn.AddClickListener(OnFilterPart5Btn);
			e_filterPart6Btn.AddClickListener(OnFilterPart6Btn);
			e_commonBtnS2Btn.AddClickListener(OnCommonBtnS2Btn);
			e_commonBtn1Btn.AddClickListener(OnCommonBtn1Btn);
			e_commonBtn3Btn.AddClickListener(OnCommonBtn3Btn);
			e_arrow2Btn.AddClickListener(OnArrow2Btn);
			e_arrow3Btn.AddClickListener(OnArrow3Btn);
		}
		protected virtual void OnNormalBtn()
		{
		}
		protected virtual void OnSelectedBtn()
		{
		}
		protected virtual void OnFilterPart1Btn()
		{
		}
		protected virtual void OnFilterPart2Btn()
		{
		}
		protected virtual void OnFilterPart3Btn()
		{
		}
		protected virtual void OnFilterPart4Btn()
		{
		}
		protected virtual void OnFilterPart5Btn()
		{
		}
		protected virtual void OnFilterPart6Btn()
		{
		}
		protected virtual void OnCommonBtnS2Btn()
		{
		}
		protected virtual void OnCommonBtn1Btn()
		{
		}
		protected virtual void OnCommonBtn3Btn()
		{
		}
		protected virtual void OnArrow2Btn()
		{
		}
		protected virtual void OnArrow3Btn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
