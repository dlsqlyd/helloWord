#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using DH;
using Slot.Config;
namespace Slot.Game
{
	public class GoodReviewUI : GoodReviewUIBase
	{

        public override void Refresh()
        {
            e_descTxt.text = ConfigCenter.GetGlobalString("ConfRateTips1");
            e_nextTxt.text = ConfigCenter.GetGlobalString("ConfRateTips4");
            e_goodReviewTxt.text = ConfigCenter.GetGlobalString("ConfRateTips2"); 
        }

        protected override void OnGoodReviewBtn()
        {
#if BEEWORD_DH_ONLINE
            Usdk.CallService("Utils_evaluateApp", string.Empty);
#endif
            CloseUI();
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnNextBtn()
        {
            CloseUI();
        }
    }
}

#endif  // [disabled]
