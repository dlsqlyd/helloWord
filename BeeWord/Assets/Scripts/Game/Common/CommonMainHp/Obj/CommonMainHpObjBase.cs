#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class CommonMainHpObjBase : UIObject
	{
		public RectTransform e_buffLayoutNodeRtf; //root/e_buff_layout_node_rtf
		public Image e_hpBottomImg; //root/hp_node/e_hp_bottom_img
		public Image e_hpTopImg; //root/hp_node/e_hp_top_img
		public Image e_mpBottomImg; //root/mp_node/e_mp_bottom_img
		public Image e_mpTopImg; //root/mp_node/e_mp_top_img
		public TextMeshProUGUI e_fightTxt; //root/fight_node/e_fight_txt
		public UIClickEvent e_attrBtn; //root/fight_node/e_attr_btn
		public Image e_expBgImg; //root/exp_node/e_exp_bg_img
		public Image e_expProgressImg; //root/exp_node/e_exp_bg_img/e_exp_progress_img
		public TextMeshProUGUI e_expTxt; //root/exp_node/e_exp_bg_img/e_exp_txt
		public TextMeshProUGUI e_lvTxt; //root/exp_node/lv_node/e_lv_txt
		public UIClickEvent e_upgradeBtn; //root/exp_node/e_upgrade_btn
		public TextMeshProUGUI e_upgradeTxt; //root/exp_node/e_upgrade_btn/e_upgrade_txt
		public UIClickEvent e_upgradeGreyBtn; //root/exp_node/e_upgrade_grey_btn
		public TextMeshProUGUI e_upgradeGreyTxt; //root/exp_node/e_upgrade_grey_btn/e_upgrade_grey_txt
		public override void Init()
		{
			e_attrBtn.AddClickListener(OnAttrBtn);
			e_upgradeBtn.AddClickListener(OnUpgradeBtn);
			e_upgradeGreyBtn.AddClickListener(OnUpgradeGreyBtn);
		}
		protected virtual void OnAttrBtn()
		{
		}
		protected virtual void OnUpgradeBtn()
		{
		}
		protected virtual void OnUpgradeGreyBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
