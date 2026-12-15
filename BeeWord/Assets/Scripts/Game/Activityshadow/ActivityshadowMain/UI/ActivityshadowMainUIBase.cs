//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityshadowMainUIBase : UIObject
	{
		public TextMeshProUGUI e_titleTxt;
		public GameObject e_bgGo; //root/e_bg_go
		public GameObject e_safeGo; //root/e_safe_go
		public UIClickEvent e_helpBtn; //root/e_safe_go/e_help_btn
		// public GameObject e_activityEndGo; //root/e_safe_go/e_activity_end_go
		// public TextMeshProUGUI e_activityEndTimeTxt; //root/e_safe_go/e_activity_end_go/e_activity_end_time_txt
		public UIObject e_exploreObj; //root/e_explore_obj
		public UIObject e_monsterObj; //root/e_monster_obj
		public UIObject e_holeObj; //root/e_hole_obj
		public UIObject e_boxObj; //root/e_box_obj
		public UIObject e_shopObj; //root/e_shop_obj
		public UIObject e_pvpObj; //root/e_pvp_obj
		public UIClickEvent e_giftBtn; //root/bottom_btn/e_gift_btn
		public TextMeshProUGUI e_giftTxt; //root/bottom_btn/e_gift_btn/e_gift_txt
		public TextMeshProUGUI e_giftTimeTxt; //root/bottom_btn/e_gift_btn/e_gift_time_txt
		public UIClickEvent e_rankBtn; //root/bottom_btn/e_rank_btn
		public TextMeshProUGUI e_rankTxt; //root/bottom_btn/e_rank_btn/e_rank_txt
		public UIClickEvent e_boxBtn; //root/bottom_btn/e_box_btn
		public TextMeshProUGUI e_boxTxt; //root/bottom_btn/e_box_btn/e_box_txt
		public UIClickEvent e_recordBtn; //root/bottom_btn/e_record_btn
		public TextMeshProUGUI e_recordTxt; //root/bottom_btn/e_record_btn/e_record_txt
		public TextMeshProUGUI e_exploreEndTxt;
		public TextMeshProUGUI e_warriorEnterTxt;

        public TextMeshProUGUI e_exploreItemNumTxt; //root/activityshadow_main_ui/e_explore_obj/e_explore_bottom_go/item_cell/e_explore_item_num_txt
		public UIClickEvent e_exploreItemAddBtn; //root/activityshadow_main_ui/e_explore_obj/e_explore_bottom_go/item_cell/e_explore_item_add_btn
		public UIClickEvent e_staminaBtn; //root/activityshadow_main_ui/e_explore_obj/e_explore_bottom_go/item_cell/e_stamina_btn
		public TextMeshProUGUI e_exploreItemTimeTxt; //root/activityshadow_main_ui/e_explore_obj/e_explore_bottom_go/e_explore_item_time_txt
		public GameObject e_PowerGo; 
		public UIClickEvent e_warriorEnterBtn;
        public override void Init()
		{
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_giftBtn.AddClickListener(OnGiftBtn);
			e_rankBtn.AddClickListener(OnRankBtn);
			e_boxBtn.AddClickListener(OnBoxBtn);
			e_recordBtn.AddClickListener(OnRecordBtn);
			e_exploreItemAddBtn.AddClickListener(OnExploreItemAddBtn);
			e_staminaBtn.AddClickListener(OnStaminaBtn);
			e_warriorEnterBtn.AddClickListener(OnWarriorEnterBtn);
            var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnExploreItemAddBtn()
		{
		}
		protected virtual void OnStaminaBtn()
		{
		}
		protected virtual void OnHelpBtn()
		{
		}
	
		protected virtual void OnGiftBtn()
		{
		}
		protected virtual void OnRankBtn()
		{
		}
		protected virtual void OnBoxBtn()
		{
		}
		protected virtual void OnRecordBtn()
		{
		}
        protected virtual void OnWarriorEnterBtn()
        {
        }
        protected virtual void OnCloseBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ActivityshadowMainUIExploreObjBase : UIObject
	{
		public GameObject e_exploreBottomGo; //root/activityshadow_main_ui/e_explore_obj/e_explore_bottom_go
		public UIClickEvent e_exploreBtn; //root/activityshadow_main_ui/e_explore_obj/e_explore_bottom_go/explore_btn/e_explore_btn
		public TextMeshProUGUI e_exploreNumTxt; //root/activityshadow_main_ui/e_explore_obj/e_explore_bottom_go/explore_btn/e_explore_btn/e_explore_num_txt
		public TextMeshProUGUI e_exploreBtnTxt; //root/activityshadow_main_ui/e_explore_obj/e_explore_bottom_go/explore_btn/e_explore_btn/e_explore_btn_txt
		public override void Init()
		{
			e_exploreBtn.AddClickListener(OnExploreBtn);

		}
		protected virtual void OnExploreBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ActivityshadowMainUIMonsterObjBase : UIObject
	{
		public TextMeshProUGUI e_monsterTimeTxt; //root/activityshadow_main_ui/e_monster_obj/monster_bottom_go/e_monster_time_txt
		public UIClickEvent e_monsterChallengeBtn; //root/activityshadow_main_ui/e_monster_obj/monster_bottom_go/monster_challenge_btn/monster_challenge_btn1/e_monster_challenge_btn
		public TextMeshProUGUI e_monsterChallengeTxt; //root/activityshadow_main_ui/e_monster_obj/monster_bottom_go/monster_challenge_btn/monster_challenge_btn1/e_monster_challenge_btn/e_monster_challenge_txt
		public UIClickEvent e_monsterAvoidBtn; //root/activityshadow_main_ui/e_monster_obj/monster_bottom_go/monster_avoid_btn/monster_avoid_btn1/e_monster_avoid_btn
		public TextMeshProUGUI e_monsterAvoidTxt; //root/activityshadow_main_ui/e_monster_obj/monster_bottom_go/monster_avoid_btn/monster_avoid_btn1/e_monster_avoid_btn/e_monster_avoid_txt
		public UIClickEvent e_monsterMarkBtn; //root/activityshadow_main_ui/e_monster_obj/monster_bottom_go/monster_mark_btn/monster_mark_btn1/e_monster_mark_btn
		public TextMeshProUGUI e_monsterMarkTxt; //root/activityshadow_main_ui/e_monster_obj/monster_bottom_go/monster_mark_btn/monster_mark_btn1/e_monster_mark_btn/e_monster_mark_txt
		public TextMeshProUGUI e_monsterMarkedTxt; //root/activityshadow_main_ui/e_monster_obj/monster_bottom_go/monster_mark_btn/monster_mark_btn1/e_monster_marked_txt
		public TextMeshProUGUI e_defNameTxt; //root/activityshadow_main_ui/e_monster_obj/def_name_bg/e_def_name_txt
		public RESlider e_hpSlider; //root/activityshadow_main_ui/e_monster_obj/hp_bg/e_hp_slider
		public TextMeshProUGUI e_hpTxt; //root/activityshadow_main_ui/e_monster_obj/e_hp_txt
		public GameObject e_spineGo; //root/activityshadow_main_ui/e_monster_obj/e_spine_go
		public UIClickEvent e_searchBtn; //root/activityshadow_main_ui/e_monster_obj/e_search_btn
		public TextMeshProUGUI e_powerTxt;
		public override void Init()
		{
			e_monsterChallengeBtn.AddClickListener(OnMonsterChallengeBtn);
			e_monsterAvoidBtn.AddClickListener(OnMonsterAvoidBtn);
			e_monsterMarkBtn.AddClickListener(OnMonsterMarkBtn);
			e_searchBtn.AddClickListener(OnSearchBtn);
		}
		protected virtual void OnMonsterChallengeBtn()
		{
		}
		protected virtual void OnMonsterAvoidBtn()
		{
		}
		protected virtual void OnMonsterMarkBtn()
		{
		}
		protected virtual void OnSearchBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ActivityshadowMainUIHoleObjBase : UIObject
	{
		public TextMeshProUGUI e_holeTitleTxt; //root/activityshadow_main_ui/e_hole_obj/hole_bottom_go/e_hole_title_txt
		public TextMeshProUGUI e_holeDesTxt; //root/activityshadow_main_ui/e_hole_obj/hole_bottom_go/e_hole_des_txt
		public UIClickEvent e_holeEnterBtn; //root/activityshadow_main_ui/e_hole_obj/hole_bottom_go/hole_enter_btn/hole_enter_btn1/e_hole_enter_btn
		public TextMeshProUGUI e_holeEnterTxt; //root/activityshadow_main_ui/e_hole_obj/hole_bottom_go/hole_enter_btn/hole_enter_btn1/e_hole_enter_btn/e_hole_enter_txt
		public override void Init()
		{
			e_holeEnterBtn.AddClickListener(OnHoleEnterBtn);
		}
		protected virtual void OnHoleEnterBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ActivityshadowMainUIBoxObjBase : UIObject
	{
		public TextMeshProUGUI e_boxTitleTxt; //root/activityshadow_main_ui/e_box_obj/box_bottom_go/e_box_title_txt
		public TextMeshProUGUI e_boxDesTxt; //root/activityshadow_main_ui/e_box_obj/box_bottom_go/e_box_des_txt
		public UIClickEvent e_boxRecoveryBtn; //root/activityshadow_main_ui/e_box_obj/box_bottom_go/box_recovery_btn/box_recovery_btn1/e_box_recovery_btn
		public TextMeshProUGUI e_boxRecoveryTxt; //root/activityshadow_main_ui/e_box_obj/box_bottom_go/box_recovery_btn/box_recovery_btn1/e_box_recovery_btn/e_box_recovery_txt
		public override void Init()
		{
			e_boxRecoveryBtn.AddClickListener(OnBoxRecoveryBtn);
		}
		protected virtual void OnBoxRecoveryBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ActivityshadowMainUIShopObjBase : UIObject
	{
		public TextMeshProUGUI e_shopTitleTxt; //root/activityshadow_main_ui/e_shop_obj/shop_bottom_go/e_shop_title_txt
		public TextMeshProUGUI e_shopDesTxt; //root/activityshadow_main_ui/e_shop_obj/shop_bottom_go/e_shop_des_txt
		public UIClickEvent e_shopCheckBtn; //root/activityshadow_main_ui/e_shop_obj/shop_bottom_go/shop_check_btn/shop_check_btn1/e_shop_check_btn
		public TextMeshProUGUI e_shopCheckTxt; //root/activityshadow_main_ui/e_shop_obj/shop_bottom_go/shop_check_btn/shop_check_btn1/e_shop_check_btn/e_shop_check_txt
		public override void Init()
		{
			e_shopCheckBtn.AddClickListener(OnShopCheckBtn);
		}
		protected virtual void OnShopCheckBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ActivityshadowMainUIRestObjBase : UIObject
	{
		public TextMeshProUGUI e_restDesTxt; //root/activityshadow_main_ui/e_rest_obj/rest_bottom_go/e_rest_des_txt
		public TextMeshProUGUI e_restTimeDesTxt; //root/activityshadow_main_ui/e_rest_obj/rest_bottom_go/e_rest_time_des_txt
		public TextMeshProUGUI e_restTimeTxt; //root/activityshadow_main_ui/e_rest_obj/rest_bottom_go/time_bg_img/e_rest_time_txt
		public override void Init()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ActivityshadowMainUIPvpObjBase : UIObject
	{
		public TextMeshProUGUI e_pvpTimeTxt; //root/activityshadow_main_ui/e_pvp_obj/pvp_bottom_go/e_pvp_time_txt
		public UIClickEvent e_pvpChallengeBtn; //root/activityshadow_main_ui/e_pvp_obj/pvp_bottom_go/pvp_challenge_btn/pvp_avoid_btn1/e_pvp_challenge_btn
		public TextMeshProUGUI e_pvpChallengeTxt; //root/activityshadow_main_ui/e_pvp_obj/pvp_bottom_go/pvp_challenge_btn/pvp_avoid_btn1/e_pvp_challenge_btn/e_pvp_challenge_txt
		public UIClickEvent e_pvpAvoidBtn; //root/activityshadow_main_ui/e_pvp_obj/pvp_bottom_go/pvp_avoid_btn/pvp_avoid_btn1/e_pvp_avoid_btn
		public TextMeshProUGUI e_pvpAvoidTxt; //root/activityshadow_main_ui/e_pvp_obj/pvp_bottom_go/pvp_avoid_btn/pvp_avoid_btn1/e_pvp_avoid_btn/e_pvp_avoid_txt
		public UIClickEvent e_pvpMarkBtn; //root/activityshadow_main_ui/e_pvp_obj/pvp_bottom_go/pvp_mark_btn/pvp_mark_btn1/e_pvp_mark_btn
		public TextMeshProUGUI e_pvpMarkTxt; //root/activityshadow_main_ui/e_pvp_obj/pvp_bottom_go/pvp_mark_btn/pvp_mark_btn1/e_pvp_mark_btn/e_pvp_mark_txt
		public TextMeshProUGUI e_pvpMarkedTxt; //root/activityshadow_main_ui/e_pvp_obj/pvp_bottom_go/pvp_mark_btn/pvp_mark_btn1/e_pvp_marked_txt
		public TextMeshProUGUI e_defNameTxt; //root/activityshadow_main_ui/e_pvp_obj/def_name_bg/e_def_name_txt
		public RESlider e_hpSlider; //root/activityshadow_main_ui/e_pvp_obj/hp_bg/e_hp_slider
		public TextMeshProUGUI e_hpTxt; //root/activityshadow_main_ui/e_pvp_obj/e_hp_txt
		public UIClickEvent e_searchBtn; //root/activityshadow_main_ui/e_pvp_obj/e_search_btn
		public TextMeshProUGUI e_powerTxt;
		public override void Init()
		{
			e_pvpChallengeBtn.AddClickListener(OnPvpChallengeBtn);
			e_pvpAvoidBtn.AddClickListener(OnPvpAvoidBtn);
			e_pvpMarkBtn.AddClickListener(OnPvpMarkBtn);
			e_searchBtn.AddClickListener(OnSearchBtn);
		}
		protected virtual void OnPvpChallengeBtn()
		{
		}
		protected virtual void OnPvpAvoidBtn()
		{
		}
		protected virtual void OnPvpMarkBtn()
		{
		}
		protected virtual void OnSearchBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
