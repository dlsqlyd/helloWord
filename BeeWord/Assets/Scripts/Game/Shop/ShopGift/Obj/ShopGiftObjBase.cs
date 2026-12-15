//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ShopGiftObjBase : UIObject
	{
		public REScrollRectBase e_newPlayerScroll; //root/e_newPlayer_scroll
		public Image e_giftNameImg; //root/e_newPlayer_scroll/e_giftName_img
		public GameObject e_dailyNodeGo; //root/e_daily_node_go
		public Image e_dailyLanguageTitleImg; //root/e_daily_node_go/language_bg/e_daily_language_title_img
		public REScrollRectBase e_dailyScroll; //root/e_daily_node_go/e_daily_scroll
		public GameObject e_weekNodeGo; //root/e_week_node_go
		public Image e_weekLanguageTitleImg; //root/e_week_node_go/language_bg/e_week_language_title_img
		public REScrollRectBase e_weekScroll; //root/e_week_node_go/e_week_scroll
		public GameObject e_diamondNodeGo; //root/e_diamond_node_go
		public Image e_diamondLanguageTitleImg; //root/e_diamond_node_go/language_bg/e_diamond_language_title_img
		public REScrollRectBase e_diamondScroll; //root/e_diamond_node_go/e_diamond_scroll
		public BaseCell e_diamondCell; //root/e_diamond_node_go/e_diamond_scroll/viewport/content/e_diamond_cell
		public RectTransform e_timeNodeRtf; //root/e_timeNode_rtf
		public TextMeshProUGUI e_timeTxt; //root/e_timeNode_rtf/e_time_txt
		public RectTransform e_tabsLayoutRtf; //root/e_tabs_layout_rtf
		public UIClickEvent e_newPlayerGiftBtn; //root/e_tabs_layout_rtf/e_newPlayerGift_btn
		public TextMeshProUGUI e_newPlayerGiftTxt; //root/e_tabs_layout_rtf/e_newPlayerGift_btn/e_newPlayerGift_txt
		public UIClickEvent e_dayGiftBtn; //root/e_tabs_layout_rtf/e_dayGift_btn
		public TextMeshProUGUI e_dayGiftTxt; //root/e_tabs_layout_rtf/e_dayGift_btn/e_dayGift_txt
		public UIClickEvent e_weekGiftBtn; //root/e_tabs_layout_rtf/e_weekGift_btn
		public TextMeshProUGUI e_weekGiftTxt; //root/e_tabs_layout_rtf/e_weekGift_btn/e_weekGift_txt
		public UIClickEvent e_diamondGiftBtn; //root/e_tabs_layout_rtf/e_diamondGift_btn
		public TextMeshProUGUI e_diamondGiftTxt; //root/e_tabs_layout_rtf/e_diamondGift_btn/e_diamondGift_txt
		public override void Init()
		{
			e_newPlayerGiftBtn.AddClickListener(OnNewPlayerGiftBtn);
			e_dayGiftBtn.AddClickListener(OnDayGiftBtn);
			e_weekGiftBtn.AddClickListener(OnWeekGiftBtn);
			e_diamondGiftBtn.AddClickListener(OnDiamondGiftBtn);
			e_newPlayerScroll.SetOnInstantiateCellAction(OnNewPlayerScrollInit);
			e_newPlayerScroll.SetRefreshAction(OnNewPlayerScrollRefresh);
			e_dailyScroll.SetOnInstantiateCellAction(OnDailyScrollInit);
			e_dailyScroll.SetRefreshAction(OnDailyScrollRefresh);
			e_weekScroll.SetOnInstantiateCellAction(OnWeekScrollInit);
			e_weekScroll.SetRefreshAction(OnWeekScrollRefresh);
			e_diamondScroll.SetOnInstantiateCellAction(OnDiamondScrollInit);
			e_diamondScroll.SetRefreshAction(OnDiamondScrollRefresh);
		}
		protected virtual void OnNewPlayerGiftBtn()
		{
		}
		protected virtual void OnDayGiftBtn()
		{
		}
		protected virtual void OnWeekGiftBtn()
		{
		}
		protected virtual void OnDiamondGiftBtn()
		{
		}
		protected virtual void OnNewPlayerScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnNewPlayerScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		protected virtual void OnDailyScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnDailyScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		protected virtual void OnWeekScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnWeekScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		protected virtual void OnDiamondScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnDiamondScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ShopGiftObjDiamondCellBase : BaseCell
	{
		public Image e_iconImg; //root/shop_gift_obj/e_diamond_node_go/e_diamond_scroll/viewport/content/e_diamond_cell/bg/e_icon_img
		public RectTransform e_numberLayoutRtf; //root/shop_gift_obj/e_diamond_node_go/e_diamond_scroll/viewport/content/e_diamond_cell/bg/e_number_layout_rtf
		public TextMeshProUGUI e_nameTxt; //root/shop_gift_obj/e_diamond_node_go/e_diamond_scroll/viewport/content/e_diamond_cell/bg/e_number_layout_rtf/e_name_txt
		public UIClickEvent e_iconBtn; //root/shop_gift_obj/e_diamond_node_go/e_diamond_scroll/viewport/content/e_diamond_cell/bg/e_icon_btn
		public GameObject e_doubleTipsGo; //root/shop_gift_obj/e_diamond_node_go/e_diamond_scroll/viewport/content/e_diamond_cell/bg/e_doubleTips_go
		public TextMeshProUGUI e_doubleTips1Txt; //root/shop_gift_obj/e_diamond_node_go/e_diamond_scroll/viewport/content/e_diamond_cell/bg/e_doubleTips_go/e_doubleTips1_txt
		public TextMeshProUGUI e_doubleTips2Txt; //root/shop_gift_obj/e_diamond_node_go/e_diamond_scroll/viewport/content/e_diamond_cell/bg/e_doubleTips2_txt
		public UIClickEvent e_buyBtn; //root/shop_gift_obj/e_diamond_node_go/e_diamond_scroll/viewport/content/e_diamond_cell/bg/e_buy_btn
		public TextMeshProUGUI e_consumeTxt; //root/shop_gift_obj/e_diamond_node_go/e_diamond_scroll/viewport/content/e_diamond_cell/bg/e_buy_btn/Image/e_consume_txt
		public virtual void Init()
		{
			e_iconBtn.AddClickListener(OnIconBtn);
			e_buyBtn.AddClickListener(OnBuyBtn);

        }
		protected virtual void OnIconBtn()
		{
		}
		protected virtual void OnBuyBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
