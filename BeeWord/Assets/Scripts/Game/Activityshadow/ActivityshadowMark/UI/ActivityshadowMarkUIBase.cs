//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityshadowMarkUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/e_title_txt
		public TextMeshProUGUI e_desTxt; //root/e_des_txt
		public UIClickEvent e_markBtn; //root/mark_btn1/e_mark_btn
		public TextMeshProUGUI e_markTxt; //root/mark_btn1/e_mark_btn/e_mark_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_markBtn.AddClickListener(OnMarkBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnMarkBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
