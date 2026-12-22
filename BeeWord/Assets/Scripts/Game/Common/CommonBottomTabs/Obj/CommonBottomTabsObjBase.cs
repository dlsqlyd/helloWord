#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class CommonBottomTabsObjBase : UIObject
	{
		public RectTransform e_contentRtf; //root/e_content_rtf
		public UIObject e_tagObj; //root/e_content_rtf/e_tag_obj
		public override void Init()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class CommonBottomTabsObjTagObjBase : UIObject
	{
		public UIClickEvent e_tagBtn; //root/common_bottom_tabs_obj/e_content_rtf/e_tag_obj/e_tag_btn
		public GameObject e_selectGo; //root/common_bottom_tabs_obj/e_content_rtf/e_tag_obj/e_tag_btn/e_select_go
		public TextMeshProUGUI e_tagTxt; //root/common_bottom_tabs_obj/e_content_rtf/e_tag_obj/e_tag_btn/e_tag_txt
		public GameObject e_lockGo; //root/common_bottom_tabs_obj/e_content_rtf/e_tag_obj/e_tag_btn/e_lock_go
		public GameObject e_maskGo; //root/common_bottom_tabs_obj/e_content_rtf/e_tag_obj/e_tag_btn/e_mask_go
		public override void Init()
		{
			e_tagBtn.AddClickListener(OnTagBtn);
		}
		protected virtual void OnTagBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
