//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class EquipSynthesisUIBase : BaseUI
	{
		public Image e_bgsImg; //root/content/e_bgs_img
		public GameObject e_bagGo; //root/content/e_bag_go
		public Image e_bottomImg; //root/content/e_bag_go/e_bottom_img
		public TextMeshProUGUI e_bagTxt; //root/content/e_bag_go/e_bag_txt
		public GameObject e_synthesisGo; //root/content/e_synthesis_go
		public Image e_synthesiiBgImg; //root/content/e_synthesis_go/e_synthesii_bg_img
		public Image e_commonAddImg; //root/content/e_synthesis_go/e_common_add_img
		public TextMeshProUGUI e_consumeTxt; //root/content/e_synthesis_go/e_consume_txt
		public TextMeshProUGUI e_equipTxt; //root/content/e_synthesis_go/e_equip_txt
		public Image e_arrowImg; //root/content/e_arrow_img
		public GameObject e_unselectedGo; //root/content/e_unselected_go
		public GameObject e_attriGo; //root/content/e_unselected_go/e_attri_go
		public Image e_bottomImg1; //root/content/e_unselected_go/e_attri_go/e_bottom_img
		public GameObject e_filterTabGo; //root/content/e_unselected_go/e_filter_tab_go
		public GameObject e_tab1Go; //root/content/e_unselected_go/e_filter_tab_go/e_tab1_go
		public UIClickEvent e_selectedBtn; //root/content/e_unselected_go/e_filter_tab_go/e_tab1_go/e_selected_btn
		public TextMeshProUGUI e_allTxt; //root/content/e_unselected_go/e_filter_tab_go/e_tab1_go/e_all_txt
		public UIClickEvent e_filterPart1Btn; //root/content/e_unselected_go/e_filter_tab_go/e_filter_part_1_btn
		public UIClickEvent e_filterPart2Btn; //root/content/e_unselected_go/e_filter_tab_go/e_filter_part_2_btn
		public UIClickEvent e_filterPart3Btn; //root/content/e_unselected_go/e_filter_tab_go/e_filter_part_3_btn
		public UIClickEvent e_filterPart4Btn; //root/content/e_unselected_go/e_filter_tab_go/e_filter_part_4_btn
		public UIClickEvent e_filterPart5Btn; //root/content/e_unselected_go/e_filter_tab_go/e_filter_part_5_btn
		public UIClickEvent e_filterPart6Btn; //root/content/e_unselected_go/e_filter_tab_go/e_filter_part_6_btn
		public TextMeshProUGUI e_equipNoneTxt; //root/content/e_unselected_go/e_equip_none_txt
		public GameObject e_emptySlotsGo; //root/content/e_unselected_go/e_empty_slots_go
		public Image e_emptySlot3Img; //root/content/e_unselected_go/e_empty_slots_go/e_empty_slot_3_img
		public Image e_emptySlot2Img; //root/content/e_unselected_go/e_empty_slots_go/e_empty_slot_2_img
		public Image e_emptySlot1Img; //root/content/e_unselected_go/e_empty_slots_go/e_empty_slot_1_img
		public TextMeshProUGUI e_unknownNameTxt; //root/content/e_unselected_go/e_unknown_name_txt
		public Image e_emptyResultImg; //root/content/e_unselected_go/e_empty_result_img
		public GameObject e_selectedGo; //root/content/e_selected_go
		public GameObject e_btnGo; //root/content/e_selected_go/e_btn_go
		public UIClickEvent e_btn2Btn; //root/content/e_selected_go/e_btn_go/e_btn2_btn
		public TextMeshProUGUI e_btn2Txt; //root/content/e_selected_go/e_btn_go/e_btn2_txt
		public GameObject e_selectedSlotsGo; //root/content/e_selected_go/e_selected_slots_go
		public Image e_selectedSlot4Img; //root/content/e_selected_go/e_selected_slots_go/e_selected_slot_4_img
		public Image e_selectedSlot3Img; //root/content/e_selected_go/e_selected_slots_go/e_selected_slot_3_img
		public Image e_selectedSlot2Img; //root/content/e_selected_go/e_selected_slots_go/e_selected_slot_2_img
		public Image e_selectedSlot1Img; //root/content/e_selected_go/e_selected_slots_go/e_selected_slot_1_img
		public TextMeshProUGUI e_equipnameTxt; //root/content/e_selected_go/e_equipname_txt
		public Image e_resultCardImg; //root/content/e_selected_go/e_result_card_img
		public ScrollRect e_affixUscroll; //root/content/e_selected_go/e_affix_uscroll
		public BaseCell e_affixCell; //root/content/e_selected_go/e_affix_uscroll/Content/e_affix_cell
		public GameObject e_bottomBarGo; //root/content/e_bottom_bar_go
		public Image e_bottomImg2; //root/content/e_bottom_bar_go/e_bottom_img
		public UIClickEvent e_backBtn; //root/content/e_bottom_bar_go/e_back_btn
		public override void Init()
		{
			e_selectedBtn.AddClickListener(OnSelectedBtn);
			e_filterPart1Btn.AddClickListener(OnFilterPart1Btn);
			e_filterPart2Btn.AddClickListener(OnFilterPart2Btn);
			e_filterPart3Btn.AddClickListener(OnFilterPart3Btn);
			e_filterPart4Btn.AddClickListener(OnFilterPart4Btn);
			e_filterPart5Btn.AddClickListener(OnFilterPart5Btn);
			e_filterPart6Btn.AddClickListener(OnFilterPart6Btn);
			e_btn2Btn.AddClickListener(OnBtn2Btn);
			e_backBtn.AddClickListener(OnBackBtn);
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
		protected virtual void OnBtn2Btn()
		{
		}
		protected virtual void OnBackBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class EquipSynthesisUIAffixCellBase : BaseCell
	{
		public Image e_bottomImg; //root/equip_synthesis_ui/content/e_selected_go/e_affix_uscroll/Content/e_affix_cell/e_bottom_img
		public TextMeshProUGUI e_attriTxt; //root/equip_synthesis_ui/content/e_selected_go/e_affix_uscroll/Content/e_affix_cell/e_attri_txt
		public Image e_pointQuality2Img; //root/equip_synthesis_ui/content/e_selected_go/e_affix_uscroll/Content/e_affix_cell/e_point_quality_2_img
		public TextMeshProUGUI e_rankTxt; //root/equip_synthesis_ui/content/e_selected_go/e_affix_uscroll/Content/e_affix_cell/e_point_quality_2_img/e_rank_txt
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
