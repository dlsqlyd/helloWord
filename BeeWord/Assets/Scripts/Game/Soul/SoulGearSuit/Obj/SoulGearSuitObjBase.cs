//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SoulGearSuitObjBase : UIObject
	{
		public UIClickEvent e_clickBtn; //root/e_click_btn
		public Image e_iconImg; //root/e_icon_img
		public TextMeshProUGUI e_suitNumTxt; //root/e_suit_num_txt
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
