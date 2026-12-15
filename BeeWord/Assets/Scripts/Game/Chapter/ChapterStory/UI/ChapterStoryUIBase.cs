//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ChapterStoryUIBase : BaseUI
	{
		public RectTransform e_img1Rtf; //root/e_img1_rtf
		public Image e_img1Img; //root/e_img1_rtf/e_img1_img
		public Image e_img1TxtImg; //root/e_img1_rtf/e_img1_txt_img
		public TextMeshProUGUI e_img1Txt; //root/e_img1_rtf/e_img1_txt
		public RectTransform e_img2Rtf; //root/e_img2_rtf
		public Image e_img2Img; //root/e_img2_rtf/e_img2_img
		public Image e_img2TxtImg; //root/e_img2_rtf/e_img2_txt_img
		public TextMeshProUGUI e_img2Txt; //root/e_img2_rtf/e_img2_txt
		public UIClickEvent e_continue1Btn; //root/e_continue1_btn
		public GameObject e_safeGo; //root/e_safe_go
		public UIClickEvent e_continueBtn; //root/e_safe_go/e_continue_btn
		public override void Init()
		{
			e_continue1Btn.AddClickListener(OnContinue1Btn);
			e_continueBtn.AddClickListener(OnContinueBtn);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnContinue1Btn()
		{
		}
		protected virtual void OnContinueBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
