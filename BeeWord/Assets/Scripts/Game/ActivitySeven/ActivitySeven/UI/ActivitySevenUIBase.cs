//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivitySevenUIBase : BaseUI
	{
		public GameObject e_safeGo; //root/e_safe_go
		public Image e_titleImg; //root/e_safe_go/e_title_img
		public TextMeshProUGUI e_timeTxt; //root/e_safe_go/time_node/e_time_txt
		public UIClickEvent e_helpBtn; //root/e_safe_go/e_help_btn
		public RectTransform e_progressItemNodeRtf; //root/e_progress_item_node_rtf
		public Image e_progressImg; //root/e_progress_item_node_rtf/progress_bg/e_progress_img
		public Image e_iconImg; //root/e_progress_item_node_rtf/start_node/e_icon_img
		public TextMeshProUGUI e_startNodeValueTxt; //root/e_progress_item_node_rtf/start_node/e_start_node_value_txt
		public GameObject e_effectGo; //root/e_progress_item_node_rtf/start_node/e_effect_go
		public REScrollRectBase e_dayTabScroll; //root/content/e_day_tab_scroll
		public BaseCell e_dayTabCell; //root/content/e_day_tab_scroll/viewport/content/e_day_tab_cell
		public UIClickEvent e_goalTabBtn; //root/content/e_goal_tab_btn
		public GameObject e_goalTabLightGo; //root/content/e_goal_tab_btn/e_goal_tab_light_go
		public TextMeshProUGUI e_goalTabTxt; //root/content/e_goal_tab_btn/e_goal_tab_txt
		public GameObject e_taskRedPointGo; //root/content/e_goal_tab_btn/e_task_red_point_go
		public UIClickEvent e_giftTabBtn; //root/content/e_gift_tab_btn
		public GameObject e_giftTabLightGo; //root/content/e_gift_tab_btn/e_gift_tab_light_go
		public TextMeshProUGUI e_giftTabTxt; //root/content/e_gift_tab_btn/e_gift_tab_txt
		public GameObject e_giftRedPointGo; //root/content/e_gift_tab_btn/e_gift_red_point_go
		public REScrollRectBase e_goalScroll; //root/content/e_goal_scroll
		public BaseCell e_goalCell; //root/content/e_goal_scroll/Viewport/Content/e_goal_cell
		public REScrollRectBase e_giftScroll; //root/content/e_gift_scroll
		public BaseCell e_giftCell; //root/content/e_gift_scroll/Viewport/Content/e_gift_cell
		public UIClickEvent e_backBtn; //root/bg_bottom_1/e_back_btn
		public override void Init()
		{
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_goalTabBtn.AddClickListener(OnGoalTabBtn);
			e_giftTabBtn.AddClickListener(OnGiftTabBtn);
			e_backBtn.AddClickListener(OnBackBtn);
			e_dayTabScroll.SetOnInstantiateCellAction(OnDayTabScrollInit);
			e_dayTabScroll.SetRefreshAction(OnDayTabScrollRefresh);
			e_goalScroll.SetOnInstantiateCellAction(OnGoalScrollInit);
			e_goalScroll.SetRefreshAction(OnGoalScrollRefresh);
			e_giftScroll.SetOnInstantiateCellAction(OnGiftScrollInit);
			e_giftScroll.SetRefreshAction(OnGiftScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnHelpBtn()
		{
		}
		protected virtual void OnGoalTabBtn()
		{
		}
		protected virtual void OnGiftTabBtn()
		{
		}
		protected virtual void OnBackBtn()
		{
		}
		protected virtual void OnDayTabScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnDayTabScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		protected virtual void OnGoalScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnGoalScrollRefresh(int idx, BaseCell baseCell)
		{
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
	public class ActivitySevenUIDayTabCellBase : BaseCell
	{
		public GameObject e_normalBgGo; //root/activitySeven_ui/content/e_day_tab_scroll/viewport/content/e_day_tab_cell/e_normal_bg_go
		public GameObject e_lightBgGo; //root/activitySeven_ui/content/e_day_tab_scroll/viewport/content/e_day_tab_cell/e_light_bg_go
		public TextMeshProUGUI e_dayTxt; //root/activitySeven_ui/content/e_day_tab_scroll/viewport/content/e_day_tab_cell/e_day_txt
		public GameObject e_lockMarkGo; //root/activitySeven_ui/content/e_day_tab_scroll/viewport/content/e_day_tab_cell/e_lock_mark_go
		public GameObject e_redPointGo; //root/activitySeven_ui/content/e_day_tab_scroll/viewport/content/e_day_tab_cell/e_red_point_go
		public UIClickEvent e_clickBtn; //root/activitySeven_ui/content/e_day_tab_scroll/viewport/content/e_day_tab_cell/e_click_btn
		public virtual void Init()
		{
			e_clickBtn.AddClickListener(OnClickBtn);
		}
		protected virtual void OnClickBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
	public class ActivitySevenUIGoalCellBase : BaseCell
	{
		public Image e_normalBgImg; //root/activitySeven_ui/content/e_goal_scroll/Viewport/Content/e_goal_cell/e_normal_bg_img
		public TextMeshProUGUI e_titleTxt; //root/activitySeven_ui/content/e_goal_scroll/Viewport/Content/e_goal_cell/e_normal_bg_img/e_title_txt
		public UIClickEvent e_rewardBtn; //root/activitySeven_ui/content/e_goal_scroll/Viewport/Content/e_goal_cell/e_reward_btn
		public TextMeshProUGUI e_rewardBtnTxt; //root/activitySeven_ui/content/e_goal_scroll/Viewport/Content/e_goal_cell/e_reward_btn/e_reward_btn_txt
		public UIClickEvent e_goBtn; //root/activitySeven_ui/content/e_goal_scroll/Viewport/Content/e_goal_cell/e_go_btn
		public TextMeshProUGUI e_goBtnTxt; //root/activitySeven_ui/content/e_goal_scroll/Viewport/Content/e_goal_cell/e_go_btn/e_go_btn_txt
		public TextMeshProUGUI e_gotTxt; //root/activitySeven_ui/content/e_goal_scroll/Viewport/Content/e_goal_cell/e_got_txt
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
	public class ActivitySevenUIGiftCellBase : BaseCell
	{
		public Image e_normalBgImg; //root/activitySeven_ui/content/e_gift_scroll/Viewport/Content/e_gift_cell/e_normal_bg_img
		public TextMeshProUGUI e_titleTxt; //root/activitySeven_ui/content/e_gift_scroll/Viewport/Content/e_gift_cell/e_normal_bg_img/e_title_txt
		public TextMeshProUGUI e_limitTxt; //root/activitySeven_ui/content/e_gift_scroll/Viewport/Content/e_gift_cell/e_limit_txt
		public UIClickEvent e_freeBtn; //root/activitySeven_ui/content/e_gift_scroll/Viewport/Content/e_gift_cell/e_free_btn
		public TextMeshProUGUI e_freeBtnTxt; //root/activitySeven_ui/content/e_gift_scroll/Viewport/Content/e_gift_cell/e_free_btn/e_free_btn_txt
		public UIClickEvent e_buyBtn; //root/activitySeven_ui/content/e_gift_scroll/Viewport/Content/e_gift_cell/e_buy_btn
		public TextMeshProUGUI e_buyBtnTxt; //root/activitySeven_ui/content/e_gift_scroll/Viewport/Content/e_gift_cell/e_buy_btn/e_buy_btn_txt
		public TextMeshProUGUI e_gotTxt; //root/activitySeven_ui/content/e_gift_scroll/Viewport/Content/e_gift_cell/e_got_txt
		public GameObject e_priceMarkGo; //root/activitySeven_ui/content/e_gift_scroll/Viewport/Content/e_gift_cell/e_price_mark_go
		public TextMeshProUGUI e_priceMarkTxt; //root/activitySeven_ui/content/e_gift_scroll/Viewport/Content/e_gift_cell/e_price_mark_go/e_price_mark_txt
		public virtual void Init()
		{
			e_freeBtn.AddClickListener(OnFreeBtn);
			e_buyBtn.AddClickListener(OnBuyBtn);
		}
		protected virtual void OnFreeBtn()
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
