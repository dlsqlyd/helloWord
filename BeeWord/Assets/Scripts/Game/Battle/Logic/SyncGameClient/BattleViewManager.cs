using System.Collections;
using System.Collections.Generic;
using SP.Framework;
using UnityEngine;

namespace BGame.Battle
{
    public class BattleViewManager
    {
        static BattleViewManager ins;  
        public static BattleViewManager Instance
        {
            get
            {
                if (ins == null) 
                {   
                    ins = new BattleViewManager();
                    ins.Init();
                }
                return ins;
            }
        }
        //特效缓存池
        public UnityObjectPool EffectObjects {get;private set;}
        public Transform BattlePoolTr{get;private set;}
        public void Init()
        {
            EffectObjects = ManagerCenter.PoolMgr.GetUnityObjectPool();
            BattlePoolTr = new GameObject().transform;
            BattlePoolTr.name = "[Battle Pool]"; 
            BattlePoolTr.localPosition = new Vector3(99999,999999,99999);
            GameObject.DontDestroyOnLoad(BattlePoolTr);
        }
        public void Clear()
        {
            EffectObjects.Clear();
        }

        public void PutPool(string path,GameObject gameObj)
        {
            if(gameObj!= null)
            {
                gameObj.transform.SetParent(BattlePoolTr);
                gameObj.transform.localPosition = Vector3.zero * 10000000;
                EffectObjects.Put(path,gameObj);
                gameObj.SetActive(false);
            } 
        }

        public GameObject GetPool(string path,Transform parent)
        {
            GameObject obj = EffectObjects.Get(path);
            if(obj != null)
            {
                if(parent != null)
                    obj.transform.SetParent(parent);
                obj.SetActive(true);
            }
            return obj;
        }
    }
}

