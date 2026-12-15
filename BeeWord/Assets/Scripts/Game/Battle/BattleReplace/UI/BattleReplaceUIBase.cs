//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class BattleReplaceUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/e_title_txt
		public TextMeshProUGUI e_tipTxt; //root/bg/e_tip_txt
		public TextMeshProUGUI e_tip2Txt; //root/bg/e_tip2_txt
		public UIClickEvent e_cancleBtn; //root/bg/click_panel/e_cancle_btn
		public TextMeshProUGUI e_cancleBtnTxt; //root/bg/click_panel/e_cancle_btn/e_cancle_btn_txt
		public UIClickEvent e_confirmBtn; //root/bg/click_panel/e_confirm_btn
		public TextMeshProUGUI e_confitmBtnTxt; //root/bg/click_panel/e_confirm_btn/e_confitm_btn_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_cancleBtn.AddClickListener(OnCancleBtn);
			e_confirmBtn.AddClickListener(OnConfirmBtn);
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
		public override void Refresh()
		{
		}

	}
}
