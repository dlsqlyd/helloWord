using SP.Base;
using UnityEngine;
using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UObject = UnityEngine.Object;

namespace SP.Framework
{
    public class BaseScene : MonoBehaviour, ISceneObjectLoader, IInitedable
    {
        [NonSerialized]
        public string scenePath;

        public bool Released { get; private set; }

        private List<BaseSceneObject> loadedSceneObjList = new List<BaseSceneObject>();
        private List<UObject> loadedAssetList = new List<UObject>();

        protected long LoadSceneObjAsync<T>(string path, Transform parent, Action<T> callback = null) where T : BaseSceneObject
        {
            return ManagerCenter.ResMgr.InstantiateAsync(path, parent, false, (gameObject) =>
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
            var gameObject = await ManagerCenter.ResMgr.UniTaskInstantiateAsync(path, parent, false);
            var sceneObj = gameObject.GetComponentStrict<T>();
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

        protected void LoadAssetAsync<T>(string path, Action<T> callback = null) where T : UObject
        {
            ManagerCenter.ResMgr.LoadAssetAsync<T>(path, (asset) =>
            {
                if (Released)
                {
                    ManagerCenter.ResMgr.Release(asset);
                    return;
                }

                loadedAssetList.Add(asset);
                callback?.Invoke(asset);
            });
        }

        protected T LoadAssetSync<T>(string path) where T : UObject
        {
            if (Released)
            {
                return null;
            }

            var asset = ManagerCenter.ResMgr.LoadAssetSync<T>(path);
            loadedAssetList.Add(asset);
            
            return asset;
        }

        protected void ReleaseAsset(UObject asset)
        {
            loadedAssetList.Remove(asset);
            ManagerCenter.ResMgr.Release(asset);
        }

        internal void ReleaseRes()
        {
            if (Released)
                return;
            Clear();

            for (int i = 0; i < loadedSceneObjList.Count; i++)
            {
                var sceneObj = loadedSceneObjList[i];
                sceneObj.RelaseRes();
                ManagerCenter.ResMgr.Release(loadedSceneObjList[i].gameObject);
            }

            for (int i = 0; i < loadedAssetList.Count; i++)
            {
                var asset = loadedAssetList[i];
                ManagerCenter.ResMgr.Release(asset);
            }

            loadedSceneObjList.Clear();
            loadedAssetList.Clear();

            Released = true;
        }

        public virtual void Init() { }

        public virtual void Clear() { }

        public virtual void ClearData() { }

        protected void OnDestroy()
        {
            if (!Released)
                ReleaseRes();
            ClearData();
        }

#if UNITY_EDITOR
        private void Update()
        {
            UpdateControl();
        }

        public void UpdateControl()
        {
            if (Input.anyKeyDown)
            {
                int flag = 0;
                foreach (KeyCode keyCode in Enum.GetValues(typeof(KeyCode)))
                {
                    if (Input.GetKeyDown(KeyCode.J))
                    {
                       flag = flag + 1;
                    }
                    else if (Input.GetKeyDown(KeyCode.RightControl) || Input.GetKeyDown(KeyCode.LeftControl))
                    {
                       flag = flag + 1;
                    }
                }
                if (flag >= 2)
                {
                    RELog.Log("===Screen shot 截图==");
                    string desktopDir = System.Environment.GetFolderPath(System.Environment.SpecialFolder.DesktopDirectory);
                    string path = System.IO.Path.Combine(desktopDir, "re_screenshot.png");

#if !UNITY_WEBGL
                    UnityEngine.ScreenCapture.CaptureScreenshot(path, 1);
#endif
                    
                    RELog.Log("截图保存地址: " + path);
                }
            }

            if (Input.anyKeyDown)
            {
                bool isControl = false;
                if (Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl))
                {
                    isControl = true;
                }
                if (!isControl)
                    return;
                else if (Input.GetKeyDown(KeyCode.J))
                {
                    RELog.Log("===Screen shot 截图==");
                    string desktopDir = System.Environment.GetFolderPath(System.Environment.SpecialFolder.DesktopDirectory);
                    string path = System.IO.Path.Combine(desktopDir, "re_screenshot.png");
                    UnityEngine.ScreenCapture.CaptureScreenshot(path, 1);
                    RELog.Log("截图保存地址: " + path);
                    return;
                }
                else if (Input.GetKeyDown(KeyCode.KeypadPlus) || Input.GetKeyDown(KeyCode.Plus) || Input.GetKeyDown(KeyCode.Equals))
                {
                    string[] lanKeys = {"en", "cn"};
                    string curLan = ManagerCenter.I18NMgr.CurLanguageName;
                    string nextLan = string.Empty;
                    for (int i = 0; i < lanKeys.Length; i++)
                    {
                        if (curLan == lanKeys[i] && i + 1 < lanKeys.Length)
                        {
                            nextLan = lanKeys[i + 1];
                            break;
                        }
                    }
                    if (nextLan == string.Empty)
                        nextLan = lanKeys[0];
                    ManagerCenter.I18NMgr.SwitchLanguage(nextLan);
                    return;
                }
                else if (Input.GetKeyDown(KeyCode.KeypadMinus) || Input.GetKeyDown(KeyCode.Minus))
                {
                    string[] lanKeys = {"en", "cn", "zh", "ja", "ko"};
                    string curLan = ManagerCenter.I18NMgr.CurLanguageName;
                    string lastLan = string.Empty;
                    for (int i = 0; i < lanKeys.Length; i++)
                    {
                        if (curLan == lanKeys[i] && i - 1 > 0)
                        {
                            lastLan = lanKeys[i - 1];
                            break;
                        }
                    }
                    if (lastLan == string.Empty)
                        lastLan = lanKeys[lanKeys.Length - 1];
                    ManagerCenter.I18NMgr.SwitchLanguage(lastLan);
                    return; 
                }
            }
        }
#endif
    }
}