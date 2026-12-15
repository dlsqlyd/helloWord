using System.Collections.Generic;
using SP.Base;

namespace SP.Framework
{
    public class ControllerManager : IManager, ICleanable, IInitedable
    {
        private readonly List<IInitedable> initedableList = new List<IInitedable>();
        private readonly List<ICleanable> cleanableList = new List<ICleanable>();
        private readonly List<IDestroyable> destroyableList = new List<IDestroyable>();

        internal void RegisterController<T>(BaseController<T> controller) where T : class
        {
            initedableList.Add(controller);
            cleanableList.Add(controller);
            destroyableList.Add(controller);
        }

        internal void UnRegisterController<T>(BaseController<T> controller) where T : class
        {
            initedableList.Remove(controller);
            cleanableList.Remove(controller);
            destroyableList.Remove(controller);
        }

        /// <summary>
        /// 断线的时候会clear注册的controller
        /// </summary>
        public void Clear()
        {
            foreach (var cleanable in cleanableList)
            {
                cleanable.Clear();
            }
        }

        /// <summary>
        /// 重连回来的时候会init注册的controller
        /// </summary>
        public void Init()
        {
            foreach (var initedable in initedableList)
            {
                initedable.Init();
            }
        }
    }
}