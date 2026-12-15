//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityshadowEventBoxObjBase : UIObject
	{
		public TextMeshProUGUI e_boxTitleTxt; //root/e_box_title_txt
		public TextMeshProUGUI e_curBoxNumTxt; //root/cur_num_bg/e_cur_box_num_txt
		public Image e_boxImg; //root/e_box_img
		public TextMeshProUGUI e_itemNumTxt; //root/item_go/e_item_num_txt
		public UIClickEvent e_itemIconBtn; //root/item_go/e_item_icon_btn
		public UIClickEvent e_openBtn; //root/e_open_btn
		public Image e_openImg; //root/e_open_btn/e_open_img
		public TextMeshProUGUI e_openTxt; //root/e_open_btn/e_open_txt
		public GameObject e_rpGo; //root/e_open_btn/e_rp_go
		public REScrollRectBase e_rewardScroll; //root/e_reward_scroll
		public BaseCell e_rewardCell; //root/e_reward_scroll/Viewport/Content/e_reward_cell
		public override void Init()
		{
			e_itemIconBtn.AddClickListener(OnItemIconBtn);
			e_openBtn.AddClickListener(OnOpenBtn);
			e_rewardScroll.SetOnInstantiateCellAction(OnRewardScrollInit);
			e_rewardScroll.SetRefreshAction(OnRewardScrollRefresh);
		}
		protected virtual void OnItemIconBtn()
		{
		}
		protected virtual void OnOpenBtn()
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
	public class ActivityshadowEventBoxObjRewardCellBase : BaseCell
	{
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
