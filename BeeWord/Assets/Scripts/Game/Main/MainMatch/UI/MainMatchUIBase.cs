#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class MainMatchUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public RectTransform e_monsterPreviewRtf; //root/centerNode/e_monster_preview_rtf
		public RectTransform e_previewMonster3Rtf; //root/centerNode/e_monster_preview_rtf/e_preview_monster3_rtf
		public RectTransform e_previewMonster2Rtf; //root/centerNode/e_monster_preview_rtf/e_preview_monster2_rtf
		public RectTransform e_previewMonster1Rtf; //root/centerNode/e_monster_preview_rtf/e_preview_monster1_rtf
		public TextMeshProUGUI e_matchRemainTxt; //root/centerNode/e_match_remain_txt
		public RectTransform e_powerRtf; //root/centerNode/e_power_rtf
		public TextMeshProUGUI e_powerTxt; //root/centerNode/e_power_rtf/e_power_txt
		public RectTransform e_comboRtf; //root/centerNode/e_combo_rtf
		public Image e_comboImg; //root/centerNode/e_combo_rtf/e_combo_img
		public Text e_comboText; //root/centerNode/e_combo_rtf/e_combo_text
		public RectTransform e_levelPowerRtf; //root/centerNode/e_level_power_rtf
		public TextMeshProUGUI e_levelPowerTxt; //root/centerNode/e_level_power_rtf/e_level_power_txt
		public RectTransform e_formationGuide1Rtf; //root/centerNode/guide_formation/e_formation_guide_1_rtf
		public RectTransform e_formationGuide2Rtf; //root/centerNode/guide_formation/e_formation_guide_2_rtf
		public RectTransform e_formationGuide3Rtf; //root/centerNode/guide_formation/e_formation_guide_3_rtf
		public RectTransform e_formationGuide4Rtf; //root/centerNode/guide_formation/e_formation_guide_4_rtf
		public RectTransform e_formationGuide5Rtf; //root/centerNode/guide_formation/e_formation_guide_5_rtf
		public UIClickEvent e_selectBtn; //root/e_select_btn
		public GameObject e_safeGo; //root/e_safe_go
		public UIClickEvent e_helpBtn; //root/e_safe_go/e_help_btn
		public GameObject e_deadlockTipGo; //root/e_deadlock_tip_go
		public TextMeshProUGUI e_deadlockTipTxt; //root/e_deadlock_tip_go/e_deadlock_tip_txt
		public Image e_swapHintForwardImg; //root/aitip/e_swap_hint_forward_img
		public Image e_swapHintBackwardImg; //root/aitip/e_swap_hint_backward_img
		public UIClickEvent e_challengeBtn; //root/bottomNode/e_challenge_btn
		public Image e_challengeImg; //root/bottomNode/e_challenge_btn/e_challenge_img
		public TextMeshProUGUI e_challengeTxt; //root/bottomNode/e_challenge_btn/e_challenge_txt
		public Image e_challengePowerIconImg; //root/bottomNode/e_challenge_btn/e_challenge_power_icon_img
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_selectBtn.AddClickListener(OnSelectBtn);
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_challengeBtn.AddClickListener(OnChallengeBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnSelectBtn()
		{
		}
		protected virtual void OnHelpBtn()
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

#endif  // [disabled]
