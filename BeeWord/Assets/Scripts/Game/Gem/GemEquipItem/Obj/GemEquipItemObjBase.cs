//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GemEquipItemObjBase : UIObject
	{
		public UIClickEvent e_addBtn; //root/e_add_btn
		public TextMeshProUGUI e_emptyTxt; //root/e_add_btn/e_empty_txt
		public UIClickEvent e_selectBtn; //root/e_select_btn
		public override void Init()
		{
			e_addBtn.AddClickListener(OnAddBtn);
			e_selectBtn.AddClickListener(OnSelectBtn);
		}
		protected virtual void OnAddBtn()
		{
		}
		protected virtual void OnSelectBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
