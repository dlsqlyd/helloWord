using System;
using System.Collections;
using System.Collections.Generic;
using SP.Base;
using SP.Framework;
using UnityEngine;
using UnityEngine.Scripting;

namespace SP.Framework
{ 
    public class UIObjectPool<T> : Singleton<UIObjectPool<T>>, ICleanable where T : UIObject
    { 
        private Queue<T> pool = new Queue<T>();

        [Preserve]
        public UIObjectPool()
        {
            
        }
        
        
        /// <summary>
        /// 获取池数据
        /// </summary> 
        public T Get()
        {
            if (pool.Count > 0)
            {
                var t = pool.Dequeue();
                return t;
            } 
            return null;
        } 

        /// <summary>
        /// 入池
        /// </summary> 
        public void Put(T t)
        {
            if(t == null)
                throw new ArgumentNullException($"{typeof(T).ToString()} Error Try Pool Null Item");
            t.Clear();
            pool.Enqueue(t); 
        } 

        /// <summary>
        /// 清空池的数据
        /// </summary>
        public void Clear()
        {
            foreach(var obj in pool)
            {
                UIObject iObject = obj as UIObject;
                if(iObject != null)
                {
                    GameObject.Destroy(iObject.gameObject); 
#if BEEWORD_DH_ONLINE
                    DH.Asset.AssetsManager.ReleaseInstance(iObject.gameObject);
#else
                    UnityEngine.Object.Destroy(iObject.gameObject);
#endif
                }
            }
            pool.Clear();
        }
    }
}