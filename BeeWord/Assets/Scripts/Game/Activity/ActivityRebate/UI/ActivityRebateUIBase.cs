//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityRebateUIBase : BaseUI
	{
		public TextMeshProUGUI e_timeTxt; //root/content/time_bg/bg/e_time_txt
		public UIClickEvent e_signBtn; //root/content/sign_btn/e_sign_btn
		public GameObject e_signNormalGo; //root/content/sign_btn/e_sign_btn/e_sign_normal_go
		public GameObject e_signGreyGo; //root/content/sign_btn/e_sign_btn/e_sign_grey_go
		public TextMeshProUGUI e_signBtnTxt; //root/content/sign_btn/e_sign_btn/e_sign_btn_txt
		public GameObject e_notSignNodeGo; //root/content/sign_btn/e_not_sign_node_go
		public TextMeshProUGUI e_signDescTxt; //root/content/sign_btn/e_not_sign_node_go/e_sign_desc_txt
		public TextMeshProUGUI e_signNumTxt; //root/content/sign_btn/e_not_sign_node_go/GameObject/e_sign_num_txt
		public Image e_scoreItemImg; //root/content/sign_btn/e_not_sign_node_go/GameObject/e_score_item_img
		public GameObject e_safeGo; //root/content/e_safe_go
		public Image e_titleImg; //root/content/e_safe_go/e_title_img
		public TextMeshProUGUI e_descTxt; //root/content/e_safe_go/e_desc_txt
		public UIClickEvent e_helpBtn; //root/content/e_safe_go/e_help_btn
		public REScrollRectBase e_shopScroll; //root/content/list_panel/e_shop_scroll
		public BaseCell e_shopCell; //root/content/list_panel/e_shop_scroll/viewport/content/e_shop_cell
		public UIClickEvent e_backBtn; //root/e_back_btn
		public override void Init()
		{
			e_signBtn.AddClickListener(OnSignBtn);
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_backBtn.AddClickListener(OnBackBtn);
			e_shopScroll.SetOnInstantiateCellAction(OnShopScrollInit);
			e_shopScroll.SetRefreshAction(OnShopScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnSignBtn()
		{
		}
		protected virtual void OnHelpBtn()
		{
		}
		protected virtual void OnBackBtn()
		{
		}
		protected virtual void OnShopScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnShopScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ActivityRebateUIShopCellBase : BaseCell
	{
		public TextMeshProUGUI e_itemNameTxt; //root/activity_rebate_ui/content/list_panel/e_shop_scroll/viewport/content/e_shop_cell/e_item_name_txt
		public TextMeshProUGUI e_limitTxt; //root/activity_rebate_ui/content/list_panel/e_shop_scroll/viewport/content/e_shop_cell/e_limit_txt
		public UIClickEvent e_buyBtn; //root/activity_rebate_ui/content/list_panel/e_shop_scroll/viewport/content/e_shop_cell/e_buy_btn
		public Image e_costIconImg; //root/activity_rebate_ui/content/list_panel/e_shop_scroll/viewport/content/e_shop_cell/e_buy_btn/e_cost_icon_img
		public TextMeshProUGUI e_costNumTxt; //root/activity_rebate_ui/content/list_panel/e_shop_scroll/viewport/content/e_shop_cell/e_buy_btn/e_cost_num_txt
		public TextMeshProUGUI e_soldOutTxt; //root/activity_rebate_ui/content/list_panel/e_shop_scroll/viewport/content/e_shop_cell/e_sold_out_txt
		public GameObject e_lockTipGo; //root/activity_rebate_ui/content/list_panel/e_shop_scroll/viewport/content/e_shop_cell/e_lock_tip_go
		public TextMeshProUGUI e_lockTipTxt; //root/activity_rebate_ui/content/list_panel/e_shop_scroll/viewport/content/e_shop_cell/e_lock_tip_go/e_lock_tip_txt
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
