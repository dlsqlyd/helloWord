//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class MountInfoUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public Image e_bgImg; //root/e_bg_img
		public TextMeshProUGUI e_titleTxt; //root/e_bg_img/e_title_txt
		public GameObject e_normalGo; //root/e_bg_img/e_normal_go
		public TextMeshProUGUI e_attrTxt; //root/e_bg_img/e_normal_go/attr_content/attr_bg/e_attr_txt
		public TextMeshProUGUI e_atkTxt; //root/e_bg_img/e_normal_go/attr_content/atk_bg/icon/e_atk_txt
		public TextMeshProUGUI e_atkValTxt; //root/e_bg_img/e_normal_go/attr_content/atk_bg/e_atk_val_txt
		public TextMeshProUGUI e_defTxt; //root/e_bg_img/e_normal_go/attr_content/def_bg/icon/e_def_txt
		public TextMeshProUGUI e_defValTxt; //root/e_bg_img/e_normal_go/attr_content/def_bg/e_def_val_txt
		public TextMeshProUGUI e_hpTxt; //root/e_bg_img/e_normal_go/attr_content/hp_bg/icon/e_hp_txt
		public TextMeshProUGUI e_hpValTxt; //root/e_bg_img/e_normal_go/attr_content/hp_bg/e_hp_val_txt
		public TextMeshProUGUI e_pvpTxt; //root/e_bg_img/e_normal_go/attr_content/pvp_bg/icon/e_pvp_txt
		public TextMeshProUGUI e_pvpValTxt; //root/e_bg_img/e_normal_go/attr_content/pvp_bg/e_pvp_val_txt
		public UIClickEvent e_okBtn; //root/e_bg_img/e_normal_go/e_ok_btn
		public TextMeshProUGUI e_okTxt; //root/e_bg_img/e_normal_go/e_ok_btn/e_ok_txt
		public GameObject e_prewGo; //root/e_bg_img/e_prew_go
		public TextMeshProUGUI e_prewAtkTxt; //root/e_bg_img/e_prew_go/bg/atk_bg/icon/e_prew_atk_txt
		public TextMeshProUGUI e_prewAtkValTxt; //root/e_bg_img/e_prew_go/bg/atk_bg/e_prew_atk_val_txt
		public TextMeshProUGUI e_prewDefTxt; //root/e_bg_img/e_prew_go/bg/def_bg/icon/e_prew_def_txt
		public TextMeshProUGUI e_prewDefValTxt; //root/e_bg_img/e_prew_go/bg/def_bg/e_prew_def_val_txt
		public TextMeshProUGUI e_prewHpTxt; //root/e_bg_img/e_prew_go/bg/hp_bg/icon/e_prew_hp_txt
		public TextMeshProUGUI e_prewHpValTxt; //root/e_bg_img/e_prew_go/bg/hp_bg/e_prew_hp_val_txt
		public TextMeshProUGUI e_prewPvpTxt; //root/e_bg_img/e_prew_go/bg/pvp_bg/icon/e_prew_pvp_txt
		public TextMeshProUGUI e_prewPvpValTxt; //root/e_bg_img/e_prew_go/bg/pvp_bg/e_prew_pvp_val_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_okBtn.AddClickListener(OnOkBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnOkBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
