//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class InventryMainUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/titleBg/e_title_txt
		public REScrollRectBase e_bagScroll; //root/bg/e_bag_scroll
		public REScrollRectBase e_tabScroll; //root/bg/e_tab_scroll
		public BaseCell e_tabCell; //root/bg/e_tab_scroll/Viewport/Content/e_tab_cell
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_bagScroll.SetOnInstantiateCellAction(OnBagScrollInit);
			e_bagScroll.SetRefreshAction(OnBagScrollRefresh);
			e_tabScroll.SetOnInstantiateCellAction(OnTabScrollInit);
			e_tabScroll.SetRefreshAction(OnTabScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnBagScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnBagScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		protected virtual void OnTabScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnTabScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class InventryMainUITabCellBase : BaseCell
	{
		public UIClickEvent e_tabBtn; //root/inventry_main_ui/bg/e_tab_scroll/Viewport/Content/e_tab_cell/e_tab_btn
		public GameObject e_lightGo; //root/inventry_main_ui/bg/e_tab_scroll/Viewport/Content/e_tab_cell/e_light_go
		public TextMeshProUGUI e_tabNameTxt; //root/inventry_main_ui/bg/e_tab_scroll/Viewport/Content/e_tab_cell/e_tabName_txt
		public virtual void Init()
		{
			e_tabBtn.AddClickListener(OnTabBtn);
		}
		protected virtual void OnTabBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
