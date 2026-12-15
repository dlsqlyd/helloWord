//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PetBookObjPetObjBase : UIObject
	{
		public RectTransform e_spineRtf; //root/e_spine_rtf
		public TextMeshProUGUI e_petNameTxt; //root/e_pet_name_txt
		public UIClickEvent e_petBtn; //root/e_pet_btn
		public override void Init()
		{
			e_petBtn.AddClickListener(OnPetBtn);
		}
		protected virtual void OnPetBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
