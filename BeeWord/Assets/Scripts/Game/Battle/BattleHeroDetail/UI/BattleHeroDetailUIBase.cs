//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class BattleHeroDetailUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public RectTransform e_panelRtf; //root/e_panel_rtf
		public Image e_headerQualityImg; //root/e_panel_rtf/e_header_quality_img
		public Image e_heroQualityBottomImg; //root/e_panel_rtf/e_header_quality_img/hero_preview/e_hero_quality_bottom_img
		public RectTransform e_heroPreviewRtf; //root/e_panel_rtf/e_header_quality_img/hero_preview/e_hero_preview_rtf
		public Image e_professionImg; //root/e_panel_rtf/e_header_quality_img/e_profession_img
		public TextMeshProUGUI e_nameTxt; //root/e_panel_rtf/e_header_quality_img/e_name_txt
		public TextMeshProUGUI e_attrRateTxt; //root/e_panel_rtf/e_header_quality_img/rate_bg/e_attr_rate_txt
		public TextMeshProUGUI e_starTxt; //root/e_panel_rtf/e_header_quality_img/star/e_star_txt
		public TextMeshProUGUI e_baseAttrTitleTxt; //root/e_panel_rtf/attributes/e_base_attr_title_txt
		public RectTransform e_baseAttrContentRtf; //root/e_panel_rtf/attributes/e_base_attr_content_rtf
		public TextMeshProUGUI e_otherAttrTitleTxt; //root/e_panel_rtf/attributes/e_other_attr_title_txt
		public RectTransform e_otherAttrContentRtf; //root/e_panel_rtf/attributes/e_other_attr_content_rtf
		public TextMeshProUGUI e_skillTitleTxt; //root/e_panel_rtf/skill_title_bg/e_skill_title_txt
		public ScrollRect e_skillUscroll; //root/e_panel_rtf/e_skill_uscroll
		public RectTransform e_skillContentRtf; //root/e_panel_rtf/e_skill_uscroll/viewport/e_skill_content_rtf
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
