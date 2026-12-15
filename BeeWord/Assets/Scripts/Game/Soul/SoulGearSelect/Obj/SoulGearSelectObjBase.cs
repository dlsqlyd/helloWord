//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SoulGearSelectObjBase : UIObject
	{
		public UIClickEvent e_clickBtn; //root/e_click_btn
		public GameObject e_selectGo; //root/e_select_go
		public TextMeshProUGUI e_selectTxt; //root/e_select_txt
		public override void Init()
		{
			e_clickBtn.AddClickListener(OnClickBtn);
		}
		protected virtual void OnClickBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
