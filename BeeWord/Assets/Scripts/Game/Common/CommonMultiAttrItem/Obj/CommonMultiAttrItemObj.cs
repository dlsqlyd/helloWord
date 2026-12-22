#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class CommonMultiAttrItemObj : CommonMultiAttrItemObjBase
	{
        public CommonNormalAttrItemObj normalAttrObj1;
        public CommonNormalAttrItemObj normalAttrObj2;

        public override void Init()
        {
            base.Init();
            normalAttrObj1.Init();
            normalAttrObj2.Init();
        }

        public void Refresh(int attrId1, long attrValue1, int attrId2, long attrValue2, bool showBg, bool canClick)
        {
            e_bgGo.SetActive(showBg);
            normalAttrObj1.Refresh(attrId1, attrValue1, canClick);
            if (attrId2 == 0)
            {
                normalAttrObj2.gameObject.SetActive(false);
                return;
            }
            normalAttrObj2.gameObject.SetActive(true);
            normalAttrObj2.Refresh(attrId2, attrValue2, canClick);
        }
    }
}

#endif  // [disabled]
