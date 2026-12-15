//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityTurkeyTipsUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/e_title_txt
		public UIClickEvent e_freeActiveBtn; //root/content/e_free_active_btn
		public Image e_freeIconImg; //root/content/e_free_active_btn/e_free_icon_img
		public TextMeshProUGUI e_freeActiveBtnTxt; //root/content/e_free_active_btn/e_free_active_btn_txt
		public TextMeshProUGUI e_freeActiveCoolingTxt; //root/content/e_free_active_btn/e_free_active_cooling_txt
		public UIClickEvent e_activeBtn; //root/content/e_active_btn
		public Image e_costIconImg; //root/content/e_active_btn/cost_item/e_cost_icon_img
		public TextMeshProUGUI e_costNumTxt; //root/content/e_active_btn/cost_item/e_cost_num_txt
		public TextMeshProUGUI e_activeBtnTxt; //root/content/e_active_btn/e_active_btn_txt
		public TextMeshProUGUI e_tipsContentTxt; //root/content/text_content_layout/e_tips_content_txt
		public TextMeshProUGUI e_remainTimesTxt; //root/content/text_content_layout/e_remain_times_txt
		public GameObject e_safeGo; //root/e_safe_go
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_freeActiveBtn.AddClickListener(OnFreeActiveBtn);
			e_activeBtn.AddClickListener(OnActiveBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnFreeActiveBtn()
		{
		}
		protected virtual void OnActiveBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
