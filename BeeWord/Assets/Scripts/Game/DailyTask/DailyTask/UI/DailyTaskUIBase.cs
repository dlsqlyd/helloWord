//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class DailyTaskUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/e_title_txt
		public RectTransform e_timeNodeRtf; //root/content/e_timeNode_rtf
		public TextMeshProUGUI e_timeTxt; //root/content/e_timeNode_rtf/e_time_txt
		public Image e_fillImg; //root/content/progress/Background/e_fill_img
		public TextMeshProUGUI e_curScoreTxt; //root/content/progress/icon/e_curScore_txt
		public RectTransform e_giftContentRtf; //root/content/progress/e_giftContent_rtf
		public Image e_showRewardsImg; //root/content/e_show_rewards_img
		public UIClickEvent e_showRewardsCloseBtn; //root/content/e_show_rewards_img/e_show_rewards_close_btn
		public REScrollRectBase e_scroll; //root/content/e_scroll
		public BaseCell e_cell; //root/content/e_scroll/viewport/content/e_cell
		public TextMeshProUGUI e_taskTxt; //root/content/e_task_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_showRewardsCloseBtn.AddClickListener(OnShowRewardsCloseBtn);
			e_scroll.SetOnInstantiateCellAction(OnScrollInit);
			e_scroll.SetRefreshAction(OnScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnShowRewardsCloseBtn()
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
	public class DailyTaskUICellBase : BaseCell
	{
		public GameObject e_normalBgGo; //root/dailyTask_ui/content/e_scroll/viewport/content/e_cell/e_normal_bg_go
		public GameObject e_gotBgGo; //root/dailyTask_ui/content/e_scroll/viewport/content/e_cell/e_got_bg_go
		public TextMeshProUGUI e_desTxt; //root/dailyTask_ui/content/e_scroll/viewport/content/e_cell/e_des_txt
		public GameObject e_completeGo; //root/dailyTask_ui/content/e_scroll/viewport/content/e_cell/e_complete_go
		public TextMeshProUGUI e_completeTxt; //root/dailyTask_ui/content/e_scroll/viewport/content/e_cell/e_complete_go/e_complete_txt
		public UIClickEvent e_goBtn; //root/dailyTask_ui/content/e_scroll/viewport/content/e_cell/e_go_btn
		public TextMeshProUGUI e_goTxt; //root/dailyTask_ui/content/e_scroll/viewport/content/e_cell/e_go_btn/e_go_txt
		public Image e_skillImg; //root/dailyTask_ui/content/e_scroll/viewport/content/e_cell/rewardScrollView/Viewport/Content/reward_cell/reward/click/skill_img_bg/e_skill_img
		public virtual void Init()
		{
			e_goBtn.AddClickListener(OnGoBtn);
		}
		protected virtual void OnGoBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
