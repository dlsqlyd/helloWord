//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityshadowGiftUIBase : BaseUI
	{
		public GameObject e_shopGo; //root/node/e_shop_go
		public GameObject e_normalGiftGo; //root/node/e_normal_gift_go
		public GameObject e_bgPaperGo; //root/node/e_normal_gift_go/e_bg_paper_go
		public Image e_titleImg; //root/node/e_normal_gift_go/e_title_img
		public REScrollRectBase e_giftScroll; //root/node/e_normal_gift_go/e_gift_scroll
		public GameObject e_viewportGo; //root/node/e_normal_gift_go/e_gift_scroll/e_viewport_go
		public BaseCell e_giftScrollCell; //root/node/e_normal_gift_go/e_gift_scroll/e_viewport_go/content/e_gift_scroll_cell
		public GameObject e_bottomGo; //root/e_bottom_go
		public UIClickEvent e_backBtn; //root/e_bottom_go/btn_back_node/e_back_btn
		public override void Init()
		{
			e_backBtn.AddClickListener(OnBackBtn);
			e_giftScroll.SetOnInstantiateCellAction(OnGiftScrollInit);
			e_giftScroll.SetRefreshAction(OnGiftScrollRefresh);
		}
		protected virtual void OnBackBtn()
		{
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
	public class ActivityshadowGiftUIGiftScrollCellBase : BaseCell
	{
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
