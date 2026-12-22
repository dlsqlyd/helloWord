#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildPVPShopUIBase : BaseUI
	{
		public GameObject e_timeNodeGo; //root/e_time_node_go
		public TextMeshProUGUI e_timeTxt; //root/e_time_node_go/bg/e_time_txt
		public REScrollRectBase e_viewScroll; //root/e_view_scroll
		public BaseCell e_rewardCell; //root/e_view_scroll/viewport/content/e_reward_cell
		public Image e_titleImg; //root/e_title_img
		public UIClickEvent e_backBtn; //root/bg_bottom_1/e_back_btn
		public override void Init()
		{
			e_backBtn.AddClickListener(OnBackBtn);
			e_viewScroll.SetOnInstantiateCellAction(OnViewScrollInit);
			e_viewScroll.SetRefreshAction(OnViewScrollRefresh);
		}
		protected virtual void OnBackBtn()
		{
		}
		protected virtual void OnViewScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnViewScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class GuildPVPShopUIRewardCellBase : BaseCell
	{
		public GameObject e_bgTopGo; //root/guildPVP_shop_ui/e_view_scroll/viewport/content/e_reward_cell/e_bg_top_go
		public GameObject e_bgBottomGo; //root/guildPVP_shop_ui/e_view_scroll/viewport/content/e_reward_cell/e_bg_bottom_go
		public TextMeshProUGUI e_giftNameTxt; //root/guildPVP_shop_ui/e_view_scroll/viewport/content/e_reward_cell/e_gift_name_txt
		public GameObject e_soldOutGo; //root/guildPVP_shop_ui/e_view_scroll/viewport/content/e_reward_cell/e_sold_out_go
		public TextMeshProUGUI e_soldOutTxt; //root/guildPVP_shop_ui/e_view_scroll/viewport/content/e_reward_cell/e_sold_out_go/e_sold_out_txt
		public UIClickEvent e_buyBtn; //root/guildPVP_shop_ui/e_view_scroll/viewport/content/e_reward_cell/e_buy_btn
		public TextMeshProUGUI e_priceTxt; //root/guildPVP_shop_ui/e_view_scroll/viewport/content/e_reward_cell/e_buy_btn/e_price_txt
		public GameObject e_adGo; //root/guildPVP_shop_ui/e_view_scroll/viewport/content/e_reward_cell/e_buy_btn/e_ad_go
		public TextMeshProUGUI e_adTxt; //root/guildPVP_shop_ui/e_view_scroll/viewport/content/e_reward_cell/e_buy_btn/e_ad_go/e_ad_txt
		public TextMeshProUGUI e_receiveTxt; //root/guildPVP_shop_ui/e_view_scroll/viewport/content/e_reward_cell/e_buy_btn/e_receive_txt
		public TextMeshProUGUI e_limitTxt; //root/guildPVP_shop_ui/e_view_scroll/viewport/content/e_reward_cell/e_buy_btn/e_limit_txt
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

#endif  // [disabled]
