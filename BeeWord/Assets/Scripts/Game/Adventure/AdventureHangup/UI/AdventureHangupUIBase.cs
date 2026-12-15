//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class AdventureHangupUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_hangupTitleTxt; //root/content/e_hangup_title_txt
		public RectTransform e_timeLayoutRtf; //root/content/e_time_layout_rtf
		public TextMeshProUGUI e_remainTimeTitleTxt; //root/content/e_time_layout_rtf/e_remain_time_title_txt
		public TextMeshProUGUI e_timeTxt; //root/content/e_time_layout_rtf/e_time_txt
		public Image e_progressImg; //root/content/progress_bg/e_progress_img
		public TextMeshProUGUI e_timeTipsTxt; //root/content/e_time_tips_txt
		public TextMeshProUGUI e_hangupProductionTitleTxt; //root/content/e_hangup_production_title_txt
		public TextMeshProUGUI e_hangupRewardTitleTxt; //root/content/e_hangup_reward_title_txt
		public RectTransform e_productDropLayoutRtf; //root/content/e_product_drop_layout_rtf
		public REScrollRectBase e_dropScroll; //root/content/e_drop_scroll
		public TextMeshProUGUI e_noDropTxt; //root/content/e_drop_scroll/e_no_drop_txt
		public UIClickEvent e_getBtn; //root/content/get_btn/e_get_btn
		public TextMeshProUGUI e_getBtnTxt; //root/content/get_btn/e_get_btn/e_get_btn_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_getBtn.AddClickListener(OnGetBtn);
			e_dropScroll.SetOnInstantiateCellAction(OnDropScrollInit);
			e_dropScroll.SetRefreshAction(OnDropScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnGetBtn()
		{
		}
		protected virtual void OnDropScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnDropScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
}
