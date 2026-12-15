//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SoulRefineTipsObjBase : UIObject
	{
		public RectTransform e_contentRtf; //root/e_content_rtf
		public TextMeshProUGUI e_tipsTxt; //root/e_content_rtf/e_tips_txt
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
