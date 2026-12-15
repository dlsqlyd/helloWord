//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class AdventureMainObjBase : UIObject
	{
		public Image e_backTopBgImg; //root/e_back_top_bg_img
		public Image e_backBottomBgImg; //root/e_back_bottom_bg_img
		public ScrollRect e_uscroll; //root/e_uscroll
		public Image e_chapterBgImg; //root/e_uscroll/viewport/content/e_chapter_bg_img
		public RectTransform e_routeNodeRtf; //root/e_uscroll/viewport/content/e_chapter_bg_img/e_route_node_rtf
		public RectTransform e_bannerNodeRtf; //root/e_uscroll/viewport/content/e_chapter_bg_img/e_banner_node_rtf
		public GameObject e_safeGo; //root/e_safe_go
		public RectTransform e_chapterProgressNodeRtf; //root/e_chapter_progress_node_rtf
		public Image e_chapterProgressImg; //root/e_chapter_progress_node_rtf/chapter_progress_bg/e_chapter_progress_img
		public TextMeshProUGUI e_chapterNameTxt; //root/e_chapter_progress_node_rtf/e_chapter_name_txt
		public Image e_showRewardsImg; //root/e_show_rewards_img
		public UIClickEvent e_showRewardsCloseBtn; //root/e_show_rewards_img/e_show_rewards_close_btn
		public Image e_frontBgImg; //root/bottom_node/e_front_bg_img
		public RectTransform e_battleRootRtf; //root/bottom_node/e_battle_root_rtf
		public UIClickEvent e_talentBtn; //root/e_talent_btn
		public TextMeshProUGUI e_talentBtnTxt; //root/e_talent_btn/e_talent_btn_txt
		public UIClickEvent e_challengeBtn; //root/e_challenge_btn
		public TextMeshProUGUI e_powerCostTxt; //root/e_challenge_btn/bg/e_power_cost_txt
		public TextMeshProUGUI e_challengeBtnTxt; //root/e_challenge_btn/e_challenge_btn_txt
		public override void Init()
		{
			e_showRewardsCloseBtn.AddClickListener(OnShowRewardsCloseBtn);
			e_talentBtn.AddClickListener(OnTalentBtn);
			e_challengeBtn.AddClickListener(OnChallengeBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnShowRewardsCloseBtn()
		{
		}
		protected virtual void OnTalentBtn()
		{
		}
		protected virtual void OnChallengeBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
