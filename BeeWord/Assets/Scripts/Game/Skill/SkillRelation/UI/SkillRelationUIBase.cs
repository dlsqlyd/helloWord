//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SkillRelationUIBase : BaseUI
	{
		public TextMeshProUGUI e_titleTxt; //root/bg/e_title_txt
		public TextMeshProUGUI e_tipTxt; //root/bg/e_tip_txt
		public Image e_typeIconImg; //root/bg/line/e_type_icon_img
		public TextMeshProUGUI e_typeNameTxt; //root/bg/line/e_type_icon_img/e_type_name_txt
		public RectTransform e_arrowRtf; //root/bg/content/e_arrow_rtf
		public TextMeshProUGUI e_content1Txt; //root/bg/content/cell1/e_content1_txt
		public TextMeshProUGUI e_content2Txt; //root/bg/content/cell2/e_content2_txt
		public TextMeshProUGUI e_content1Txt1; //root/bg/content/cell3/e_content1_txt
		public UIClickEvent e_type1Btn; //root/bg/click_panel/type_bg/e_type1_btn
		public UIClickEvent e_type2Btn; //root/bg/click_panel/type_bg/e_type2_btn
		public UIClickEvent e_type3Btn; //root/bg/click_panel/type_bg/e_type3_btn
		public UIClickEvent e_type4Btn; //root/bg/click_panel/type_bg/e_type4_btn
		public UIClickEvent e_type5Btn; //root/bg/click_panel/type_bg/e_type5_btn
		public UIClickEvent e_closeBtn;
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_type1Btn.AddClickListener(OnType1Btn);
			e_type2Btn.AddClickListener(OnType2Btn);
			e_type3Btn.AddClickListener(OnType3Btn);
			e_type4Btn.AddClickListener(OnType4Btn);
			e_type5Btn.AddClickListener(OnType5Btn);
		}
		protected virtual void OnType1Btn()
		{
		}
		protected virtual void OnType2Btn()
		{
		}
		protected virtual void OnType3Btn()
		{
		}
		protected virtual void OnType4Btn()
		{
		}
		protected virtual void OnType5Btn()
		{
		}
		public override void Refresh()
		{
		}
		protected virtual void OnCloseBtn()
		{
		}

	}
}
