//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ShopPassObjBase : UIObject
	{
		public GameObject e_levelBgGo; //root/top_bgs/e_level_bg_go
		public GameObject e_chapterBgGo; //root/top_bgs/e_chapter_bg_go
		public GameObject e_machineBgGo; //root/top_bgs/e_machine_bg_go
		public GameObject e_arenaBgGo; //root/top_bgs/e_arena_bg_go
		public TextMeshProUGUI e_dataTxt; //root/data_rtf/e_data_txt
		public Image e_dataIconImg; //root/data_rtf/e_data_icon_img
		public Image e_languageImg; //root/e_language_img
		public TextMeshProUGUI e_descTxt; //root/e_desc_txt
		public UIClickEvent e_buyBtn; //root/e_buy_btn
		public TextMeshProUGUI e_priceTxt; //root/e_buy_btn/e_price_txt
		public REScrollRectBase e_rewardScroll; //root/e_reward_scroll
		public BaseCell e_rewardCell; //root/e_reward_scroll/Viewport/Content/e_reward_cell
		public TextMeshProUGUI e_advanceTitleTxt; //root/scrollBg/e_advanceTitle_txt
		public TextMeshProUGUI e_normalTitleTxt; //root/scrollBg/e_normalTitle_txt
		public GameObject e_safeGo; //root/content/e_safe_go
		public RectTransform e_tabsLayoutRtf; //root/e_tabs_layout_rtf
		public override void Init()
		{
			e_buyBtn.AddClickListener(OnBuyBtn);
			e_rewardScroll.SetOnInstantiateCellAction(OnRewardScrollInit);
			e_rewardScroll.SetRefreshAction(OnRewardScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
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
	public class ShopPassObjRewardCellBase : BaseCell
	{
		public RectTransform e_gradeRtf; //root/shop_pass_obj/e_reward_scroll/Viewport/Content/e_reward_cell/bg/e_grade_rtf
		public TextMeshProUGUI e_lvTxt; //root/shop_pass_obj/e_reward_scroll/Viewport/Content/e_reward_cell/bg/e_grade_rtf/e_lv_txt
		public GameObject e_receivedGo; //root/shop_pass_obj/e_reward_scroll/Viewport/Content/e_reward_cell/bg/e_received_go
		public TextMeshProUGUI e_receivedTxt; //root/shop_pass_obj/e_reward_scroll/Viewport/Content/e_reward_cell/bg/e_received_go/e_received_txt
		public UIClickEvent e_receiveBtn; //root/shop_pass_obj/e_reward_scroll/Viewport/Content/e_reward_cell/bg/e_receive_btn
		public Image e_receiveBlueImg; //root/shop_pass_obj/e_reward_scroll/Viewport/Content/e_reward_cell/bg/e_receive_btn/e_receive_blue_img
		public TextMeshProUGUI e_receiveTxt; //root/shop_pass_obj/e_reward_scroll/Viewport/Content/e_reward_cell/bg/e_receive_btn/e_receive_txt
		public virtual void Init()
		{
			e_receiveBtn.AddClickListener(OnReceiveBtn);
		}
		protected virtual void OnReceiveBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
