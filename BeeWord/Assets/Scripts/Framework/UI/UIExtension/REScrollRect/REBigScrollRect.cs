using UnityEngine;
using UnityEngine.UI;

namespace SP.Framework
{
    // 针对于上万条数据滑动不流畅的情况使用
    public sealed class REBigScrollRect : ScrollRect
    {
        protected override void SetNormalizedPosition(float value, int axis)
        {
            float current = axis == 0 ? horizontalNormalizedPosition : verticalNormalizedPosition;
            Vector2 oldVelocity = velocity;
            base.SetNormalizedPosition(value, axis);
            if (value == current) velocity = oldVelocity;
        }
    }
}
