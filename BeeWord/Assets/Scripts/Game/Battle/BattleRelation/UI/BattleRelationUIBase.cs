//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class BattleRelationUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/e_title_txt
		public TextMeshProUGUI e_tipTxt; //root/bg/e_tip_txt
		public Image e_typeIconImg; //root/bg/line/e_type_icon_img
		public TextMeshProUGUI e_typeNameTxt; //root/bg/line/e_type_icon_img/e_type_name_txt
		public TextMeshProUGUI e_skillTitleTxt; //root/bg/content/skill_bg/e_skill_title_txt
		public TextMeshProUGUI e_skillNumTxt; //root/bg/content/skill_bg/e_skill_num_txt
		public Image e_flag1Img; //root/bg/content/cell1/e_flag1_img
		public TextMeshProUGUI e_number1Txt; //root/bg/content/cell1/e_number1_txt
		public TextMeshProUGUI e_content1Txt; //root/bg/content/cell1/e_content1_txt
		public Image e_flag2Img; //root/bg/content/cell2/e_flag2_img
		public TextMeshProUGUI e_number2Txt; //root/bg/content/cell2/e_number2_txt
		public TextMeshProUGUI e_content2Txt; //root/bg/content/cell2/e_content2_txt
		public Image e_flag3Img; //root/bg/content/cell3/e_flag3_img
		public TextMeshProUGUI e_number3Txt; //root/bg/content/cell3/e_number3_txt
		public TextMeshProUGUI e_content3Txt; //root/bg/content/cell3/e_content3_txt
		public REScrollRectBase e_scroll; //root/bg/content/e_scroll
		public UIClickEvent e_type1Btn; //root/bg/click_panel/type_bg/e_type1_btn
		public UIClickEvent e_type2Btn; //root/bg/click_panel/type_bg/e_type2_btn
		public UIClickEvent e_type3Btn; //root/bg/click_panel/type_bg/e_type3_btn
		public UIClickEvent e_type4Btn; //root/bg/click_panel/type_bg/e_type4_btn
		public UIClickEvent e_type5Btn; //root/bg/click_panel/type_bg/e_type5_btn

		public TextMeshProUGUI e_number1NoActiveTxt; //
		public TextMeshProUGUI e_content1NoActiveTxt; //
		public TextMeshProUGUI e_number2NoActiveTxt; //
		public TextMeshProUGUI e_content2NoActiveTxt; //
		public TextMeshProUGUI e_number3NoActiveTxt; //
		public TextMeshProUGUI e_content3NoActiveTxt; //
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_type1Btn.AddClickListener(OnType1Btn);
			e_type2Btn.AddClickListener(OnType2Btn);
			e_type3Btn.AddClickListener(OnType3Btn);
			e_type4Btn.AddClickListener(OnType4Btn);
			e_type5Btn.AddClickListener(OnType5Btn);
			e_scroll.SetOnInstantiateCellAction(OnScrollInit);
			e_scroll.SetRefreshAction(OnScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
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
		protected virtual void OnScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class BattleRelationUICellBase : BaseCell
	{
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
