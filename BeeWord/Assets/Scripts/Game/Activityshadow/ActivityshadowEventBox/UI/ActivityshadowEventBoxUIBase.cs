//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityshadowEventBoxUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/top_bg/e_title_txt
		public TextMeshProUGUI e_tipsTxt; //root/top_bg/e_tips_txt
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
