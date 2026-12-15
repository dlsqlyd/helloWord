//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class BattleBuffTipsUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public RectTransform e_dotRtf; //root/e_dot_rtf
		public RectTransform e_buffBgRtf; //root/e_dot_rtf/e_buff_bg_rtf
		public RectTransform e_buffIconRtf; //root/e_dot_rtf/e_buff_bg_rtf/e_buff_icon_rtf
		public Image e_buffIconImg; //root/e_dot_rtf/e_buff_bg_rtf/e_buff_icon_rtf/e_buff_icon_img
		public TextMeshProUGUI e_nameTxt; //root/e_dot_rtf/e_buff_bg_rtf/e_buff_icon_rtf/e_name_txt
		public TextMeshProUGUI e_tipsTxt; //root/e_dot_rtf/e_buff_bg_rtf/e_tips_txt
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
