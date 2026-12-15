//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SoulGearEquipingObjBase : UIObject
	{
		public Image e_qltImg; //root/qlt_img/e_qlt_img
		public GameObject e_titleGo; //root/qlt_img/e_qlt_img/conetnt/e_title_go
		public TextMeshProUGUI e_titleTxt; //root/qlt_img/e_qlt_img/conetnt/e_title_go/e_title_txt
		public GameObject e_soulGearGo; //root/qlt_img/e_qlt_img/conetnt/e_soul_gear_go
		public TextMeshProUGUI e_nameLvTxt; //root/qlt_img/e_qlt_img/conetnt/e_soul_gear_go/e_name_lv_txt
		public GameObject e_equipGo; //root/qlt_img/e_qlt_img/conetnt/e_soul_gear_go/e_equip_go
		public TextMeshProUGUI e_equipSoulTxt; //root/qlt_img/e_qlt_img/conetnt/e_soul_gear_go/e_equip_go/e_equip_soul_txt
		public TextMeshProUGUI e_lvTxt; //root/qlt_img/e_qlt_img/conetnt/e_soul_gear_go/e_lv_txt
		public TextMeshProUGUI e_nameTxt; //root/qlt_img/e_qlt_img/conetnt/e_soul_gear_go/e_name_txt
		public TextMeshProUGUI e_mainAttrTxt; //root/qlt_img/e_qlt_img/conetnt/e_soul_gear_go/e_main_attr_txt
		public TextMeshProUGUI e_mainAttrValTxt; //root/qlt_img/e_qlt_img/conetnt/e_soul_gear_go/e_main_attr_val_txt
		public Image e_lockImg; //root/qlt_img/e_qlt_img/conetnt/e_soul_gear_go/e_lock_img
		public GameObject e_powerGo; //root/qlt_img/e_qlt_img/conetnt/e_power_go
		public TextMeshProUGUI e_powerTxt; //root/qlt_img/e_qlt_img/conetnt/e_power_go/power_bg/e_power_txt
		public Image e_powerUpImg; //root/qlt_img/e_qlt_img/conetnt/e_power_go/power_bg/e_power_up_img
		public GameObject e_randomAttrGo; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go
		public TextMeshProUGUI e_randomTitleTxt; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/random_title/bg/e_random_title_txt
		public GameObject e_randomAttr1Go; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr1_go
		public TextMeshProUGUI e_randomAttr1NameTxt; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr1_go/e_random_attr1_name_txt
		public TextMeshProUGUI e_randomAttr1ValTxt; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr1_go/e_random_attr1_val_txt
		public Image e_randomAttr1Img; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr1_go/e_random_attr1_img
		public Image e_randomAttr1SliderImg; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr1_go/selide_bg/e_random_attr1_slider_img
		public GameObject e_randomAttr2Go; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr2_go
		public TextMeshProUGUI e_randomAttr2NameTxt; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr2_go/e_random_attr2_name_txt
		public TextMeshProUGUI e_randomAttr2ValTxt; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr2_go/e_random_attr2_val_txt
		public Image e_randomAttr2Img; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr2_go/e_random_attr2_img
		public Image e_randomAttr2SliderImg; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr2_go/selide_bg/e_random_attr2_slider_img
		public GameObject e_randomAttr3Go; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr3_go
		public TextMeshProUGUI e_randomAttr3NameTxt; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr3_go/e_random_attr3_name_txt
		public TextMeshProUGUI e_randomAttr3ValTxt; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr3_go/e_random_attr3_val_txt
		public Image e_randomAttr3Img; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr3_go/e_random_attr3_img
		public Image e_randomAttr3SliderImg; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr3_go/selide_bg/e_random_attr3_slider_img
		public GameObject e_randomAttr4Go; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr4_go
		public TextMeshProUGUI e_randomAttr4NameTxt; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr4_go/e_random_attr4_name_txt
		public TextMeshProUGUI e_randomAttr4ValTxt; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr4_go/e_random_attr4_val_txt
		public Image e_randomAttr4Img; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr4_go/e_random_attr4_img
		public Image e_randomAttr4SliderImg; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr4_go/selide_bg/e_random_attr4_slider_img
		public GameObject e_randomAttr5Go; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr5_go
		public TextMeshProUGUI e_randomAttr5NameTxt; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr5_go/e_random_attr5_name_txt
		public TextMeshProUGUI e_randomAttr5ValTxt; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr5_go/e_random_attr5_val_txt
		public Image e_randomAttr5Img; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr5_go/e_random_attr5_img
		public Image e_randomAttr5SliderImg; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr5_go/selide_bg/e_random_attr5_slider_img
		public GameObject e_randomAttr6Go; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr6_go
		public TextMeshProUGUI e_randomAttr6NameTxt; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr6_go/e_random_attr6_name_txt
		public TextMeshProUGUI e_randomAttr6ValTxt; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr6_go/e_random_attr6_val_txt
		public Image e_randomAttr6Img; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr6_go/e_random_attr6_img
		public Image e_randomAttr6SliderImg; //root/qlt_img/e_qlt_img/conetnt/e_random_attr_go/e_random_attr6_go/selide_bg/e_random_attr6_slider_img
		public GameObject e_suitGo; //root/qlt_img/e_qlt_img/conetnt/e_suit_go
		public TextMeshProUGUI e_suitTitleTxt; //root/qlt_img/e_qlt_img/conetnt/e_suit_go/suits_title/bg/e_suit_title_txt
		public TextMeshProUGUI e_suitNameTxt; //root/qlt_img/e_qlt_img/conetnt/e_suit_go/suit_scroll/Viewport/Content/suit_desc/e_suit_name_txt
		public Image e_suitImg; //root/qlt_img/e_qlt_img/conetnt/e_suit_go/suit_scroll/Viewport/Content/suit_desc/e_suit_name_txt/e_suit_img
		public TextMeshProUGUI e_suitNameNumTxt; //root/qlt_img/e_qlt_img/conetnt/e_suit_go/suit_scroll/Viewport/Content/suit_desc/e_suit_name_num_txt
		public TextMeshProUGUI e_suit1NameTxt; //root/qlt_img/e_qlt_img/conetnt/e_suit_go/suit_scroll/Viewport/Content/suit_go/e_suit1_name_txt
		public TextMeshProUGUI e_suit2NameTxt; //root/qlt_img/e_qlt_img/conetnt/e_suit_go/suit_scroll/Viewport/Content/suit_go/e_suit2_name_txt
		public TextMeshProUGUI e_suit3NameTxt; //root/qlt_img/e_qlt_img/conetnt/e_suit_go/suit_scroll/Viewport/Content/suit_go/e_suit3_name_txt
		public TextMeshProUGUI e_suit4NameTxt; //root/qlt_img/e_qlt_img/conetnt/e_suit_go/suit_scroll/Viewport/Content/suit_go/e_suit4_name_txt
		public TextMeshProUGUI e_suit5NameTxt; //root/qlt_img/e_qlt_img/conetnt/e_suit_go/suit_scroll/Viewport/Content/suit_go/e_suit5_name_txt
		public TextMeshProUGUI e_suit6NameTxt; //root/qlt_img/e_qlt_img/conetnt/e_suit_go/suit_scroll/Viewport/Content/suit_go/e_suit6_name_txt
		public Image e_suitCoop1Img; //root/qlt_img/e_qlt_img/conetnt/e_suit_go/suit_scroll/Viewport/Content/suit_go/e_suit_coop1_img
		public Image e_suitCoop2Img; //root/qlt_img/e_qlt_img/conetnt/e_suit_go/suit_scroll/Viewport/Content/suit_go/e_suit_coop2_img
		public Image e_suitCoop3Img; //root/qlt_img/e_qlt_img/conetnt/e_suit_go/suit_scroll/Viewport/Content/suit_go/e_suit_coop3_img
		public Image e_suitCoop4Img; //root/qlt_img/e_qlt_img/conetnt/e_suit_go/suit_scroll/Viewport/Content/suit_go/e_suit_coop4_img
		public Image e_suitCoop5Img; //root/qlt_img/e_qlt_img/conetnt/e_suit_go/suit_scroll/Viewport/Content/suit_go/e_suit_coop5_img
		public Image e_suitCoop6Img; //root/qlt_img/e_qlt_img/conetnt/e_suit_go/suit_scroll/Viewport/Content/suit_go/e_suit_coop6_img
		public TextMeshProUGUI e_suit2DescTxt; //root/qlt_img/e_qlt_img/conetnt/e_suit_go/suit_scroll/Viewport/Content/e_suit2_desc_txt
		public TextMeshProUGUI e_suit4DescTxt; //root/qlt_img/e_qlt_img/conetnt/e_suit_go/suit_scroll/Viewport/Content/e_suit4_desc_txt
		public TextMeshProUGUI e_suit6DescTxt; //root/qlt_img/e_qlt_img/conetnt/e_suit_go/suit_scroll/Viewport/Content/e_suit6_desc_txt
		public GameObject e_entryGo; //root/qlt_img/e_qlt_img/conetnt/e_entry_go
		public TextMeshProUGUI e_entryTitleTxt; //root/qlt_img/e_qlt_img/conetnt/e_entry_go/entry_title/bg/e_entry_title_txt
		public TextMeshProUGUI e_entryDescTxt; //root/qlt_img/e_qlt_img/conetnt/e_entry_go/e_entry_desc_txt
		public GameObject e_strengGo; //root/qlt_img/e_qlt_img/conetnt/e_streng_go
		public UIClickEvent e_strengBtn; //root/qlt_img/e_qlt_img/conetnt/e_streng_go/e_streng_btn
		public TextMeshProUGUI e_strengTxt; //root/qlt_img/e_qlt_img/conetnt/e_streng_go/e_streng_btn/e_streng_txt
		public TextMeshProUGUI e_maxStrengLvTxt; //root/qlt_img/e_qlt_img/conetnt/e_streng_go/e_max_streng_lv_txt
		public TextMeshProUGUI e_limitStrengLvTxt; //root/qlt_img/e_qlt_img/conetnt/e_streng_go/e_limit_streng_lv_txt
		public GameObject e_refineGo; //root/qlt_img/e_qlt_img/conetnt/e_refine_go
		public UIClickEvent e_refineBtn; //root/qlt_img/e_qlt_img/conetnt/e_refine_go/e_refine_btn
		public TextMeshProUGUI e_refineTxt; //root/qlt_img/e_qlt_img/conetnt/e_refine_go/e_refine_btn/e_refine_txt
		public GameObject e_equipResolveGo; //root/qlt_img/e_qlt_img/conetnt/e_equip_resolve_go
		public UIClickEvent e_equipBtn; //root/qlt_img/e_qlt_img/conetnt/e_equip_resolve_go/e_equip_btn
		public TextMeshProUGUI e_equipTxt; //root/qlt_img/e_qlt_img/conetnt/e_equip_resolve_go/e_equip_btn/e_equip_txt
		public UIClickEvent e_resolveBtn; //root/qlt_img/e_qlt_img/conetnt/e_equip_resolve_go/e_resolve_btn
		public TextMeshProUGUI e_resolveTxt; //root/qlt_img/e_qlt_img/conetnt/e_equip_resolve_go/e_resolve_btn/e_resolve_txt
		public TextMeshProUGUI e_tipsTxt; //root/qlt_img/e_tips_txt
		public override void Init()
		{
			e_strengBtn.AddClickListener(OnStrengBtn);
			e_refineBtn.AddClickListener(OnRefineBtn);
			e_equipBtn.AddClickListener(OnEquipBtn);
			e_resolveBtn.AddClickListener(OnResolveBtn);
		}
		protected virtual void OnStrengBtn()
		{
		}
		protected virtual void OnRefineBtn()
		{
		}
		protected virtual void OnEquipBtn()
		{
		}
		protected virtual void OnResolveBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
