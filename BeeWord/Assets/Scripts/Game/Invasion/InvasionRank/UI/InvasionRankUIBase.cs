//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class InvasionRankUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public UIObject e_rankObj; //root/e_rank_obj
		public UIObject e_rewardObj; //root/e_reward_obj
		public TextMeshProUGUI e_titleTxt; //root/e_title_txt
		public UIClickEvent e_rankBtn; //root/select_state/e_rank_btn
		public GameObject e_rankLightBgGo; //root/select_state/e_rank_btn/e_rank_light_bg_go
		public TextMeshProUGUI e_rankBtnTxt; //root/select_state/e_rank_btn/e_rank_btn_txt
		public UIClickEvent e_rewardBtn; //root/select_state/e_reward_btn
		public GameObject e_rewardLightBgGo; //root/select_state/e_reward_btn/e_reward_light_bg_go
		public TextMeshProUGUI e_rewardBtnTxt; //root/select_state/e_reward_btn/e_reward_btn_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_rankBtn.AddClickListener(OnRankBtn);
			e_rewardBtn.AddClickListener(OnRewardBtn);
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
		public override void Refresh()
		{
		}

	}
	public class InvasionRankUIRankObjBase : UIObject
	{
		public Image e_bgImg; //root/invasion_rank_ui/e_rank_obj/e_bg_img
		public REScrollRectBase e_rankScroll; //root/invasion_rank_ui/e_rank_obj/e_rank_scroll
		public TextMeshProUGUI e_selfRankTitleTxt; //root/invasion_rank_ui/e_rank_obj/self_cell/e_self_rank_title_txt
		public TextMeshProUGUI e_rankTipsTxt; //root/invasion_rank_ui/e_rank_obj/e_rank_tips_txt
		public override void Init()
		{
			e_rankScroll.SetOnInstantiateCellAction(OnRankScrollInit);
			e_rankScroll.SetRefreshAction(OnRankScrollRefresh);
		}
		protected virtual void OnRankScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnRankScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class InvasionRankUIRewardObjBase : UIObject
	{
		public REScrollRectBase e_scroll; //root/invasion_rank_ui/e_reward_obj/e_scroll
		public BaseCell e_rewardCell; //root/invasion_rank_ui/e_reward_obj/e_scroll/viewport/content/e_reward_cell
		public TextMeshProUGUI e_rewardRankTipsTxt; //root/invasion_rank_ui/e_reward_obj/e_reward_rank_tips_txt
		public TextMeshProUGUI e_rewardTimeTipsTxt; //root/invasion_rank_ui/e_reward_obj/e_reward_time_tips_txt
		public override void Init()
		{
			e_scroll.SetOnInstantiateCellAction(OnScrollInit);
			e_scroll.SetRefreshAction(OnScrollRefresh);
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
	public class InvasionRankUIRewardCellBase : BaseCell
	{
		public TextMeshProUGUI e_rankTxt; //root/invasion_rank_ui/e_reward_obj/e_scroll/viewport/content/e_reward_cell/e_rank_txt
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
