//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TitleTaskUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/title_bg/e_title_txt
		public TextMeshProUGUI e_levelTitleTxt; //root/content/cur_level_node/level_title_bg/e_level_title_txt
		public Image e_sliderImg; //root/content/cur_level_node/slider_bg/e_slider_img
		public TextMeshProUGUI e_sliderValueTxt; //root/content/cur_level_node/slider_bg/e_slider_value_txt
		public TextMeshProUGUI e_levelTxt; //root/content/cur_level_node/slider_bg/level_bg/e_level_txt
		public TextMeshProUGUI e_nextLevelTitleTxt; //root/content/e_next_level_title_txt
		public TextMeshProUGUI e_scrollTitleTxt; //root/content/e_scroll_title_txt
		public REScrollRectBase e_scroll; //root/content/e_scroll
		public BaseCell e_cell; //root/content/e_scroll/viewport/content/e_cell
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_scroll.SetOnInstantiateCellAction(OnScrollInit);
			e_scroll.SetRefreshAction(OnScrollRefresh);
		}
		protected virtual void OnCloseBtn()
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
	public class TitleTaskUICellBase : BaseCell
	{
		public GameObject e_normalBgGo; //root/title_task_ui/content/e_scroll/viewport/content/e_cell/e_normal_bg_go
		public GameObject e_gotBgGo; //root/title_task_ui/content/e_scroll/viewport/content/e_cell/e_got_bg_go
		public TextMeshProUGUI e_taskNameTxt; //root/title_task_ui/content/e_scroll/viewport/content/e_cell/e_task_name_txt
		public UIClickEvent e_goBtn; //root/title_task_ui/content/e_scroll/viewport/content/e_cell/e_go_btn
		public TextMeshProUGUI e_goBtnTxt; //root/title_task_ui/content/e_scroll/viewport/content/e_cell/e_go_btn/e_go_btn_txt
		public UIClickEvent e_rewardBtn; //root/title_task_ui/content/e_scroll/viewport/content/e_cell/e_reward_btn
		public TextMeshProUGUI e_rewardBtnTxt; //root/title_task_ui/content/e_scroll/viewport/content/e_cell/e_reward_btn/e_reward_btn_txt
		public GameObject e_gotGo; //root/title_task_ui/content/e_scroll/viewport/content/e_cell/e_got_go
		public TextMeshProUGUI e_gotTxt; //root/title_task_ui/content/e_scroll/viewport/content/e_cell/e_got_go/e_got_txt
		public virtual void Init()
		{
			e_goBtn.AddClickListener(OnGoBtn);
			e_rewardBtn.AddClickListener(OnRewardBtn);
		}
		protected virtual void OnGoBtn()
		{
		}
		protected virtual void OnRewardBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
