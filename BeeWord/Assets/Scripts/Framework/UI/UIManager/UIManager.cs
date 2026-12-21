using System.Linq;
using System;
using System.Collections.Generic;
using DHFramework;
using UnityEngine;
using SP.Base;
using UnityEngine.EventSystems;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;
using UnityEngine.Sprites;

namespace SP.Framework
{
    public class UIManager : IManager, ICleanable
    {
        private const int uiStartOrder = 1000;
        private const int uiIntervalOrder = 400; // 相邻ui之间的层级
#if UNITY_WEBGL || WECHAT_MINI
        private const int maxCacheUiCount = 5; // ui最大缓存数量
#else
        private const int maxCacheUiCount = 10; // ui最大缓存数量
#endif
        private const int safeOrder = 50;
        private const string uiRootPath = "prefabs/ui/ui_root.prefab";

        public static EventContainer<UIMgrEvent> UiMgrEventContainer = new EventContainer<UIMgrEvent>();

        public Camera uiCamera;
        // public Camera baseCamera;
        public LoadingUI loadingUI;
        public NetWaittingUI netWaittingUI;
        public ToastUI toastUI;
        public MessageBoxUI messageBoxUI; 
        public GameObject mainCanvasRoot;
        public Volume volume;
        public Action<string> openBeforeUICall;
        public Action<string> openUICall;
        public Action closeBeforeUICall;
        public Action closeUICall;
        public Action loadingEndAction;

        private readonly List<BaseUI> showUiList = new List<BaseUI>(16);
        private readonly List<string> notLoadedUiList = new List<string>(4);
        private readonly List<string> cacheUiList = new List<string>(maxCacheUiCount);
        private readonly Dictionary<string, BaseUI> showUiDict = new Dictionary<string, BaseUI>();
        private readonly Dictionary<string, BaseUI> cacheUiDict = new Dictionary<string, BaseUI>();
        private readonly Dictionary<string, int> pathIndexDict = new Dictionary<string, int>();

        private bool isDestroyed;
        private int orderIndex = -1;
        private int uiTopOrder;
        private GameObject uiRoot;
        private GameObject cacheCanvasRoot;
        private Canvas baseUITouchProtect;
        private GameObject gmCanvasRoot;
        private int cachedUiCount;
        private bool hasFullScreenUi;
        private bool inited;

        public void Init(Action initFinishCallback)
        {
            isDestroyed = false;

            if (inited)
            {
                initFinishCallback?.Invoke();
                return;
            }

            ManagerCenter.ResMgr.InstantiateAsync(uiRootPath, (gameObject) =>
            {
                if (!gameObject)
                {
                    DHLog.Error($"UI 根节点加载失败，请检查 Addressables 地址 {uiRootPath}");
                    return;
                }
                if (isDestroyed)
                {
                    ManagerCenter.ResMgr.ReleaseInstance(gameObject);
                    return;
                }
                DHLog.Debug($"[] uimanager init");
                // GameObject launch_camera = GameObject.Find("launch_camera");
                // if (launch_camera != null)
                //     launch_camera.SetActive(false);

                UnityEngine.Object.DontDestroyOnLoad(gameObject);

                uiRoot = gameObject;
                uiCamera = gameObject.transform.Find("ui_camera").GetComponent<Camera>();
                // baseCamera = gameObject.transform.Find("base_camera").GetComponent<Camera>();
                mainCanvasRoot = gameObject.transform.Find("main_canvas").gameObject;
                cacheCanvasRoot = gameObject.transform.Find("cache_canvas").gameObject;
                gmCanvasRoot = gameObject.transform.Find("gm_canvas ").gameObject;
                baseUITouchProtect = mainCanvasRoot.transform.Find("base_ui_touch_protect").GetComponent<Canvas>();
                loadingUI = gameObject.transform.Find("loading_canvas").GetComponent<LoadingUI>();
                netWaittingUI = gameObject.transform.Find("net_waitting_canvas").GetComponent<NetWaittingUI>();
                toastUI = gameObject.transform.Find("toast_canvas").GetComponent<ToastUI>();
                messageBoxUI = gameObject.transform.Find("message_box_canvas").GetComponent<MessageBoxUI>();
                // volume = gameObject.transform.Find("Global Volume").GetComponent<Volume>();
                initFinishCallback?.Invoke();
                GameObject eventSys = gameObject.transform.Find("EventSystem").gameObject;
                #if !UNITY_EDITOR && WECHAT_MINI
                    eventSys.SetActive(false);
                #else
                    eventSys.SetActive(true);
                #endif

                ManagerCenter.InputMgr.AddMouseButtonEvent(0, () => { toastUI.ShowClickFx(Input.mousePosition); });

                inited = true;
            });
        }

        public void OpenUI<T>(string uiPath, params object[] uiParams) where T : BaseUI
        {
            OpenUI<T>(uiPath, null, uiParams);
        }

        public void OpenUI<T>(string uiPath, Action<T> callback, params object[] uiParams) where T : BaseUI
        {
            if (!uiRoot)
            {
                return;
            }  
            if (TryOpenFormExist(uiPath, out T existUI, uiParams))
            { 
                callback?.Invoke(existUI);
                return;
            }
            
            if (TryOpenFormCache(uiPath, out T cacheUI, uiParams))
            { 
                callback?.Invoke(cacheUI); 
                return;
            }

            LoadNewUI(uiPath, callback, uiParams);
        }

        private bool TryOpenFormExist<T>(string uiPath, out T baseUI, params object[] uiParams) where T : BaseUI
        {
            int count = showUiList.Count;
            if (showUiDict.TryGetValue(uiPath, out BaseUI existUI))
            { 
                baseUI = existUI as T;
                BaseUI topUI = GetTopUI();
                if (topUI != existUI)
                {
                    showUiList.Remove(baseUI);
                    showUiList.Add(baseUI);
                    //
                    baseUI.rectTransform.localPosition = Vector3.zero;
                    int order = CreateUIOrder(uiPath);
                    baseUI.RefreshSortingOrder(order);
                }
                //
                openUICall?.Invoke(uiPath);
                if (baseUI.gameObject.activeSelf == false)
                    baseUI.gameObject.SetActive(true); 
                baseUI.SetUIParams(uiParams);
                baseUI.RefreshUIObj();
                baseUI.Refresh();
                baseUI.LanguageChange();
                baseUI.PlayBindEffectAndAnimation();
                baseUI.TryPlayUiSound();
                TryHideBebindUI(baseUI); 
                return true;
            }
            else
            {
                baseUI = null;
                return false;
            }
        }

        private bool TryOpenFormCache<T>(string uiPath, out T baseUI, params object[] uiParams) where T : BaseUI
        {
            if (cacheUiDict.TryGetValue(uiPath, out BaseUI cacheUI))
            { 
                baseUI = cacheUI as T;
                baseUI.closed = false;
                cacheUiList.Remove(uiPath);
                cacheUiDict.Remove(uiPath);
                cachedUiCount--;
                showUiList.Add(baseUI);
                showUiDict.Add(uiPath, baseUI); 
                //
                baseUI.transform.SetParent(mainCanvasRoot.transform);
                baseUI.rectTransform.localPosition = Vector3.zero;
                int order = CreateUIOrder(uiPath);
                baseUI.RefreshSortingOrder(order);
                //
                openUICall?.Invoke(uiPath);
                if (baseUI.gameObject.activeSelf == false)
                    baseUI.gameObject.SetActive(true); 
                // try
                { 
                    baseUI.InitEventListener();
                    baseUI.InitEventListenerUIObj();
                    baseUI.SetUIParams(uiParams);
                    baseUI.RefreshUIObj();
                    baseUI.Refresh();
                    baseUI.LanguageChange();
                    baseUI.PlayBindEffectAndAnimation();
                    baseUI.TryPlayUiSound();
                    TryHideBebindUI(baseUI);
                }
                // catch(Exception e)
                // {
                //     throw e;
                // } 
                return true;
            }
            else
            {
                baseUI = null;
                return false;
            }
        }

        private void LoadNewUI<T>(string uiPath, Action<T> callback, params object[] uiParams) where T : BaseUI
        {
            if (notLoadedUiList.Contains(uiPath))
            {
                return;
            }

            notLoadedUiList.Add(uiPath);
            int order = CreateUIOrder(uiPath); 
            ManagerCenter.ResMgr.InstantiateAsync(uiPath, mainCanvasRoot.transform, false, (uiObject) =>
            {
                if (isDestroyed)
                {
                    ManagerCenter.ResMgr.Release(uiObject);
                    return;
                }

                if (!notLoadedUiList.Contains(uiPath))
                {
                    ManagerCenter.ResMgr.Release(uiObject);
                    return;
                }

                var baseUI = uiObject.GetComponentStrict<T>();
                baseUI.SetUIPath(uiPath);
                baseUI.SetUIParams(uiParams);
                baseUI.Init();
                baseUI.InitUIObj();
                notLoadedUiList.Remove(uiPath); 
                int count = showUiList.Count;
                if (count == 0 || showUiList[count - 1].BaseCanvas.sortingOrder < order)
                {
                    showUiList.Add(baseUI);
                }
                else
                {
                    bool tempFlag = false;
                    for (int i = count - 2; i >= 0; i--)
                    {
                        int sortingOrder = showUiList[i].BaseCanvas.sortingOrder;
                        if (sortingOrder < order)
                        {
                            showUiList.Insert(i + 1, baseUI);
                            tempFlag = true;
                            break;
                        }
                    }

                    if (!tempFlag)
                    {
                        showUiList.Insert(0, baseUI);
                    }
                }

                showUiDict.Add(uiPath, baseUI);
                openUICall?.Invoke(uiPath);
                baseUI.RefreshSortingOrder(order);
                baseUI.InitEventListener();
                baseUI.InitEventListenerUIObj();
                baseUI.SetUIParams(uiParams);
                baseUI.RefreshUIObj();
                baseUI.Refresh();
                baseUI.LanguageChange();
                baseUI.SetVisible(false); 
                baseUI.TryWaitAnimStartPlay(()=>
                {
                    baseUI.SetVisible(true);
                    baseUI.TryPlayUiSound();
                    TryHideBebindUI(baseUI);
                    baseUI.OnLoadFinish();
                    callback?.Invoke(baseUI); 
                });
            });
        }

        private int CreateUIOrder(string uiPath)
        {
            if (uiPath == "prefabs/ui/ui_transcene.prefab")
            {
                int index = uiStartOrder + 1000 * uiIntervalOrder;
                return index;
            }
            orderIndex++;
            int order = uiStartOrder + orderIndex * uiIntervalOrder;
            uiTopOrder = order;
            baseUITouchProtect.sortingOrder = order - safeOrder;
            if (pathIndexDict.ContainsKey(uiPath))
            {
                pathIndexDict.Remove(uiPath);
            }

            pathIndexDict.Add(uiPath, orderIndex);
            return order;
        }

        // 关闭窗口
        // closeType = 0 可以打开前一个窗口  1:不打开前一个窗口
        public void CloseUI(string uiPath, bool playAni = true, bool isRelease = false, int closeType = 0)
        {
            try
            {
                closeBeforeUICall?.Invoke();
                if (playAni)
                {
                    var ui = GetUI(uiPath);
                    if (!ui)
                    {
                        return;
                    }

                    ui.TryPlayCloseAni(() => CloseUI(uiPath, isRelease, closeType));
                }
                else
                {
                    CloseUI(uiPath, isRelease, closeType);
                }
            }
            catch (Exception e)
            {
                DHLog.Error(uiPath);
                DHLog.Error($"UIManager CloseUI exception: {e.Message}\n{e.StackTrace}");
            }
        }

        // 关闭窗口
        // closeType = 0 可以打开前一个窗口  1:不打开前一个窗口
        private void CloseUI(string uiPath, bool isRelease = false, int closeType = 0)
        {
            if (string.IsNullOrEmpty(uiPath))
            {
                return;
            }
            int i = -1;
            pathIndexDict.TryGetValue(uiPath, out i);

            pathIndexDict.Remove(uiPath);

            if (i == orderIndex)
            {
                int lastIndex = 0;
                if (pathIndexDict.Count > 0)
                {
                    lastIndex = GetLastIndex();
                }

                orderIndex = lastIndex;
                int order = uiStartOrder + orderIndex * uiIntervalOrder;
                uiTopOrder = order;
                baseUITouchProtect.sortingOrder = order - safeOrder;
            }

            if (notLoadedUiList.Contains(uiPath))
            {
                notLoadedUiList.Remove(uiPath);
                return;
            }

            var ui = GetUI(uiPath);
            if (!ui)
            {
                return;
            }

            bool bShowBehindUI = closeType == 0;
            TryOpenBebindUI(ui, bShowBehindUI);
            ui.RemoveEventListener();
            ui.RemoveEventListenerUIObj();
            ui.OnClose();
            ui.OnCloseUIObj();
            ui.closed = true;
            showUiDict.Remove(uiPath);
            showUiList.Remove(ui);

            if (cachedUiCount == maxCacheUiCount && cacheUiList.Count > 0)
            {
                var firstCachePath = cacheUiList[0];
                var firstCacheUi = cacheUiDict[firstCachePath];
                firstCacheUi.ReleaseRes();
                ManagerCenter.ResMgr.ReleaseInstance(firstCacheUi.gameObject);
                cacheUiList.RemoveAt(0);
                cacheUiDict.Remove(firstCachePath);
                cachedUiCount--;
            }
            if (!isRelease)
            {
                ui.transform.SetParent(cacheCanvasRoot.transform);
                ui.rectTransform.localPosition = new Vector3(0, 0, 100000000);
                cachedUiCount++;
                cacheUiList.Add(uiPath);
                cacheUiDict.Add(uiPath, ui);
            }
            else
            {
                ui.ReleaseRes();
                ManagerCenter.ResMgr.ReleaseInstance(ui.gameObject);
            }

            // 改变物体被动画改变的某些状态s
            ui.gameObject.SetActive(false);
            closeUICall?.Invoke();
        }

        /// <summary>
        /// 绕过界面关闭逻辑 直接释放缓存。 只能释放已经关闭的而且还没释放的界面
        /// </summary>
        /// <param name="uiPath"></param>
        public void ReleaseUIPreafabs(string uiPath)
        {
            var ui = GetUI(uiPath);
            if (ui)
            {
                RELog.LogError("cant remove because is showing。 uiPath = " + uiPath);
                return;
            }

            cacheUiDict.TryGetValue(uiPath, out BaseUI cacheUI);
            if (cacheUI == null)
                return;
            cachedUiCount--;
            cacheUiDict.Remove(uiPath);
            for (int i = cacheUiList.Count - 1; i >= 0; i--)
            {
                if (uiPath == cacheUiList[i])
                {
                    cacheUiList.RemoveAt(i);
                    break;
                }
            }
            cacheUI.ReleaseRes();
            ManagerCenter.ResMgr.ReleaseInstance(cacheUI.gameObject);
        }

        private int GetLastIndex()
        {
            int lastIndex = 0;
            foreach (var value in pathIndexDict.Values)
            {
                if (lastIndex < value)
                {
                    lastIndex = value;
                }
            }

            return lastIndex;
        }

        public string GetFocusUI()
        {
            if (showUiDict.Count == 0)
            {
                return string.Empty;
            }

            var maxSort = showUiDict.ElementAt(0).Value.GetComponent<Canvas>().sortingOrder;
            var focusUI = showUiDict.ElementAt(0).Key;
            foreach (var item in showUiDict)
            {
                var sortingOrder = item.Value.GetComponent<Canvas>().sortingOrder;
                if (sortingOrder > maxSort)
                {
                    maxSort = sortingOrder;
                    focusUI = item.Key;
                }
            }

            return focusUI;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isForce"></param> 无视NeedRelease 清除所有
        public void CloseAllUI(bool isForce = false)
        {
            try
            {
                var keys = pathIndexDict.Keys.ToList();
                for (int i = keys.Count - 1; i >= 0; i--)
                {
                    var uiPath = keys[i];
                    if (uiPath != "prefabs/ui/ui_transcene.prefab")
                        CloseUI(uiPath, false, 1);
                }

                for (int i = cacheUiList.Count - 1; i >= 0; i--)
                {
                    var uiPath = cacheUiList[i];
                    var ui = cacheUiDict[uiPath];
                    bool isNeed = ui.NeedRelease;
                    if (isForce)
                        isNeed = true;
                    if (isNeed)
                    {
                        ui.ReleaseRes();
                        if(ui.gameObject != null)
                            ManagerCenter.ResMgr.ReleaseInstance(ui.gameObject);
                        cacheUiList.RemoveAt(i);
                        cacheUiDict.Remove(uiPath);
                        cachedUiCount--;
                    }
                }
            }
            catch (Exception e)
            {
                DHLog.Error($"UIManager CloseAllUI exception: {e.Message}\n{e.StackTrace}");
            }
        }

        //otherPath 不关闭
        public void CloseAllUIFilterOther(string otherPath, bool isForce = false)
        {
            try
            {
                var keys = pathIndexDict.Keys.ToList();
                for (int i = keys.Count - 1; i >= 0; i--)
                {
                    var uiPath = keys[i];
                    if (uiPath != otherPath)
                        CloseUI(uiPath, false, 1);
                }

                for (int i = cacheUiList.Count - 1; i >= 0; i--)
                {
                    var uiPath = cacheUiList[i];
                    if (uiPath == otherPath)
                        continue;
                    var ui = cacheUiDict[uiPath];
                    bool isNeed = ui.NeedRelease;
                    if (isForce)
                        isNeed = true;
                    if (isNeed)
                    {
                        ui.ReleaseRes();
                        ManagerCenter.ResMgr.ReleaseInstance(ui.gameObject);
                        cacheUiList.RemoveAt(i);
                        cacheUiDict.Remove(uiPath);
                        cachedUiCount--;
                    }
                }
            }
            catch (Exception e)
            {
                DHLog.Error($"UIManager CloseAllUI exception: {e.Message}\n{e.StackTrace}");
            }
            finally
            {
                BaseUI baseUI = GetTopUI();
                if(baseUI != null)
                    baseUI.SetVisible(true);
            }
        }

        public BaseUI GetTopUI()
        {
            int count = showUiList.Count;
            if (count > 0)
            {
                return showUiList[count - 1];
            }

            return null;
        }

        public BaseUI GetUI(string uiPath)
        {
            if (showUiDict.TryGetValue(uiPath, out BaseUI ui))
            {
                return ui;
            }

            return null;
        }

        public List<BaseUI> GetShowUIList()
        {
            return showUiList;
        }

        public void UpdateLoading(int progress)
        {
            loadingUI.UpdateLoading(progress);
        }

        public void UpdateLoadingExtra(int extra)
        {
            loadingUI.UpdateLoadingExtra(extra);
        }

        public void InitLoading(string loadingStr)
        {
            loadingUI.InitLoading(loadingStr, OnLoadingEnd);
        }

        private void OnLoadingEnd()
        {
            loadingEndAction?.Invoke();
            loadingEndAction = null;
        }

        public void CloseLoading()
        {
            loadingUI.CloseLoading();
        }

        public void ShowMessageBox(MessageBoxParam boxParam)
        {
            messageBoxUI.ShowMessageBox(boxParam);
        }

        public void ShowToast(string content)
        {
            toastUI.ShowToast(content);
        }

        public void ShowPower(long power, BaseUI baseUI)
        {
            toastUI.ShowPowerAsync(power, baseUI);
        }

        public void SetPower(long power)
        {
            toastUI.SetPowerAsync(power);
        }

        public RectTransform GetMainCanvas()
        {
            return mainCanvasRoot.GetComponent<RectTransform>();
        }

        public void TryOpenBebindUI(BaseUI ui, bool showTempUI)
        {
            if (!ui.FullScreen)
            {
                return;
            }

            int index = showUiList.IndexOf(ui);
            index--;
            while (index >= 0)
            {
                var tempUI = showUiList[index];
                if(showTempUI) 
                    tempUI.SetVisible(true);
                if (tempUI.FullScreen)
                {
                    break;
                }

                index--;
            }

            UiMgrEventContainer.TriggerEvent(UIMgrEvent.FullScreenUIExit, ui);

            if (index < 0)
            {
                hasFullScreenUi = false;
                UiMgrEventContainer.TriggerEvent(UIMgrEvent.FullScreenUINotExist);
            }
        }

        public void TryHideBebindUI(BaseUI ui)
        {
            if (!ui.FullScreen)
            {
                return;
            }

            int index = showUiList.IndexOf(ui);
            index--;
            while (index >= 0)
            {
                showUiList[index].SetVisible(false);
                index--;
            }

            UiMgrEventContainer.TriggerEvent(UIMgrEvent.FullScreenUIEnter, ui);

            if (!hasFullScreenUi)
            {
                hasFullScreenUi = true;
                UiMgrEventContainer.TriggerEvent(UIMgrEvent.FullScreenUIExist, ui);
            }
        }

        public void ShowGMBtnCanvas(bool bShow)
        {
            gmCanvasRoot.SetActive(bShow);
        }

        public void SetUICameraRenderType(CameraRenderType renderType)
        {
            var uiCameraData = uiCamera?.GetUniversalAdditionalCameraData();
            if (uiCameraData != null)
                uiCameraData.renderType = renderType;
            
        }

         public void AddCameraToBase(Camera battleCamera)
        {
            // if (baseCamera == null)
            //     return;
            // var data = baseCamera.GetUniversalAdditionalCameraData();
            // if (data == null)
            //     return;
            // data.cameraStack.Clear();
            // if(battleCamera != null)
            //     data.cameraStack.Add(battleCamera);
            // if (uiCamera != null)
            //     data.cameraStack.Add(uiCamera); 
        }

        public GameObject GetUiRoot()
        {
            return uiRoot;
        }

        public void Clear()
        {
            CloseAllUI(true);

            loadingUI.Clear();
            netWaittingUI.Clear();

            if (uiRoot)
            {
                ManagerCenter.ResMgr.ReleaseInstance(uiRoot);
                uiRoot = null;
            }

            UiMgrEventContainer.RemoveAllListeners();

            isDestroyed = true;
            inited = false;
        }

        public void SetClick(bool isClick, string param)
        {
            RELog.LogWarning("EventSystem: " + isClick + " param :" + param);
            GameObject.Find("EventSystem").GetComponent<EventSystem>().enabled = isClick;
        }
    }
}