#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GoodReviewUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public TextMeshProUGUI e_descTxt; //root/bg/e_desc_txt
		public UIClickEvent e_goodReviewBtn; //root/bg/e_good_review_btn
		public TextMeshProUGUI e_goodReviewTxt; //root/bg/e_good_review_btn/e_good_review_txt
		public UIClickEvent e_nextBtn; //root/bg/e_next_btn
		public TextMeshProUGUI e_nextTxt; //root/bg/e_next_btn/e_next_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_goodReviewBtn.AddClickListener(OnGoodReviewBtn);
			e_nextBtn.AddClickListener(OnNextBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnGoodReviewBtn()
		{
		}
		protected virtual void OnNextBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
