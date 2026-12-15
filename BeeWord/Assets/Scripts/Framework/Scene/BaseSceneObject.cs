using System.Collections.Generic;
using UnityEngine;
using System;
using Cysharp.Threading.Tasks;

namespace SP.Framework
{
    public class BaseSceneObject : MonoBehaviour, ISceneObjectLoader
    {
        public bool Released { get; private set; }
        private List<BaseSceneObject> loadedSceneObjList = new List<BaseSceneObject>();

        protected void LoadSceneObjAsync<T>(string path, Transform parent, Action<T> callback) where T : BaseSceneObject
        {
            ManagerCenter.ResMgr.InstantiateAsync(path, parent, false, (gameObject) =>
            {
                if (Released)
                {
                    ManagerCenter.ResMgr.ReleaseInstance(gameObject);
                    return;
                }
                var sceneObj = gameObject.GetComponentStrict<T>();
                sceneObj.Init();
                loadedSceneObjList.Add(sceneObj);
                callback?.Invoke(sceneObj);
            });
        }

        public async UniTask<T> UniTaskLoadSceneObjAsync<T>(string path, Transform parent) where T : BaseSceneObject
        {
            var gameObject = await ManagerCenter.ResMgr.UniTaskInstantiateAsync(path, parent, false); var sceneObj = gameObject.GetComponentStrict<T>();
            sceneObj.Init();
            loadedSceneObjList.Add(sceneObj);
            return sceneObj;
        }

        protected T LoadSceneObjSync<T>(string path, Transform parent) where T : BaseSceneObject
        {
            var gameObject = ManagerCenter.ResMgr.InstantiateSync(path, parent, false);
            var sceneObj = gameObject.GetComponentStrict<T>();
            sceneObj.Init();
            loadedSceneObjList.Add(sceneObj);
            return sceneObj;
        }

        protected void ReleaseSceneObj(BaseSceneObject sceneObject)
        {
            if (loadedSceneObjList.Remove(sceneObject))
            {
                sceneObject.RelaseRes();
                ManagerCenter.ResMgr.ReleaseInstance(sceneObject.gameObject);
            }
        }

        internal void RelaseRes()
        {
            Clear();

            for (int i = 0; i < loadedSceneObjList.Count; i++)
            {
                var sceneObj = loadedSceneObjList[i];
                sceneObj.RelaseRes();
                ManagerCenter.ResMgr.Release(loadedSceneObjList[i].gameObject);
            }

            loadedSceneObjList.Clear();

            Released = true;
        }

        public virtual void Init() { }

        protected virtual void Clear() { }
    }
}