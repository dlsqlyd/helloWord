using System;
using System.Collections;
using System.Collections.Generic;
using DHFramework;
using UnityEngine;

namespace SP.Framework
{ 
    public class UnityObjectPool : UnityEngine.Object
    { 
         private Dictionary<string,List<UnityEngine.GameObject>> pool = new Dictionary<string,List<UnityEngine.GameObject>>(); 
        /// <summary>
        /// 获取池数据
        /// </summary> 
        public GameObject Get(string name)
        {
            if(pool.TryGetValue(name,out var objs) && objs.Count > 0)
            {
                int lastIndex = objs.Count - 1;
                var obj = objs[lastIndex];
                objs.RemoveAt(lastIndex);
                return obj;
            }
            return null;
        } 

        /// <summary>
        /// 入池
        /// </summary> 
        public void Put(string name, UnityEngine.GameObject obj)
        {
            if(obj == null)
                throw new ArgumentNullException($"Put Error Try Pool Null Item");
            if(!pool.TryGetValue(name,out var objs))
            {
                objs = new List<UnityEngine.GameObject>();
                pool.Add(name,objs);
            } 
            objs.Add(obj);
        } 

        /// <summary>
        /// 清空池的数据
        /// </summary>
        public void Clear()
        {
            foreach(var key in pool.Keys)
            {
                List<UnityEngine.GameObject> objects = pool[key];
                for(int i= objects.Count - 1;i>=0;i--)
                {
                    UnityEngine.GameObject iObject = objects[i];
                    if(iObject != null)
                    {
                        if(iObject != null)
                        {
#if BEEWORD_DH_ONLINE
                            DH.Asset.AssetsManager.ReleaseInstance(iObject);
#else
                            UnityEngine.Object.Destroy(iObject);
#endif
                            GameObject.Destroy(iObject); 
                        } 
                    }
                } 
            }
            pool.Clear();
        }
    }
}
