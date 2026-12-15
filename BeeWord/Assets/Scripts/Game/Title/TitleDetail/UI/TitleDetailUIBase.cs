//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TitleDetailUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public Image e_qualityImg; //root/content/e_quality_img
		public TextMeshProUGUI e_titleTxt; //root/content/e_title_txt
		public TextMeshProUGUI e_titleTimeTxt; //root/content/e_title_time_txt
		public TextMeshProUGUI e_attrTitleTxt; //root/content/attr_title_bg/e_attr_title_txt
		public TextMeshProUGUI e_noAttrTxt; //root/content/e_no_attr_txt
		public REScrollRectBase e_scroll; //root/content/e_scroll
		public BaseCell e_cell; //root/content/e_scroll/viewport/content/e_cell
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_scroll.SetOnInstantiateCellAction(OnScrollInit);
			e_scroll.SetRefreshAction(OnScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class TitleDetailUICellBase : BaseCell
	{
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
