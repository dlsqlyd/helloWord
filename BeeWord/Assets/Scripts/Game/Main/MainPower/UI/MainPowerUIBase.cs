#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class MainPowerUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_titleTxt; //root/bg/e_title_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
	public class MainPowerUICellObjBase : UIObject
	{
		public UIClickEvent e_confirmBtn; //root/mian_power_ui/bg/content/e_cell_obj/e_confirm_btn
		public GameObject e_itemGo; //root/mian_power_ui/bg/content/e_cell_obj/e_confirm_btn/e_item_go
		public Image e_itemIconImg; //root/mian_power_ui/bg/content/e_cell_obj/e_confirm_btn/e_item_go/e_item_icon_img
		public TextMeshProUGUI e_itemNumTxt; //root/mian_power_ui/bg/content/e_cell_obj/e_confirm_btn/e_item_go/e_item_num_txt
		public TextMeshProUGUI e_confitmBtnTxt; //root/mian_power_ui/bg/content/e_cell_obj/e_confirm_btn/e_confitm_btn_txt
		public TextMeshProUGUI e_nameTxt; //root/mian_power_ui/bg/content/e_cell_obj/e_name_txt
		public TextMeshProUGUI e_descTxt; //root/mian_power_ui/bg/content/e_cell_obj/e_desc_txt
		public GameObject e_finishFlagGo; //root/mian_power_ui/bg/content/e_cell_obj/e_finish_flag_go
		public TextMeshProUGUI e_finishTxt; //root/mian_power_ui/bg/content/e_cell_obj/e_finish_flag_go/e_finish_txt
		public GameObject e_functionFlagGo; //root/mian_power_ui/bg/content/e_cell_obj/e_function_flag_go
		public RectTransform btnRft;
		public override void Init()
		{
			e_confirmBtn.AddClickListener(OnConfirmBtn);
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
