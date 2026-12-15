//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class InventryInfoUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public RectTransform e_bgRtf; //root/e_bg_rtf
		public TextMeshProUGUI e_titleTxt; //root/e_bg_rtf/titleBg/e_title_txt
		public GameObject e_descTitleGo; //root/e_bg_rtf/e_descTitle_go
		public TextMeshProUGUI e_descTitleTxt; //root/e_bg_rtf/e_descTitle_go/e_descTitle_txt
		public GameObject e_descBgGo; //root/e_bg_rtf/e_descBg_go
		public TextMeshProUGUI e_descTxt; //root/e_bg_rtf/e_descBg_go/e_desc_txt
		public GameObject e_useTitleGo; //root/e_bg_rtf/e_useTitle_go
		public TextMeshProUGUI e_useTitleTxt; //root/e_bg_rtf/e_useTitle_go/e_useTitle_txt
		public GameObject e_useLayoutGo; //root/e_bg_rtf/e_useLayout_go
		public GameObject e_sellBtnGo; //root/e_bg_rtf/e_sellBtn_go
		public UIClickEvent e_sellBtn; //root/e_bg_rtf/e_sellBtn_go/e_sell_btn
		public TextMeshProUGUI e_sellTxt; //root/e_bg_rtf/e_sellBtn_go/e_sell_btn/e_sell_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_sellBtn.AddClickListener(OnSellBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnSellBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
