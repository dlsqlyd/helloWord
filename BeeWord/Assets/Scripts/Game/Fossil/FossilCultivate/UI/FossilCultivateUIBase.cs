//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class FossilCultivateUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/bg/e_title_txt
		public TextMeshProUGUI e_baseAttrTitleTxt; //root/content/bg/base_attr_node/title_bg/e_base_attr_title_txt
		public RectTransform e_baseAttrLayoutRtf; //root/content/bg/base_attr_node/e_base_attr_layout_rtf
		public TextMeshProUGUI e_extraAttrTitleTxt; //root/content/bg/extra_attr_node/title_bg/e_extra_attr_title_txt
		public RectTransform e_extraAttrLayoutRtf; //root/content/bg/extra_attr_node/e_extra_attr_layout_rtf
		public TextMeshProUGUI e_extra1Txt; //root/content/bg/extra_attr_node/e_extra_attr_layout_rtf/e_extra_1_txt
		public TextMeshProUGUI e_extra2Txt; //root/content/bg/extra_attr_node/e_extra_attr_layout_rtf/e_extra_2_txt
		public TextMeshProUGUI e_maxStarTxt; //root/content/bg/bottom_node_go/e_max_star_txt
		public TextMeshProUGUI e_maxLvTxt; //root/content/bg/bottom_node_go/e_max_lv_txt
		public GameObject e_upgradeGo; //root/content/bg/bottom_node_go/e_upgrade_go
		public UIClickEvent e_upgradeBtn; //root/content/bg/bottom_node_go/e_upgrade_go/upgrade_btn/e_upgrade_btn
		public TextMeshProUGUI e_upgradeBtnTxt; //root/content/bg/bottom_node_go/e_upgrade_go/upgrade_btn/e_upgrade_btn/e_upgrade_btn_txt
		public GameObject e_shadowGo; //root/content/bg/bottom_node_go/e_shadow_go
		public Image e_sliderImg; //root/content/bg/bottom_node_go/e_shadow_go/shadow_node/slider_bg/e_slider_img
		public TextMeshProUGUI e_sliderNumTxt; //root/content/bg/bottom_node_go/e_shadow_go/shadow_node/slider_bg/e_slider_num_txt
		public UIClickEvent e_synthesisBtn; //root/content/bg/bottom_node_go/e_shadow_go/synthesis_btn/e_synthesis_btn
		public TextMeshProUGUI e_synthesisBtnTxt; //root/content/bg/bottom_node_go/e_shadow_go/synthesis_btn/e_synthesis_btn/e_synthesis_btn_txt
		public UIClickEvent e_upStarBtn; //root/content/bg/bottom_node_go/e_shadow_go/upStar_btn/e_upStar_btn
		public TextMeshProUGUI e_upStarBtnTxt; //root/content/bg/bottom_node_go/e_shadow_go/upStar_btn/e_upStar_btn/e_upStar_btn_txt
		public GameObject e_tabsNodeGo; //root/content/bg/e_tabs_node_go
		public GameObject e_upStarNormalBgGo; //root/content/bg/e_tabs_node_go/upStar_tab/e_upStar_normal_bg_go
		public GameObject e_upStarLightBgGo; //root/content/bg/e_tabs_node_go/upStar_tab/e_upStar_light_bg_go
		public TextMeshProUGUI e_upStarTabBtnTxt; //root/content/bg/e_tabs_node_go/upStar_tab/e_upStar_tab_btn_txt
		public GameObject e_upStarRedPointGo; //root/content/bg/e_tabs_node_go/upStar_tab/e_upStar_red_point_go
		public UIClickEvent e_upStarClickBtn; //root/content/bg/e_tabs_node_go/upStar_tab/e_upStar_click_btn
		public GameObject e_upLevelNormalBgGo; //root/content/bg/e_tabs_node_go/upLevel_tab/e_upLevel_normal_bg_go
		public GameObject e_upLevelLightBgGo; //root/content/bg/e_tabs_node_go/upLevel_tab/e_upLevel_light_bg_go
		public TextMeshProUGUI e_upLevelTabBtnTxt; //root/content/bg/e_tabs_node_go/upLevel_tab/e_upLevel_tab_btn_txt
		public GameObject e_upLevelRedPointGo; //root/content/bg/e_tabs_node_go/upLevel_tab/e_upLevel_red_point_go
		public UIClickEvent e_upLevelClickBtn; //root/content/bg/e_tabs_node_go/upLevel_tab/e_upLevel_click_btn
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_upgradeBtn.AddClickListener(OnUpgradeBtn);
			e_synthesisBtn.AddClickListener(OnSynthesisBtn);
			e_upStarBtn.AddClickListener(OnUpStarBtn);
			e_upStarClickBtn.AddClickListener(OnUpStarClickBtn);
			e_upLevelClickBtn.AddClickListener(OnUpLevelClickBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnUpgradeBtn()
		{
		}
		protected virtual void OnSynthesisBtn()
		{
		}
		protected virtual void OnUpStarBtn()
		{
		}
		protected virtual void OnUpStarClickBtn()
		{
		}
		protected virtual void OnUpLevelClickBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
