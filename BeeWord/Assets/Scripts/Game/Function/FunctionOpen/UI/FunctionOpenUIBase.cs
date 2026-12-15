//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class FunctionOpenUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/title_bg/e_title_txt
		public Image e_iconImg; //root/content/function_icon_node/e_icon_img
		public TextMeshProUGUI e_functionNameTxt; //root/content/function_icon_node/e_function_name_txt
		public UIClickEvent e_goBtn; //root/content/e_go_btn
		public TextMeshProUGUI e_goTxt; //root/content/e_go_btn/e_go_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_goBtn.AddClickListener(OnGoBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnGoBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
