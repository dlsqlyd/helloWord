#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections;
using System.Collections.Generic;
using SP.Framework;
using UnityEngine;
using TMPro;
using Slot.Config;
using UnityEngine.UI;
using Slot.Data;

namespace Slot.Game
{
    public class CommonSkillTipsUI : BaseTipsUI
    {
        public override bool FullScreen => false;

        public UIClickEvent closeBtn;
        public RectTransform obj;
        public RectTransform bg;
        public TextMeshProUGUI titleText;
        public TextMeshProUGUI tipsText;
        public override void Init()
        {
            closeBtn.AddClickListener(CloseUI);
        }

        public override void Refresh()
        {
            if (!GameUtils.IsNull(this.uiParams))
            {
                var title = (string)this.uiParams[2];
                titleText.text = title;
                tipsText.text = (string)this.uiParams[3];
                obj.anchoredPosition = Vector2.zero;

                LayoutRebuilder.ForceRebuildLayoutImmediate(bg);
                LayoutRebuilder.ForceRebuildLayoutImmediate(obj);
                var sizeDelta = obj.sizeDelta;
                Locate((RectTransform)uiParams[0], (TipsAlignType)uiParams[1], sizeDelta, obj);
            }
        }
    }
}

#endif  // [disabled]
