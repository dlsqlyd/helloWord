#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildDonationMainUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/title_bg/e_title_txt
		public RectTransform e_machineSpineRtf; //root/content/e_machine_spine_rtf
		public RectTransform e_compassProgressRtf; //root/content/e_machine_spine_rtf/progress_node/e_compass_progress_rtf
		public Image e_markCircleImg; //root/content/e_machine_spine_rtf/progress_node/e_mark_circle_img
		public GameObject e_donationRewardBoxEffectGo; //root/content/e_machine_spine_rtf/progress_node/donation_reward_box_node/e_donation_reward_box_effect_go
		public TextMeshProUGUI e_donationCurProgressTxt; //root/content/e_machine_spine_rtf/progress_node/donation_cur_progress_bg/e_donation_cur_progress_txt
		public GameObject e_machineEffectGo; //root/content/e_machine_effect_go
		public UIClickEvent e_donationRewardBtn; //root/content/e_donation_reward_btn
		public TextMeshProUGUI e_donationDescTxt; //root/content/e_donation_desc_txt
		public UIClickEvent e_itemDonationBtn; //root/content/e_item_donation_btn
		public TextMeshProUGUI e_itemDonationBtnTxt; //root/content/e_item_donation_btn/e_item_donation_btn_txt
		public UIClickEvent e_diamondDonationBtn; //root/content/e_diamond_donation_btn
		public TextMeshProUGUI e_diamondDonationBtnTxt; //root/content/e_diamond_donation_btn/e_diamond_donation_btn_txt
		public TextMeshProUGUI e_diamondProgressTxt; //root/content/diamond_progress_node/e_diamond_progress_txt
		public TextMeshProUGUI e_diamondDonationTimeTxt; //root/content/e_diamond_donation_time_txt
		public RectTransform e_donationToastNodeRtf; //root/content/e_donation_toast_node_rtf
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_donationRewardBtn.AddClickListener(OnDonationRewardBtn);
			e_itemDonationBtn.AddClickListener(OnItemDonationBtn);
			e_diamondDonationBtn.AddClickListener(OnDiamondDonationBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnDonationRewardBtn()
		{
		}
		protected virtual void OnItemDonationBtn()
		{
		}
		protected virtual void OnDiamondDonationBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
