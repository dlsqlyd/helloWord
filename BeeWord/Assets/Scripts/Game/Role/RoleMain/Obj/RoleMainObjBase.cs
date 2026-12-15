//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class RoleMainObjBase : UIObject
	{
		public RectTransform e_spineNodeRtf; //root/character_node/e_spine_node_rtf
		public UIClickEvent e_talentBtn; //root/e_talent_btn
		public Image e_talentIconImg; //root/e_talent_btn/e_talent_icon_img
		public TextMeshProUGUI e_talentBtnTxt; //root/e_talent_btn/e_talent_btn_txt
		public GameObject e_talentLockGo; //root/e_talent_btn/e_talent_lock_go
		public RectTransform e_weaponNodeRtf; //root/e_weapon_node_rtf
		public GameObject e_weaponWearedGo; //root/e_weapon_node_rtf/e_weapon_weared_go
		public UIClickEvent e_weaponWearedBtn; //root/e_weapon_node_rtf/e_weapon_weared_go/e_weapon_weared_btn
		public Image e_weaponQualityImg; //root/e_weapon_node_rtf/e_weapon_weared_go/e_weapon_weared_btn/e_weapon_quality_img
		public Image e_weaponIconImg; //root/e_weapon_node_rtf/e_weapon_weared_go/e_weapon_weared_btn/e_weapon_icon_img
		public TextMeshProUGUI e_weaponLevelTxt; //root/e_weapon_node_rtf/e_weapon_weared_go/e_weapon_weared_btn/e_weapon_level_txt
		public TextMeshProUGUI e_weaponStageTxt; //root/e_weapon_node_rtf/e_weapon_weared_go/e_weapon_weared_btn/e_weapon_stage_txt
		public GameObject e_weaponEffectGo; //root/e_weapon_node_rtf/e_weapon_weared_go/e_weapon_weared_btn/e_weapon_effect_go
		public GameObject e_weaponNotWearedGo; //root/e_weapon_node_rtf/e_weapon_not_weared_go
		public TextMeshProUGUI e_weaponBtnTxt; //root/e_weapon_node_rtf/e_weapon_not_weared_go/e_weapon_btn_txt
		public GameObject e_weaponLockGo; //root/e_weapon_node_rtf/e_weapon_lock_go
		public UIClickEvent e_skillBtn; //root/e_skill_btn
		public TextMeshProUGUI e_skillBtnTxt; //root/e_skill_btn/e_skill_btn_txt
		public GameObject e_skillLockGo; //root/e_skill_btn/e_skill_lock_go
		public UIClickEvent e_attrDetailBtn; //root/middle_node/e_attr_detail_btn
		public RectTransform e_powerRtf; //root/middle_node/e_power_rtf
		public TextMeshProUGUI e_powerTxt; //root/middle_node/e_power_rtf/e_power_txt
		public Image e_expProgressImg; //root/middle_node/level_exp_node/exp_node/exp_progress_bg/e_exp_progress_img
		public TextMeshProUGUI e_expProgressTxt; //root/middle_node/level_exp_node/exp_node/exp_progress_bg/e_exp_progress_txt
		public TextMeshProUGUI e_roleLevelTxt; //root/middle_node/level_exp_node/level_bg/e_role_level_txt
		public UIClickEvent e_infoBtn; //root/e_info_btn
		public GameObject e_safeGo; //root/e_safe_go
		public override void Init()
		{
			e_talentBtn.AddClickListener(OnTalentBtn);
			e_weaponWearedBtn.AddClickListener(OnWeaponWearedBtn);
			e_skillBtn.AddClickListener(OnSkillBtn);
			e_attrDetailBtn.AddClickListener(OnAttrDetailBtn);
			e_infoBtn.AddClickListener(OnInfoBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnTalentBtn()
		{
		}
		protected virtual void OnWeaponWearedBtn()
		{
		}
		protected virtual void OnSkillBtn()
		{
		}
		protected virtual void OnAttrDetailBtn()
		{
		}
		protected virtual void OnInfoBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
