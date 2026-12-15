//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ToparenaRewardUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/e_title_txt
		public REScrollRectBase e_rewardScroll; //root/panel/e_reward_scroll
		public TextMeshProUGUI e_lineTxt; //root/panel/e_line_txt
		public TextMeshProUGUI e_noRankTxt; //root/panel/self_cell/e_no_rank_txt
		public Image e_rankIconImg; //root/panel/self_cell/e_rank_num_img
		public TextMeshProUGUI e_rankIconTxt; 
		public Image e_rankNumBgImg; //root/panel/self_cell/e_rank_num_bg_img
		public TextMeshProUGUI e_rankNumTxt; //root/panel/self_cell/e_rank_num_bg_img/e_rank_num_txt
		public TextMeshProUGUI e_tipTxt;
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
}
