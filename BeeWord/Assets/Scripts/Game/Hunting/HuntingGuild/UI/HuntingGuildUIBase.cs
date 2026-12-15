//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class HuntingGuildUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public UIClickEvent e_tippsBtn; //root/content/bg/e_tipps_btn
		public TextMeshProUGUI e_titleTxt; //root/content/bg/e_title_txt
		public REScrollRectBase e_listScroll; //root/content/bg/e_list_scroll
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_tippsBtn.AddClickListener(OnTippsBtn);
			e_listScroll.SetOnInstantiateCellAction(OnListScrollInit);
			e_listScroll.SetRefreshAction(OnListScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnTippsBtn()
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
