//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class FirstActHeroPkgObjBase : UIObject
	{
		public TextMeshProUGUI e_titleTxt; //root/e_title_txt
		public TextMeshProUGUI e_priceTipsTxt; //root/Image (2)/e_price_tips_txt
		public REScrollRectBase e_rewardScroll; //root/e_reward_scroll
		public TextMeshProUGUI e_soldOutTxt; //root/e_sold_out_txt
		public UIClickEvent e_buyBtn; //root/e_buy_btn
		public TextMeshProUGUI e_buyTxt; //root/e_buy_btn/e_buy_txt
		public override void Init()
		{
			e_buyBtn.AddClickListener(OnBuyBtn);
			e_rewardScroll.SetOnInstantiateCellAction(OnRewardScrollInit);
			e_rewardScroll.SetRefreshAction(OnRewardScrollRefresh);
		}
		protected virtual void OnBuyBtn()
		{
		}
		protected virtual void OnRewardScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnRewardScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
}
