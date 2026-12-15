//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class MountRearingObjBase : UIObject
	{
		public GameObject e_mountUpGo; //root/e_mount_up_go
		public GameObject e_safeGo; //root/e_mount_up_go/e_safe_go
		public GameObject e_lvBgGo; //root/e_mount_up_go/e_lv_bg_go
		public TextMeshProUGUI e_starNameTxt; //root/e_mount_up_go/e_lv_bg_go/bg/e_star_name_txt
		public TextMeshProUGUI e_starDescTxt; //root/e_mount_up_go/e_lv_bg_go/e_star_desc_txt
		public GameObject e_starBgGo; //root/e_mount_up_go/e_star_bg_go
		public TextMeshProUGUI e_starName1Txt; //root/e_mount_up_go/e_star_bg_go/bg/e_star_name1_txt
		public TextMeshProUGUI e_starName2Txt; //root/e_mount_up_go/e_star_bg_go/bg/e_star_name2_txt
		public TextMeshProUGUI e_starDesc1Txt; //root/e_mount_up_go/e_star_bg_go/e_star_desc1_txt
		public TextMeshProUGUI e_starDesc2Txt; //root/e_mount_up_go/e_star_bg_go/e_star_desc2_txt
		public TextMeshProUGUI e_starVal1Txt; //root/e_mount_up_go/lv_bg/star_bg/e_star_val1_txt
		public TextMeshProUGUI e_starVal2Txt; //root/e_mount_up_go/lv_bg/star_bg/e_star_val2_txt
		public TextMeshProUGUI e_atkVal1Txt; //root/e_mount_up_go/lv_bg/atk_bg/icon/e_atk_val1_txt
		public TextMeshProUGUI e_atkVal2Txt; //root/e_mount_up_go/lv_bg/atk_bg/icon/e_atk_val2_txt
		public TextMeshProUGUI e_defVal1Txt; //root/e_mount_up_go/lv_bg/def_bg/icon/e_def_val1_txt
		public TextMeshProUGUI e_defVal2Txt; //root/e_mount_up_go/lv_bg/def_bg/icon/e_def_val2_txt
		public TextMeshProUGUI e_hpVal1Txt; //root/e_mount_up_go/lv_bg/hp_bg/icon/e_hp_val1_txt
		public TextMeshProUGUI e_hpVal2Txt; //root/e_mount_up_go/lv_bg/hp_bg/icon/e_hp_val2_txt
		public UIClickEvent e_upBtn; //root/e_mount_up_go/e_up_btn
		public TextMeshProUGUI e_upTxt; //root/e_mount_up_go/e_up_btn/e_up_txt
		public TextMeshProUGUI e_tipsTxt; //root/e_mount_up_go/e_tips_txt
		public GameObject e_mountMaxGo; //root/e_mount_max_go
		public TextMeshProUGUI e_maxNameTxt; //root/e_mount_max_go/max_go/bg/e_max_name_txt
		public TextMeshProUGUI e_maxDescTxt; //root/e_mount_max_go/max_go/e_max_desc_txt
		public TextMeshProUGUI e_maxLvTxt; //root/e_mount_max_go/lv_bg/star_bg/e_max_lv_txt
		public TextMeshProUGUI e_maxAtkVal1Txt; //root/e_mount_max_go/lv_bg/atk_bg/icon/e_max_atk_val1_txt
		public TextMeshProUGUI e_maxAtkVal2Txt; //root/e_mount_max_go/lv_bg/atk_bg/e_max_atk_val2_txt
		public TextMeshProUGUI e_maxDefVal1Txt; //root/e_mount_max_go/lv_bg/def_bg/icon/e_max_def_val1_txt
		public TextMeshProUGUI e_maxDefVal2Txt; //root/e_mount_max_go/lv_bg/def_bg/e_max_def_val2_txt
		public TextMeshProUGUI e_maxHpVal1Txt; //root/e_mount_max_go/lv_bg/hp_bg/icon/e_max_hp_val1_txt
		public TextMeshProUGUI e_maxHpVal2Txt; //root/e_mount_max_go/lv_bg/hp_bg/e_max_hp_val2_txt
		public TextMeshProUGUI e_maxLvDescTxt; //root/e_mount_max_go/lv_bg/e_max_lv_desc_txt
		public override void Init()
		{
			e_upBtn.AddClickListener(OnUpBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnUpBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
