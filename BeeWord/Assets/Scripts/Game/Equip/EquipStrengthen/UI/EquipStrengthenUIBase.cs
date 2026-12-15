//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class EquipStrengthenUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/content/e_close_btn
		public Image e_bottomImg; //root/content/panel/e_bottom_img
		public Image e_equipbgImg; //root/content/panel/equipmentHeader/e_equipbg_img
		public TextMeshProUGUI e_equipnameTxt; //root/content/panel/equipmentHeader/e_equipname_txt
		public GameObject e_equip1Go; //root/content/panel/equipmentHeader/e_equip_1_go
		public GameObject e_levelUpGo; //root/content/panel/e_level_up_go
		public Image e_titlebgImg; //root/content/panel/e_level_up_go/e_titlebg_img
		public TextMeshProUGUI e_level2Txt; //root/content/panel/e_level_up_go/e_level_2_txt
		public Image e_arrowImg; //root/content/panel/e_level_up_go/e_arrow_img
		public TextMeshProUGUI e_level1Txt; //root/content/panel/e_level_up_go/e_level_1_txt
		public GameObject e_attriGo; //root/content/panel/e_attri_go
		public TextMeshProUGUI e_attriTitleTxt; //root/content/panel/e_attri_go/Title/e_attri_title_txt
		public ScrollRect e_attrUscroll; //root/content/panel/e_attri_go/e_attr_uscroll
		public BaseCell e_attrCell; //root/content/panel/e_attri_go/e_attr_uscroll/Content/e_attr_cell
		public GameObject e_btnGo; //root/content/panel/e_btn_go
		public UIClickEvent e_btn3Btn; //root/content/panel/e_btn_go/e_btn3_btn
		public TextMeshProUGUI e_btn1Txt; //root/content/panel/e_btn_go/e_btn1_txt
		public GameObject e_consume1Go; //root/content/panel/e_btn_go/e_consume1_go
		public Image e_consumebgImg; //root/content/panel/e_btn_go/e_consume1_go/e_consumebg_img
		public TextMeshProUGUI e_numberTxt; //root/content/panel/e_btn_go/e_consume1_go/e_number_txt
		public Image e_icon1Img; //root/content/panel/e_btn_go/e_consume1_go/e_icon1_img
		public GameObject e_consume2Go; //root/content/panel/e_btn_go/e_consume2_go
		public Image e_consumebg2Img; //root/content/panel/e_btn_go/e_consume2_go/e_consumebg2_img
		public TextMeshProUGUI e_amount2Txt; //root/content/panel/e_btn_go/e_consume2_go/e_amount2_txt
		public Image e_icon2Img; //root/content/panel/e_btn_go/e_consume2_go/e_icon2_img
		public UIClickEvent e_arrow2Btn; //root/content/e_arrow_2_btn
		public UIClickEvent e_arrow3Btn; //root/content/e_arrow_3_btn
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_btn3Btn.AddClickListener(OnBtn3Btn);
			e_arrow2Btn.AddClickListener(OnArrow2Btn);
			e_arrow3Btn.AddClickListener(OnArrow3Btn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnBtn3Btn()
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
	public class EquipStrengthenUIAttrCellBase : BaseCell
	{
		public Image e_attriBgImg; //root/equip_strengthen_ui/content/panel/e_attri_go/e_attr_uscroll/Content/e_attr_cell/e_attri_bg_img
		public TextMeshProUGUI e_attriNumber2Txt; //root/equip_strengthen_ui/content/panel/e_attri_go/e_attr_uscroll/Content/e_attr_cell/e_attri_number2_txt
		public Image e_arrowImg; //root/equip_strengthen_ui/content/panel/e_attri_go/e_attr_uscroll/Content/e_attr_cell/e_arrow_img
		public TextMeshProUGUI e_attriNumber1Txt; //root/equip_strengthen_ui/content/panel/e_attri_go/e_attr_uscroll/Content/e_attr_cell/e_attri_number1_txt
		public TextMeshProUGUI e_attriTxt; //root/equip_strengthen_ui/content/panel/e_attri_go/e_attr_uscroll/Content/e_attr_cell/e_attri_txt
		public Image e_attriIconImg; //root/equip_strengthen_ui/content/panel/e_attri_go/e_attr_uscroll/Content/e_attr_cell/e_attri_icon_img
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
