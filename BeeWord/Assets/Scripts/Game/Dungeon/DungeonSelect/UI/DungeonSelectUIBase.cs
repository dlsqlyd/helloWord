//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class DungeonSelectUIBase : BaseUI
	{
		public UIObject e_towerObj; //root/content/e_tower_obj
		public UIObject e_invasionObj; //root/content/e_invasion_obj
		public UIObject e_shadowObj; //root/content/e_invasion_obj
		public UIClickEvent e_closeBtn; //root/content/e_close_btn
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class DungeonSelectUIDungeonObjBase : UIObject
	{
		public UIClickEvent e_helpBtn; //root/dungeon_select_ui/content/e_dungeon_obj/e_help_btn
		public REScrollRectBase e_dungeonScroll; //root/dungeon_select_ui/content/e_dungeon_obj/e_dungeon_scroll
		public BaseCell e_dungeonCell; //root/dungeon_select_ui/content/e_dungeon_obj/e_dungeon_scroll/Viewport/Content/e_dungeon_cell
		public TextMeshProUGUI e_titleTxt; //root/dungeon_select_ui/content/e_dungeon_obj/title/e_title_txt
		public override void Init()
		{
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_dungeonScroll.SetOnInstantiateCellAction(OnDungeonScrollInit);
			e_dungeonScroll.SetRefreshAction(OnDungeonScrollRefresh);
		}
		protected virtual void OnHelpBtn()
		{
		}
		protected virtual void OnDungeonScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnDungeonScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class DungeonSelectUITowerObjBase : UIObject
	{
		public UIClickEvent e_helpBtn; //root/dungeon_select_ui/content/e_tower_obj/e_help_btn
		public TextMeshProUGUI e_titleTxt; //root/dungeon_select_ui/content/e_tower_obj/title/e_title_txt
		public REScrollRectBase e_towerScroll; //root/dungeon_select_ui/content/e_tower_obj/e_tower_scroll
		public BaseCell e_towerCell; //root/dungeon_select_ui/content/e_tower_obj/e_tower_scroll/Viewport/Content/e_tower_cell
		public override void Init()
		{
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_towerScroll.SetOnInstantiateCellAction(OnTowerScrollInit);
			e_towerScroll.SetRefreshAction(OnTowerScrollRefresh);
		}
		protected virtual void OnHelpBtn()
		{
		}
		protected virtual void OnTowerScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnTowerScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class DungeonSelectUIBossObjBase : UIObject
	{
		public UIClickEvent e_helpBtn; //root/dungeon_select_ui/content/e_boss_obj/e_help_btn
		public TextMeshProUGUI e_titleTxt; //root/dungeon_select_ui/content/e_boss_obj/title/e_title_txt
		public GameObject e_monsterGo; //root/dungeon_select_ui/content/e_boss_obj/e_monster_go
		public UIClickEvent e_rightBtn; //root/dungeon_select_ui/content/e_boss_obj/e_right_btn
		public UIClickEvent e_leftBtn; //root/dungeon_select_ui/content/e_boss_obj/e_left_btn
		public Image e_lockImg; //root/dungeon_select_ui/content/e_boss_obj/e_lock_img
		public RectTransform e_attrRootRtf; //root/dungeon_select_ui/content/e_boss_obj/tips/Scroll View/Viewport/e_attr_root_rtf
		public UIClickEvent e_attrBtn; //root/dungeon_select_ui/content/e_boss_obj/tips/Scroll View/e_attr_btn
		public TextMeshProUGUI e_nameTxt; //root/dungeon_select_ui/content/e_boss_obj/tips/e_name_txt
		public TextMeshProUGUI e_notSkillTxt; //root/dungeon_select_ui/content/e_boss_obj/tips/e_not_skill_txt
		public TextMeshProUGUI e_rewardTitleTxt; //root/dungeon_select_ui/content/e_boss_obj/tips/reward/e_reward_title_txt
		public REScrollRectBase e_rewardScroll; //root/dungeon_select_ui/content/e_boss_obj/tips/reward/list/e_reward_scroll
		public UIClickEvent e_challengeBtn; //root/dungeon_select_ui/content/e_boss_obj/tips/challenge_btn/e_challenge_btn
		public TextMeshProUGUI e_challengeBtnTxt; //root/dungeon_select_ui/content/e_boss_obj/tips/challenge_btn/e_challenge_btn/e_challenge_btn_txt
		public TextMeshProUGUI e_lockTipTxt; //root/dungeon_select_ui/content/e_boss_obj/tips/e_lock_tip_txt
		public TextMeshProUGUI e_timeTxt; //root/dungeon_select_ui/content/e_boss_obj/e_time_txt
		public override void Init()
		{
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_rightBtn.AddClickListener(OnRightBtn);
			e_leftBtn.AddClickListener(OnLeftBtn);
			e_attrBtn.AddClickListener(OnAttrBtn);
			e_challengeBtn.AddClickListener(OnChallengeBtn);
			e_rewardScroll.SetOnInstantiateCellAction(OnRewardScrollInit);
			e_rewardScroll.SetRefreshAction(OnRewardScrollRefresh);
		}
		protected virtual void OnHelpBtn()
		{
		}
		protected virtual void OnRightBtn()
		{
		}
		protected virtual void OnLeftBtn()
		{
		}
		protected virtual void OnAttrBtn()
		{
		}
		protected virtual void OnChallengeBtn()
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
	public class DungeonSelectUIInvasionObjBase : UIObject
	{
		public GameObject e_safeGo; //root/dungeon_select_ui/content/e_invasion_obj/e_safe_go
		public UIClickEvent e_helpBtn; //root/dungeon_select_ui/content/e_invasion_obj/e_safe_go/e_help_btn
		public TextMeshProUGUI e_titleTxt; //root/dungeon_select_ui/content/e_invasion_obj/e_safe_go/title/e_title_txt
		public TextMeshProUGUI e_timeTxt; //root/dungeon_select_ui/content/e_invasion_obj/e_safe_go/e_time_txt
		public GameObject e_monsterGo; //root/dungeon_select_ui/content/e_invasion_obj/e_monster_go
		public TextMeshProUGUI e_bossNameTxt; //root/dungeon_select_ui/content/e_invasion_obj/e_boss_name_txt
		public UIClickEvent e_skillBtn; //root/dungeon_select_ui/content/e_invasion_obj/e_skill_btn
		public TextMeshProUGUI e_skillBtnNameTxt; //root/dungeon_select_ui/content/e_invasion_obj/e_skill_btn/e_skill_btn_name_txt
		public TextMeshProUGUI e_rankTitleTxt; //root/dungeon_select_ui/content/e_invasion_obj/middle_node/rank_node/e_rank_title_txt
		public TextMeshProUGUI e_rankTxt; //root/dungeon_select_ui/content/e_invasion_obj/middle_node/rank_node/e_rank_txt
		public UIClickEvent e_rankBtn; //root/dungeon_select_ui/content/e_invasion_obj/middle_node/e_rank_btn
		public TextMeshProUGUI e_rankBtnNameTxt; //root/dungeon_select_ui/content/e_invasion_obj/middle_node/e_rank_btn/e_rank_btn_name_txt
		public TextMeshProUGUI e_powerTitleTxt; //root/dungeon_select_ui/content/e_invasion_obj/middle_node/e_power_title_txt
		public TextMeshProUGUI e_powerTxt; //root/dungeon_select_ui/content/e_invasion_obj/middle_node/e_power_txt
		public TextMeshProUGUI e_rewardTitleTxt; //root/dungeon_select_ui/content/e_invasion_obj/reward_node/e_reward_title_txt
		public TextMeshProUGUI e_challengeTimeTxt; //root/dungeon_select_ui/content/e_invasion_obj/e_challenge_time_txt
		public UIClickEvent e_challengeBtn; //root/dungeon_select_ui/content/e_invasion_obj/e_challenge_btn
		public TextMeshProUGUI e_challengeBtnTxt; //root/dungeon_select_ui/content/e_invasion_obj/e_challenge_btn/e_challenge_btn_txt
		public UIClickEvent e_sweepBtn; //root/dungeon_select_ui/content/e_invasion_obj/e_sweep_btn
		public TextMeshProUGUI e_sweepBtnTxt; //root/dungeon_select_ui/content/e_invasion_obj/e_sweep_btn/e_sweep_btn_txt
		public UIClickEvent e_adBtn; //root/dungeon_select_ui/content/e_invasion_obj/e_ad_btn
		public TextMeshProUGUI e_adBtnTxt; //root/dungeon_select_ui/content/e_invasion_obj/e_ad_btn/e_ad_btn_txt
		public override void Init()
		{
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_skillBtn.AddClickListener(OnSkillBtn);
			e_rankBtn.AddClickListener(OnRankBtn);
			e_challengeBtn.AddClickListener(OnChallengeBtn);
			e_sweepBtn.AddClickListener(OnSweepBtn);
			e_adBtn.AddClickListener(OnAdBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnHelpBtn()
		{
		}
		protected virtual void OnSkillBtn()
		{
		}
		protected virtual void OnRankBtn()
		{
		}
		protected virtual void OnChallengeBtn()
		{
		}
		protected virtual void OnSweepBtn()
		{
		}
		protected virtual void OnAdBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class DungeonSelectUIDungeonCellBase : BaseCell
	{
		public UIClickEvent e_bgBtn; //root/dungeon_select_ui/content/e_dungeon_obj/e_dungeon_scroll/Viewport/Content/e_dungeon_cell/bg_btn/e_bg_btn
		public Image e_iconImg; //root/dungeon_select_ui/content/e_dungeon_obj/e_dungeon_scroll/Viewport/Content/e_dungeon_cell/bg_btn/e_bg_btn/e_icon_img
		public TextMeshProUGUI e_lockTxt; //root/dungeon_select_ui/content/e_dungeon_obj/e_dungeon_scroll/Viewport/Content/e_dungeon_cell/e_lock_txt
		public GameObject e_challengeGo; //root/dungeon_select_ui/content/e_dungeon_obj/e_dungeon_scroll/Viewport/Content/e_dungeon_cell/btn/e_challenge_go
		public UIClickEvent e_challengeBtn; //root/dungeon_select_ui/content/e_dungeon_obj/e_dungeon_scroll/Viewport/Content/e_dungeon_cell/btn/e_challenge_go/e_challenge_btn
		public Image e_itemImg; //root/dungeon_select_ui/content/e_dungeon_obj/e_dungeon_scroll/Viewport/Content/e_dungeon_cell/btn/e_challenge_go/e_challenge_btn/layout/e_item_img
		public TextMeshProUGUI e_itemTxt; //root/dungeon_select_ui/content/e_dungeon_obj/e_dungeon_scroll/Viewport/Content/e_dungeon_cell/btn/e_challenge_go/e_challenge_btn/layout/e_item_img/e_item_txt
		public TextMeshProUGUI e_btnTxt; //root/dungeon_select_ui/content/e_dungeon_obj/e_dungeon_scroll/Viewport/Content/e_dungeon_cell/btn/e_challenge_go/e_challenge_btn/layout/e_btn_txt
		public GameObject e_freeGo; //root/dungeon_select_ui/content/e_dungeon_obj/e_dungeon_scroll/Viewport/Content/e_dungeon_cell/btn/e_free_go
		public UIClickEvent e_freeBtn; //root/dungeon_select_ui/content/e_dungeon_obj/e_dungeon_scroll/Viewport/Content/e_dungeon_cell/btn/e_free_go/e_free_btn
		public TextMeshProUGUI e_freeBtnTxt; //root/dungeon_select_ui/content/e_dungeon_obj/e_dungeon_scroll/Viewport/Content/e_dungeon_cell/btn/e_free_go/e_free_btn/e_free_btn_txt
		public TextMeshProUGUI e_nameTxt; //root/dungeon_select_ui/content/e_dungeon_obj/e_dungeon_scroll/Viewport/Content/e_dungeon_cell/e_name_txt
		public virtual void Init()
		{
			e_bgBtn.AddClickListener(OnBgBtn);
			e_challengeBtn.AddClickListener(OnChallengeBtn);
			e_freeBtn.AddClickListener(OnFreeBtn);
		}
		protected virtual void OnBgBtn()
		{
		}
		protected virtual void OnChallengeBtn()
		{
		}
		protected virtual void OnFreeBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
	public class DungeonSelectUITowerCellBase : BaseCell
	{
		public Image e_iconImg; //root/dungeon_select_ui/content/e_tower_obj/e_tower_scroll/Viewport/Content/e_tower_cell/e_icon_img
		public Image e_titleImg; //root/dungeon_select_ui/content/e_tower_obj/e_tower_scroll/Viewport/Content/e_tower_cell/e_title_img
		public TextMeshProUGUI e_titleTxt; //root/dungeon_select_ui/content/e_tower_obj/e_tower_scroll/Viewport/Content/e_tower_cell/e_title_img/e_title_txt
		public GameObject e_monsterGo; //root/dungeon_select_ui/content/e_tower_obj/e_tower_scroll/Viewport/Content/e_tower_cell/e_monster_go
		public GameObject e_lockGo; //root/dungeon_select_ui/content/e_tower_obj/e_tower_scroll/Viewport/Content/e_tower_cell/e_lock_go
		public TextMeshProUGUI e_tipsTxt; //root/dungeon_select_ui/content/e_tower_obj/e_tower_scroll/Viewport/Content/e_tower_cell/e_lock_go/e_tips_txt
		public GameObject e_redGo; //root/dungeon_select_ui/content/e_tower_obj/e_tower_scroll/Viewport/Content/e_tower_cell/e_red_go
		public TextMeshProUGUI e_floorNumTxt; //root/dungeon_select_ui/content/e_tower_obj/e_tower_scroll/Viewport/Content/e_tower_cell/floor_img/e_floor_num_txt
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
