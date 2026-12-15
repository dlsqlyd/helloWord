//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ActivityshadowStaminaUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/top_bg/e_title_txt
		public TextMeshProUGUI e_itemNameTxt; //root/e_item_name_txt
		public TextMeshProUGUI e_itemDesTxt; //root/e_item_des_txt
		public UIClickEvent e_cancleBtn; //root/e_cancle_btn
		public TextMeshProUGUI e_cancleTxt; //root/e_cancle_btn/e_cancle_txt
		public UIClickEvent e_confirmBtn; //root/e_confirm_btn
		public TextMeshProUGUI e_confirmTxt; //root/e_confirm_btn/e_confirm_txt
		public UIClickEvent e_bigDeleteBtn; //root/select_panel/e_big_delete_btn
		public UIClickEvent e_smallDeleteBtn; //root/select_panel/e_small_delete_btn
		public TextMeshProUGUI e_numTxt; //root/select_panel/num_bg/e_num_txt
		public UIClickEvent e_smallAddBtn; //root/select_panel/e_small_add_btn
		public UIClickEvent e_bigAddBtn; //root/select_panel/e_big_add_btn
		public TextMeshProUGUI e_addStaminaNumTxt; //root/stamina_icon/e_add_stamina_num_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_cancleBtn.AddClickListener(OnCancleBtn);
			e_confirmBtn.AddClickListener(OnConfirmBtn);
			e_bigDeleteBtn.AddClickListener(OnBigDeleteBtn);
			e_smallDeleteBtn.AddClickListener(OnSmallDeleteBtn);
			e_smallAddBtn.AddClickListener(OnSmallAddBtn);
			e_bigAddBtn.AddClickListener(OnBigAddBtn);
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
		protected virtual void OnBigDeleteBtn()
		{
		}
		protected virtual void OnSmallDeleteBtn()
		{
		}
		protected virtual void OnSmallAddBtn()
		{
		}
		protected virtual void OnBigAddBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
