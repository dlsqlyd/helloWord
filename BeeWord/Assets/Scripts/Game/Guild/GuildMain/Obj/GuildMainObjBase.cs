#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GuildMainObjBase : UIObject
	{
		public UIClickEvent e_shopBtn; //root/shop/e_shop_btn
		public TextMeshProUGUI e_shopBtnTxt; //root/shop/e_shop_btn/Image/e_shop_btn_txt
		public UIClickEvent e_managerBtn; //root/manager/e_manager_btn
		public TextMeshProUGUI e_managerBtnTxt; //root/manager/e_manager_btn/Image (1)/e_manager_btn_txt
		public UIClickEvent e_roomBtn; //root/e_room_btn
		public RectTransform e_bossSpineRtf; //root/e_room_btn/e_boss_spine_rtf
		public TextMeshProUGUI e_roomBtnTxt; //root/e_room_btn/Image (2)/e_room_btn_txt
		public UIClickEvent e_free1Btn; //root/e_free1_btn
		public TextMeshProUGUI e_free1BtnTxt; //root/e_free1_btn/Image (3)/e_free1_btn_txt
		public UIClickEvent e_free2Btn; //root/e_free2_btn
		public TextMeshProUGUI e_free2BtnTxt; //root/e_free2_btn/Image (4)/e_free2_btn_txt
		public GameObject e_safeGo; //root/e_safe_go
		public UIClickEvent e_infoBtn; //root/e_safe_go/e_info_btn
		public UIClickEvent e_donationBtn; //root/e_donation_btn
		public RectTransform e_machineSpineRtf; //root/e_donation_btn/e_machine_spine_rtf
		public RectTransform e_compassProgressRtf; //root/e_donation_btn/e_machine_spine_rtf/progress_node/e_compass_progress_rtf
		public Image e_markCircleImg; //root/e_donation_btn/e_machine_spine_rtf/progress_node/e_mark_circle_img
		public GameObject e_donationRewardBoxEffectGo; //root/e_donation_btn/e_machine_spine_rtf/progress_node/donation_reward_box_node/e_donation_reward_box_effect_go
		public TextMeshProUGUI e_donationTxt; //root/e_donation_btn/donation/e_donation_txt
		public UIClickEvent e_backBtn; //root/e_back_btn
		public override void Init()
		{
			e_shopBtn.AddClickListener(OnShopBtn);
			e_managerBtn.AddClickListener(OnManagerBtn);
			e_roomBtn.AddClickListener(OnRoomBtn);
			e_free1Btn.AddClickListener(OnFree1Btn);
			e_free2Btn.AddClickListener(OnFree2Btn);
			e_infoBtn.AddClickListener(OnInfoBtn);
			e_donationBtn.AddClickListener(OnDonationBtn);
			e_backBtn.AddClickListener(OnBackBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnShopBtn()
		{
		}
		protected virtual void OnManagerBtn()
		{
		}
		protected virtual void OnRoomBtn()
		{
		}
		protected virtual void OnFree1Btn()
		{
		}
		protected virtual void OnFree2Btn()
		{
		}
		protected virtual void OnInfoBtn()
		{
		}
		protected virtual void OnDonationBtn()
		{
		}
		protected virtual void OnBackBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
