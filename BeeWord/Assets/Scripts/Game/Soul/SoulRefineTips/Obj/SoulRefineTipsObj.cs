using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SoulRefineTipsObj : SoulRefineTipsObjBase
	{
        protected override void OnCloseBtn()
        {
            base.OnCloseBtn();
            gameObject.SetActive(false);
        }

        public void SetData(string msg)
        {
            e_tipsTxt.text = msg;
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_tipsTxt.rectTransform);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_contentRtf);
        }
    }
}
