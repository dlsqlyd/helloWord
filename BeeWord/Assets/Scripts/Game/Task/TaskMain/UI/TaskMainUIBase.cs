//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TaskMainUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/e_title_txt
		public TextMeshProUGUI e_mainTasktitleTxt; //root/bg/e_mainTasktitle_txt
		public TextMeshProUGUI e_otherTasktitleTxt; //root/bg/e_otherTasktitle_txt
		public UIClickEvent e_taskListBtn; //root/bg/e_taskList_btn
		public TextMeshProUGUI e_taskListTxt; //root/bg/e_taskList_btn/e_taskList_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_taskListBtn.AddClickListener(OnTaskListBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnTaskListBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
