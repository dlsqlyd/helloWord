//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ToparenaHallUIBase : BaseUI
	{
		public GameObject e_safeGo; //root/e_safe_go
		public UIClickEvent e_helpBtn; //root/e_safe_go/e_help_btn
		public TextMeshProUGUI e_titleTxt; //root/e_safe_go/e_title_txt
		public TextMeshProUGUI e_zoneTxt; //root/e_safe_go/zone_bg/e_zone_txt
		public UIClickEvent e_rewardBtn; //root/bottom_node/e_reward_btn
		public TextMeshProUGUI e_rewardBtnTxt; //root/bottom_node/e_reward_btn/e_reward_btn_txt
		public UIClickEvent e_recordBtn; //root/bottom_node/e_record_btn
		public TextMeshProUGUI e_recordBtnTxt; //root/bottom_node/e_record_btn/e_record_btn_txt
		public TextMeshProUGUI e_timeTxt; //root/bottom_node/time_bg_img/e_time_txt
		public REScrollRectBase e_rankScroll; //root/bottom_node/e_rank_scroll
		public TextMeshProUGUI e_selfRankTitleTxt; //root/bottom_node/self_cell/e_self_rank_title_txt
		public UIClickEvent e_backBtn; //root/bottom_node/bottom/back_bg/e_back_btn
		public UIClickEvent e_challengeBtn; //root/bottom_node/bottom/e_challenge_btn
		public TextMeshProUGUI e_challengeBtnTxt; //root/bottom_node/bottom/e_challenge_btn/e_challenge_btn_txt
		public TextMeshProUGUI e_tipsTxt; //root/bottom_node/bottom/e_tips_txt
		public override void Init()
		{
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_rewardBtn.AddClickListener(OnRewardBtn);
			e_recordBtn.AddClickListener(OnRecordBtn);
			e_backBtn.AddClickListener(OnBackBtn);
			e_challengeBtn.AddClickListener(OnChallengeBtn);
			e_rankScroll.SetOnInstantiateCellAction(OnRankScrollInit);
			e_rankScroll.SetRefreshAction(OnRankScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnHelpBtn()
		{
		}
		protected virtual void OnRewardBtn()
		{
		}
		protected virtual void OnRecordBtn()
		{
		}
		protected virtual void OnBackBtn()
		{
		}
		protected virtual void OnChallengeBtn()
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
}
