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
    public class CommonDesTipsUI : BaseTipsUI
    {
        public override bool FullScreen => false;

        public UIClickEvent closeBtn;
        public RectTransform obj;
        public GameObject titleObj;
        public TextMeshProUGUI titleText;
        public TextMeshProUGUI tipsText;
        public TextMeshProUGUI ownText;
        public RectTransform arrowRtf;
        public override void Init()
        {
            closeBtn.AddClickListener(CloseUI);
        }

        public override void Refresh()
        {
            if (!GameUtils.IsNull(this.uiParams))
            {
                var title = (string)this.uiParams[2];
                titleObj.gameObject.SetActive(!string.IsNullOrEmpty(title));
                titleText.text = title;
                tipsText.text = (string)this.uiParams[3];
                ownText.text = null;
                obj.anchoredPosition = Vector2.zero;

                LayoutRebuilder.ForceRebuildLayoutImmediate(obj);
                var sizeDelta = obj.sizeDelta;
                Locate((RectTransform)uiParams[0], (TipsAlignType)uiParams[1], sizeDelta, obj);
            }
        }
    }
}

#endif  // [disabled]
