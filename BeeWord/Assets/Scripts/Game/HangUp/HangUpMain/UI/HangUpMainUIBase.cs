//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class HangUpMainUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public UIClickEvent e_helpBtn; //root/content_bg/e_help_btn
		public Image e_titleImg; //root/content_bg/titleBg/e_title_img
		public TextMeshProUGUI e_adBenifitTxt; //root/content_bg/bottom_node/month_card_benifit_node/month_card_benifit_node/e_ad_benifit_txt
		public TextMeshProUGUI e_adDoubleBenifitTxt; //root/content_bg/bottom_node/month_card_benifit_node/e_ad_double_benifit_txt
		public GameObject e_monthCardGo; //root/content_bg/bottom_node/month_card_benifit_node/e_month_card_go
		public UIClickEvent e_monthCardBtn; //root/content_bg/bottom_node/month_card_benifit_node/e_month_card_go/e_month_card_btn
		public TextMeshProUGUI e_monthCardBtnTxt; //root/content_bg/bottom_node/month_card_benifit_node/e_month_card_go/e_month_card_btn/e_month_card_btn_txt
		public TextMeshProUGUI e_monthCardDescTxt; //root/content_bg/bottom_node/month_card_benifit_node/e_month_card_go/e_month_card_desc_txt
		public TextMeshProUGUI e_rewardTitleTxt; //root/content_bg/bottom_node/rewardTitle/e_rewardTitle_txt
		public TextMeshProUGUI e_timeTxt; //root/content_bg/bottom_node/rewardBg/total_time_node/e_time_txt
		public UIClickEvent e_drawBtn; //root/content_bg/bottom_node/draw_btn/e_draw_btn
		public GameObject e_drawGreyGo; //root/content_bg/bottom_node/draw_btn/e_draw_btn/e_drawGrey_go
		public TextMeshProUGUI e_drawTxt; //root/content_bg/bottom_node/draw_btn/e_draw_btn/e_draw_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_monthCardBtn.AddClickListener(OnMonthCardBtn);
			e_drawBtn.AddClickListener(OnDrawBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnHelpBtn()
		{
		}
		protected virtual void OnMonthCardBtn()
		{
		}
		protected virtual void OnDrawBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
