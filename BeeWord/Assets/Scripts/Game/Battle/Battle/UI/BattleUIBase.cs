//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class BattleUIBase : BaseUI
	{
		public TextMeshProUGUI e_timeTxt; //root/top/time/e_time_txt
		public TextMeshProUGUI e_stageTitleTxt; //root/top/e_stage_title_txt
		public TextMeshProUGUI e_stageValueTxt; //root/top/e_stage_title_txt/e_stage_value_txt
		public GameObject e_stageProgressGo; //root/top/e_stage_progress_go
		public Image e_stageProgressValueImg; //root/top/e_stage_progress_go/e_stage_progress_value_img
		public TextMeshProUGUI e_stageProgressValueTxt; //root/top/e_stage_progress_go/e_stage_progress_value_txt
		public TextMeshProUGUI e_releationTitleTxt; //root/bottom/releation_panel/e_releation_title_txt
		public RectTransform e_buffLayoutRtf; //root/bottom/e_buff_layout_rtf
		public UIClickEvent e_pauseBtn; //root/bottom/game_panel/e_pause_btn
		public UIClickEvent e_speedBtn; //root/bottom/game_panel/e_speed_btn
		public UIClickEvent e_autoBtn; //root/bottom/game_panel/e_auto_btn
		public GameObject warningBoss;
		public TextMeshProUGUI warningBossTxt;
		public TextMeshProUGUI bossFeatureTxt;
		public GameObject warningElit;
		public TextMeshProUGUI warningElitTxt;
		public GameObject warningRelation;
		public GameObject warningSkill;
		public TextMeshProUGUI e_skillName;
		public TextMeshProUGUI e_relationName;
		public GameObject e_speed2BtnGo; //root/bottom_node/e_speed_btn/e_speed2_btn_go
		public GameObject e_speed3BtnGo; //root/bottom_node/e_speed_btn/e_speed3_btn_go
		public TextMeshProUGUI e_worldBosstimeTxt;
		public TextMeshProUGUI e_extraTimeTxt; 
		public GameObject warningChapter;
		public TextMeshProUGUI warningChapterTxt;
		
		public override void Init()
		{
			e_pauseBtn.AddClickListener(OnPauseBtn);
			e_speedBtn.AddClickListener(OnSpeedBtn);
			e_autoBtn.AddClickListener(OnAutoBtn);
		}
		protected virtual void OnPauseBtn()
		{
		}
		protected virtual void OnSpeedBtn()
		{
		}
		protected virtual void OnAutoBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class BattleUIBossHpObjBase : UIObject
	{
		public Image e_hpProgressValueImg; //root/battle_ui/top/e_boss_hp_obj/e_hp_progress_value_img
		public Image e_hpMask;
		public TextMeshProUGUI e_hpProgressValueTxt; //root/battle_ui/top/e_boss_hp_obj/e_hp_progress_value_txt
		public TextMeshProUGUI e_hpProgressNumTxt; //root/battle_ui/top/e_boss_hp_obj/e_hp_progress_num_txt
		public Image e_headImg; //root/battle_ui/top/e_boss_hp_obj/head_bg/e_head_img
		public RectTransform e_bossBuffLayoutRtf; //root/battle_ui/top/e_boss_hp_obj/e_boss_buff_layout_rtf
		public TextMeshProUGUI e_bossName;
		public override void Init()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class BattleUINormalHpObjBase : UIObject
	{
		public GameObject e_heroHpGo; //root/battle_ui/top/e_normal_hp_obj/e_hero_hp_go
		public Image e_heroHpProgressValueImg; //root/battle_ui/top/e_normal_hp_obj/e_hero_hp_go/e_hero_hp_progress_value_img
		public Image e_heroHpMask;
		public GameObject e_elitMonsterHpGo; //root/battle_ui/top/e_normal_hp_obj/e_elit_monster_hp_go
		public Image e_elitHpProgressValueImg; //root/battle_ui/top/e_normal_hp_obj/e_elit_monster_hp_go/e_hero_hp_progress_value_img
		public Image e_elitHpMask;
		public GameObject e_eliteFlagGo; //root/battle_ui/top/e_normal_hp_obj/e_elit_monster_hp_go/e_elite_flag_go
		public GameObject e_monsterHpGo; //root/battle_ui/top/e_normal_hp_obj/e_monster_hp_go
		public Image e_monsterHpProgressValueImg; //root/battle_ui/top/e_normal_hp_obj/e_monster_hp_go/e_hero_hp_progress_value_img
		public Image e_monsterHpMask;
		public override void Init()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class BattleUIReleationIconObjBase : UIObject
	{
		public TextMeshProUGUI e_numTxt; //root/battle_ui/bottom/releation_panel/e_releation_layout_rtf/e_releation_icon_obj/e_num_txt
		public GameObject e_maskGo; //root/battle_ui/bottom/releation_panel/e_releation_layout_rtf/e_releation_icon_obj/e_mask_go
		public UIClickEvent e_touchBtn; //root/battle_ui/bottom/releation_panel/e_releation_layout_rtf/e_releation_icon_obj/e_touch_btn
		public Image icon;
		public override void Init()
		{
			e_touchBtn.AddClickListener(OnTouchBtn);
		}
		protected virtual void OnTouchBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class BattleUISkillObjBase : UIObject
	{
		public Image e_skillIconImg; //root/battle_ui/bottom/skill_panel/e_skill_obj/e_skill_icon_img
		public Image e_skillCapImg; //root/battle_ui/bottom/skill_panel/e_skill_obj/e_skill_cap_img
		public TextMeshProUGUI e_hpProgressNumTxt; //root/battle_ui/bottom/skill_panel/e_skill_obj/e_hp_progress_num_txt
		public UIClickEvent e_skillBtn;
		public Image e_skillBgImg;
		public override void Init()
		{
			e_skillBtn.AddClickListener(OnSkillBtn);
		}
		public override void Refresh()
		{
		}
		protected virtual void OnSkillBtn()
		{
		}

	}
	public class BattleUITipObjBase : UIObject
	{
		public GameObject e_warningBossGo; //root/battle_ui/e_tip_obj/e_warning_boss_go
		public TextMeshProUGUI e_bossTxt; //root/battle_ui/e_tip_obj/e_warning_boss_go/e_boss_txt
		public GameObject e_warningEliteGo; //root/battle_ui/e_tip_obj/e_warning_elite_go
		public TextMeshProUGUI e_elitTxt; //root/battle_ui/e_tip_obj/e_warning_elite_go/e_elit_txt
		public GameObject e_warningReleationGo; //root/battle_ui/e_tip_obj/e_warning_releation_go
		public TextMeshProUGUI e_releationTxt; //root/battle_ui/e_tip_obj/e_warning_releation_go/e_releation_txt
		public GameObject e_warningSkillGo; //root/battle_ui/e_tip_obj/e_warning_skill_go
		public RectTransform e_skillRtf; //root/battle_ui/e_tip_obj/e_warning_skill_go/e_skill_rtf
		public TextMeshProUGUI e_skillnameTxt; //root/battle_ui/e_tip_obj/e_warning_skill_go/e_skill_rtf/e_skillname_txt
		public override void Init()
		{
		}
		public override void Refresh()
		{
		}

	}
}
