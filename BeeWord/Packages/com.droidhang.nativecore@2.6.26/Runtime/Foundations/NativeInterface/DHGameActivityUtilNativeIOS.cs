

using System.Runtime.InteropServices;
using UnityEngine.Accessibility;

namespace DH.NativeCore.NativeInterface
{
    internal static class DHGameActivityUtilNativeIOS
    {
#if UNITY_IOS && !UNITY_EDITOR

        //ios 请求att
        [DllImport("__Internal")]
        public static extern void nativeRequestTrackingAuthorizationWithResult();
        
        //ios 打开设置界面弹窗
        [DllImport("__Internal")]
        public static extern void nativeShowAlertSetting(string title,string content,string okText,string cancelText);
            
         //ios 主动触发崩溃
        [DllImport("__Internal")]
        public static extern void nativeMainThrowable();    
#endif
        internal static void RequestTrackingAuthorizationWithResult()
        {
#if UNITY_IOS && !UNITY_EDITOR
                nativeRequestTrackingAuthorizationWithResult();
#endif
        }

        internal static void ShowAlertView(string title, string content, string okText, string cancelText)
        {
#if UNITY_IOS && !UNITY_EDITOR
                nativeShowAlertSetting(title,content,okText,cancelText);
#endif  
        }
        
        internal static void MainThrowable()
        {
#if UNITY_IOS && !UNITY_EDITOR
                nativeMainThrowable();
#endif  
        }
    }
    
}