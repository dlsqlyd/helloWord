using System;

namespace DH.UIFramework
{
    /// <summary>
    /// 用于列表渲染的View
    /// </summary>
    public class BaseItemView : BaseView
    {
        protected void Start()
        {
            Create();
        }

        protected void OnDestroy()
        {
            Release();
        }
    }
}