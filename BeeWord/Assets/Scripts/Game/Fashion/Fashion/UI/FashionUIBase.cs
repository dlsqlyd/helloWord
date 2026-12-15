//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class FashionUIBase : BaseUI
	{
		public GameObject e_safeGo; //root/e_safe_go
		public TextMeshProUGUI e_titleTxt; //root/e_safe_go/e_title_txt
		public RectTransform e_autoSetTipLayoutRtf; //root/auto_set_node/e_auto_set_tip_layout_rtf
		public GameObject e_autoTipGo; //root/auto_set_node/e_auto_set_tip_layout_rtf/auto_tip_bg/e_auto_tip_go
		public TextMeshProUGUI e_autoSetTipTxt; //root/auto_set_node/e_auto_set_tip_layout_rtf/e_auto_set_tip_txt
		public UIClickEvent e_autoSetBtn; //root/auto_set_node/e_auto_set_btn
		public Toggle e_1Utog; //root/content_bg/tab_toggle_group/e_1_utog
		public Toggle e_2Utog; //root/content_bg/tab_toggle_group/e_2_utog
		public Toggle e_3Utog; //root/content_bg/tab_toggle_group/e_3_utog
		public Toggle e_4Utog; //root/content_bg/tab_toggle_group/e_4_utog
		public Toggle e_5Utog; //root/content_bg/tab_toggle_group/e_5_utog
		public Toggle e_6Utog; //root/content_bg/tab_toggle_group/e_6_utog
		public Toggle e_7Utog; //root/content_bg/tab_toggle_group/e_7_utog
		public Toggle e_8Utog; //root/content_bg/tab_toggle_group/e_8_utog
		public REScrollRectBase e_bagScroll; //root/content_bg/e_bag_scroll
		public BaseCell e_cell; //root/content_bg/e_bag_scroll/Viewport/Content/e_cell
		public UIClickEvent e_wearBtn; //root/e_wear_btn
		public TextMeshProUGUI e_wearBtnTxt; //root/e_wear_btn/e_wear_btn_txt
		public TextMeshProUGUI e_tipsTxt; //root/e_tips_txt
		public TextMeshProUGUI e_wearedTxt; //root/e_weared_txt
		public UIClickEvent e_backBtn; //root/e_back_btn
		public override void Init()
		{
			e_autoSetBtn.AddClickListener(OnAutoSetBtn);
			e_wearBtn.AddClickListener(OnWearBtn);
			e_backBtn.AddClickListener(OnBackBtn);
			e_bagScroll.SetOnInstantiateCellAction(OnBagScrollInit);
			e_bagScroll.SetRefreshAction(OnBagScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnAutoSetBtn()
		{
		}
		protected virtual void OnWearBtn()
		{
		}
		protected virtual void OnBackBtn()
		{
		}
		protected virtual void OnBagScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnBagScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class FashionUICellBase : BaseCell
	{
		public GameObject e_noneGo; //root/fashion_ui/content_bg/e_bag_scroll/Viewport/Content/e_cell/e_none_go
		public Image e_iconImg; //root/fashion_ui/content_bg/e_bag_scroll/Viewport/Content/e_cell/e_icon_img
		public GameObject e_lockGo; //root/fashion_ui/content_bg/e_bag_scroll/Viewport/Content/e_cell/e_lock_go
		public GameObject e_canRewardGo; //root/fashion_ui/content_bg/e_bag_scroll/Viewport/Content/e_cell/e_can_reward_go
		public Image e_rewardIconImg; //root/fashion_ui/content_bg/e_bag_scroll/Viewport/Content/e_cell/e_can_reward_go/e_reward_icon_img
		public GameObject e_choosedGo; //root/fashion_ui/content_bg/e_bag_scroll/Viewport/Content/e_cell/e_choosed_go
		public GameObject e_selectMarkGo; //root/fashion_ui/content_bg/e_bag_scroll/Viewport/Content/e_cell/e_select_mark_go
		public UIClickEvent e_btn; //root/fashion_ui/content_bg/e_bag_scroll/Viewport/Content/e_cell/e_btn
		public virtual void Init()
		{
			e_btn.AddClickListener(OnBtn);
		}
		protected virtual void OnBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
