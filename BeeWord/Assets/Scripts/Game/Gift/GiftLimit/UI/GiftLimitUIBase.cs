//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GiftLimitUIBase : PopUpUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public UIObject e_normalGiftObj; //root/e_normal_gift_obj
		public UIClickEvent e_leftBtn; //root/e_left_btn
		public UIClickEvent e_rightBtn; //root/e_right_btn
		public GameObject e_redGo; //root/e_right_btn/e_red_go
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_leftBtn.AddClickListener(OnLeftBtn);
			e_rightBtn.AddClickListener(OnRightBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnLeftBtn()
		{
		}
		protected virtual void OnRightBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class GiftLimitUINormalGiftObjBase : UIObject
	{
		public Image e_languageImg; //root/gift_limit_ui/e_normal_gift_obj/e_language_img
		public TextMeshProUGUI e_superTitleTxt; //root/gift_limit_ui/e_normal_gift_obj/super_bg/e_super_title_txt
		public TextMeshProUGUI e_timeTxt; //root/gift_limit_ui/e_normal_gift_obj/time_node/e_time_txt
		public TextMeshProUGUI e_descTxt; //root/gift_limit_ui/e_normal_gift_obj/e_desc_txt
		public REScrollRectBase e_fixedScroll; //root/gift_limit_ui/e_normal_gift_obj/cur_rewards_node/e_fixed_scroll
		public TextMeshProUGUI e_fixedTitleTxt; //root/gift_limit_ui/e_normal_gift_obj/cur_rewards_node/e_fixed_title_txt
		public TextMeshProUGUI e_selectTitleTxt; //root/gift_limit_ui/e_normal_gift_obj/cur_rewards_node/e_select_title_txt
		public REScrollRectBase e_chooseScroll; //root/gift_limit_ui/e_normal_gift_obj/select_item_node/e_choose_scroll
		public TextMeshProUGUI e_limitTxt; //root/gift_limit_ui/e_normal_gift_obj/e_limit_txt
		public UIClickEvent e_payBtn; //root/gift_limit_ui/e_normal_gift_obj/pay_btn/e_pay_btn
		public TextMeshProUGUI e_payTxt; //root/gift_limit_ui/e_normal_gift_obj/pay_btn/e_pay_btn/e_pay_txt
		public override void Init()
		{
			e_payBtn.AddClickListener(OnPayBtn);
			e_fixedScroll.SetOnInstantiateCellAction(OnFixedScrollInit);
			e_fixedScroll.SetRefreshAction(OnFixedScrollRefresh);
			e_chooseScroll.SetOnInstantiateCellAction(OnChooseScrollInit);
			e_chooseScroll.SetRefreshAction(OnChooseScrollRefresh);
		}
		protected virtual void OnPayBtn()
		{
		}
		protected virtual void OnFixedScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnFixedScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		protected virtual void OnChooseScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnChooseScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
}
