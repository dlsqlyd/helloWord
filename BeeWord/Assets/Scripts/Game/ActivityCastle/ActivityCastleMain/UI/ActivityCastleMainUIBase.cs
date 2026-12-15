//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityCastleMainUIBase : BaseUI
	{
		public UIObject e_castleObj; //root/content/e_castle_obj
		public UIObject e_orderObj; //root/content/e_order_obj
		public UIObject e_giftObj; //root/content/e_gift_obj
		public GameObject e_bottomGo; //root/e_bottom_go
		public UIClickEvent e_backBtn; //root/e_bottom_go/btn_back_node/e_back_btn
		public override void Init()
		{
			e_backBtn.AddClickListener(OnBackBtn);
		}
		protected virtual void OnBackBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ActivityCastleMainUICastleObjBase : UIObject
	{
		public GameObject e_safeGo; //root/activityCastle_main_ui/content/e_castle_obj/e_safe_go
		public Image e_titleImg; //root/activityCastle_main_ui/content/e_castle_obj/e_safe_go/e_title_img
		public TextMeshProUGUI e_timeTxt; //root/activityCastle_main_ui/content/e_castle_obj/e_safe_go/time_node/e_time_txt
		public UIClickEvent e_helpBtn; //root/activityCastle_main_ui/content/e_castle_obj/e_safe_go/e_help_btn
		public UIClickEvent e_rankBtn; //root/activityCastle_main_ui/content/e_castle_obj/e_safe_go/e_rank_btn
		public TextMeshProUGUI e_rankBtnNameTxt; //root/activityCastle_main_ui/content/e_castle_obj/e_safe_go/e_rank_btn/e_rank_btn_name_txt
		public override void Init()
		{
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_rankBtn.AddClickListener(OnRankBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnHelpBtn()
		{
		}
		protected virtual void OnRankBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ActivityCastleMainUIOrderObjBase : UIObject
	{
		public GameObject e_timePanelGo; //root/activityCastle_main_ui/content/e_order_obj/e_timePanel_go
		public Image e_languageImg; //root/activityCastle_main_ui/content/e_order_obj/e_language_img
		public TextMeshProUGUI e_descTxt; //root/activityCastle_main_ui/content/e_order_obj/e_desc_txt
		public TextMeshProUGUI e_boughtTxt; //root/activityCastle_main_ui/content/e_order_obj/e_bought_txt
		public TextMeshProUGUI e_timeTxt; //root/activityCastle_main_ui/content/e_order_obj/time_node/e_time_txt
		public UIClickEvent e_buyBtn; //root/activityCastle_main_ui/content/e_order_obj/buy_btn/e_buy_btn
		public TextMeshProUGUI e_priceTxt; //root/activityCastle_main_ui/content/e_order_obj/buy_btn/e_buy_btn/e_price_txt
		public UIClickEvent e_itemIconBtn; //root/activityCastle_main_ui/content/e_order_obj/item_node/e_item_icon_btn
		public TextMeshProUGUI e_itemNumTxt; //root/activityCastle_main_ui/content/e_order_obj/item_node/e_item_num_txt
		public TextMeshProUGUI e_advanceTitleTxt; //root/activityCastle_main_ui/content/e_order_obj/scrollBg/e_advanceTitle_txt
		public TextMeshProUGUI e_normalTitleTxt; //root/activityCastle_main_ui/content/e_order_obj/scrollBg/e_normalTitle_txt
		public REScrollRectBase e_orderScroll; //root/activityCastle_main_ui/content/e_order_obj/scrollBg/e_order_scroll
		public BaseCell e_orderCell; //root/activityCastle_main_ui/content/e_order_obj/scrollBg/e_order_scroll/Viewport/Content/e_order_cell
		public GameObject e_safeGo; //root/activityCastle_main_ui/content/e_order_obj/e_safe_go
		public override void Init()
		{
			e_buyBtn.AddClickListener(OnBuyBtn);
			e_itemIconBtn.AddClickListener(OnItemIconBtn);
			e_orderScroll.SetOnInstantiateCellAction(OnOrderScrollInit);
			e_orderScroll.SetRefreshAction(OnOrderScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnBuyBtn()
		{
		}
		protected virtual void OnItemIconBtn()
		{
		}
		protected virtual void OnOrderScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnOrderScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ActivityCastleMainUIGiftObjBase : UIObject
	{
		public Image e_languageImg; //root/activityCastle_main_ui/content/e_gift_obj/e_language_img
		public REScrollRectBase e_giftScroll; //root/activityCastle_main_ui/content/e_gift_obj/scroll_bg/e_gift_scroll
		public BaseCell e_giftCell; //root/activityCastle_main_ui/content/e_gift_obj/scroll_bg/e_gift_scroll/Viewport/Content/e_gift_cell
		public TextMeshProUGUI e_descTxt; //root/activityCastle_main_ui/content/e_gift_obj/e_desc_txt
		public GameObject e_safeGo; //root/activityCastle_main_ui/content/e_gift_obj/e_safe_go
		public TextMeshProUGUI e_timeTxt; //root/activityCastle_main_ui/content/e_gift_obj/time_node/e_time_txt
		public override void Init()
		{
			e_giftScroll.SetOnInstantiateCellAction(OnGiftScrollInit);
			e_giftScroll.SetRefreshAction(OnGiftScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnGiftScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnGiftScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ActivityCastleMainUIOrderCellBase : BaseCell
	{
		public GameObject e_expMarkGo; //root/activityCastle_main_ui/content/e_order_obj/scrollBg/e_order_scroll/Viewport/Content/e_order_cell/bg/Image/layout/e_exp_mark_go
		public TextMeshProUGUI e_lvTxt; //root/activityCastle_main_ui/content/e_order_obj/scrollBg/e_order_scroll/Viewport/Content/e_order_cell/bg/Image/layout/e_lv_txt
		public GameObject e_receivedGo; //root/activityCastle_main_ui/content/e_order_obj/scrollBg/e_order_scroll/Viewport/Content/e_order_cell/bg/e_received_go
		public TextMeshProUGUI e_receivedTxt; //root/activityCastle_main_ui/content/e_order_obj/scrollBg/e_order_scroll/Viewport/Content/e_order_cell/bg/e_received_go/e_received_txt
		public UIClickEvent e_receiveBtn; //root/activityCastle_main_ui/content/e_order_obj/scrollBg/e_order_scroll/Viewport/Content/e_order_cell/bg/e_receive_btn
		public GameObject e_receiveGreyGo; //root/activityCastle_main_ui/content/e_order_obj/scrollBg/e_order_scroll/Viewport/Content/e_order_cell/bg/e_receive_btn/e_receiveGrey_go
		public TextMeshProUGUI e_receiveTxt; //root/activityCastle_main_ui/content/e_order_obj/scrollBg/e_order_scroll/Viewport/Content/e_order_cell/bg/e_receive_btn/e_receive_txt
		public virtual void Init()
		{
			e_receiveBtn.AddClickListener(OnReceiveBtn);
		}
		protected virtual void OnReceiveBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
	public class ActivityCastleMainUIGiftCellBase : BaseCell
	{
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
