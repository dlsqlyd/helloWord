//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SoulGearRefineObjBase : UIObject
	{
		public UIClickEvent e_addBtn; //root/bg/top_content/e_add_btn
		public RectTransform e_addRtf; //root/bg/top_content/e_add_btn/e_add_rtf
		public UIClickEvent e_changeBtn; //root/bg/top_content/e_add_btn/e_change_btn
		public GameObject e_tapContentGo; //root/buttom_content/e_tap_content_go
		public TextMeshProUGUI e_selectTxt; //root/buttom_content/e_tap_content_go/select_img/e_select_txt
		public REScrollRectBase e_soulScroll; //root/buttom_content/e_tap_content_go/e_soul_scroll
		public GameObject e_refineContentGo; //root/buttom_content/e_refine_content_go
		public TextMeshProUGUI e_refineTxt; //root/buttom_content/e_refine_content_go/refine_img/e_refine_txt
		public UIClickEvent e_tipsBtn; //root/buttom_content/e_refine_content_go/refine_img/e_tips_btn
		public UIClickEvent e_refineBtn; //root/buttom_content/e_refine_content_go/e_refine_btn
		public TextMeshProUGUI e_refineBtnTxt; //root/buttom_content/e_refine_content_go/e_refine_btn/e_refine_btn_txt
		public override void Init()
		{
			e_addBtn.AddClickListener(OnAddBtn);
			e_changeBtn.AddClickListener(OnChangeBtn);
			e_tipsBtn.AddClickListener(OnTipsBtn);
			e_refineBtn.AddClickListener(OnRefineBtn);
			e_soulScroll.SetOnInstantiateCellAction(OnSoulScrollInit);
			e_soulScroll.SetRefreshAction(OnSoulScrollRefresh);
		}
		protected virtual void OnAddBtn()
		{
		}
		protected virtual void OnChangeBtn()
		{
		}
		protected virtual void OnTipsBtn()
		{
		}
		protected virtual void OnRefineBtn()
		{
		}
		protected virtual void OnSoulScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnSoulScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
}
