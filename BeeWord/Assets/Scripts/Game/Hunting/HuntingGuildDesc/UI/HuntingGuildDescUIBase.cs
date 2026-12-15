//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class HuntingGuildDescUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public REScrollRectBase e_listScroll; //root/content/bg/e_list_scroll
		public UIClickEvent e_huntingBtn; //root/content/bg/e_hunting_btn
		public TextMeshProUGUI e_huntingTxt; //root/content/bg/e_hunting_btn/e_hunting_txt
		public TextMeshProUGUI e_titleTxt; //root/content/bg/e_title_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_huntingBtn.AddClickListener(OnHuntingBtn);
			e_listScroll.SetOnInstantiateCellAction(OnListScrollInit);
			e_listScroll.SetRefreshAction(OnListScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnHuntingBtn()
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
