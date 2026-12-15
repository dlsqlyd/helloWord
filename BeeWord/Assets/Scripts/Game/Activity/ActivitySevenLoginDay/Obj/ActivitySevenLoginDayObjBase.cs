//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivitySevenLoginDayObjBase : UIObject
	{
		public TextMeshProUGUI e_dayTxt; //root/e_day_txt
		public UIClickEvent e_getBtn; //root/e_get_btn
		public Image e_maskImg; //root/e_mask_img
		public TextMeshProUGUI e_signTxt; //root/e_mask_img/sign/e_sign_txt
		public TextMeshProUGUI e_timeTxt; //root/e_time_txt
		public override void Init()
		{
			e_getBtn.AddClickListener(OnGetBtn);
		}
		protected virtual void OnGetBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
