//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TaskInfoUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/titleBg/e_title_txt
		public TextMeshProUGUI e_tasktitleTxt; //root/bg/bg1/titleBg/e_tasktitle_txt
		public TextMeshProUGUI e_taskDescTxt; //root/bg/bg1/e_taskDesc_txt
		public GameObject e_progressMaskGo; //root/bg/bg1/progressSlider/e_progress_mask_go
		public RESlider e_progressSlider; //root/bg/bg1/progressSlider/e_progress_mask_go/e_progress_slider
		public TextMeshProUGUI e_progressTxt; //root/bg/bg1/progressSlider/e_progress_txt
		public TextMeshProUGUI e_rewardTitleTxt; //root/bg/bg1/rewardTitle/e_rewardTitle_txt
		public REScrollRectBase e_rewardScroll; //root/bg/bg1/rewardBg/e_reward_scroll
		public RectTransform e_btnLayoutRtf; //root/bg/bg1/e_btnLayout_rtf
		public UIClickEvent e_getTaskBtn; //root/bg/bg1/e_btnLayout_rtf/e_getTask_btn
		public TextMeshProUGUI e_getTaskTxt; //root/bg/bg1/e_btnLayout_rtf/e_getTask_btn/e_getTask_txt
		public UIClickEvent e_getRewardBtn; //root/bg/bg1/e_btnLayout_rtf/e_getReward_btn
		public TextMeshProUGUI e_getRewardTxt; //root/bg/bg1/e_btnLayout_rtf/e_getReward_btn/e_getReward_txt
		public UIClickEvent e_abandonTaskBtn; //root/bg/bg1/e_btnLayout_rtf/e_abandonTask_btn
		public TextMeshProUGUI e_abandonTaskTxt; //root/bg/bg1/e_btnLayout_rtf/e_abandonTask_btn/e_abandonTask_txt
		public UIClickEvent e_goTaskBtn; //root/bg/bg1/e_btnLayout_rtf/e_goTask_btn
		public TextMeshProUGUI e_goTaskTxt; //root/bg/bg1/e_btnLayout_rtf/e_goTask_btn/e_goTask_txt
		public GameObject e_handInTaskGo; //root/bg/bg1/e_btnLayout_rtf/e_handInTask_go
		public UIClickEvent e_handInTaskBtn; //root/bg/bg1/e_btnLayout_rtf/e_handInTask_go/e_handInTask_btn
		public TextMeshProUGUI e_handInTaskTxt; //root/bg/bg1/e_btnLayout_rtf/e_handInTask_go/e_handInTask_btn/e_handInTask_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_getTaskBtn.AddClickListener(OnGetTaskBtn);
			e_getRewardBtn.AddClickListener(OnGetRewardBtn);
			e_abandonTaskBtn.AddClickListener(OnAbandonTaskBtn);
			e_goTaskBtn.AddClickListener(OnGoTaskBtn);
			e_handInTaskBtn.AddClickListener(OnHandInTaskBtn);
			e_rewardScroll.SetOnInstantiateCellAction(OnRewardScrollInit);
			e_rewardScroll.SetRefreshAction(OnRewardScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnGetTaskBtn()
		{
		}
		protected virtual void OnGetRewardBtn()
		{
		}
		protected virtual void OnAbandonTaskBtn()
		{
		}
		protected virtual void OnGoTaskBtn()
		{
		}
		protected virtual void OnHandInTaskBtn()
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
}
