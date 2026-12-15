//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TeamBattleSettleUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public Image e_titleImg; //root/e_title_img
		public TextMeshProUGUI e_topTipsTxt; //root/e_top_tips_txt
		public REScrollRectBase e_rewardScroll; //root/e_reward_scroll
		public TextMeshProUGUI e_tipsTxt; //root/e_tips_txt
		public UIClickEvent e_detailBtn; //root/e_detail_btn
		public TextMeshProUGUI e_detailBtnTxt; //root/e_detail_btn/e_detail_btn_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_detailBtn.AddClickListener(OnDetailBtn);
			e_rewardScroll.SetOnInstantiateCellAction(OnRewardScrollInit);
			e_rewardScroll.SetRefreshAction(OnRewardScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnDetailBtn()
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
