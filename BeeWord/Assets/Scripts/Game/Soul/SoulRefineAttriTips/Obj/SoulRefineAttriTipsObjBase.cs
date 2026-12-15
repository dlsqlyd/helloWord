//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SoulRefineAttriTipsObjBase : UIObject
	{
		public RectTransform e_contentRtf; //root/e_content_rtf
		public TextMeshProUGUI e_getTxt; //root/e_content_rtf/content/e_get_txt
		public RectTransform e_attrsRtf; //root/e_content_rtf/content/e_attrs_rtf
		public TextMeshProUGUI e_attrTxt; //root/e_content_rtf/content/e_attrs_rtf/e_attr_txt
		public TextMeshProUGUI e_tipsTxt; //root/e_content_rtf/content/e_tips_txt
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
