//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ArenaMainUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public RectTransform e_heroNodeRtf; //root/e_hero_node_rtf
		public TextMeshProUGUI e_rankTitleTxt; //root/e_rank_title_txt
		public UIClickEvent e_historyBtn; //root/e_history_btn
		public TextMeshProUGUI e_historyBtnTxt; //root/e_history_btn/e_history_btn_txt
		public UIClickEvent e_rewardBtn; //root/e_reward_btn
		public TextMeshProUGUI e_rewardBtnTxt; //root/e_reward_btn/e_reward_btn_txt
		public TextMeshProUGUI e_countdownTxt; //root/e_countdown_txt
		public REScrollRectBase e_rankScroll; //root/e_rank_scroll
		public BaseCell e_rankCell; //root/e_rank_scroll/viewport/content/e_rank_cell
		public TextMeshProUGUI e_myRankTxt; //root/myself_rank_rtf/my_rank_text_bg_img/e_my_rank_txt
		public TextMeshProUGUI e_challengeRemainTxt; //root/challenge_btn/e_challenge_remain_txt
		public UIClickEvent e_challengeBtn; //root/challenge_btn/e_challenge_btn
		public RectTransform e_challengeLayoutRtf; //root/challenge_btn/e_challenge_btn/e_challenge_layout_rtf
		public Image e_challengeTicketImg; //root/challenge_btn/e_challenge_btn/e_challenge_layout_rtf/e_challenge_ticket_img
		public TextMeshProUGUI e_challengeBtnTxt; //root/challenge_btn/e_challenge_btn/e_challenge_layout_rtf/e_challenge_btn_txt
		public UIClickEvent e_backBtn; //root/e_back_btn
		public UIClickEvent e_formationBtn; //root/e_formation_btn
		public TextMeshProUGUI e_formationBtnTxt; //root/e_formation_btn/e_formation_btn_txt
		public GameObject e_safeGo; //root/e_safe_go
		public RectTransform e_resNodeRtf; //root/e_safe_go/e_res_node_rtf
		public UIClickEvent e_helpBtn; //root/e_safe_go/e_help_btn
		public UIClickEvent e_shopBtn; //root/e_safe_go/e_shop_btn
		public UIClickEvent e_iconBtn; //root/e_safe_go/e_shop_btn/e_icon_btn
		public TextMeshProUGUI e_shopTxt; //root/e_safe_go/e_shop_btn/e_shop_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_historyBtn.AddClickListener(OnHistoryBtn);
			e_rewardBtn.AddClickListener(OnRewardBtn);
			e_challengeBtn.AddClickListener(OnChallengeBtn);
			e_backBtn.AddClickListener(OnBackBtn);
			e_formationBtn.AddClickListener(OnFormationBtn);
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_shopBtn.AddClickListener(OnShopBtn);
			e_iconBtn.AddClickListener(OnIconBtn);
			e_rankScroll.SetOnInstantiateCellAction(OnRankScrollInit);
			e_rankScroll.SetRefreshAction(OnRankScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnHistoryBtn()
		{
		}
		protected virtual void OnRewardBtn()
		{
		}
		protected virtual void OnChallengeBtn()
		{
		}
		protected virtual void OnBackBtn()
		{
		}
		protected virtual void OnFormationBtn()
		{
		}
		protected virtual void OnHelpBtn()
		{
		}
		protected virtual void OnShopBtn()
		{
		}
		protected virtual void OnIconBtn()
		{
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
	public class ArenaMainUIRankCellBase : BaseCell
	{
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
