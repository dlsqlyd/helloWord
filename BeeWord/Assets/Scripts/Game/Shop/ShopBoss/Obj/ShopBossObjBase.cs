//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ShopBossObjBase : UIObject
	{
		public TextMeshProUGUI e_dialogTxt; //root/top_node/npc/dialog_bg/e_dialog_txt
		public GameObject e_timePanelGo; //root/bottom_node/e_timePanel_go
		public TextMeshProUGUI e_timeTxt; //root/bottom_node/e_timePanel_go/bg/e_time_txt
		public REScrollRectBase e_goodsScroll; //root/bottom_node/list_panel/e_goods_scroll
		public BaseCell e_shopCell; //root/bottom_node/list_panel/e_goods_scroll/viewport/content/e_shop_cell
		public override void Init()
		{
			e_goodsScroll.SetOnInstantiateCellAction(OnGoodsScrollInit);
			e_goodsScroll.SetRefreshAction(OnGoodsScrollRefresh);
		}
		protected virtual void OnGoodsScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnGoodsScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ShopBossObjShopCellBase : BaseCell
	{
		public TextMeshProUGUI e_nameTxt; //root/shop_boss_obj/bottom_node/list_panel/e_goods_scroll/viewport/content/e_shop_cell/nameBg/e_name_txt
		public TextMeshProUGUI e_limitTxt; //root/shop_boss_obj/bottom_node/list_panel/e_goods_scroll/viewport/content/e_shop_cell/e_limit_txt
		public UIClickEvent e_buyBtn; //root/shop_boss_obj/bottom_node/list_panel/e_goods_scroll/viewport/content/e_shop_cell/e_buy_btn
		public Image e_consumeIconImg; //root/shop_boss_obj/bottom_node/list_panel/e_goods_scroll/viewport/content/e_shop_cell/e_buy_btn/e_consumeIcon_img
		public TextMeshProUGUI e_consumeNumTxt; //root/shop_boss_obj/bottom_node/list_panel/e_goods_scroll/viewport/content/e_shop_cell/e_buy_btn/e_consumeNum_txt
		public TextMeshProUGUI e_sellOutTxt; //root/shop_boss_obj/bottom_node/list_panel/e_goods_scroll/viewport/content/e_shop_cell/e_sellOut_txt
		public TextMeshProUGUI e_unlockTxt; //root/shop_boss_obj/bottom_node/list_panel/e_goods_scroll/viewport/content/e_shop_cell/e_unlock_txt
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
