//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ShopBuyMultiUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg_1/e_title_txt
		public UIClickEvent e_addBtn; //root/operate_node/e_add_btn
		public UIClickEvent e_reduceBtn; //root/operate_node/e_reduce_btn
		public UIClickEvent e_minBtn; //root/operate_node/e_min_btn
		public UIClickEvent e_maxBtn; //root/operate_node/e_max_btn
		public UIClickEvent e_confirmBtn; //root/e_confirm_btn
		public TextMeshProUGUI e_sureTxt; //root/e_confirm_btn/e_sure_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_addBtn.AddClickListener(OnAddBtn);
			e_reduceBtn.AddClickListener(OnReduceBtn);
			e_minBtn.AddClickListener(OnMinBtn);
			e_maxBtn.AddClickListener(OnMaxBtn);
			e_confirmBtn.AddClickListener(OnConfirmBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnAddBtn()
		{
		}
		protected virtual void OnReduceBtn()
		{
		}
		protected virtual void OnMinBtn()
		{
		}
		protected virtual void OnMaxBtn()
		{
		}
		protected virtual void OnConfirmBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
