//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PetCarryObjBase : UIObject
	{
		public TextMeshProUGUI e_rideTxt; //root/rideGo/e_ride_txt
		public GameObject e_bufflvGo; //root/rideGo/e_bufflv_go
		public TextMeshProUGUI e_bufflvTxt; //root/rideGo/e_bufflv_go/e_bufflv_txt
		public TextMeshProUGUI e_unlockTxt; //root/e_unlock_txt
		public RectTransform e_petNodeRtf; //root/e_petNode_rtf
		public GameObject e_infoGo; //root/e_info_go
		public GameObject e_nameGo; //root/e_info_go/e_name_go
		public GameObject e_iconMeleeGo; //root/e_info_go/e_name_go/e_icon_melee_go
		public GameObject e_iconRemoteGo; //root/e_info_go/e_name_go/e_icon_remote_go
		public UIClickEvent e_petBtn; //root/e_info_go/e_pet_btn
		public TextMeshProUGUI e_petNameTxt; //root/e_info_go/e_petName_txt
		public GameObject e_redPointGo; //root/e_info_go/e_petName_txt/e_redPoint_go
		public TextMeshProUGUI e_petLveTxt; //root/e_info_go/e_petLve_txt
		public GameObject e_starGo; //root/e_info_go/e_star_go
		public UIClickEvent e_addBtn; //root/add_btn/e_add_btn
		public override void Init()
		{
			e_petBtn.AddClickListener(OnPetBtn);
			e_addBtn.AddClickListener(OnAddBtn);
		}
		protected virtual void OnPetBtn()
		{
		}
		protected virtual void OnAddBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
