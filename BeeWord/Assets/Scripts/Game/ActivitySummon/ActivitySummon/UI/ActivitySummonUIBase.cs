//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivitySummonUIBase : BaseUI
	{
		public GameObject e_glyphsBgsGo; //root/e_glyphs_bgs_go
		public GameObject e_petBgsGo; //root/e_pet_bgs_go
		public GameObject e_petBgTopGo; //root/e_pet_bgs_go/e_pet_bg_top_go
		public GameObject e_fossilBgsGo; //root/e_fossil_bgs_go
		public GameObject e_safeGo; //root/e_safe_go
		public Image e_titleImg; //root/e_safe_go/e_title_img
		public TextMeshProUGUI e_timeTxt; //root/e_safe_go/time_node/e_time_txt
		public UIClickEvent e_helpBtn; //root/e_safe_go/e_help_btn
		public GameObject e_normalContentBgGo; //root/content/e_normal_content_bg_go
		public GameObject e_fossilContentBgGo; //root/content/e_fossil_content_bg_go
		public TextMeshProUGUI e_descTxt; //root/content/e_desc_txt
		public GameObject e_turnGo; //root/content/e_turn_go
		public TextMeshProUGUI e_turnTxt; //root/content/e_turn_go/e_turn_txt
		public UIClickEvent e_taskTabBtn; //root/content/e_task_tab_btn
		public GameObject e_taskTabLightGo; //root/content/e_task_tab_btn/e_task_tab_light_go
		public TextMeshProUGUI e_taskTabTxt; //root/content/e_task_tab_btn/e_task_tab_txt
		public GameObject e_taskRedPointGo; //root/content/e_task_tab_btn/e_task_red_point_go
		public UIClickEvent e_giftTabBtn; //root/content/e_gift_tab_btn
		public GameObject e_giftTabLightGo; //root/content/e_gift_tab_btn/e_gift_tab_light_go
		public TextMeshProUGUI e_giftTabTxt; //root/content/e_gift_tab_btn/e_gift_tab_txt
		public GameObject e_giftRedPointGo; //root/content/e_gift_tab_btn/e_gift_red_point_go
		public REScrollRectBase e_taskScroll; //root/content/e_task_scroll
		public BaseCell e_taskCell; //root/content/e_task_scroll/Viewport/Content/e_task_cell
		public REScrollRectBase e_giftScroll; //root/content/e_gift_scroll
		public BaseCell e_cell; //root/content/e_gift_scroll/Viewport/Content/e_cell
		public UIClickEvent e_backBtn; //root/bg_bottom_1/e_back_btn
		public override void Init()
		{
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_taskTabBtn.AddClickListener(OnTaskTabBtn);
			e_giftTabBtn.AddClickListener(OnGiftTabBtn);
			e_backBtn.AddClickListener(OnBackBtn);
			e_taskScroll.SetOnInstantiateCellAction(OnTaskScrollInit);
			e_taskScroll.SetRefreshAction(OnTaskScrollRefresh);
			e_giftScroll.SetOnInstantiateCellAction(OnGiftScrollInit);
			e_giftScroll.SetRefreshAction(OnGiftScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnHelpBtn()
		{
		}
		protected virtual void OnTaskTabBtn()
		{
		}
		protected virtual void OnGiftTabBtn()
		{
		}
		protected virtual void OnBackBtn()
		{
		}
		protected virtual void OnTaskScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnTaskScrollRefresh(int idx, BaseCell baseCell)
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
	public class ActivitySummonUITaskCellBase : BaseCell
	{
		public Image e_normalBgImg; //root/activitySummon_ui/content/e_task_scroll/Viewport/Content/e_task_cell/e_normal_bg_img
		public TextMeshProUGUI e_titleTxt; //root/activitySummon_ui/content/e_task_scroll/Viewport/Content/e_task_cell/e_normal_bg_img/e_title_txt
		public UIClickEvent e_rewardBtn; //root/activitySummon_ui/content/e_task_scroll/Viewport/Content/e_task_cell/e_reward_btn
		public TextMeshProUGUI e_rewardBtnTxt; //root/activitySummon_ui/content/e_task_scroll/Viewport/Content/e_task_cell/e_reward_btn/e_reward_btn_txt
		public UIClickEvent e_goBtn; //root/activitySummon_ui/content/e_task_scroll/Viewport/Content/e_task_cell/e_go_btn
		public TextMeshProUGUI e_goBtnTxt; //root/activitySummon_ui/content/e_task_scroll/Viewport/Content/e_task_cell/e_go_btn/e_go_btn_txt
		public TextMeshProUGUI e_gotTxt; //root/activitySummon_ui/content/e_task_scroll/Viewport/Content/e_task_cell/e_got_txt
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
	public class ActivitySummonUICellBase : BaseCell
	{
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
