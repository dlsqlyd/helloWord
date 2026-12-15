//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TalentTreeFruitObjBase : UIObject
	{
		public TextMeshProUGUI e_nameTxt; //root/e_name_txt
		public TextMeshProUGUI e_sliderValueTxt; //root/slider_value_bg/e_slider_value_txt
		public Image e_attrIconImg; //root/attr_node/e_attr_icon_img
		public TextMeshProUGUI e_attrNameTxt; //root/attr_node/e_attr_name_txt
		public TextMeshProUGUI e_attrValueTxt; //root/attr_node/e_attr_value_txt
		public UIClickEvent e_upgradeBtn; //root/e_upgrade_btn
		public TextMeshProUGUI e_upgradeBtnTxt; //root/e_upgrade_btn/e_upgrade_btn_txt
		public Image e_flowerImg; //root/flower_bg/e_flower_img
		public Image e_sliderImg; //root/slider_bg/e_slider_img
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
}
