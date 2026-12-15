//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TaskShowObjBase : UIObject
	{
		public UIClickEvent e_taskInfoBtn; //root/e_taskInfo_btn
		public GameObject e_taskInfoGo; //root/e_taskInfo_go
		public TextMeshProUGUI e_tasktitleTxt; //root/e_taskInfo_go/titleBg/e_tasktitle_txt
		public TextMeshProUGUI e_taskDescTxt; //root/e_taskInfo_go/e_taskDesc_txt
		public GameObject e_progressMaskGo; //root/e_taskInfo_go/progressSlider/e_progress_mask_go
		public RESlider e_progressSlider; //root/e_taskInfo_go/progressSlider/e_progress_mask_go/e_progress_slider
		public TextMeshProUGUI e_progressTxt; //root/e_taskInfo_go/progressSlider/e_progress_txt
		public UIClickEvent e_followBtn; //root/e_taskInfo_go/e_follow_btn
		public GameObject e_followIconGo; //root/e_taskInfo_go/e_follow_btn/e_followIcon_go
		public TextMeshProUGUI e_followTxt; //root/e_taskInfo_go/e_follow_btn/e_follow_txt
		public TextMeshProUGUI e_mainTaskDoneTxt; //root/e_mainTaskDone_txt
		public GameObject e_effectNodeGo; //root/e_effectNode_go
		public GameObject e_emptyBgGo; //root/e_emptyBg_go
		public TextMeshProUGUI e_getTaskTxt; //root/e_emptyBg_go/e_getTask_txt
		public UIClickEvent e_getTaskBtn; //root/e_emptyBg_go/e_getTask_btn
		public GameObject e_redPointGo; //root/e_redPoint_go
		public override void Init()
		{
			e_taskInfoBtn.AddClickListener(OnTaskInfoBtn);
			e_followBtn.AddClickListener(OnFollowBtn);
			e_getTaskBtn.AddClickListener(OnGetTaskBtn);
		}
		protected virtual void OnTaskInfoBtn()
		{
		}
		protected virtual void OnFollowBtn()
		{
		}
		protected virtual void OnGetTaskBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
