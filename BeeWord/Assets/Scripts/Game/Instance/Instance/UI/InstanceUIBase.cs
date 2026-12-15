//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class InstanceUIBase : BaseUI
	{
		public UIClickEvent e_backBtn; //root/e_back_btn
		public GameObject e_singleArenaGo; //root/e_single_arena_go
		public RectTransform e_singleArenaTimeLayoutRtf; //root/e_single_arena_go/e_single_arena_time_layout_rtf
		public TextMeshProUGUI e_singleArenaTimeTxt; //root/e_single_arena_go/e_single_arena_time_layout_rtf/e_single_arena_time_txt
		public RectTransform e_arenaTitleBgRtf; //root/e_single_arena_go/e_arena_title_bg_rtf
		public TextMeshProUGUI e_singleArenaTxt; //root/e_single_arena_go/e_arena_title_bg_rtf/e_single_arena_txt
		public UIClickEvent e_singleArenaBtn; //root/e_single_arena_go/e_single_arena_btn
		public GameObject e_singleArenaLockGo; //root/e_single_arena_go/e_single_arena_lock_go
		public GameObject e_worldBossGo; //root/e_world_boss_go
		public RectTransform e_bossTitleBgRtf; //root/e_world_boss_go/e_boss_title_bg_rtf
		public TextMeshProUGUI e_worldBossTxt; //root/e_world_boss_go/e_boss_title_bg_rtf/e_world_boss_txt
		public UIClickEvent e_worldBossBtn; //root/e_world_boss_go/e_world_boss_btn
		public GameObject e_worldBossLockGo; //root/e_world_boss_go/e_world_boss_lock_go
		public GameObject e_towerGo; //root/e_tower_go
		public RectTransform e_towerTitleBgRtf; //root/e_tower_go/e_tower_title_bg_rtf
		public TextMeshProUGUI e_towerTxt; //root/e_tower_go/e_tower_title_bg_rtf/e_tower_txt
		public UIClickEvent e_towerBtn; //root/e_tower_go/e_tower_btn
		public GameObject e_towerLockGo; //root/e_tower_go/e_tower_lock_go
		public UIClickEvent e_free1Btn; //root/e_free1_btn
		public UIClickEvent e_free2Btn; //root/e_free2_btn
		public override void Init()
		{
			e_backBtn.AddClickListener(OnBackBtn);
			e_singleArenaBtn.AddClickListener(OnSingleArenaBtn);
			e_worldBossBtn.AddClickListener(OnWorldBossBtn);
			e_towerBtn.AddClickListener(OnTowerBtn);
			e_free1Btn.AddClickListener(OnFree1Btn);
			e_free2Btn.AddClickListener(OnFree2Btn);
		}
		protected virtual void OnBackBtn()
		{
		}
		protected virtual void OnSingleArenaBtn()
		{
		}
		protected virtual void OnWorldBossBtn()
		{
		}
		protected virtual void OnTowerBtn()
		{
		}
		protected virtual void OnFree1Btn()
		{
		}
		protected virtual void OnFree2Btn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
