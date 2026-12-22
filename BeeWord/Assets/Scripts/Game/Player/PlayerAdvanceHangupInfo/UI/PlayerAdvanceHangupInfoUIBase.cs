#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PlayerAdvanceHangupInfoUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/title/e_title_txt
		public TextMeshProUGUI e_messageTitleTxt; //root/content/message_title/e_message_title_txt
		public TextMeshProUGUI e_expNumTxt; //root/content/message_rtf/message/exp/e_exp_num_txt
		public TextMeshProUGUI e_timeLimitTxt; //root/content/message_rtf/message/time/e_time_limit_txt
		public TextMeshProUGUI e_timeTxt; //root/content/message_rtf/message/time/e_time_txt
		public TextMeshProUGUI e_bonusTitleTxt; //root/content/total_bonus_title/e_bonus_title_txt
		public RectTransform e_productDropLayoutRtf; //root/content/rewards_rtf/e_product_drop_layout_rtf
		public TextMeshProUGUI e_contentTxt; //root/content/e_content_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
