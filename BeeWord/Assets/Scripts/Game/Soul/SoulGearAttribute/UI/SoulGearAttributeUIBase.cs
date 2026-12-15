//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SoulGearAttributeUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/e_title_txt
		public ScrollRect e_attrUscroll; //root/content/e_attr_uscroll
		public RectTransform e_contentRtf; //root/content/e_attr_uscroll/Viewport/e_content_rtf
		public RectTransform e_part1AttrRtf; //root/content/e_attr_uscroll/Viewport/e_content_rtf/e_part1_attr_rtf
		public GameObject e_line1Go; //root/content/e_attr_uscroll/Viewport/e_content_rtf/e_line_1_go
		public RectTransform e_part2AttrRtf; //root/content/e_attr_uscroll/Viewport/e_content_rtf/e_part2_attr_rtf
		public GameObject e_line2Go; //root/content/e_attr_uscroll/Viewport/e_content_rtf/e_line_2_go
		public RectTransform e_part3AttrRtf; //root/content/e_attr_uscroll/Viewport/e_content_rtf/e_part3_attr_rtf
		public GameObject e_emptyGo; //root/content/e_empty_go
		public TextMeshProUGUI e_emptyTxt; //root/content/e_empty_go/e_empty_txt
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
