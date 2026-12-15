using SP.Base;
using System;
using Cysharp.Threading.Tasks;

namespace SP.Framework
{
    public abstract class Singleton<T> : IDestroyable where T : class
    {
        protected static T instance;
        public static T Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = (T)Activator.CreateInstance(typeof(T), true);
                    (instance as Singleton<T>).OnCreate();
                }
                return instance;
            }
        }

        async UniTask IDestroyable.Destroy()
        {
            OnDestroy();
            instance = null;
        }

        protected virtual void OnCreate() { }

        protected virtual void OnDestroy() { }
    }
}