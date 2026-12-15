//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class BattleSelectUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/middle/titlebg/e_title_txt
		public UIObject e_skillObj; //root/middle/content/e_skill_obj
		public TextMeshProUGUI e_summonFreeCountTxt; //root/bottom/e_summon_free_count_txt
		public UIClickEvent e_refreshBtn; //root/bottom/e_refresh_btn
		public TextMeshProUGUI e_refreshBtnFreeTxt; //root/bottom/e_refresh_btn/e_refresh_btn_free_txt
		public TextMeshProUGUI e_refreshBtnTxt; //root/bottom/e_refresh_btn/e_refresh_btn_txt
		public UIClickEvent e_infoBtn; //root/bottom/e_info_btn
		public UIClickEvent e_adsBtn; //root/bottom/e_ads_btn
		public TextMeshProUGUI e_adsBtnTxt; //root/bottom/e_ads_btn/e_ads_btn_txt
		public RectTransform e_tipRft; //
		public TextMeshProUGUI e_tipsTxt; //
		public TextMeshProUGUI e_totalTipsTxt; //
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_refreshBtn.AddClickListener(OnRefreshBtn);
			e_infoBtn.AddClickListener(OnInfoBtn);
			e_adsBtn.AddClickListener(OnAdsBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnRefreshBtn()
		{
		}
		protected virtual void OnInfoBtn()
		{
		}
		protected virtual void OnAdsBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class BattleSelectUISkillObjBase : UIObject
	{
		public Image e_bgImg; //root/battle_select_ui/middle/content/e_skill_obj/e_bg_img
		public TextMeshProUGUI e_skillNameTxt; //root/battle_select_ui/middle/content/e_skill_obj/e_skill_name_txt
		public TextMeshProUGUI e_skillDescTxt; //root/battle_select_ui/middle/content/e_skill_obj/e_skill_desc_txt
		// public GameObject e_star1Go; //root/battle_select_ui/middle/content/e_skill_obj/GameObject/e_star1_go
		// public GameObject e_star2Go; //root/battle_select_ui/middle/content/e_skill_obj/GameObject/e_star2_go
		// public GameObject e_star3Go; //root/battle_select_ui/middle/content/e_skill_obj/GameObject/e_star3_go
		// public Image e_progressValueImg; //root/battle_select_ui/middle/content/e_skill_obj/progressBg/e_progress_value_img
		// public TextMeshProUGUI e_progressValueTxt; //root/battle_select_ui/middle/content/e_skill_obj/progressBg/e_progress_value_txt
		public UIClickEvent e_selectBtn;
		public UIClickEvent e_longTouchBtn;
		public override void Init()
		{
			e_selectBtn.AddClickListener(OnSelectBtn);
		}
		public override void Refresh()
		{
		}
		protected virtual void OnSelectBtn()
		{
		}

	}
}
