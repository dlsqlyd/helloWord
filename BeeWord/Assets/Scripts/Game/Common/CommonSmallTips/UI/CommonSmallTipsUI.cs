#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class CommonSmallTipsUI : CommonSmallTipsUIBase
	{
        public override void Refresh()
        {
            base.Refresh();
            string title = (string)this.uiParams[0];
            string desc = (string)this.uiParams[1];
            e_titleTxt.text = title;
            e_descTxt.text = desc;
        }
        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}

#endif  // [disabled]
