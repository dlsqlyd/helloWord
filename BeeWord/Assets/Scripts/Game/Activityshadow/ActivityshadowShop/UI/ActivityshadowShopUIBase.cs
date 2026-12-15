//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityshadowShopUIBase : BaseUI
	{
		public UIClickEvent e_bgBtn; //root/e_bg_btn
		public override void Init()
		{
			e_bgBtn.AddClickListener(OnBgBtn);
		}
		protected virtual void OnBgBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
