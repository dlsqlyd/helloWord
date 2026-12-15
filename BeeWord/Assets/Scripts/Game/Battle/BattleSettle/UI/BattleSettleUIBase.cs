//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class BattleSettleUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_topTipsTxt; //root/e_top_tips_txt
		public Image e_titleImg; //root/e_title_img
		public RectTransform e_contentRtf; //root/Scroll View/Viewport/e_content_rtf
		public TextMeshProUGUI e_tipsTxt; //root/e_tips_txt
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
