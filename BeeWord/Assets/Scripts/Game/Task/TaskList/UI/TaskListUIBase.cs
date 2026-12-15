//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TaskListUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/titleBg/e_title_txt
		public REScrollRectBase e_taskScroll; //root/bg/e_task_scroll
		public BaseCell e_taskCell; //root/bg/e_task_scroll/Viewport/Content/e_task_cell
		public UIClickEvent e_normalTaskBtn; //root/bg/btnLayout/e_normalTask_btn
		public GameObject e_normalTaslLightGo; //root/bg/btnLayout/e_normalTask_btn/e_normalTaslLight_go
		public TextMeshProUGUI e_normalTaskTxt; //root/bg/btnLayout/e_normalTask_btn/e_normalTask_txt
		public UIClickEvent e_offerTaskBtn; //root/bg/btnLayout/e_offerTask_btn
		public GameObject e_offerTaslLightGo; //root/bg/btnLayout/e_offerTask_btn/e_offerTaslLight_go
		public TextMeshProUGUI e_offerTaskTxt; //root/bg/btnLayout/e_offerTask_btn/e_offerTask_txt
		public GameObject e_noTaskGo; //root/bg/e_noTask_go
		public TextMeshProUGUI e_noTaskTxt; //root/bg/e_noTask_go/e_noTask_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_normalTaskBtn.AddClickListener(OnNormalTaskBtn);
			e_offerTaskBtn.AddClickListener(OnOfferTaskBtn);
			e_taskScroll.SetOnInstantiateCellAction(OnTaskScrollInit);
			e_taskScroll.SetRefreshAction(OnTaskScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnNormalTaskBtn()
		{
		}
		protected virtual void OnOfferTaskBtn()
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
	public class TaskListUITaskCellBase : BaseCell
	{
		public TextMeshProUGUI e_tasktitleTxt; //root/task_list_ui/bg/e_task_scroll/Viewport/Content/e_task_cell/bg/titleBg/e_tasktitle_txt
		public TextMeshProUGUI e_taskDescTxt; //root/task_list_ui/bg/e_task_scroll/Viewport/Content/e_task_cell/bg/e_taskDesc_txt
		public GameObject e_lvBgGo; //root/task_list_ui/bg/e_task_scroll/Viewport/Content/e_task_cell/bg/e_lvBg_go
		public GameObject e_lockLvBgGo; //root/task_list_ui/bg/e_task_scroll/Viewport/Content/e_task_cell/bg/e_lvBg_go/e_lockLvBg_go
		public TextMeshProUGUI e_lvLimitTxt; //root/task_list_ui/bg/e_task_scroll/Viewport/Content/e_task_cell/bg/e_lvBg_go/e_lvLimit_txt
		public UIClickEvent e_taskBtn; //root/task_list_ui/bg/e_task_scroll/Viewport/Content/e_task_cell/bg/e_task_btn
		public TextMeshProUGUI e_receiveTxt; //root/task_list_ui/bg/e_task_scroll/Viewport/Content/e_task_cell/bg/e_task_btn/e_receive_txt
		public TextMeshProUGUI e_rewardTitleTxt; //root/task_list_ui/bg/e_task_scroll/Viewport/Content/e_task_cell/bg/rewardTitle/e_rewardTitle_txt
		public REScrollRectBase e_rewardScroll; //root/task_list_ui/bg/e_task_scroll/Viewport/Content/e_task_cell/bg/rewardBg/e_reward_scroll
		public virtual void Init()
		{
			e_taskBtn.AddClickListener(OnTaskBtn);
			e_rewardScroll.SetOnInstantiateCellAction(OnRewardScrollInit);
			e_rewardScroll.SetRefreshAction(OnRewardScrollRefresh);
		}
		protected virtual void OnTaskBtn()
		{
		}
		protected virtual void OnRewardScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnRewardScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
