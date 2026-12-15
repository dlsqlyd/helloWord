using UnityEngine;

namespace DH.NativeCore
{
    internal static partial class ThirdEventLogUtil
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        private const string JavaClassName = "com.unity3d.player.UnityPlayer";
        private static AndroidJavaObject nativeJavaObject;
#endif

        static ThirdEventLogUtil()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (nativeJavaObject == null)
            {
                AndroidJavaClass loginJavaClass = new AndroidJavaClass(JavaClassName);
                nativeJavaObject = loginJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
            }
#endif
        }

        internal static void CallNativeMethod(string methodName)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            nativeJavaObject.Call(methodName);
#else
            
#endif
        }
        
    }
}