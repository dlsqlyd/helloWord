//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class HuntingStatueUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/e_title_txt
		public UIClickEvent e_tipsBtn; //root/bg/bg/e_tips_btn
		public Image e_statueIconImg; //root/bg/bg/e_statue_icon_img
		public TextMeshProUGUI e_nameTxt; //root/bg/bg/name_bg/e_name_txt
		public Image e_sliderImg; //root/bg/lv_go/slider_bg/e_slider_img
		public TextMeshProUGUI e_sliderTxt; //root/bg/lv_go/slider_bg/e_slider_txt
		public TextMeshProUGUI e_lvTxt; //root/bg/lv_go/lv_bg/e_lv_txt
		public GameObject e_upLvRedGo; //root/bg/lv_go/reward_go/e_up_lv_red_go
		public TextMeshProUGUI e_attrTitleTxt; //root/bg/attr_go/attr_img/e_attr_title_txt
		public TextMeshProUGUI e_attrHpTxt; //root/bg/attr_go/attr_bg/attr_hp/e_attr_hp_txt
		public TextMeshProUGUI e_attrAtkTxt; //root/bg/attr_go/attr_bg/attr_atk/e_attr_atk_txt
		public TextMeshProUGUI e_attrDefTxt; //root/bg/attr_go/attr_bg/attr_def/e_attr_def_txt
		public TextMeshProUGUI e_attrNameTxt; //root/bg/attr_go/attr_bg/attr_go/e_attr_name_txt
		public TextMeshProUGUI e_attrValTxt; //root/bg/attr_go/attr_bg/attr_go/e_attr_val_txt
		public TextMeshProUGUI e_huntNameTxt; //root/bg/attr_go/attr_bg/hunting_go/e_hunt_name_txt
		public TextMeshProUGUI e_huntValTxt; //root/bg/attr_go/attr_bg/hunting_go/e_hunt_val_txt
		public GameObject e_attrBtnGo; //root/bg/attr_go/attr_bg/e_attr_btn_go
		public UIClickEvent e_attrBtn; //root/bg/attr_go/attr_bg/e_attr_btn_go/e_attr_btn
		public TextMeshProUGUI e_attrEnableTxt; //root/bg/attr_go/attr_bg/e_attr_btn_go/e_attr_enable_txt
		public GameObject e_buttomGo; //root/bg/e_buttom_go
		public TextMeshProUGUI e_maxLvTxt; //root/bg/e_buttom_go/e_max_lv_txt
		public GameObject e_unlockGo; //root/bg/e_buttom_go/e_unlock_go
		public TextMeshProUGUI e_unlockTipsTxt; //root/bg/e_buttom_go/e_unlock_go/e_unlock_tips_txt
		public UIClickEvent e_unlockBtn; //root/bg/e_buttom_go/e_unlock_go/e_unlock_btn
		public TextMeshProUGUI e_unlockTxt; //root/bg/e_buttom_go/e_unlock_go/e_unlock_btn/e_unlock_txt
		public GameObject e_unlockRedGo; //root/bg/e_buttom_go/e_unlock_go/e_unlock_red_go
		public GameObject e_upLvGo; //root/bg/e_buttom_go/e_up_lv_go
		public UIClickEvent e_upLv1Btn; //root/bg/e_buttom_go/e_up_lv_go/e_up_lv1_btn
		public TextMeshProUGUI e_upLv1Txt; //root/bg/e_buttom_go/e_up_lv_go/e_up_lv1_btn/e_up_lv1_txt
		public UIClickEvent e_leftBtn; //root/bg/e_left_btn
		public UIClickEvent e_rightBtn; //root/bg/e_right_btn
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_tipsBtn.AddClickListener(OnTipsBtn);
			e_attrBtn.AddClickListener(OnAttrBtn);
			e_unlockBtn.AddClickListener(OnUnlockBtn);
			e_upLv1Btn.AddClickListener(OnUpLv1Btn);
			e_leftBtn.AddClickListener(OnLeftBtn);
			e_rightBtn.AddClickListener(OnRightBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnTipsBtn()
		{
		}
		protected virtual void OnAttrBtn()
		{
		}
		protected virtual void OnUnlockBtn()
		{
		}
		protected virtual void OnUpLv1Btn()
		{
		}
		protected virtual void OnLeftBtn()
		{
		}
		protected virtual void OnRightBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
