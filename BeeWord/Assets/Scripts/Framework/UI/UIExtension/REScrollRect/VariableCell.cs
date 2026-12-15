using UnityEngine;
using UnityEngine.UI;
using Spine.Unity;

namespace SP.Framework
{
    /// <summary>
    /// 宽高可变  是否隐藏/出现/回收 在这个累实现 而不是在Scroll实现
    /// </summary>
    public class VariableCell : BaseCell
    {    
        public REUIDirection direction;

        protected RectTransform ContentTrans;

        protected RectTransform ViewPortTrans;
    
        public void Init(RectTransform content, RectTransform view)
        {
            ContentTrans = content;
            ViewPortTrans = view;
        }

        public bool NeedCull()
        {
            if (direction == REUIDirection.Vertical)
            {
                var d2 = AnchoredPosition.y + ContentTrans.anchoredPosition.y;
                var d3 = ViewPortTrans.sizeDelta.y;
                if (d2 > d3 + 0.01)
                {
                    return true;
                }
            
                d2 = AnchoredPosition.y + Height + ContentTrans.anchoredPosition.y;
                d3 = 0;//-ViewPortTrans.sizeDelta.y;
                if (d2 < d3 - 0.01)
                {
                    return true;
                }
            }
            else
            {
                var d2 = AnchoredPosition.x + Width + ContentTrans.anchoredPosition.x;
                var d3 = 0.0001;//-ViewPortTrans.sizeDelta.x;
                if (d2 < d3 - 0.01)
                {
                    return true;
                }
            
                d2 = AnchoredPosition.x + ContentTrans.anchoredPosition.x;
                d3 = ViewPortTrans.sizeDelta.x;
                if (d2 > d3 + 0.01)
                {
                    return true;
                }
            }
            return false;
        }    

        public void OnRemove()
        {

        }

        public void OnShow()
        {
            
        }
    }
}
