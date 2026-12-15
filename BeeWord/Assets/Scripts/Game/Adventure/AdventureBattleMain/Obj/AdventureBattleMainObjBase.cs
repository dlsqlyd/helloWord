//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class AdventureBattleMainObjBase : UIObject
	{
		public Image e_battleBgImg; //root/e_battle_bg_img
		public RectTransform e_objsNodeRtf; //root/center_node/e_objs_node_rtf
		public GameObject e_safeGo; //root/e_safe_go
		public RectTransform e_boxRewardRtf; //root/e_safe_go/e_boxReward_rtf
		public UIClickEvent e_powerItemBtn; //root/e_safe_go/e_powerItem_btn
		public TextMeshProUGUI e_powerNumTxt; //root/e_safe_go/e_powerItem_btn/e_power_num_txt
		public RectTransform e_powerNumRtf; //root/e_safe_go/e_powerItem_btn/e_power_num_rtf
		public TextMeshProUGUI e_powerTimeTxt; //root/e_safe_go/e_powerItem_btn/e_power_num_rtf/e_power_time_txt
		public RectTransform e_previewMonster1Rtf; //root/e_safe_go/e_preview_monster1_rtf
		public RectTransform e_previewMonster2Rtf; //root/e_safe_go/e_preview_monster2_rtf
		public RectTransform e_previewMonster3Rtf; //root/e_safe_go/e_preview_monster3_rtf
		public UIClickEvent e_jobDetailBtn; //root/e_job_detail_btn
		public Image e_job1Img; //root/e_job_detail_btn/e_job1_img
		public Image e_job2Img; //root/e_job_detail_btn/e_job2_img
		public Image e_job3Img; //root/e_job_detail_btn/e_job3_img
		public Image e_job4Img; //root/e_job_detail_btn/e_job4_img
		public Image e_job5Img; //root/e_job_detail_btn/e_job5_img
		public Image e_job6Img; //root/e_job_detail_btn/e_job6_img
		public GameObject e_chapterBlackGo; //root/e_chapter_black_go
		public TextMeshProUGUI e_chapterNameTxt; //root/e_chapter_black_go/e_chapter_name_txt
		public RectTransform e_bottomNodeRtf; //root/bottom_node/e_bottom_node_rtf
		public RectTransform e_previewHero3Rtf; //root/bottom_node/e_bottom_node_rtf/e_preview_hero3_rtf
		public RectTransform e_previewHero2Rtf; //root/bottom_node/e_bottom_node_rtf/e_preview_hero2_rtf
		public RectTransform e_previewHero1Rtf; //root/bottom_node/e_bottom_node_rtf/e_preview_hero1_rtf
		public UIClickEvent e_challengeBtn; //root/bottom_node/e_bottom_node_rtf/e_challenge_btn
		public Image e_challengeImg; //root/bottom_node/e_bottom_node_rtf/e_challenge_btn/e_challenge_img
		public TextMeshProUGUI e_challengeTxt; //root/bottom_node/e_bottom_node_rtf/e_challenge_btn/e_challenge_txt
		public Image e_challengePowerIconImg; //root/bottom_node/e_bottom_node_rtf/e_challenge_btn/e_challenge_power_icon_img
		public TextMeshProUGUI e_challengeRemainTxt; //root/bottom_node/e_bottom_node_rtf/e_challenge_btn/e_challenge_remain_txt
		public UIClickEvent e_hangUpBtn; //root/bottom_node/e_bottom_node_rtf/e_hang_up_btn
		public TextMeshProUGUI e_hangUpTimeTxt; //root/bottom_node/e_bottom_node_rtf/e_hang_up_btn/e_hang_up_time_txt
		public UIClickEvent e_speedBtn; //root/bottom_node/e_bottom_node_rtf/e_speed_btn
		public GameObject e_speed1Go; //root/bottom_node/e_bottom_node_rtf/e_speed_btn/e_speed_1_go
		public GameObject e_speed2Go; //root/bottom_node/e_bottom_node_rtf/e_speed_btn/e_speed_2_go
		public GameObject e_speed3Go; //root/bottom_node/e_bottom_node_rtf/e_speed_btn/e_speed_3_go
		public RectTransform e_equipSlotsNodeRtf; //root/bottom_node/e_bottom_node_rtf/e_equip_slots_node_rtf
		public RectTransform e_slotMaskRtf; //root/bottom_node/e_bottom_node_rtf/e_equip_slots_node_rtf/e_slot_mask_rtf
		public RectTransform e_equipBagNodeRtf; //root/bottom_node/e_bottom_node_rtf/e_equip_bag_node_rtf
		public REScrollRectBase e_bagScroll; //root/bottom_node/e_bottom_node_rtf/e_equip_bag_node_rtf/e_bag_scroll
		public BaseCell e_cell; //root/bottom_node/e_bottom_node_rtf/e_equip_bag_node_rtf/e_bag_scroll/viewport/content/e_cell
		public UIClickEvent e_allCombineBtn; //root/bottom_node/e_bottom_node_rtf/e_equip_bag_node_rtf/e_all_combine_btn
		public TextMeshProUGUI e_allCombineBtnTxt; //root/bottom_node/e_bottom_node_rtf/e_equip_bag_node_rtf/e_all_combine_btn/e_all_combine_btn_txt
		public RectTransform e_dragTipsRtf; //root/bottom_node/e_bottom_node_rtf/e_equip_bag_node_rtf/e_drag_tips_rtf
		public TextMeshProUGUI e_dragTipsTxt; //root/bottom_node/e_bottom_node_rtf/e_equip_bag_node_rtf/e_drag_tips_rtf/e_drag_tips_txt
		public RectTransform e_bagListMaskRtf; //root/bottom_node/e_bottom_node_rtf/e_equip_bag_node_rtf/e_bag_list_mask_rtf
		public override void Init()
		{
			e_powerItemBtn.AddClickListener(OnPowerItemBtn);
			e_jobDetailBtn.AddClickListener(OnJobDetailBtn);
			e_challengeBtn.AddClickListener(OnChallengeBtn);
			e_hangUpBtn.AddClickListener(OnHangUpBtn);
			e_speedBtn.AddClickListener(OnSpeedBtn);
			e_allCombineBtn.AddClickListener(OnAllCombineBtn);
			e_bagScroll.SetOnInstantiateCellAction(OnBagScrollInit);
			e_bagScroll.SetRefreshAction(OnBagScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnPowerItemBtn()
		{
		}
		protected virtual void OnJobDetailBtn()
		{
		}
		protected virtual void OnChallengeBtn()
		{
		}
		protected virtual void OnHangUpBtn()
		{
		}
		protected virtual void OnSpeedBtn()
		{
		}
		protected virtual void OnAllCombineBtn()
		{
		}
		protected virtual void OnBagScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnBagScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class AdventureBattleMainObjCellBase : BaseCell
	{
		public GameObject e_equipSmallLightGo; //root/adventure_battle_main_obj/bottom_node/e_bottom_node_rtf/e_equip_bag_node_rtf/e_bag_scroll/viewport/content/e_cell/e_equip_small_light_go
		public GameObject e_itemSmallLightGo; //root/adventure_battle_main_obj/bottom_node/e_bottom_node_rtf/e_equip_bag_node_rtf/e_bag_scroll/viewport/content/e_cell/e_item_small_light_go
		public GameObject e_equipLightGo; //root/adventure_battle_main_obj/bottom_node/e_bottom_node_rtf/e_equip_bag_node_rtf/e_bag_scroll/viewport/content/e_cell/e_equip_light_go
		public GameObject e_itemLightGo; //root/adventure_battle_main_obj/bottom_node/e_bottom_node_rtf/e_equip_bag_node_rtf/e_bag_scroll/viewport/content/e_cell/e_item_light_go
		public GameObject e_maskGo; //root/adventure_battle_main_obj/bottom_node/e_bottom_node_rtf/e_equip_bag_node_rtf/e_bag_scroll/viewport/content/e_cell/e_mask_go
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
