//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PowerBuyUIBase : BaseUI
	{
		public Image e_bgBlakcImg; //root/content/e_bg_blakc_img
		public Image e_bgImg; //root/content/e_bg_img
		public GameObject e_cell1Go; //root/content/e_cell1_go
		public GameObject e_cell4Go; //root/content/e_cell1_go/e_cell4_go
		public Image e_cellBgImg; //root/content/e_cell1_go/e_cell4_go/e_cell_bg_img
		public GameObject e_goBtnGo; //root/content/e_cell1_go/e_cell4_go/e_go_btn_go
		public UIClickEvent e_btnBlueBtn; //root/content/e_cell1_go/e_cell4_go/e_go_btn_go/e_btn_blue_btn
		public TextMeshProUGUI e_goBtnTxt; //root/content/e_cell1_go/e_cell4_go/e_go_btn_go/e_go_btn_txt
		public Image e_shopImg; //root/content/e_cell1_go/e_cell4_go/e_shop_img
		public TextMeshProUGUI e_cell4Txt; //root/content/e_cell1_go/e_cell4_go/e_cell4_txt
		public GameObject e_cell3Go; //root/content/e_cell1_go/e_cell3_go
		public Image e_cellBgImg1; //root/content/e_cell1_go/e_cell3_go/e_cell_bg_img
		public GameObject e_buyBtnGo; //root/content/e_cell1_go/e_cell3_go/e_buy_btn_go
		public UIClickEvent e_btnYellowBtn; //root/content/e_cell1_go/e_cell3_go/e_buy_btn_go/e_btn_yellow_btn
		public TextMeshProUGUI e_numberBtnTxt; //root/content/e_cell1_go/e_cell3_go/e_buy_btn_go/e_number_btn_txt
		public Image e_item1Img; //root/content/e_cell1_go/e_cell3_go/e_buy_btn_go/e_item1_img
		public TextMeshProUGUI e_buyBtnTxt; //root/content/e_cell1_go/e_cell3_go/e_buy_btn_go/e_buy_btn_txt
		public TextMeshProUGUI e_cell3Txt; //root/content/e_cell1_go/e_cell3_go/e_cell3_txt
		public TextMeshProUGUI e_cell3TitleTxt; //root/content/e_cell1_go/e_cell3_go/e_cell3_title_txt
		public GameObject e_propsGo; //root/content/e_cell1_go/e_cell3_go/e_props_go
		public Image e_quality3Img; //root/content/e_cell1_go/e_cell3_go/e_props_go/e_quality3_img
		public Image e_item2Img; //root/content/e_cell1_go/e_cell3_go/e_props_go/e_item2_img
		public GameObject e_cell2Go; //root/content/e_cell1_go/e_cell2_go
		public Image e_cellBgImg2; //root/content/e_cell1_go/e_cell2_go/e_cell_bg_img
		public GameObject e_soldOutGo; //root/content/e_cell1_go/e_cell2_go/e_sold_out_go
		public Image e_soldOutImg; //root/content/e_cell1_go/e_cell2_go/e_sold_out_go/e_sold_out_img
		public TextMeshProUGUI e_soldOutTxt; //root/content/e_cell1_go/e_cell2_go/e_sold_out_go/e_sold_out_txt
		public TextMeshProUGUI e_cell2Txt; //root/content/e_cell1_go/e_cell2_go/e_cell2_txt
		public TextMeshProUGUI e_cell2TitleTxt; //root/content/e_cell1_go/e_cell2_go/e_cell2_title_txt
		public GameObject e_propsGo1; //root/content/e_cell1_go/e_cell2_go/e_props_go
		public Image e_quality4Img; //root/content/e_cell1_go/e_cell2_go/e_props_go/e_quality4_img
		public Image e_item2Img1; //root/content/e_cell1_go/e_cell2_go/e_props_go/e_item2_img
		public TextMeshProUGUI e_numberTxt; //root/content/e_cell1_go/e_cell2_go/e_props_go/e_number_txt
		public TextMeshProUGUI e_powerTitleTxt; //root/content/e_power_title_txt
		public override void Init()
		{
			e_btnBlueBtn.AddClickListener(OnBtnBlueBtn);
			e_btnYellowBtn.AddClickListener(OnBtnYellowBtn);
		}
		protected virtual void OnBtnBlueBtn()
		{
		}
		protected virtual void OnBtnYellowBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
