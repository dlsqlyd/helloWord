//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityTurkeyShopObjBase : UIObject
	{
		public TextMeshProUGUI e_dialogTxt; //root/bg/bg/dialog_bg/e_dialog_txt
		public GameObject e_safeGo; //root/content/e_safe_go
		public GameObject e_timePanelGo; //root/bottom_node/e_timePanel_go
		public TextMeshProUGUI e_timeTxt; //root/bottom_node/e_timePanel_go/bg/e_time_txt
		public REScrollRectBase e_goodsScroll; //root/bottom_node/list_panel/e_goods_scroll
		public BaseCell e_shopCell; //root/bottom_node/list_panel/e_goods_scroll/viewport/content/e_shop_cell
		public override void Init()
		{
			e_goodsScroll.SetOnInstantiateCellAction(OnGoodsScrollInit);
			e_goodsScroll.SetRefreshAction(OnGoodsScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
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
	public class ActivityTurkeyShopObjShopCellBase : BaseCell
	{
		public TextMeshProUGUI e_nameTxt; //root/activityTurkey_shop_obj/bottom_node/list_panel/e_goods_scroll/viewport/content/e_shop_cell/nameBg/e_name_txt
		public TextMeshProUGUI e_limitTxt; //root/activityTurkey_shop_obj/bottom_node/list_panel/e_goods_scroll/viewport/content/e_shop_cell/e_limit_txt
		public UIClickEvent e_buyBtn; //root/activityTurkey_shop_obj/bottom_node/list_panel/e_goods_scroll/viewport/content/e_shop_cell/e_buy_btn
		public Image e_consumeIconImg; //root/activityTurkey_shop_obj/bottom_node/list_panel/e_goods_scroll/viewport/content/e_shop_cell/e_buy_btn/item_obj/e_consumeIcon_img
		public TextMeshProUGUI e_consumeNumTxt; //root/activityTurkey_shop_obj/bottom_node/list_panel/e_goods_scroll/viewport/content/e_shop_cell/e_buy_btn/item_obj/e_consumeNum_txt
		public TextMeshProUGUI e_sellOutTxt; //root/activityTurkey_shop_obj/bottom_node/list_panel/e_goods_scroll/viewport/content/e_shop_cell/e_sellOut_txt
		public TextMeshProUGUI e_unlockTxt; //root/activityTurkey_shop_obj/bottom_node/list_panel/e_goods_scroll/viewport/content/e_shop_cell/e_unlock_txt
		public GameObject e_lockTipGo; //root/activityTurkey_shop_obj/bottom_node/list_panel/e_goods_scroll/viewport/content/e_shop_cell/e_lock_tip_go
		public TextMeshProUGUI e_lockTipTxt; //root/activityTurkey_shop_obj/bottom_node/list_panel/e_goods_scroll/viewport/content/e_shop_cell/e_lock_tip_go/e_lock_tip_txt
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
