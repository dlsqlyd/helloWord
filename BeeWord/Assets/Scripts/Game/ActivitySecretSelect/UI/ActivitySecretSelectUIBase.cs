//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivitySecretSelectUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleNameTxt; //root/bg/title/e_title_name_txt
		public RewardCell e_selectedCell; //root/bg/e_selected_cell
		public TextMeshProUGUI e_ItemNameTxt; 
		public GameObject e_NoSelected;
		public TextMeshProUGUI e_stoneDescTxt; //root/bg/stone_desc_bg/e_stone_desc_txt
		public REScrollRectBase e_stoneBagScroll; //root/bg/stone_bag_bg/e_stone_bag_scroll
		public UIClickEvent e_cancelBtn; //root/bg/cancle_btn/e_cancel_btn
		public TextMeshProUGUI e_cancelBtnTxt; //root/bg/cancle_btn/e_cancel_btn/e_cancel_btn_txt
		public UIClickEvent e_confirmBtn; //root/bg/confirm_btn/e_confirm_btn
		public TextMeshProUGUI e_confirmBtnTxt; //root/bg/confirm_btn/e_confirm_btn/e_confirm_btn_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_cancelBtn.AddClickListener(OnCancelBtn);
			e_confirmBtn.AddClickListener(OnConfirmBtn);
			e_stoneBagScroll.SetOnInstantiateCellAction(OnStoneBagScrollInit);
			e_stoneBagScroll.SetRefreshAction(OnStoneBagScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnCancelBtn()
		{
		}
		protected virtual void OnConfirmBtn()
		{
		}
		protected virtual void OnStoneBagScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnStoneBagScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ActivitySecretSelectUISelectedCellBase : BaseCell
	{
		public GameObject e_noStoneGo; //root/activity_secret_select_ui/bg/e_selected_cell/e_no_stone_go
		public TextMeshProUGUI e_rewardNameTxt; //root/activity_secret_select_ui/bg/e_selected_cell/e_reward_name_txt
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
