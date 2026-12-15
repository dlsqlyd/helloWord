//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ArenaBuyTicketUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/content/e_title_txt
		public TextMeshProUGUI e_contentTxt; //root/content/e_content_txt
		public TextMeshProUGUI e_tipsTxt; //root/content/e_tips_txt
		public TextMeshProUGUI e_numTxt; //root/content/operate_node/num_img/e_num_txt
		public UIClickEvent e_addBtn; //root/content/operate_node/e_add_btn
		public UIClickEvent e_reduceBtn; //root/content/operate_node/e_reduce_btn
		public UIClickEvent e_minBtn; //root/content/operate_node/e_min_btn
		public UIClickEvent e_maxBtn; //root/content/operate_node/e_max_btn
		public UIClickEvent e_confirmBtn; //root/content/e_confirm_btn
		public TextMeshProUGUI e_confirmBtnTxt; //root/content/e_confirm_btn/e_confirm_btn_txt
		public GameObject e_safeGo; //root/e_safe_go
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_addBtn.AddClickListener(OnAddBtn);
			e_reduceBtn.AddClickListener(OnReduceBtn);
			e_minBtn.AddClickListener(OnMinBtn);
			e_maxBtn.AddClickListener(OnMaxBtn);
			e_confirmBtn.AddClickListener(OnConfirmBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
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
