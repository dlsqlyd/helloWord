//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class FirstTopUpUIBase : PopUpUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public UIClickEvent e_firstRechargeBtn; //root/buy_btns_node/e_first_recharge_btn
		public TextMeshProUGUI e_firstRechargeBtnTxt; //root/buy_btns_node/e_first_recharge_btn/e_first_recharge_btn_txt
		public GameObject e_firstRedPointGo; //root/buy_btns_node/e_first_recharge_btn/e_first_red_point_go
		public UIClickEvent e_secondRechargeBtn; //root/buy_btns_node/e_second_recharge_btn
		public TextMeshProUGUI e_secondRechargeBtnTxt; //root/buy_btns_node/e_second_recharge_btn/e_second_recharge_btn_txt
		public GameObject e_secondRedPointGo; //root/buy_btns_node/e_second_recharge_btn/e_second_red_point_go
		public UIClickEvent e_second1RechargeBtn; //root/buy_btns_node/e_second_1_recharge_btn
		public TextMeshProUGUI e_second1RechargeBtnTxt; //root/buy_btns_node/e_second_1_recharge_btn/e_second_1_recharge_btn_txt
		public GameObject e_second1RedPointGo; //root/buy_btns_node/e_second_1_recharge_btn/e_second_1_red_point_go
		public UIClickEvent e_thirdRechargeBtn; //root/buy_btns_node/e_third_recharge_btn
		public TextMeshProUGUI e_thirdRechargeBtnTxt; //root/buy_btns_node/e_third_recharge_btn/e_third_recharge_btn_txt
		public GameObject e_thirdRedPointGo; //root/buy_btns_node/e_third_recharge_btn/e_third_red_point_go
		public RectTransform e_spineRtf; //root/first_act/e_spine_rtf
		public Image e_titleImg; //root/first_act/e_title_img
		public TextMeshProUGUI e_weaponTxt; //root/first_act/weapon_bg_img/e_weapon_txt
		public UIClickEvent e_weaponBtn; //root/first_act/weapon_bg_img/e_weapon_btn
		public UIClickEvent e_weaponDetailBtn; //root/first_act/weapon_bg_img/e_weapon_detail_btn
		public TextMeshProUGUI e_skillTxt; //root/first_act/skill_bg_img/e_skill_txt
		public UIClickEvent e_skillBtn; //root/first_act/skill_bg_img/e_skill_btn
		public UIClickEvent e_skillDetailBtn; //root/first_act/skill_bg_img/e_skill_detail_btn
		public TextMeshProUGUI e_gashaponMachineTxt; //root/first_act/e_gashapon_machine_txt
		public TextMeshProUGUI e_tipsTxt; //root/first_act/tips_bg_img/e_tips_txt
		public TextMeshProUGUI e_firstDayTxt; //root/first_act/e_first_day_txt
		public TextMeshProUGUI e_secondDayTxt; //root/first_act/e_second_day_txt
		public TextMeshProUGUI e_thirdDayTxt; //root/first_act/e_third_day_txt
		public UIClickEvent e_unlockBtn; //root/first_act/e_unlock_btn
		public TextMeshProUGUI e_unlockTxt; //root/first_act/e_unlock_btn/e_unlock_txt
		public UIClickEvent e_getAwardBtn; //root/first_act/e_get_award_btn
		public TextMeshProUGUI e_getAwardTxt; //root/first_act/e_get_award_btn/e_get_award_txt
		public TextMeshProUGUI e_timeTxt; //root/first_act/e_time_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_firstRechargeBtn.AddClickListener(OnFirstRechargeBtn);
			e_secondRechargeBtn.AddClickListener(OnSecondRechargeBtn);
			e_second1RechargeBtn.AddClickListener(OnSecond1RechargeBtn);
			e_thirdRechargeBtn.AddClickListener(OnThirdRechargeBtn);
			e_weaponBtn.AddClickListener(OnWeaponBtn);
			e_weaponDetailBtn.AddClickListener(OnWeaponDetailBtn);
			e_skillBtn.AddClickListener(OnSkillBtn);
			e_skillDetailBtn.AddClickListener(OnSkillDetailBtn);
			e_unlockBtn.AddClickListener(OnUnlockBtn);
			e_getAwardBtn.AddClickListener(OnGetAwardBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnFirstRechargeBtn()
		{
		}
		protected virtual void OnSecondRechargeBtn()
		{
		}
		protected virtual void OnSecond1RechargeBtn()
		{
		}
		protected virtual void OnThirdRechargeBtn()
		{
		}
		protected virtual void OnWeaponBtn()
		{
		}
		protected virtual void OnWeaponDetailBtn()
		{
		}
		protected virtual void OnSkillBtn()
		{
		}
		protected virtual void OnSkillDetailBtn()
		{
		}
		protected virtual void OnUnlockBtn()
		{
		}
		protected virtual void OnGetAwardBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
