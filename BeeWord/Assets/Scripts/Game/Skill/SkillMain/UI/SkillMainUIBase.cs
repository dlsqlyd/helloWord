//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SkillMainUIBase : BaseUI
	{
		public UIObject e_roleObj; //root/e_role_obj
		public UIObject e_illustratedObj; //root/e_Illustrated_obj
		public UIObject e_summonObj; //root/e_summon_obj
		public override void Init()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class SkillMainUIRoleObjBase : UIObject
	{
		public UIClickEvent e_infoClickBtn; //root/skill_main_ui/e_role_obj/top_panel/e_info_click_btn
		public UIClickEvent e_relationClickBtn; //root/skill_main_ui/e_role_obj/top_panel/e_relation_click_btn
		public TextMeshProUGUI e_relationClickBtnTxt; //root/skill_main_ui/e_role_obj/top_panel/e_relation_click_btn/e_relation_click_btn_txt
		public UIObject e_skillObj; //root/skill_main_ui/e_role_obj/top_panel/line/e_skill_obj
		public TextMeshProUGUI e_normalTitleTxt; //root/skill_main_ui/e_role_obj/down_panel/bg/Scroll View/Viewport/Content/normal_panel/titleBg/e_normal_title_txt
		public RectTransform e_ContentRtf; //root/skill_main_ui/e_role_obj/down_panel/bg/Scroll View/Viewport/Content/normal_panel/e_normal_skill_content_rtf
		public TextMeshProUGUI e_otherTitleTxt; //root/skill_main_ui/e_role_obj/down_panel/bg/Scroll View/Viewport/Content/otherl_panel/titleBg/e_other_title_txt
		public UIClickEvent e_allBtn; //root/skill_main_ui/e_role_obj/down_panel/bg/click_panel/type_bg/e_all_btn
		public TextMeshProUGUI e_allBtnTxt; //root/skill_main_ui/e_role_obj/down_panel/bg/click_panel/type_bg/e_all_btn/e_all_btn_txt
		public UIClickEvent e_type1Btn; //root/skill_main_ui/e_role_obj/down_panel/bg/click_panel/type_bg/e_type1_btn
		public UIClickEvent e_type2Btn; //root/skill_main_ui/e_role_obj/down_panel/bg/click_panel/type_bg/e_type2_btn
		public UIClickEvent e_type3Btn; //root/skill_main_ui/e_role_obj/down_panel/bg/click_panel/type_bg/e_type3_btn
		public UIClickEvent e_type4Btn; //root/skill_main_ui/e_role_obj/down_panel/bg/click_panel/type_bg/e_type4_btn
		public UIClickEvent e_type5Btn; //root/skill_main_ui/e_role_obj/down_panel/bg/click_panel/type_bg/e_type5_btn
		public UIClickEvent e_oneUpgradeBtn; //root/skill_main_ui/e_role_obj/down_panel/bg/click_panel/e_one_upgrade_btn
		public TextMeshProUGUI e_oneUpgradeBtnTxt; //root/skill_main_ui/e_role_obj/down_panel/bg/click_panel/e_one_upgrade_btn/e_one_upgrade_btn_txt
		public RectTransform e_spineNodeRtf; //root/character_node/e_spine_node_rtf
		public GameObject e_safeGo;
		public override void Init()
		{
			e_infoClickBtn.AddClickListener(OnInfoClickBtn);
			e_relationClickBtn.AddClickListener(OnRelationClickBtn);
			e_allBtn.AddClickListener(OnAllBtn);
			e_type1Btn.AddClickListener(OnType1Btn);
			e_type2Btn.AddClickListener(OnType2Btn);
			e_type3Btn.AddClickListener(OnType3Btn);
			e_type4Btn.AddClickListener(OnType4Btn);
			e_type5Btn.AddClickListener(OnType5Btn);
			e_oneUpgradeBtn.AddClickListener(OnOneUpgradeBtn);
		}
		protected virtual void OnInfoClickBtn()
		{
		}
		protected virtual void OnRelationClickBtn()
		{
		}
		protected virtual void OnAllBtn()
		{
		}
		protected virtual void OnType1Btn()
		{
		}
		protected virtual void OnType2Btn()
		{
		}
		protected virtual void OnType3Btn()
		{
		}
		protected virtual void OnType4Btn()
		{
		}
		protected virtual void OnType5Btn()
		{
		}
		protected virtual void OnOneUpgradeBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class SkillMainUISkillObjBase : UIObject
	{
		public Image e_qualityBgImg; //root/skill_main_ui/e_role_obj/top_panel/line/e_skill_obj/e_quality_bg_img
		public Image e_iconImg;
		public Image e_typeBgImg; //root/skill_main_ui/e_role_obj/top_panel/line/e_skill_obj/e_type_bg_img
		public Image e_levelUpImg; //root/skill_main_ui/e_role_obj/top_panel/line/e_skill_obj/e_level_up_img
		public TextMeshProUGUI e_levelTxt; //root/skill_main_ui/e_role_obj/top_panel/line/e_skill_obj/e_level_txt
		public Image e_progressValueImg; //root/skill_main_ui/e_role_obj/top_panel/line/e_skill_obj/progressBg/e_progress_value_img
		public TextMeshProUGUI e_progressValueTxt; //root/skill_main_ui/e_role_obj/top_panel/line/e_skill_obj/progressBg/e_progress_value_txt
		public UIClickEvent e_skillClickBtn; //root/skill_main_ui/e_role_obj/top_panel/line/e_skill_obj/e_skill_click_btn
		public Image e_headImg;
		public GameObject e_headGray;
		public GameObject e_greyGo;
		public GameObject e_greyGo2;
		public TextMeshProUGUI e_newTxt;
		public override void Init()
		{
			e_skillClickBtn.AddClickListener(OnSkillClickBtn);
		}
		protected virtual void OnSkillClickBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class SkillMainUIIllustratedObjBase : UIObject
	{
		public UIClickEvent e_infoClickBtn; //root/skill_main_ui/e_Illustrated_obj/bg/e_info_click_btn
		public TextMeshProUGUI e_title;
		public override void Init()
		{
			e_infoClickBtn.AddClickListener(OnInfoClickBtn);
		}
		protected virtual void OnInfoClickBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class SkillMainUIIllObjBase : UIObject
	{
		public Image e_bgImg; //root/skill_main_ui/e_Illustrated_obj/bg/Scroll View/Viewport/Content/e_ill_obj/e_bg_img
		public UIClickEvent e_upgradeBtn; //root/skill_main_ui/e_Illustrated_obj/bg/Scroll View/Viewport/Content/e_ill_obj/e_upgrade_btn
		public TextMeshProUGUI e_upgradeBtnTxt; //root/skill_main_ui/e_Illustrated_obj/bg/Scroll View/Viewport/Content/e_ill_obj/e_upgrade_btn/e_upgrade_btn_txt
		public Image e_TypeIcon;
		public TextMeshProUGUI e_TypeName;
		public TextMeshProUGUI e_AllTitleTxt;
		public TextMeshProUGUI e_EffTitleTxt;
		public TextMeshProUGUI e_AttrValueLeftTxt;
		public TextMeshProUGUI e_AttrValueRightTxt;
		public TextMeshProUGUI e_UpgradeTitleTxt;
		public TextMeshProUGUI e_maxTxt;
		
		public RectTransform e_All_rtf;
		public RectTransform e_Eff_rtf;
		public RectTransform e_Title_rtf;
		public GameObject e_all_arrow_go;
		public GameObject e_eff_arrow_go;
		public GameObject e_eff_temp_go;
		public GameObject e_redpoint_go;
		public override void Init()
		{
			e_upgradeBtn.AddClickListener(OnUpgradeBtn);
		}
		protected virtual void OnUpgradeBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class SkillMainUISummonObjBase : UIObject
	{
		public UIClickEvent e_infoClickBtn; //root/skill_main_ui/e_summon_obj/bg/e_info_click_btn
		public Image e_progressValueImg; //root/skill_main_ui/e_summon_obj/bg/top/progress_panel/progress_bg/e_progress_value_img
		public TextMeshProUGUI e_progressValueTxt; //root/skill_main_ui/e_summon_obj/bg/top/progress_panel/progress_bg/e_progress_value_txt
		public TextMeshProUGUI e_LevelTxt; //root/skill_main_ui/e_summon_obj/bg/top/progress_panel/level_bg/e_consume_txt
		public TextMeshProUGUI e_RewardNumTxt; //root/skill_main_ui/e_summon_obj/bg/top/progress_panel/reward_bg/e_consume_txt
		public TextMeshProUGUI e_ContentTipTxt; //root/skill_main_ui/e_summon_obj/bg/middle/bg/e_consume_txt
		public UIClickEvent e_adsClickBtn; //root/skill_main_ui/e_summon_obj/bg/bottom/e_ads_click_btn
		public TextMeshProUGUI e_adsBtnTxt; //root/skill_main_ui/e_summon_obj/bg/bottom/e_ads_click_btn/e_ads_btn_txt
		public TextMeshProUGUI e_summonFreeCountTxt; //root/skill_main_ui/e_summon_obj/bg/bottom/e_summon_free_count_txt
		public UIClickEvent e_oneSummonBtn; //root/skill_main_ui/e_summon_obj/bg/bottom/e_one_summon_btn
		public TextMeshProUGUI e_oneSummonBtnTxt; //root/skill_main_ui/e_summon_obj/bg/bottom/e_one_summon_btn/e_one_summon_btn_txt
		public UIClickEvent e_tenSummonBtn; //root/skill_main_ui/e_summon_obj/bg/bottom/e_ten_summon_btn
		public TextMeshProUGUI e_tenSummonBtnTxt; //root/skill_main_ui/e_summon_obj/bg/bottom/e_ten_summon_btn/e_ten_summon_btn_txt
		public UIClickEvent e_moreTimeBtn; 
		public GameObject e_moreTimeFlag; 
		public TextMeshProUGUI e_moreTimeTxt;
		public TextMeshProUGUI e_oneSummonBtnFreeTxt;
		public CommonConsume2Obj e_oneConsume;
		public CommonConsume2Obj e_tenConsume;
		public CommonRes1Obj e_topConsume1;
		public CommonRes1Obj e_topConsume2;
		public UIClickEvent e_lvRewardBtn;
		public TextMeshProUGUI e_summonTitleTxt;
		public UIClickEvent e_infoClickBtn2;
		public override void Init()
		{
			e_infoClickBtn.AddClickListener(OnInfoClickBtn);
			e_infoClickBtn2.AddClickListener(OnInfoClickBtn);
			e_adsClickBtn.AddClickListener(OnAdsClickBtn);
			e_oneSummonBtn.AddClickListener(OnOneSummonBtn);
			e_tenSummonBtn.AddClickListener(OnTenSummonBtn);
			e_moreTimeBtn.AddClickListener(OnMoreTimeBtn);
			e_lvRewardBtn.AddClickListener(OnLevelRewardBtn);
		}
		protected virtual void OnLevelRewardBtn()
		{
		}
		protected virtual void OnMoreTimeBtn()
		{
		}
		protected virtual void OnInfoClickBtn()
		{
		}
		protected virtual void OnAdsClickBtn()
		{
		}
		protected virtual void OnOneSummonBtn()
		{
		}
		protected virtual void OnTenSummonBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
