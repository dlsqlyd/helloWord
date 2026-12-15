//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class BattlePauseUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/e_title_txt
		public TextMeshProUGUI e_skillGetTitleTxt; //root/bg/line (1)/e_skill_get_title_txt
		public REScrollRectBase e_scroll; //root/bg/content/e_scroll
		public BaseCell e_cell; //root/bg/content/e_scroll/viewport/content/e_cell
		public UIClickEvent e_cancleBtn; //root/bg/click_panel/e_cancle_btn
		public TextMeshProUGUI e_cancleBtnTxt; //root/bg/click_panel/e_cancle_btn/e_cancle_btn_txt
		public UIClickEvent e_confirmBtn; //root/bg/click_panel/e_confirm_btn
		public TextMeshProUGUI e_confitmBtnTxt; //root/bg/click_panel/e_confirm_btn/e_confitm_btn_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_cancleBtn.AddClickListener(OnCancleBtn);
			e_confirmBtn.AddClickListener(OnConfirmBtn);
			e_scroll.SetOnInstantiateCellAction(OnScrollInit);
			e_scroll.SetRefreshAction(OnScrollRefresh);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnCancleBtn()
		{
		}
		protected virtual void OnConfirmBtn()
		{
		}
		protected virtual void OnScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class BattlePauseUICellBase : BaseCell
	{
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
