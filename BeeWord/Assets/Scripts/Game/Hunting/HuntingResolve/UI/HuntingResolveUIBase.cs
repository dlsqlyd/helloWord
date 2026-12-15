//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class HuntingResolveUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public Image e_newImg; //root/content/bg/bg/e_new_img
		public Image e_iconImg; //root/content/bg/bg/e_icon_img
		public TextMeshProUGUI e_nameTxt; //root/content/bg/name_bg/e_name_txt
		public TextMeshProUGUI e_typeTxt; //root/content/bg/type_bg/e_type_txt
		public TextMeshProUGUI e_qltTxt; //root/content/bg/type_bg/e_qlt_txt
		public UIClickEvent e_resolveBtn; //root/content/bg/e_resolve_btn
		public TextMeshProUGUI e_resolveTxt; //root/content/bg/e_resolve_btn/e_resolve_txt
		public TextMeshProUGUI e_titleTxt; //root/content/bg/e_title_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_resolveBtn.AddClickListener(OnResolveBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnResolveBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
