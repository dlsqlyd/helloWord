//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class EquipInfoUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/content/e_close_btn
		public Image e_bottomImg; //root/content/panel/e_bottom_img
		public Image e_equipbgImg; //root/content/panel/e_equipbg_img
		public GameObject e_typeGo; //root/content/panel/e_equipbg_img/e_type_go
		public Image e_typeBgImg; //root/content/panel/e_equipbg_img/e_type_go/e_type_bg_img
		public Image e_type1Img; //root/content/panel/e_equipbg_img/e_type_go/e_type1_img
		public TextMeshProUGUI e_type1Txt; //root/content/panel/e_equipbg_img/e_type_go/e_type1_txt
		public TextMeshProUGUI e_recommendTxt; //root/content/panel/e_equipbg_img/e_recommend_txt
		public TextMeshProUGUI e_equipnameTxt; //root/content/panel/e_equipbg_img/e_equipname_txt
		public GameObject e_equip1Go; //root/content/panel/e_equipbg_img/e_equip_1_go
		public GameObject e_btnGo; //root/content/panel/e_equipbg_img/e_btn_go
		public UIClickEvent e_btnS3Btn; //root/content/panel/e_equipbg_img/e_btn_go/e_btn_s3_btn
		public TextMeshProUGUI e_btn4Txt; //root/content/panel/e_equipbg_img/e_btn_go/e_btn4_txt
		public UIClickEvent e_resetBtn; //root/content/panel/e_equipbg_img/e_reset_btn
		public GameObject e_attriGo; //root/content/panel/e_attri_go
		public TextMeshProUGUI e_attriTitleTxt; //root/content/panel/e_attri_go/Title/e_attri_title_txt
		public ScrollRect e_attrUscroll; //root/content/panel/e_attri_go/e_attr_uscroll
		public BaseCell e_attrCell; //root/content/panel/e_attri_go/e_attr_uscroll/Content/e_attr_cell
		public GameObject e_qualityEntriesGo; //root/content/panel/e_quality_entries_go
		public GameObject e_titleGo; //root/content/panel/e_quality_entries_go/e_title_go
		public Image e_titlebgImg; //root/content/panel/e_quality_entries_go/e_title_go/e_titlebg_img
		public TextMeshProUGUI e_titleTxt; //root/content/panel/e_quality_entries_go/e_title_go/e_title_txt
		public ScrollRect e_affixUscroll; //root/content/panel/e_quality_entries_go/e_affix_uscroll
		public BaseCell e_affixCell; //root/content/panel/e_quality_entries_go/e_affix_uscroll/Content/FirstSixRows/e_affix_cell
		public RectTransform e_affixOverflowRtf; //root/content/panel/e_quality_entries_go/e_affix_uscroll/Content/e_affix_overflow_rtf
		public GameObject e_actionsGo; //root/content/panel/e_actions_go
		public GameObject e_btn1Go; //root/content/panel/e_actions_go/e_btn1_go
		public UIClickEvent e_btn2Btn; //root/content/panel/e_actions_go/e_btn1_go/e_btn2_btn
		public TextMeshProUGUI e_btn2Txt; //root/content/panel/e_actions_go/e_btn1_go/e_btn2_txt
		public Image e_redImg; //root/content/panel/e_actions_go/e_btn1_go/e_red_img
		public GameObject e_btn2Go; //root/content/panel/e_actions_go/e_btn2_go
		public UIClickEvent e_btn3Btn; //root/content/panel/e_actions_go/e_btn2_go/e_btn3_btn
		public TextMeshProUGUI e_btn1Txt; //root/content/panel/e_actions_go/e_btn2_go/e_btn1_txt
		public Image e_upgradeRedImg; //root/content/panel/e_actions_go/e_btn2_go/e_upgrade_red_img
		public GameObject e_btn3Go; //root/content/panel/e_actions_go/e_btn3_go
		public UIClickEvent e_btn1Btn; //root/content/panel/e_actions_go/e_btn3_go/e_btn1_btn
		public TextMeshProUGUI e_btn1Txt1; //root/content/panel/e_actions_go/e_btn3_go/e_btn1_txt
		public UIClickEvent e_arrow2Btn; //root/content/e_arrow_2_btn
		public UIClickEvent e_arrow3Btn; //root/content/e_arrow_3_btn
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_btnS3Btn.AddClickListener(OnBtnS3Btn);
			e_resetBtn.AddClickListener(OnResetBtn);
			e_btn2Btn.AddClickListener(OnBtn2Btn);
			e_btn3Btn.AddClickListener(OnBtn3Btn);
			e_btn1Btn.AddClickListener(OnBtn1Btn);
			e_arrow2Btn.AddClickListener(OnArrow2Btn);
			e_arrow3Btn.AddClickListener(OnArrow3Btn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnBtnS3Btn()
		{
		}
		protected virtual void OnResetBtn()
		{
		}
		protected virtual void OnBtn2Btn()
		{
		}
		protected virtual void OnBtn3Btn()
		{
		}
		protected virtual void OnBtn1Btn()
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
	public class EquipInfoUIAttrCellBase : BaseCell
	{
		public Image e_baseAttriBgImg; //root/equip_info_ui/content/panel/e_attri_go/e_attr_uscroll/Content/e_attr_cell/e_base_attri_bg_img
		public TextMeshProUGUI e_attriNumberTxt; //root/equip_info_ui/content/panel/e_attri_go/e_attr_uscroll/Content/e_attr_cell/e_attri_number_txt
		public TextMeshProUGUI e_baseAttriTxt; //root/equip_info_ui/content/panel/e_attri_go/e_attr_uscroll/Content/e_attr_cell/e_base_attri_txt
		public Image e_attriIconImg; //root/equip_info_ui/content/panel/e_attri_go/e_attr_uscroll/Content/e_attr_cell/e_attri_icon_img
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
	public class EquipInfoUIAffixCellBase : BaseCell
	{
		public Image e_attriBgLockImg; //root/equip_info_ui/content/panel/e_quality_entries_go/e_affix_uscroll/Content/FirstSixRows/e_affix_cell/e_attri_bg_lock_img
		public Image e_commonIconLockImg; //root/equip_info_ui/content/panel/e_quality_entries_go/e_affix_uscroll/Content/FirstSixRows/e_affix_cell/e_common_icon_lock_img
		public Image e_attriBgImg; //root/equip_info_ui/content/panel/e_quality_entries_go/e_affix_uscroll/Content/FirstSixRows/e_affix_cell/e_attri_bg_img
		public TextMeshProUGUI e_attriTxt; //root/equip_info_ui/content/panel/e_quality_entries_go/e_affix_uscroll/Content/FirstSixRows/e_affix_cell/e_attri_txt
		public Image e_pointQuality1Img; //root/equip_info_ui/content/panel/e_quality_entries_go/e_affix_uscroll/Content/FirstSixRows/e_affix_cell/e_point_quality_1_img
		public TextMeshProUGUI e_rankTxt; //root/equip_info_ui/content/panel/e_quality_entries_go/e_affix_uscroll/Content/FirstSixRows/e_affix_cell/e_point_quality_1_img/e_rank_txt
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
