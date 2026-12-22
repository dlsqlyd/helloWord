#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class CommonRewardTipsUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public RectTransform e_layoutRtf; //root/e_layout_rtf
		public TextMeshProUGUI e_titleTxt; //root/e_layout_rtf/e_title_txt
		public RectTransform e_contentBgRtf; //root/e_layout_rtf/e_content_bg_rtf
		public TextMeshProUGUI e_contentTxt; //root/e_layout_rtf/e_content_bg_rtf/e_content_txt
		public GameObject e_rewardGo; //root/e_layout_rtf/e_content_bg_rtf/e_reward_go
		public Image e_rewardIconImg; //root/e_layout_rtf/e_content_bg_rtf/e_reward_go/e_reward_icon_img
		public TextMeshProUGUI e_rewardNumTxt; //root/e_layout_rtf/e_content_bg_rtf/e_reward_go/e_reward_num_txt
		public GameObject e_secondTipGo; //root/e_layout_rtf/e_second_tip_go
		public RectTransform e_secondTipLayoutRtf; //root/e_layout_rtf/e_second_tip_go/e_second_tip_layout_rtf
		public GameObject e_secondMarkTipGo; //root/e_layout_rtf/e_second_tip_go/e_second_tip_layout_rtf/second_tip_bg/e_second_mark_tip_go
		public TextMeshProUGUI e_secondTipTxt; //root/e_layout_rtf/e_second_tip_go/e_second_tip_layout_rtf/e_second_tip_txt
		public UIClickEvent e_secondTipBtn; //root/e_layout_rtf/e_second_tip_go/e_second_tip_btn
		public RectTransform e_bottomLayoutRtf; //root/e_layout_rtf/e_bottom_layout_rtf
		public UIClickEvent e_cancelBtn; //root/e_layout_rtf/e_bottom_layout_rtf/e_cancel_btn
		public TextMeshProUGUI e_cancelBtnTxt; //root/e_layout_rtf/e_bottom_layout_rtf/e_cancel_btn/e_cancel_btn_txt
		public UIClickEvent e_confirmBtn; //root/e_layout_rtf/e_bottom_layout_rtf/e_confirm_btn
		public TextMeshProUGUI e_confirmBtnTxt; //root/e_layout_rtf/e_bottom_layout_rtf/e_confirm_btn/e_confirm_btn_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_secondTipBtn.AddClickListener(OnSecondTipBtn);
			e_cancelBtn.AddClickListener(OnCancelBtn);
			e_confirmBtn.AddClickListener(OnConfirmBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnSecondTipBtn()
		{
		}
		protected virtual void OnCancelBtn()
		{
		}
		protected virtual void OnConfirmBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
