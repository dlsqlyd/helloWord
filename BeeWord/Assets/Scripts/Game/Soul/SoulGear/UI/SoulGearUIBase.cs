//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SoulGearUIBase : BaseUI
	{
		public GameObject e_safeGo; //root/e_safe_go
		public UIClickEvent e_tipsBtn; //root/e_safe_go/e_tips_btn
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public override void Init()
		{
			e_tipsBtn.AddClickListener(OnTipsBtn);
			e_closeBtn.AddClickListener(OnCloseBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnTipsBtn()
		{
		}
		protected virtual void OnCloseBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
