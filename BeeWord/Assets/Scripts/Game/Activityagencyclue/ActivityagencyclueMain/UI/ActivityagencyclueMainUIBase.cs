//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityagencyclueMainUIBase : BaseUI
	{
		public UIObject e_orderObj; //root/content/e_order_obj
		public UIObject e_taskObj; //root/content/e_task_obj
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
	public class ActivityagencyclueMainUIOrderObjBase : UIObject
	{
		public GameObject e_timePanelGo; //root/activityagencyclue_main_ui/content/e_order_obj/e_timePanel_go
		public Image e_languageImg; //root/activityagencyclue_main_ui/content/e_order_obj/e_language_img
		public TextMeshProUGUI e_descTxt; //root/activityagencyclue_main_ui/content/e_order_obj/e_desc_txt
		public TextMeshProUGUI e_boughtTxt; //root/activityagencyclue_main_ui/content/e_order_obj/e_bought_txt
		public TextMeshProUGUI e_timeTxt; //root/activityagencyclue_main_ui/content/e_order_obj/time_node/e_time_txt
		public UIClickEvent e_buyBtn; //root/activityagencyclue_main_ui/content/e_order_obj/buy_btn/e_buy_btn
		public TextMeshProUGUI e_priceTxt; //root/activityagencyclue_main_ui/content/e_order_obj/buy_btn/e_buy_btn/e_price_txt
		public UIClickEvent e_itemIconBtn; //root/activityagencyclue_main_ui/content/e_order_obj/item_node/e_item_icon_btn
		public TextMeshProUGUI e_itemNumTxt; //root/activityagencyclue_main_ui/content/e_order_obj/item_node/e_item_num_txt
		public TextMeshProUGUI e_advanceTitleTxt; //root/activityagencyclue_main_ui/content/e_order_obj/scrollBg/e_advanceTitle_txt
		public TextMeshProUGUI e_normalTitleTxt; //root/activityagencyclue_main_ui/content/e_order_obj/scrollBg/e_normalTitle_txt
		public REScrollRectBase e_rewardScroll; //root/activityagencyclue_main_ui/content/e_order_obj/scrollBg/e_reward_scroll
		public BaseCell e_rewardCell; //root/activityagencyclue_main_ui/content/e_order_obj/scrollBg/e_reward_scroll/Viewport/Content/e_reward_cell
		public GameObject e_safeGo; //root/activityagencyclue_main_ui/content/e_order_obj/e_safe_go
		public override void Init()
		{
			e_buyBtn.AddClickListener(OnBuyBtn);
			e_itemIconBtn.AddClickListener(OnItemIconBtn);
			e_rewardScroll.SetOnInstantiateCellAction(OnRewardScrollInit);
			e_rewardScroll.SetRefreshAction(OnRewardScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnBuyBtn()
		{
		}
		protected virtual void OnItemIconBtn()
		{
		}
		protected virtual void OnRewardScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnRewardScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ActivityagencyclueMainUITaskObjBase : UIObject
	{
		public Image e_languageImg; //root/activityagencyclue_main_ui/content/e_task_obj/e_language_img
		public TextMeshProUGUI e_descTxt; //root/activityagencyclue_main_ui/content/e_task_obj/e_desc_txt
		public TextMeshProUGUI e_progressTxt; //root/activityagencyclue_main_ui/content/e_task_obj/e_progress_txt
		public GameObject e_safeGo; //root/activityagencyclue_main_ui/content/e_task_obj/e_safe_go
		public TextMeshProUGUI e_timeTxt; //root/activityagencyclue_main_ui/content/e_task_obj/time_node/e_time_txt
		public UIClickEvent e_itemIconBtn; //root/activityagencyclue_main_ui/content/e_task_obj/item_node/e_item_icon_btn
		public TextMeshProUGUI e_itemNumTxt; //root/activityagencyclue_main_ui/content/e_task_obj/item_node/e_item_num_txt
		public RectTransform e_scrollBgRtf; //root/activityagencyclue_main_ui/content/e_task_obj/e_scroll_bg_rtf
		public REScrollRectBase e_taskScroll; //root/activityagencyclue_main_ui/content/e_task_obj/e_scroll_bg_rtf/e_task_scroll
		public BaseCell e_taskCell; //root/activityagencyclue_main_ui/content/e_task_obj/e_scroll_bg_rtf/e_task_scroll/Viewport/Content/e_task_cell
		public override void Init()
		{
			e_itemIconBtn.AddClickListener(OnItemIconBtn);
			e_taskScroll.SetOnInstantiateCellAction(OnTaskScrollInit);
			e_taskScroll.SetRefreshAction(OnTaskScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnItemIconBtn()
		{
		}
		protected virtual void OnTaskScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnTaskScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ActivityagencyclueMainUIGiftObjBase : UIObject
	{
		public Image e_languageImg; //root/activityagencyclue_main_ui/content/e_gift_obj/e_language_img
		public TextMeshProUGUI e_descTxt; //root/activityagencyclue_main_ui/content/e_gift_obj/e_desc_txt
		public GameObject e_safeGo; //root/activityagencyclue_main_ui/content/e_gift_obj/e_safe_go
		public TextMeshProUGUI e_timeTxt; //root/activityagencyclue_main_ui/content/e_gift_obj/time_node/e_time_txt
		public RectTransform e_scrollBgRtf; //root/activityagencyclue_main_ui/content/e_gift_obj/e_scroll_bg_rtf
		public TextMeshProUGUI e_clueTitleTxt; //root/activityagencyclue_main_ui/content/e_gift_obj/e_scroll_bg_rtf/e_clue_title_txt
		public UIClickEvent e_clueImgBtn; //root/activityagencyclue_main_ui/content/e_gift_obj/e_scroll_bg_rtf/e_clue_title_txt/e_clue_img_btn
		public TextMeshProUGUI e_clueNumTxt; //root/activityagencyclue_main_ui/content/e_gift_obj/e_scroll_bg_rtf/e_clue_title_txt/e_clue_img_btn/e_clue_num_txt
		public TextMeshProUGUI e_clueSubTitleTxt; //root/activityagencyclue_main_ui/content/e_gift_obj/e_scroll_bg_rtf/e_clue_sub_title_txt
		public REScrollRectBase e_optionFixedScroll; //root/activityagencyclue_main_ui/content/e_gift_obj/e_scroll_bg_rtf/option_node_bg/option_node/e_option_fixed_scroll
		public GameObject e_noneGo; //root/activityagencyclue_main_ui/content/e_gift_obj/e_scroll_bg_rtf/option_node_bg/option_node/select_node/e_none_go
		public TextMeshProUGUI e_fixedRewardTitleTxt; //root/activityagencyclue_main_ui/content/e_gift_obj/e_scroll_bg_rtf/option_node_bg/option_node/e_fixed_reward_title_txt
		public TextMeshProUGUI e_selectRewardTitleTxt; //root/activityagencyclue_main_ui/content/e_gift_obj/e_scroll_bg_rtf/option_node_bg/option_node/e_select_reward_title_txt
		public REScrollRectBase e_selectScroll; //root/activityagencyclue_main_ui/content/e_gift_obj/e_scroll_bg_rtf/select_scroll_bg/e_select_scroll
		public TextMeshProUGUI e_buyLimitTxt; //root/activityagencyclue_main_ui/content/e_gift_obj/e_scroll_bg_rtf/e_buy_limit_txt
		public UIClickEvent e_buyBtn; //root/activityagencyclue_main_ui/content/e_gift_obj/e_scroll_bg_rtf/buy_btn/e_buy_btn
		public TextMeshProUGUI e_buyTxt; //root/activityagencyclue_main_ui/content/e_gift_obj/e_scroll_bg_rtf/buy_btn/e_buy_btn/e_buy_txt
		public override void Init()
		{
			e_clueImgBtn.AddClickListener(OnClueImgBtn);
			e_buyBtn.AddClickListener(OnBuyBtn);
			e_optionFixedScroll.SetOnInstantiateCellAction(OnOptionFixedScrollInit);
			e_optionFixedScroll.SetRefreshAction(OnOptionFixedScrollRefresh);
			e_selectScroll.SetOnInstantiateCellAction(OnSelectScrollInit);
			e_selectScroll.SetRefreshAction(OnSelectScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnClueImgBtn()
		{
		}
		protected virtual void OnBuyBtn()
		{
		}
		protected virtual void OnOptionFixedScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnOptionFixedScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		protected virtual void OnSelectScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnSelectScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ActivityagencyclueMainUIRewardCellBase : BaseCell
	{
		public GameObject e_expMarkGo; //root/activityagencyclue_main_ui/content/e_order_obj/scrollBg/e_reward_scroll/Viewport/Content/e_reward_cell/bg/Image/layout/e_exp_mark_go
		public TextMeshProUGUI e_lvTxt; //root/activityagencyclue_main_ui/content/e_order_obj/scrollBg/e_reward_scroll/Viewport/Content/e_reward_cell/bg/Image/layout/e_lv_txt
		public GameObject e_receivedGo; //root/activityagencyclue_main_ui/content/e_order_obj/scrollBg/e_reward_scroll/Viewport/Content/e_reward_cell/bg/e_received_go
		public TextMeshProUGUI e_receivedTxt; //root/activityagencyclue_main_ui/content/e_order_obj/scrollBg/e_reward_scroll/Viewport/Content/e_reward_cell/bg/e_received_go/e_received_txt
		public UIClickEvent e_receiveBtn; //root/activityagencyclue_main_ui/content/e_order_obj/scrollBg/e_reward_scroll/Viewport/Content/e_reward_cell/bg/e_receive_btn
		public GameObject e_receiveGreyGo; //root/activityagencyclue_main_ui/content/e_order_obj/scrollBg/e_reward_scroll/Viewport/Content/e_reward_cell/bg/e_receive_btn/e_receiveGrey_go
		public TextMeshProUGUI e_receiveTxt; //root/activityagencyclue_main_ui/content/e_order_obj/scrollBg/e_reward_scroll/Viewport/Content/e_reward_cell/bg/e_receive_btn/e_receive_txt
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
	public class ActivityagencyclueMainUITaskCellBase : BaseCell
	{
		public Image e_normalBgImg; //root/activityagencyclue_main_ui/content/e_task_obj/e_scroll_bg_rtf/e_task_scroll/Viewport/Content/e_task_cell/e_normal_bg_img
		public TextMeshProUGUI e_titleTxt; //root/activityagencyclue_main_ui/content/e_task_obj/e_scroll_bg_rtf/e_task_scroll/Viewport/Content/e_task_cell/e_normal_bg_img/e_title_txt
		public UIClickEvent e_rewardBtn; //root/activityagencyclue_main_ui/content/e_task_obj/e_scroll_bg_rtf/e_task_scroll/Viewport/Content/e_task_cell/e_reward_btn
		public TextMeshProUGUI e_rewardBtnTxt; //root/activityagencyclue_main_ui/content/e_task_obj/e_scroll_bg_rtf/e_task_scroll/Viewport/Content/e_task_cell/e_reward_btn/e_reward_btn_txt
		public UIClickEvent e_goBtn; //root/activityagencyclue_main_ui/content/e_task_obj/e_scroll_bg_rtf/e_task_scroll/Viewport/Content/e_task_cell/e_go_btn
		public TextMeshProUGUI e_goBtnTxt; //root/activityagencyclue_main_ui/content/e_task_obj/e_scroll_bg_rtf/e_task_scroll/Viewport/Content/e_task_cell/e_go_btn/e_go_btn_txt
		public TextMeshProUGUI e_gotTxt; //root/activityagencyclue_main_ui/content/e_task_obj/e_scroll_bg_rtf/e_task_scroll/Viewport/Content/e_task_cell/e_got_txt
		public virtual void Init()
		{
			e_rewardBtn.AddClickListener(OnRewardBtn);
			e_goBtn.AddClickListener(OnGoBtn);
		}
		protected virtual void OnRewardBtn()
		{
		}
		protected virtual void OnGoBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
