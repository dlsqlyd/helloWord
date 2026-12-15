//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class BattleSkillInfoUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public Image e_qualityInfobgImg; //root/bg/skill_panel/e_quality_infobg_img
		public Image e_IconImg;
		public Image e_qualityBgImg; //root/bg/skill_panel/e_quality_bg_img
		public Image e_typeBgImg; //root/bg/skill_panel/e_quality_bg_img/e_type_bg_img
		public Image e_headImg; //root/bg/skill_panel/e_quality_bg_img/e_head_img
		public TextMeshProUGUI e_nameTxt; //root/bg/skill_panel/e_name_txt
		public Image e_progressValueImg; //root/bg/skill_panel/progressBg/e_progress_value_img
		public TextMeshProUGUI e_progressValueTxt; //root/bg/skill_panel/progressBg/e_progress_value_txt
		public TextMeshProUGUI e_skillEffTitleTxt; //root/bg/line (1)/e_skill_eff_title_txt
		public TextMeshProUGUI e_content1Txt; //root/bg/content/cell1/e_content1_txt
		public TextMeshProUGUI e_content2Txt; //root/bg/content/cell1 (1)/e_content2_txt
		public TextMeshProUGUI e_content3Txt; //root/bg/content/cell1 (2)/e_content3_txt
		public UIClickEvent e_leftBtn; //root/bg/e_left_btn
		public UIClickEvent e_rightBtn; //root/bg/e_right_btn
		public UIClickEvent e_text1Btn;
		public UIClickEvent e_text2Btn;
		public UIClickEvent e_text3Btn;
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_leftBtn.AddClickListener(OnLeftBtn);
			e_rightBtn.AddClickListener(OnRightBtn);
			e_text1Btn.AddClickListener(OnText1Click);
			e_text2Btn.AddClickListener(OnText2Click);
			e_text3Btn.AddClickListener(OnText3Click);
		}
		protected virtual void OnText1Click()
		{}
		protected virtual void OnText2Click()
		{}
		protected virtual void OnText3Click()
		{}
		
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnLeftBtn()
		{
		}
		protected virtual void OnRightBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
