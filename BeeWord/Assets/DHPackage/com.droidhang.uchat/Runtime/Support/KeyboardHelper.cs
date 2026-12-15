using TMPro;
#if UNITY_ANDROID
using UnityEngine;
using System;
#endif

namespace DH.UChat.Support
{
    public static class KeyboardHelper
    {
        public static bool HandleInputEmoji(TMP_InputField inputField, string emoji,int position = -1)
        {
            if (inputField.text.Length + emoji.Length > inputField.characterLimit)
            {
                return false;
            }

            if (position < 0)
            {
                inputField.text = $"{inputField.text}{emoji}";
            }
            else
            {
                inputField.text = inputField.text.Insert(position, emoji);
            }
            return true;
        }
        
// #if !WECHAT_MINI
//         public static bool HandleDHInputEmoji(DHInputField inputField, string emoji,int position)
//         {
//             if (inputField.text.Length + emoji.Length > inputField.characterLimit)
//             {
//                 return false;
//             }
//             
//             inputField.text = inputField.text.Insert(position, emoji);
//             return true;
//         }
// #endif
        
        public static float GetKeyboardHeight(bool includeInput)
        {
#if UNITY_EDITOR
            return 0;
#elif UNITY_IOS
        return TouchScreenKeyboard.area.height;
#elif UNITY_ANDROID
        try
        {
            using (AndroidJavaClass UnityClass = new AndroidJavaClass("com.unity3d.player.UnityPlayer"))
            {
                AndroidJavaObject unityPlayer = UnityClass.GetStatic<AndroidJavaObject>("currentActivity")
                    .Get<AndroidJavaObject>("mUnityPlayer");
                    var view = unityPlayer.Call<AndroidJavaObject>("getView");
                    #if UNITY_2019_3_OR_NEWER
                    var dialog = unityPlayer.Get<AndroidJavaObject>("mSoftInputDialog");
                    #else
                    var dialog = unityPlayer.Get<AndroidJavaObject>("b");
                    #endif
                    if (view == null || dialog == null)
                    {
                        return 0;
                    }

                    var decorHeight = 0;
                    if (includeInput)
                    {
                        var decorView = dialog.Call<AndroidJavaObject>("getWindow")
                            .Call<AndroidJavaObject>("getDecorView");
                        if (decorView != null)
                        {
                            decorHeight = decorView.Call<int>("getHeight");
                        }
                    }

                using (AndroidJavaObject rect = new AndroidJavaObject("android.graphics.Rect"))
                {
                    view.Call("getWindowVisibleDisplayFrame", rect);

                    return Display.main.systemHeight - rect.Call<int>("height") + decorHeight;
                }
            }
        }
        catch(Exception e)
        {
            Debug.LogError(e);
            return 0;
        }
#else
        return 0;
#endif
        }
    }
}