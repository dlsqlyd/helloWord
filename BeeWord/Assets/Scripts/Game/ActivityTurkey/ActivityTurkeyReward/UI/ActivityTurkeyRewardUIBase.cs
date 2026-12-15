//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityTurkeyRewardUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/e_title_txt
		public REScrollRectBase e_rewardScroll; //root/panel/e_reward_scroll
		public BaseCell e_rankCell; //root/panel/e_reward_scroll/viewport/content/e_rank_cell
		public TextMeshProUGUI e_lineTxt; //root/panel/self_cell/e_line_txt
		public TextMeshProUGUI e_noRankTxt; //root/panel/self_cell/e_no_rank_txt
		public GameObject e_onRankGo; //root/panel/self_cell/e_on_rank_go
		public Image e_rankNumBgImg; //root/panel/self_cell/e_on_rank_go/e_rank_num_bg_img
		public TextMeshProUGUI e_rankNumTxt; //root/panel/self_cell/e_on_rank_go/e_rank_num_bg_img/e_rank_num_txt
		public TextMeshProUGUI e_tipTxt; //root/e_tip_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_rewardScroll.SetOnInstantiateCellAction(OnRewardScrollInit);
			e_rewardScroll.SetRefreshAction(OnRewardScrollRefresh);
		}
		protected virtual void OnCloseBtn()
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
	public class ActivityTurkeyRewardUIRankCellBase : BaseCell
	{
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
