//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TeamBattleDetailUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/title/e_title_txt
		public TextMeshProUGUI e_detailTitleTxt; //root/tips/e_detail_title_txt
		public REScrollRectBase e_teamScroll; //root/tips/e_team_scroll
		public BaseCell e_teamCell; //root/tips/e_team_scroll/Viewport/Content/e_team_cell
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_teamScroll.SetOnInstantiateCellAction(OnTeamScrollInit);
			e_teamScroll.SetRefreshAction(OnTeamScrollRefresh);
		}
		protected virtual void OnCloseBtn()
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
	public class TeamBattleDetailUITeamCellBase : BaseCell
	{
		public TextMeshProUGUI e_nameTxt; //root/team_battle_detail_ui/tips/e_team_scroll/Viewport/Content/e_team_cell/e_name_txt
		public TextMeshProUGUI e_lvTxt; //root/team_battle_detail_ui/tips/e_team_scroll/Viewport/Content/e_team_cell/e_lv_txt
		public Image e_dmgImg; //root/team_battle_detail_ui/tips/e_team_scroll/Viewport/Content/e_team_cell/e_dmg_img
		public Image e_dmgProgressImg; //root/team_battle_detail_ui/tips/e_team_scroll/Viewport/Content/e_team_cell/e_dmg_img/mask/e_dmg_progress_img
		public TextMeshProUGUI e_dmgProgressTxt; //root/team_battle_detail_ui/tips/e_team_scroll/Viewport/Content/e_team_cell/e_dmg_img/e_dmg_progress_txt
		public TextMeshProUGUI e_dmgTitleTxt; //root/team_battle_detail_ui/tips/e_team_scroll/Viewport/Content/e_team_cell/e_dmg_img/e_dmg_title_txt
		public TextMeshProUGUI e_dmgTxt; //root/team_battle_detail_ui/tips/e_team_scroll/Viewport/Content/e_team_cell/e_dmg_img/e_dmg_txt
		public Image e_defImg; //root/team_battle_detail_ui/tips/e_team_scroll/Viewport/Content/e_team_cell/e_def_img
		public Image e_defProgressImg; //root/team_battle_detail_ui/tips/e_team_scroll/Viewport/Content/e_team_cell/e_def_img/mask/e_def_progress_img
		public TextMeshProUGUI e_defProgressTxt; //root/team_battle_detail_ui/tips/e_team_scroll/Viewport/Content/e_team_cell/e_def_img/e_def_progress_txt
		public TextMeshProUGUI e_defTitleTxt; //root/team_battle_detail_ui/tips/e_team_scroll/Viewport/Content/e_team_cell/e_def_img/e_def_title_txt
		public TextMeshProUGUI e_defTxt; //root/team_battle_detail_ui/tips/e_team_scroll/Viewport/Content/e_team_cell/e_def_img/e_def_txt
		public Image e_healImg; //root/team_battle_detail_ui/tips/e_team_scroll/Viewport/Content/e_team_cell/e_heal_img
		public Image e_healProgressImg; //root/team_battle_detail_ui/tips/e_team_scroll/Viewport/Content/e_team_cell/e_heal_img/mask/e_heal_progress_img
		public TextMeshProUGUI e_healProgressTxt; //root/team_battle_detail_ui/tips/e_team_scroll/Viewport/Content/e_team_cell/e_heal_img/e_heal_progress_txt
		public TextMeshProUGUI e_healTitleTxt; //root/team_battle_detail_ui/tips/e_team_scroll/Viewport/Content/e_team_cell/e_heal_img/e_heal_title_txt
		public TextMeshProUGUI e_healTxt; //root/team_battle_detail_ui/tips/e_team_scroll/Viewport/Content/e_team_cell/e_heal_img/e_heal_txt
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
