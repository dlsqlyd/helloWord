//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityshadowShopObjBase : UIObject
	{
		public GameObject e_bgPaperGo; //root/e_bg_paper_go
		public Image e_titleImg; //root/e_title_img
		public TextMeshProUGUI e_descTxt; //root/e_desc_txt
		public TextMeshProUGUI e_timeTxt; //root/time_node/bg/e_time_txt
		public REScrollRectBase e_giftScroll; //root/e_gift_scroll
		public GameObject e_viewportGo; //root/e_gift_scroll/e_viewport_go
		public BaseCell e_giftScrollCell; //root/e_gift_scroll/e_viewport_go/content/e_gift_scroll_cell
		public override void Init()
		{
			e_giftScroll.SetOnInstantiateCellAction(OnGiftScrollInit);
			e_giftScroll.SetRefreshAction(OnGiftScrollRefresh);
		}
		protected virtual void OnGiftScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnGiftScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ActivityshadowShopObjGiftScrollCellBase : BaseCell
	{
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
