//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SelectRewardUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/e_title_txt
		public TextMeshProUGUI e_selectTxt; //root/bg/scroll_bg/e_select_txt
		public REScrollRectBase e_listScroll; //root/bg/scroll_bg/e_list_scroll
		public REScrollRectBase e_listPrewScroll; //root/bg/scroll_bg/e_list_prew_scroll
		public GameObject e_buttomGo; //root/bg/e_buttom_go
		public UIClickEvent e_reduceBtn; //root/bg/e_buttom_go/slider_bg/e_reduce_btn
		public UIClickEvent e_addBtn; //root/bg/e_buttom_go/slider_bg/e_add_btn
		public TextMeshProUGUI e_sliderTxt; //root/bg/e_buttom_go/slider_bg/e_slider_txt
		public UIClickEvent e_cencelBtn; //root/bg/e_buttom_go/e_cencel_btn
		public TextMeshProUGUI e_cancelTxt; //root/bg/e_buttom_go/e_cencel_btn/e_cancel_txt
		public UIClickEvent e_okBtn; //root/bg/e_buttom_go/e_ok_btn
		public TextMeshProUGUI e_okTxt; //root/bg/e_buttom_go/e_ok_btn/e_ok_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_reduceBtn.AddClickListener(OnReduceBtn);
			e_addBtn.AddClickListener(OnAddBtn);
			e_cencelBtn.AddClickListener(OnCencelBtn);
			e_okBtn.AddClickListener(OnOkBtn);
			e_listScroll.SetOnInstantiateCellAction(OnListScrollInit);
			e_listScroll.SetRefreshAction(OnListScrollRefresh);
			e_listPrewScroll.SetOnInstantiateCellAction(OnListPrewScrollInit);
			e_listPrewScroll.SetRefreshAction(OnListPrewScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnReduceBtn()
		{
		}
		protected virtual void OnAddBtn()
		{
		}
		protected virtual void OnCencelBtn()
		{
		}
		protected virtual void OnOkBtn()
		{
		}
		protected virtual void OnListScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnListScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		protected virtual void OnListPrewScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnListPrewScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
}
