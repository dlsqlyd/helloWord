//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class BossTeamUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public Image e_bgImg; //root/bg/e_bg_img
		public TextMeshProUGUI e_titleTxt; //root/e_title_txt
		public REScrollRectBase e_teamScroll; //root/content/e_team_scroll
		public BaseCell e_teamCell; //root/content/e_team_scroll/Viewport/Content/e_team_cell
		public UIClickEvent e_toggleBtn; //root/content/layout/e_toggle_btn
		public Image e_toggleActiveImg; //root/content/layout/e_toggle_btn/e_toggle_active_img
		public TextMeshProUGUI e_toggleTxt; //root/content/layout/e_toggle_txt
		public UIClickEvent e_showTipsBtn; //root/content/layout/e_show_tips_btn
		public UIClickEvent e_refreshBtn; //root/content/e_refresh_btn
		public GameObject e_tipsGo; //root/content/e_tips_go
		public TextMeshProUGUI e_tipsTxt; //root/content/e_tips_go/e_tips_txt
		public UIClickEvent e_closeTipsBtn; //root/content/e_close_tips_btn
		public GameObject e_noTeamGo; //root/content/e_no_team_go
		public TextMeshProUGUI e_noTeamTxt; //root/content/e_no_team_go/e_no_team_txt
		public GameObject e_challengeGo; //root/content/e_challenge_go
		public GameObject e_item2Go; //root/content/e_challenge_go/e_item2_go
		public UIClickEvent e_item2Btn; //root/content/e_challenge_go/e_item2_go/e_item2_btn
		public TextMeshProUGUI e_item2Txt; //root/content/e_challenge_go/e_item2_go/e_item2_txt
		public GameObject e_itemGo; //root/content/e_challenge_go/e_item_go
		public UIClickEvent e_itemBtn; //root/content/e_challenge_go/e_item_go/e_item_btn
		public TextMeshProUGUI e_itemTxt; //root/content/e_challenge_go/e_item_go/e_item_txt
		public UIClickEvent e_joinPrivateChallengeBtn; //root/content/e_challenge_go/join_private_challenge_btn/e_join_private_challenge_btn
		public TextMeshProUGUI e_btnPrivateChallengeTxt; //root/content/e_challenge_go/join_private_challenge_btn/e_join_private_challenge_btn/e_btn_private_challenge_txt
		public UIClickEvent e_createPublicBtn; //root/content/e_challenge_go/create_public_btn/e_create_public_btn
		public TextMeshProUGUI e_btnPublicTxt; //root/content/e_challenge_go/create_public_btn/e_create_public_btn/e_btn_public_txt
		public GameObject e_helpGo; //root/content/e_help_go
		public UIClickEvent e_joinPrivateBtn; //root/content/e_help_go/e_join_private_btn
		public TextMeshProUGUI e_joinPriviteTxt; //root/content/e_help_go/e_join_private_btn/layout/e_join_privite_txt
		public TextMeshProUGUI e_refreshTxt; //root/content/Image/e_refresh_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_toggleBtn.AddClickListener(OnToggleBtn);
			e_showTipsBtn.AddClickListener(OnShowTipsBtn);
			e_refreshBtn.AddClickListener(OnRefreshBtn);
			e_closeTipsBtn.AddClickListener(OnCloseTipsBtn);
			e_item2Btn.AddClickListener(OnItem2Btn);
			e_itemBtn.AddClickListener(OnItemBtn);
			e_joinPrivateChallengeBtn.AddClickListener(OnJoinPrivateChallengeBtn);
			e_createPublicBtn.AddClickListener(OnCreatePublicBtn);
			e_joinPrivateBtn.AddClickListener(OnJoinPrivateBtn);
			e_teamScroll.SetOnInstantiateCellAction(OnTeamScrollInit);
			e_teamScroll.SetRefreshAction(OnTeamScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnToggleBtn()
		{
		}
		protected virtual void OnShowTipsBtn()
		{
		}
		protected virtual void OnRefreshBtn()
		{
		}
		protected virtual void OnCloseTipsBtn()
		{
		}
		protected virtual void OnItem2Btn()
		{
		}
		protected virtual void OnItemBtn()
		{
		}
		protected virtual void OnJoinPrivateChallengeBtn()
		{
		}
		protected virtual void OnCreatePublicBtn()
		{
		}
		protected virtual void OnJoinPrivateBtn()
		{
		}
		protected virtual void OnTeamScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnTeamScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class BossTeamUITeamCellBase : BaseCell
	{
		public UIClickEvent e_joinBtn; //root/boss_team_ui/content/e_team_scroll/Viewport/Content/e_team_cell/e_join_btn
		public GameObject e_cellItemGo; //root/boss_team_ui/content/e_team_scroll/Viewport/Content/e_team_cell/e_join_btn/layout/e_cell_item_go
		public Image e_itemImg; //root/boss_team_ui/content/e_team_scroll/Viewport/Content/e_team_cell/e_join_btn/layout/e_cell_item_go/e_item_img
		public TextMeshProUGUI e_itemTxt; //root/boss_team_ui/content/e_team_scroll/Viewport/Content/e_team_cell/e_join_btn/layout/e_cell_item_go/e_item_img/e_item_txt
		public TextMeshProUGUI e_btnTxt; //root/boss_team_ui/content/e_team_scroll/Viewport/Content/e_team_cell/e_join_btn/layout/e_btn_txt
		public virtual void Init()
		{
			e_joinBtn.AddClickListener(OnJoinBtn);
		}
		protected virtual void OnJoinBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
