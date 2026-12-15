//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PetRefineObjBase : UIObject
	{
		public TextMeshProUGUI e_origna1Txt; //root/desc_bg/e_origna1_txt
		public TextMeshProUGUI e_newbuff1Txt; //root/desc_bg/e_newbuff1_txt
		public TextMeshProUGUI e_origna2Txt; //root/desc_bg/e_origna2_txt
		public TextMeshProUGUI e_newbuff2Txt; //root/desc_bg/e_newbuff2_txt
		public TextMeshProUGUI e_tipsTxt; //root/e_tips_txt
		public UIClickEvent e_dropBtn; //root/btn_content/e_drop_btn
		public TextMeshProUGUI e_dropTxt; //root/btn_content/e_drop_btn/e_drop_txt
		public UIClickEvent e_refineBtn; //root/btn_content/e_refine_btn
		public TextMeshProUGUI e_refineTxt; //root/btn_content/e_refine_btn/e_refine_txt
		public UIClickEvent e_saveBtn; //root/btn_content/e_save_btn
		public TextMeshProUGUI e_saveTxt; //root/btn_content/e_save_btn/e_save_txt
		public override void Init()
		{
			e_dropBtn.AddClickListener(OnDropBtn);
			e_refineBtn.AddClickListener(OnRefineBtn);
			e_saveBtn.AddClickListener(OnSaveBtn);
		}
		protected virtual void OnDropBtn()
		{
		}
		protected virtual void OnRefineBtn()
		{
		}
		protected virtual void OnSaveBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
