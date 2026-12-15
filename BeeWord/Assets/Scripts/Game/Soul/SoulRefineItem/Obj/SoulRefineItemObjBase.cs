//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SoulRefineItemObjBase : UIObject
	{
		public GameObject e_unSelectBgGo; //root/e_un_select_bg_go
		public GameObject e_selectBgGo; //root/e_select_bg_go
		public TextMeshProUGUI e_refineNameTxt; //root/e_refine_name_txt
		public TextMeshProUGUI e_refineValTxt; //root/e_refine_val_txt
		public Image e_sliderImg; //root/slider_bg/e_slider_img
		public UIClickEvent e_tipsBtn; //root/e_tips_btn
		public Image e_flagImg; //root/e_flag_img
		public GameObject e_lockGo; //root/e_lock_go
		public GameObject e_lockBgGo; //root/e_lock_bg_go
		public UIClickEvent e_clickBtn; //root/e_click_btn
		public override void Init()
		{
			e_tipsBtn.AddClickListener(OnTipsBtn);
			e_clickBtn.AddClickListener(OnClickBtn);
		}
		protected virtual void OnTipsBtn()
		{
		}
		protected virtual void OnClickBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
