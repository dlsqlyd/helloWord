//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PetPossessionObjBase : UIObject
	{
		public TextMeshProUGUI e_possionTxt; //root/pession_bg/e_possion_txt
		public TextMeshProUGUI e_hpTxt; //root/pession_bg/e_hp_txt
		public TextMeshProUGUI e_atkTxt; //root/pession_bg/e_atk_txt
		public TextMeshProUGUI e_defTxt; //root/pession_bg/e_def_txt
		public TextMeshProUGUI e_ortherTxt; //root/pession_bg/e_orther_txt
		public RectTransform e_contentRtf; //root/Scroll View/Viewport/e_content_rtf
		public UIClickEvent e_replaceBtn; //root/e_replace_btn
		public TextMeshProUGUI e_replaceTxt; //root/e_replace_btn/e_replace_txt
		public TextMeshProUGUI e_maxTxt; //root/e_max_txt
		public override void Init()
		{
			e_replaceBtn.AddClickListener(OnReplaceBtn);
		}
		protected virtual void OnReplaceBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
