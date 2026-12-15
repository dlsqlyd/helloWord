//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class AdventureBattleTopObjBase : UIObject
	{
		public GameObject e_safeGo; //root/e_safe_go
		public UIClickEvent e_battleTopInfoBtn; //root/e_safe_go/e_battle_top_info_btn
		public Image e_stageTypeImg; //root/e_safe_go/e_battle_top_info_btn/e_stage_type_img
		public TextMeshProUGUI e_chapterTxt; //root/e_safe_go/e_battle_top_info_btn/e_chapter_txt
		public UIClickEvent e_detailBtn; //root/e_safe_go/e_battle_top_info_btn/e_detail_btn
		public TextMeshProUGUI e_remainMonsterNumTxt; //root/e_safe_go/e_battle_top_info_btn/remain_monster_node/e_remain_monster_num_txt
		public TextMeshProUGUI e_remainTimeTxt; //root/e_safe_go/e_battle_top_info_btn/remain_time_node/e_remain_time_txt
		public GameObject e_tipsGo; //root/e_tips_go
		public GameObject e_warningChapterGo; //root/e_tips_go/e_warning_chapter_go
		public TextMeshProUGUI e_warningChapterTxt; //root/e_tips_go/e_warning_chapter_go/e_warning_chapter_txt
		public GameObject e_warningBossGo; //root/e_tips_go/e_warning_boss_go
		public TextMeshProUGUI e_bossTxt; //root/e_tips_go/e_warning_boss_go/e_boss_txt
		public TextMeshProUGUI e_bossFeatureTxt; //root/e_tips_go/e_warning_boss_go/e_boss_feature_txt
		public GameObject e_warningEliteGo; //root/e_tips_go/e_warning_elite_go
		public TextMeshProUGUI e_elitTxt; //root/e_tips_go/e_warning_elite_go/e_elit_txt
		public GameObject e_warningReleationGo; //root/e_tips_go/e_warning_releation_go
		public TextMeshProUGUI e_releationTxt; //root/e_tips_go/e_warning_releation_go/e_releation_txt
		public GameObject e_warningSkillGo; //root/e_tips_go/e_warning_skill_go
		public RectTransform e_skillRtf; //root/e_tips_go/e_warning_skill_go/e_skill_rtf
		public TextMeshProUGUI e_skillnameTxt; //root/e_tips_go/e_warning_skill_go/e_skill_rtf/e_skillname_txt
		public TextMeshProUGUI e_aliveMonsterCountTxt; //root/e_alive_monster_count_txt
		public TextMeshProUGUI e_battleRemainTimeTxt; //root/e_battle_remain_time_txt
		public TextMeshProUGUI e_killCountTxt; //root/e_kill_count_txt
		public UIClickEvent e_backBtn; //root/e_back_btn
		public UIClickEvent e_pauseBtn; //root/e_pause_btn
		public UIClickEvent e_speedBtn; //root/e_speed_btn
		public UIClickEvent e_autoBtn; //root/e_auto_btn
		public TextMeshProUGUI e_autoTxt; //root/e_auto_btn/e_auto_txt
		public Image e_wallHpImg; //root/wall_hp_bg/e_wall_hp_img
		public TextMeshProUGUI e_wallHpTxt; //root/wall_hp_bg/e_wall_hp_txt
		public RectTransform e_heroPanelRtf; //root/e_hero_panel_rtf
		public GameObject e_pauseGo; //root/e_pause_go
		public TextMeshProUGUI e_pauseTitleTxt; //root/e_pause_go/bg2/e_pause_title_txt
		public TextMeshProUGUI e_pauseContentTxt; //root/e_pause_go/bg3/e_pause_content_txt
		public UIClickEvent e_continueBtn; //root/e_pause_go/e_continue_btn
		public TextMeshProUGUI e_continueTxt; //root/e_pause_go/e_continue_btn/e_continue_txt
		public UIClickEvent e_exitBtn; //root/e_pause_go/e_exit_btn
		public TextMeshProUGUI e_exitTxt; //root/e_pause_go/e_exit_btn/e_exit_txt
		public GameObject e_resultGo; //root/e_result_go
		public TextMeshProUGUI e_resultTitleTxt; //root/e_result_go/e_result_title_txt
		public TextMeshProUGUI e_resultReasonTxt; //root/e_result_go/e_result_reason_txt
		public UIClickEvent e_resultConfirmBtn; //root/e_result_go/e_result_confirm_btn
		public override void Init()
		{
			e_battleTopInfoBtn.AddClickListener(OnBattleTopInfoBtn);
			e_detailBtn.AddClickListener(OnDetailBtn);
			e_backBtn.AddClickListener(OnBackBtn);
			e_pauseBtn.AddClickListener(OnPauseBtn);
			e_speedBtn.AddClickListener(OnSpeedBtn);
			e_autoBtn.AddClickListener(OnAutoBtn);
			e_continueBtn.AddClickListener(OnContinueBtn);
			e_exitBtn.AddClickListener(OnExitBtn);
			e_resultConfirmBtn.AddClickListener(OnResultConfirmBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnBattleTopInfoBtn()
		{
		}
		protected virtual void OnDetailBtn()
		{
		}
		protected virtual void OnBackBtn()
		{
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
		protected virtual void OnContinueBtn()
		{
		}
		protected virtual void OnExitBtn()
		{
		}
		protected virtual void OnResultConfirmBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
