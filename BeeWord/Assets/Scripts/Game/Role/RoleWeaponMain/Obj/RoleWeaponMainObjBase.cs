//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class RoleWeaponMainObjBase : UIObject
	{
		public UIClickEvent e_weaponTabBtn; //root/bottom_node/e_weapon_tab_btn
		public GameObject e_weaponTabLightGo; //root/bottom_node/e_weapon_tab_btn/e_weapon_tab_light_go
		public TextMeshProUGUI e_weaponTabBtnTxt; //root/bottom_node/e_weapon_tab_btn/e_weapon_tab_btn_txt
		public UIClickEvent e_summonTabBtn; //root/bottom_node/e_summon_tab_btn
		public GameObject e_summonTabLightGo; //root/bottom_node/e_summon_tab_btn/e_summon_tab_light_go
		public TextMeshProUGUI e_summonTabBtnTxt; //root/bottom_node/e_summon_tab_btn/e_summon_tab_btn_txt
		public override void Init()
		{
			e_weaponTabBtn.AddClickListener(OnWeaponTabBtn);
			e_summonTabBtn.AddClickListener(OnSummonTabBtn);
		}
		protected virtual void OnWeaponTabBtn()
		{
		}
		protected virtual void OnSummonTabBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
