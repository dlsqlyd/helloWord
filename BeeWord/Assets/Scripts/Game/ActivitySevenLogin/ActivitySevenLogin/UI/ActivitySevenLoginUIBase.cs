//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivitySevenLoginUIBase : BaseUI
	{
		public TextMeshProUGUI e_dialogTxt; //root/content/mask/dialog/e_dialog_txt
		public Image e_7dayImg; //root/content/scroll_bg/e_7day_img
		public REScrollRectBase e_rewardScroll; //root/content/scroll_bg/e_reward_scroll
		public UIClickEvent e_backBtn; //root/e_back_btn
		public override void Init()
		{
			e_backBtn.AddClickListener(OnBackBtn);
			e_rewardScroll.SetOnInstantiateCellAction(OnRewardScrollInit);
			e_rewardScroll.SetRefreshAction(OnRewardScrollRefresh);
		}
		protected virtual void OnBackBtn()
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
