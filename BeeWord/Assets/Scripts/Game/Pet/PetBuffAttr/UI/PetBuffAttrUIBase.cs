//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PetBuffAttrUIBase : BaseTipsUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public RectTransform e_bgRtf; //root/e_close_btn/e_bg_rtf
		public TextMeshProUGUI e_nameTxt; //root/e_close_btn/e_bg_rtf/e_name_txt
		public TextMeshProUGUI e_descTxt; //root/e_close_btn/e_bg_rtf/e_desc_txt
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
}
