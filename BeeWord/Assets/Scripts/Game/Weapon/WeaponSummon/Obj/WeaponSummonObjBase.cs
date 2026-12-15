//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class WeaponSummonObjBase : UIObject
	{
		public GameObject e_safeGo; //root/e_safe_go
		public UIClickEvent e_infoBtn; //root/e_safe_go/e_info_btn
		public Image e_kissSliderImg; //root/e_safe_go/kiss_slider_bg/e_kiss_slider_img
		public TextMeshProUGUI e_kissSliderValueTxt; //root/e_safe_go/kiss_slider_bg/e_kiss_slider_value_txt
		public TextMeshProUGUI e_kissLevelTxt; //root/e_safe_go/kiss_slider_bg/level_bg/e_kiss_level_txt
		public Image e_kissRewardImg; //root/e_safe_go/kiss_slider_bg/e_kiss_reward_img
		public Image e_kissRewardedImg; //root/e_safe_go/kiss_slider_bg/e_kiss_reward_img/e_kiss_rewarded_img
		public TextMeshProUGUI e_kissRewardValueTxt; //root/e_safe_go/kiss_slider_bg/e_kiss_reward_img/e_kiss_reward_value_txt
		public UIClickEvent e_kissRewardBtn; //root/e_safe_go/kiss_slider_bg/e_kiss_reward_img/e_kiss_reward_btn
		public GameObject e_kissEffectGo; //root/e_safe_go/kiss_slider_bg/e_kiss_reward_img/e_kiss_effect_go
		public TextMeshProUGUI e_kissTitleTxt; //root/e_safe_go/kiss_slider_bg/e_kiss_title_txt
		public UIClickEvent e_kissDetailBtn; //root/e_safe_go/kiss_slider_bg/e_kiss_detail_btn
		public override void Init()
		{
			e_infoBtn.AddClickListener(OnInfoBtn);
			e_kissRewardBtn.AddClickListener(OnKissRewardBtn);
			e_kissDetailBtn.AddClickListener(OnKissDetailBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnInfoBtn()
		{
		}
		protected virtual void OnKissRewardBtn()
		{
		}
		protected virtual void OnKissDetailBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
