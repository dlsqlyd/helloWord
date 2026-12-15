//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TitleGetUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/ui_title_node/e_title_txt
		public TextMeshProUGUI e_titleNameTxt; //root/content/title_bg/e_title_name_txt
		public UIClickEvent e_wearBtn; //root/content/e_wear_btn
		public TextMeshProUGUI e_wearBtnTxt; //root/content/e_wear_btn/e_wear_btn_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_wearBtn.AddClickListener(OnWearBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnWearBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
