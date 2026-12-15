using DH.CommonUI;
using UnityEngine;

namespace DH.MiniGame.WeChat
{
    internal class WxNativeViewLoader : INativeViewLoader
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateWxSDK()
        {
            NativeUIManager.Instance.InitViewLoader(new WxNativeViewLoader(), new Vector2(1080, 1920));
        }
        
        public GameObject LoadView(string viewName)
        {
            return Resources.Load($"CommonUI/Menus/{viewName}") as GameObject;
        }
    }
}