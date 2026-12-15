//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityMainUIBase : BaseUI
	{
		public RectTransform e_contentRtf; //root/e_content_rtf
		public GameObject e_safeGo; //root/e_safe_go
		public GameObject e_payClickMaskGo; //root/e_pay_click_mask_go
		public override void Init()
		{
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		public override void Refresh()
		{
		}

	}
}
