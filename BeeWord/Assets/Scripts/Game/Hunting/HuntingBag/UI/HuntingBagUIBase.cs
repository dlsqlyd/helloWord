//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class HuntingBagUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/bg/e_title_txt
		public TextMeshProUGUI e_autoTxt; //root/content/bg/bg/e_auto_txt
		public TextMeshProUGUI e_getTipsTxt; //root/content/bg/e_get_tips_txt
		public UIClickEvent e_getBtn; //root/content/bg/e_get_btn
		public TextMeshProUGUI e_getTxt; //root/content/bg/e_get_btn/e_get_txt
		public TextMeshProUGUI e_getAllTxt; //root/content/bg/scroll_bg/e_get_all_txt
		public REScrollRectBase e_listScroll; //root/content/bg/scroll_bg/e_list_scroll
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_getBtn.AddClickListener(OnGetBtn);
			e_listScroll.SetOnInstantiateCellAction(OnListScrollInit);
			e_listScroll.SetRefreshAction(OnListScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnGetBtn()
		{
		}
		protected virtual void OnListScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnListScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
}
