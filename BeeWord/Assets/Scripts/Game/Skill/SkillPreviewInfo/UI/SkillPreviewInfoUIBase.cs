//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SkillPreviewInfoUIBase : BaseUI
	{
		public TextMeshProUGUI e_titleTxt; //root/bg/title_bg/e_title_txt
		public TextMeshProUGUI e_roleAttrTitleTxt; //root/bg/line/e_role_attr_title_txt
		public Image e_attrIconImg; //root/bg/attr_cell/e_attr_icon_img
		public TextMeshProUGUI e_roleAttrNameTxt; //root/bg/attr_cell/e_role_attr_name_txt
		public TextMeshProUGUI e_roleAttrValueTxt; //root/bg/attr_cell/e_role_attr_value_txt
		public TextMeshProUGUI e_skillEffTitleTxt; //root/bg/line (1)/e_skill_eff_title_txt
		public TextMeshProUGUI e_content1Txt; //root/bg/content/cell1/e_content1_txt
		public TextMeshProUGUI e_content1Txt1; //root/bg/content/cell1 (1)/e_content1_txt
		public TextMeshProUGUI e_content3Txt; //root/bg/content/cell1 (2)/e_content3_txt
		public UIClickEvent e_closeBtn;
		public UIClickEvent e_text1Btn;
		public UIClickEvent e_text2Btn;
		public UIClickEvent e_text3Btn;
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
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
		public override void Refresh()
		{
		}

	}
}
