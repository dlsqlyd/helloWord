//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class AdventureEquipSlotObjBase : UIObject
	{
		public GameObject e_lightGo; //root/e_light_go
		public GameObject e_emptyGo; //root/e_empty_go
		public GameObject e_lockedGo; //root/e_locked_go
		public GameObject e_equipGo; //root/e_equip_go
		public Image e_qualityImg; //root/e_equip_go/e_quality_img
		public GameObject e_battleUsingGo; //root/e_equip_go/e_battle_using_go
		public Image e_iconImg; //root/e_equip_go/e_icon_img
		public Image e_jobImg; //root/e_equip_go/e_job_img
		public Image e_cdImg; //root/e_equip_go/e_cd_img
		public GameObject e_maskGo; //root/e_equip_go/e_mask_go
		public GameObject e_wearedEquipEffectGo; //root/e_weared_equip_effect_go
		public UIClickEvent e_btn; //root/e_btn
		public override void Init()
		{
			e_btn.AddClickListener(OnBtn);
		}
		protected virtual void OnBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
