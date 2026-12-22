#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class MainSkillObjBase : UIObject
	{
		public GameObject e_safeGo; //root/e_safe_go
		public UIClickEvent e_tipsBtn; //root/e_safe_go/e_tips_btn
		public TextMeshProUGUI e_titleTxt; //root/title_bg/e_title_txt
		public TextMeshProUGUI e_attrTxt; //root/attri_bg/e_attr_txt
		public TextMeshProUGUI e_atkTxt; //root/attri_bg/e_atk_txt
		public TextMeshProUGUI e_defTxt; //root/attri_bg/e_def_txt
		public TextMeshProUGUI e_hpTxt; //root/attri_bg/e_hp_txt
		public TextMeshProUGUI e_passiveTxt; //root/pass_obj/bg/e_passive_txt
		public UIClickEvent e_totemBtn; //root/e_totem_btn
		public TextMeshProUGUI e_totemTxt; //root/e_totem_btn/e_totem_txt
		public TextMeshProUGUI e_totemLvTxt; //root/e_totem_btn/e_totem_lv_txt
		public GameObject e_totemLockGo; //root/e_totem_btn/e_totem_lock_go
		public UIClickEvent e_skillBtn; //root/skill_btn/e_skill_btn
		public TextMeshProUGUI e_skillTxt; //root/skill_btn/e_skill_btn/e_skill_txt
		public UIClickEvent e_peakBtn; //root/peak_btn/e_peak_btn
		public TextMeshProUGUI e_peakTxt; //root/peak_btn/e_peak_btn/e_peak_txt
		public UIClickEvent e_contractBtn;
		public TextMeshProUGUI e_contractBtntxt;
		public Image e_contractBtnIcon;
		public override void Init()
		{
			e_tipsBtn.AddClickListener(OnTipsBtn);
			e_totemBtn.AddClickListener(OnTotemBtn);
			e_skillBtn.AddClickListener(OnSkillBtn);
			e_peakBtn.AddClickListener(OnPeakBtn);
			e_contractBtn.AddClickListener(OnContractBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnTipsBtn()
		{
		}
		protected virtual void OnTotemBtn()
		{
		}
		protected virtual void OnSkillBtn()
		{
		}
		protected virtual void OnPeakBtn()
		{
		}
		public override void Refresh()
		{
		}

		public virtual void OnContractBtn()
		{
		}

		

	}
}

#endif  // [disabled]
