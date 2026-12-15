using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SP.Framework
{
    public class UISortObjHelper : MonoBehaviour
    {
        public List<UIEffect> uiEffectList;
        public List<UISortHelper> uiSortList;

        public void SortObjList(int uiOrder)
        {
            if (!ReferenceEquals(null, uiSortList))
            {
                for (int i = 0; i < uiSortList.Count; i++)
                {
                    uiSortList[i].SetUISortingOrder(uiOrder);
                }
            }

            if (!ReferenceEquals(null, uiEffectList))
            {
                int length = uiEffectList.Count;
                for (int i = 0; i < length; i++)
                {
                    uiEffectList[i].SetSortingOrder(uiOrder);
                }
            }
        }
    }
}
