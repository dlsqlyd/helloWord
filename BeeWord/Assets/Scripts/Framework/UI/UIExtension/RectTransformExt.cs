using UnityEngine;

/// <summary>
/// RectTransform拓展类
/// </summary>
namespace SP.Framework
{
    internal static class RectTransformExt
    {
        /// <summary>
        /// 相对父节点原点返回左边的位置
        /// </summary>
        public static float GetLocalPositionLeft( this RectTransform self, Transform transform)
        {
            return transform.localPosition.x - self.sizeDelta.x * self.pivot.x * self.localScale.x;
        }

        /// <summary>
        /// 相对父节点原点返回右边的位置
        /// </summary>
        public static float GetLocalPositionRight( this RectTransform self, Transform transform)
        {
            return transform.localPosition.x + self.sizeDelta.x * ( 1 - self.pivot.x ) * self.localScale.x;
        }

        /// <summary>
        /// 相对父节点原点返回下边的位置
        /// </summary>
        public static float GetLocalPositionBottom( this RectTransform self, Transform transform)
        {
            return transform.localPosition.y - self.sizeDelta.y * self.pivot.y * self.localScale.y;
        }

        /// <summary>
        /// 相对父节点原点返回上边的位置
        /// </summary>
        public static float GetLocalPositionTop( this RectTransform self, Transform transform)
        {
            return transform.localPosition.y + self.sizeDelta.y * ( 1 - self.pivot.y ) * self.localScale.y;
        }

        /// <summary>
        /// 相对父节点原点返回边缘矩形
        /// </summary>
        public static Rect GetLocalEdge( this RectTransform self, Transform transform)
        {
            var rect = new Rect
            {
                xMin = self.GetLocalPositionLeft(transform),
                xMax = self.GetLocalPositionRight(transform),
                yMin = self.GetLocalPositionBottom(transform),
                yMax = self.GetLocalPositionTop(transform),
            };

            return rect;
        }


        /// <summary>
        /// 相对锚点返回左边的位置
        /// </summary>
        public static float GetAnchoredPositionLeft( this RectTransform self)
        {
            return self.anchoredPosition.x - self.sizeDelta.x * self.pivot.x * self.localScale.x;
        }

        /// <summary>
        /// 相对锚点返回右边的位置
        /// </summary>
        public static float GetAnchoredPositionRight( this RectTransform self)
        {
            return self.anchoredPosition.x + self.sizeDelta.x * ( 1 - self.pivot.x ) * self.localScale.x;
        }

        /// <summary>
        ///相对锚点返回下边的位置
        /// </summary>
        public static float GetAnchoredPositionBottom( this RectTransform self)
        {
            return self.anchoredPosition.y - self.sizeDelta.y * self.pivot.y * self.localScale.y;
        }

        /// <summary>
        /// 相对锚点返回上边的位置
        /// </summary>
        public static float GetAnchoredPositionTop( this RectTransform self)
        {
            return self.anchoredPosition.y + self.sizeDelta.y * ( 1 - self.pivot.y ) * self.localScale.y;
        }

        /// <summary>
        /// 相对锚点返回边缘矩形
        /// </summary>
        public static Rect GetAnchoredEdge( this RectTransform self)
        {
            var rect = new Rect
            {
                xMin = self.GetAnchoredPositionLeft(),
                xMax = self.GetAnchoredPositionRight(),
                yMin = self.GetAnchoredPositionBottom(),
                yMax = self.GetAnchoredPositionTop(),
            };

            return rect;
        }
    }
}
