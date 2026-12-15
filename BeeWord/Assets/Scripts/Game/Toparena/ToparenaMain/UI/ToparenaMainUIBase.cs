//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ToparenaMainUIBase : BaseUI
	{
		public UIObject e_honorObj; //root/content/e_honor_obj
		public UIObject e_groupObj; //root/content/e_group_obj
		public UIObject e_championObj; //root/content/e_champion_obj
		public GameObject e_safeGo; //root/content/e_safe_go
		public UIClickEvent e_helpBtn; //root/content/e_safe_go/e_help_btn
		public TextMeshProUGUI e_zoneTxt; //root/content/e_safe_go/zone_bg/e_zone_txt
		public GameObject e_timeGo; //root/content/e_safe_go/e_time_go
		public TextMeshProUGUI e_timeTxt; //root/content/e_safe_go/e_time_go/e_time_txt
		public UIClickEvent e_honorRewardBtn; //root/content/e_safe_go/e_honor_reward_btn
		public TextMeshProUGUI e_honorRewardBtnTxt; //root/content/e_safe_go/e_honor_reward_btn/e_honor_reward_btn_txt
		public UIClickEvent e_rewardBtn; //root/content/e_safe_go/e_reward_btn
		public TextMeshProUGUI e_rewardBtnTxt; //root/content/e_safe_go/e_reward_btn/e_reward_btn_txt
		public UIClickEvent e_recordBtn; //root/content/e_safe_go/e_record_btn
		public TextMeshProUGUI e_recordBtnTxt; //root/content/e_safe_go/e_record_btn/e_record_btn_txt
		public GameObject e_bottomGo; //root/e_bottom_go
		public UIClickEvent e_backBtn; //root/e_bottom_go/btn_back_node/e_back_btn
		public override void Init()
		{
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_honorRewardBtn.AddClickListener(OnHonorRewardBtn);
			e_rewardBtn.AddClickListener(OnRewardBtn);
			e_recordBtn.AddClickListener(OnRecordBtn);
			e_backBtn.AddClickListener(OnBackBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnHelpBtn()
		{
		}
		protected virtual void OnHonorRewardBtn()
		{
		}
		protected virtual void OnRewardBtn()
		{
		}
		protected virtual void OnRecordBtn()
		{
		}
		protected virtual void OnBackBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ToparenaMainUIHonorObjBase : UIObject
	{
		public Image e_bgImg; //root/toparena_main_ui/content/e_honor_obj/e_bg_img
		public GameObject e_safeGo; //root/toparena_main_ui/content/e_honor_obj/e_safe_go
		public override void Init()
		{
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		public override void Refresh()
		{
		}

	}
	public class ToparenaMainUIGroupObjBase : UIObject
	{
		public ScrollRect e_palyerUscroll; //root/toparena_main_ui/content/e_group_obj/e_palyer_uscroll
		public ScrollRect e_tabUscroll; //root/toparena_main_ui/content/e_group_obj/e_tab_uscroll
		public Toggle e_1Utog; //root/toparena_main_ui/content/e_group_obj/e_tab_uscroll/viewport/content/e_1_utog
		public TextMeshProUGUI e_tab1Txt; //root/toparena_main_ui/content/e_group_obj/e_tab_uscroll/viewport/content/e_1_utog/e_tab_1_txt
		public Toggle e_2Utog; //root/toparena_main_ui/content/e_group_obj/e_tab_uscroll/viewport/content/e_2_utog
		public TextMeshProUGUI e_tab2Txt; //root/toparena_main_ui/content/e_group_obj/e_tab_uscroll/viewport/content/e_2_utog/e_tab_2_txt
		public Toggle e_3Utog; //root/toparena_main_ui/content/e_group_obj/e_tab_uscroll/viewport/content/e_3_utog
		public TextMeshProUGUI e_tab3Txt; //root/toparena_main_ui/content/e_group_obj/e_tab_uscroll/viewport/content/e_3_utog/e_tab_3_txt
		public Toggle e_4Utog; //root/toparena_main_ui/content/e_group_obj/e_tab_uscroll/viewport/content/e_4_utog
		public TextMeshProUGUI e_tab4Txt; //root/toparena_main_ui/content/e_group_obj/e_tab_uscroll/viewport/content/e_4_utog/e_tab_4_txt
		public Toggle e_5Utog; //root/toparena_main_ui/content/e_group_obj/e_tab_uscroll/viewport/content/e_5_utog
		public TextMeshProUGUI e_tab5Txt; //root/toparena_main_ui/content/e_group_obj/e_tab_uscroll/viewport/content/e_5_utog/e_tab_5_txt
		public Toggle e_6Utog; //root/toparena_main_ui/content/e_group_obj/e_tab_uscroll/viewport/content/e_6_utog
		public TextMeshProUGUI e_tab6Txt; //root/toparena_main_ui/content/e_group_obj/e_tab_uscroll/viewport/content/e_6_utog/e_tab_6_txt
		public Toggle e_7Utog; //root/toparena_main_ui/content/e_group_obj/e_tab_uscroll/viewport/content/e_7_utog
		public TextMeshProUGUI e_tab7Txt; //root/toparena_main_ui/content/e_group_obj/e_tab_uscroll/viewport/content/e_7_utog/e_tab_7_txt
		public Toggle e_8Utog; //root/toparena_main_ui/content/e_group_obj/e_tab_uscroll/viewport/content/e_8_utog
		public TextMeshProUGUI e_tab8Txt; //root/toparena_main_ui/content/e_group_obj/e_tab_uscroll/viewport/content/e_8_utog/e_tab_8_txt
		public GameObject e_safeGo; //root/toparena_main_ui/content/e_group_obj/e_safe_go
		public override void Init()
		{
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		public override void Refresh()
		{
		}

	}
	public class ToparenaMainUIChampionObjBase : UIObject
	{
		public GameObject e_safeGo; //root/toparena_main_ui/content/e_champion_obj/e_safe_go
		public override void Init()
		{
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		public override void Refresh()
		{
		}

	}
}
