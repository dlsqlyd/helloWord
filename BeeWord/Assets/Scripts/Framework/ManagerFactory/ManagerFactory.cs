using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using SP.Base;

namespace SP.Framework
{
    /// <summary>
    /// 游戏管理器创建工厂
    /// </summary>
    public class ManagerFactory : REMonoSingleton<ManagerFactory>
    {
        private readonly List<IManager> mgrList = new List<IManager>();
        private readonly List<IUpdateable> updateList = new List<IUpdateable>();
        private readonly List<ILateUpdateable> lateUpdateList = new List<ILateUpdateable>();
        private readonly List<IFixedUpdateable> fixedUpdateList = new List<IFixedUpdateable>();

        private bool asyncFixedUpdateFlag = false;
        private bool asyncDestroyFlag = false;
        private bool asyncLateUpdateFlag = false;
        private bool asyncUpdateFlag = false;

        public T CreateManager<T>() where T : class, IManager, new()
        {
            var instance = new T();
            mgrList.Add(instance);
            return instance as T;
        }

        public T CreateUpdateManager<T>() where T : class, IManager, IUpdateable, new()
        {
            var instance = new T();
            mgrList.Add(instance);
            updateList.Add(instance);
            return instance as T;
        }

        public T CreateLateUpdateManager<T>() where T : class, IManager, ILateUpdateable, new()
        {
            var instance = new T();
            mgrList.Add(instance);
            lateUpdateList.Add(instance);
            return instance as T;
        }

        public T CreateFixedUpdateManager<T>() where T : class, IManager, IFixedUpdateable, new()
        {
            var instance = new T();
            mgrList.Add(instance);
            fixedUpdateList.Add(instance);
            return instance as T;
        }

        private void Update()
        {
            UpdateWrap().Forget();
        }

        private async UniTaskVoid UpdateWrap()
        {
            if (asyncUpdateFlag)
                return;

            asyncUpdateFlag = true;

            await AsyncUpdate();

            asyncUpdateFlag = false;
        }

        private async UniTask AsyncUpdate()
        {
            for (int i = 0; i < updateList.Count; i++)
            {
                await updateList[i].Update();
            }
        }
        private void LateUpdate()
        {
            LateUpdateWrap().Forget();
        }

        private async UniTaskVoid LateUpdateWrap()
        {
            if (asyncLateUpdateFlag)
            {
                return;
            }

            asyncLateUpdateFlag = true;

            await AsyncLateUpdate();

            asyncLateUpdateFlag = false;
        }

        private async UniTask AsyncLateUpdate()
        {
            for (int i = 0; i < lateUpdateList.Count; i++)
            {
                await lateUpdateList[i].LateUpdate();
            }
        }

        private void FixedUpdate()
        {
            FixedUpdateWrap().Forget();
        }

        private async UniTaskVoid FixedUpdateWrap()
        {
            if (asyncFixedUpdateFlag)
            {
                return;
            }

            asyncFixedUpdateFlag = true;

            await AsyncFixedUpdate();

            asyncFixedUpdateFlag = false;
        }

        private async UniTask AsyncFixedUpdate()
        {
            for (int i = 0; i < fixedUpdateList.Count; i++)
            {
                await fixedUpdateList[i].FixedUpdate();
            }
        }

        protected override void OnDestroy()
        {
            AsyncOnDestroyWrap().Forget();
        }

        private async UniTaskVoid AsyncOnDestroyWrap()
        {
            if (asyncDestroyFlag)
                return;

            asyncDestroyFlag = true;

            await AsyncOnDestroy();

            asyncDestroyFlag = false;
        }

        private async UniTask AsyncOnDestroy()
        {
            for (int i = 0; i < mgrList.Count; i++)
            {
                var mgr = mgrList[i];
                var iDestroy = mgr as IDestroyable;

                if (iDestroy != null)
                {
                    await iDestroy.Destroy();
                }
            }

            mgrList.Clear();
            updateList.Clear();
            lateUpdateList.Clear();
            fixedUpdateList.Clear();

            base.OnDestroy();
        }

        public void ClearMgr()
        {
            for (int i = 0; i < mgrList.Count; i++)
            {
                var mgr = mgrList[i];
                var iClean = mgr as ICleanable;
                if (iClean != null)
                {
                    iClean.Clear();
                }
            }
        }

#if UNITY_EDITOR
        private void OnApplicationQuit()
        {
            UnityEngine.Object.Destroy(gameObject);
        }
#endif
    }
}