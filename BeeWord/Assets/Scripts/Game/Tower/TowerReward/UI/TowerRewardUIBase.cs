//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TowerRewardUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/e_title_txt
		public REScrollRectBase e_scroll; //root/content/e_scroll
		public BaseCell e_cell; //root/content/e_scroll/viewport/content/e_cell
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_scroll.SetOnInstantiateCellAction(OnScrollInit);
			e_scroll.SetRefreshAction(OnScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class TowerRewardUICellBase : BaseCell
	{
		public GameObject e_normalBgGo; //root/tower_reward_ui/content/e_scroll/viewport/content/e_cell/e_normal_bg_go
		public GameObject e_selectGo; //root/tower_reward_ui/content/e_scroll/viewport/content/e_cell/e_select_go
		public TextMeshProUGUI e_difficultTxt; //root/tower_reward_ui/content/e_scroll/viewport/content/e_cell/floor_bg/e_difficult_txt
		public TextMeshProUGUI e_floorTxt; //root/tower_reward_ui/content/e_scroll/viewport/content/e_cell/floor_bg/e_floor_txt
		public GameObject e_greyBgGo; //root/tower_reward_ui/content/e_scroll/viewport/content/e_cell/e_grey_bg_go
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
