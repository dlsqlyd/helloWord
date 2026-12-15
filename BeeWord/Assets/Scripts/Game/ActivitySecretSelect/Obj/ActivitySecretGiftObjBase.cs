//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivitySecretGiftObjBase : UIObject
	{
		public REScrollRectBase e_giftScroll; //root/e_gift_scroll
		public BaseCell e_giftCell; //root/e_gift_scroll/viewport/content/e_gift_cell
		public Image e_titleImg; //root/title/e_title_txt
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
	public class ActivitySecretGiftUIGiftCellBase : BaseCell
	{
		public GameObject e_gotBgGo; //root/activity_secret_gift_ui/e_gift_scroll/viewport/content/e_gift_cell/e_got_bg_go
		public GameObject e_normalBgGo; //root/activity_secret_gift_ui/e_gift_scroll/viewport/content/e_gift_cell/e_normal_bg_go
		public TextMeshProUGUI e_limitTxt; //root/activity_secret_gift_ui/e_gift_scroll/viewport/content/e_gift_cell/e_limit_txt
		public TextMeshProUGUI e_giftNameTxt; //root/activity_secret_gift_ui/e_gift_scroll/viewport/content/e_gift_cell/e_gift_name_txt
		public GameObject e_soldOutGo; //root/activity_secret_gift_ui/e_gift_scroll/viewport/content/e_gift_cell/e_sold_out_go
		public TextMeshProUGUI e_soldOutTxt; //root/activity_secret_gift_ui/e_gift_scroll/viewport/content/e_gift_cell/e_sold_out_go/e_sold_out_txt
		public UIClickEvent e_buyBtn; //root/activity_secret_gift_ui/e_gift_scroll/viewport/content/e_gift_cell/e_buy_btn
		public TextMeshProUGUI e_priceTxt; //root/activity_secret_gift_ui/e_gift_scroll/viewport/content/e_gift_cell/e_buy_btn/e_price_txt
		public TextMeshProUGUI e_receiveTxt; //root/activity_secret_gift_ui/e_gift_scroll/viewport/content/e_gift_cell/e_buy_btn/e_receive_txt
		public GameObject e_adGo; //root/activity_secret_gift_ui/e_gift_scroll/viewport/content/e_gift_cell/e_buy_btn/e_ad_go
		public TextMeshProUGUI e_adFreeTxt; //root/activity_secret_gift_ui/e_gift_scroll/viewport/content/e_gift_cell/e_buy_btn/e_ad_go/e_ad_free_txt
		public virtual void Init()
		{
			e_buyBtn.AddClickListener(OnBuyBtn);
		}
		protected virtual void OnBuyBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
