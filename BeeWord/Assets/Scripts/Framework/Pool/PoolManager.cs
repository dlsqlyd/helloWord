using SP.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Cysharp.Threading.Tasks;

namespace SP.Framework
{
    public class PoolManager : IManager, IDestroyable
    {
        private readonly Dictionary<Type, ICleanable> classPoolDict = new Dictionary<Type, ICleanable>(); 
        private readonly Dictionary<Type, UnityObjectPool> unityObjPoolDict = new Dictionary<Type, UnityObjectPool>(); 

        /// <summary>
        /// 获取对象池
        /// </summary>
        /// <typeparam name="T"></typeparam>
        public UIObjectPool<T> GetUIObjectPool<T>() where T : UIObject
        {
            var classType = typeof(T);
            if (!classPoolDict.TryGetValue(classType, out ICleanable pool))
            {
                var poolInstance = UIObjectPool<T>.Instance;
                classPoolDict.Add(classType, poolInstance); 
                return poolInstance;
            }
            else
            {
                return pool as UIObjectPool<T>;
            }
        }

        public UnityObjectPool GetUnityObjectPool()
        {
            var classType = typeof(GameObject);
            if (!unityObjPoolDict.TryGetValue(classType, out UnityObjectPool pool))
            {
                UnityObjectPool poolInstance = new UnityObjectPool();
                unityObjPoolDict.Add(classType, poolInstance); 
                return poolInstance;
            }
            else
            {
                return pool;
            }
        }

        /// <summary>
        /// 获取一个普通的C#类池
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public ClassPool<T> GetObjectPool<T>() where T : class, ICleanable
        {
            var classType = typeof(T);
            if (!classPoolDict.TryGetValue(classType, out ICleanable pool))
            {
                var poolInstance = ClassPool<T>.Instance;
                classPoolDict.Add(classType, poolInstance); 
                return poolInstance;
            }
            else
            {
                return pool as ClassPool<T>;
            }
        }

        /// <summary>
        /// 清理指定对象池中的缓存
        /// </summary> 
        public void ClearPool<T>() where T : class, ICleanable
        {
            var classType = typeof(T);
            if (classPoolDict.TryGetValue(classType, out ICleanable pool))
            {
                pool.Clear();
            }
        } 

        /// <summary>
        /// 清除所有对象池
        /// </summary>
        public async UniTask Destroy()
        {
            foreach (var pool in classPoolDict.Values)
            {
                pool.Clear();
            }
            classPoolDict.Clear();
            //销毁数据
            foreach (var pool in unityObjPoolDict.Values)
            {
                pool.Clear();
            }
            unityObjPoolDict.Clear();
        }
    }
}