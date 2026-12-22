#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class CommonRewardCountSettingUIBase : BaseUI
	{
		public UIClickEvent e_bgBtn; //root/e_bg_btn
		public TextMeshProUGUI e_titleTxt; //root/top_bg/e_title_txt
		public TextMeshProUGUI e_tipsTxt; //root/e_tips_txt
		public UIClickEvent e_inputReduceMinBtn; //root/input_num_node/e_input_reduce_min_btn
		public UIClickEvent e_inputReduceBtn; //root/input_num_node/e_input_reduce_btn
		public UIClickEvent e_inputAddBtn; //root/input_num_node/e_input_add_btn
		public UIClickEvent e_inputAddMaxBtn; //root/input_num_node/e_input_add_max_btn
		public UIClickEvent e_cancelBtn; //root/btn_group/e_cancel_btn
		public TextMeshProUGUI e_cancelBtnTxt; //root/btn_group/e_cancel_btn/e_cancel_btn_txt
		public UIClickEvent e_confirmBtn; //root/btn_group/e_confirm_btn
		public TextMeshProUGUI e_confirmBtnTxt; //root/btn_group/e_confirm_btn/e_confirm_btn_txt
		public TextMeshProUGUI e_curNumTxt; //root/silderPanel/cur/e_curNum_txt
		public override void Init()
		{
			e_bgBtn.AddClickListener(OnBgBtn);
			e_inputReduceMinBtn.AddClickListener(OnInputReduceMinBtn);
			e_inputReduceBtn.AddClickListener(OnInputReduceBtn);
			e_inputAddBtn.AddClickListener(OnInputAddBtn);
			e_inputAddMaxBtn.AddClickListener(OnInputAddMaxBtn);
			e_cancelBtn.AddClickListener(OnCancelBtn);
			e_confirmBtn.AddClickListener(OnConfirmBtn);
		}
		protected virtual void OnBgBtn()
		{
		}
		protected virtual void OnInputReduceMinBtn()
		{
		}
		protected virtual void OnInputReduceBtn()
		{
		}
		protected virtual void OnInputAddBtn()
		{
		}
		protected virtual void OnInputAddMaxBtn()
		{
		}
		protected virtual void OnCancelBtn()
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

#endif  // [disabled]
