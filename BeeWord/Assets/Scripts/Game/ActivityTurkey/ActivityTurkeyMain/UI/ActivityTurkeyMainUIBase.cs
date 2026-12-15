//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityTurkeyMainUIBase : BaseUI
	{
		public RectTransform e_contentRtf; //root/e_content_rtf
		public GameObject e_bottomGo; //root/e_bottom_go
		public UIClickEvent e_backBtn; //root/e_bottom_go/e_back_btn
		public override void Init()
		{
			e_backBtn.AddClickListener(OnBackBtn);
		}
		protected virtual void OnBackBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
