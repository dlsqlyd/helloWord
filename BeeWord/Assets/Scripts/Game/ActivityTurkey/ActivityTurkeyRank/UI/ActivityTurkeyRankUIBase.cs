//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityTurkeyRankUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public UIClickEvent e_rankBtn; //root/content/tab_nodes/e_rank_btn
		public GameObject e_rankLightBgGo; //root/content/tab_nodes/e_rank_btn/e_rank_light_bg_go
		public TextMeshProUGUI e_rankBtnTxt; //root/content/tab_nodes/e_rank_btn/e_rank_btn_txt
		public UIClickEvent e_rewardBtn; //root/content/tab_nodes/e_reward_btn
		public GameObject e_rewardLightBgGo; //root/content/tab_nodes/e_reward_btn/e_reward_light_bg_go
		public TextMeshProUGUI e_rewardBtnTxt; //root/content/tab_nodes/e_reward_btn/e_reward_btn_txt
		public GameObject e_rankGo; //root/content/e_rank_go
		public REScrollRectBase e_rankScroll; //root/content/e_rank_go/e_rank_scroll
		public TextMeshProUGUI e_selfRankTitleTxt; //root/content/e_rank_go/e_rank_scroll/self_cell/e_self_rank_title_txt
		public TextMeshProUGUI e_rankTipsTxt; //root/content/e_rank_go/e_rank_scroll/e_rank_tips_txt
		public GameObject e_rewardGo; //root/content/e_reward_go
		public REScrollRectBase e_rewardScroll; //root/content/e_reward_go/e_reward_scroll
		public BaseCell e_rewardCell; //root/content/e_reward_go/e_reward_scroll/viewport/content/e_reward_cell
		public TextMeshProUGUI e_rewardTipsTxt; //root/content/e_reward_go/e_reward_scroll/e_reward_tips_txt
		public TextMeshProUGUI e_titleTxt; //root/e_title_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_rankBtn.AddClickListener(OnRankBtn);
			e_rewardBtn.AddClickListener(OnRewardBtn);
			e_rankScroll.SetOnInstantiateCellAction(OnRankScrollInit);
			e_rankScroll.SetRefreshAction(OnRankScrollRefresh);
			e_rewardScroll.SetOnInstantiateCellAction(OnRewardScrollInit);
			e_rewardScroll.SetRefreshAction(OnRewardScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnRankBtn()
		{
		}
		protected virtual void OnRewardBtn()
		{
		}
		protected virtual void OnRankScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnRankScrollRefresh(int idx, BaseCell baseCell)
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
	public class ActivityTurkeyRankUIRewardCellBase : BaseCell
	{
		public TextMeshProUGUI e_rankTxt; //root/activityTurkey_rank_ui/content/e_reward_go/e_reward_scroll/viewport/content/e_reward_cell/e_rank_txt
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
