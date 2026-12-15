#if BEEWORD_DH_ONLINE
using System;
using System.Collections.Generic;
using DH.NativeCore;
using DHFramework;
using DHFramework.Json;
using SP.Base;

namespace Slot.Game
{
    public class LoginListener : IULoginListener
    {
        private Action<ULoginResult, string> loginCompleteCallback;
        private Action<ULoginResult> logoutCompleteCallback;

        public void LoginComplete(LoginType loginType, ULoginResult result, string info)
        {
            RELog.Log($"[Login]LoginComplete result:{result}\n info:{info}");

            if (result == ULoginResult.Success)
            {
                //取出DH_Token用作登录
                // try to deserialize login info json data
                Dictionary<string, object> dic;
                try
                {
                    dic = DHUtility.Json.ToObject<Dictionary<string, object>>(info);
                    if (dic == null)
                    {
                        return;
                    }

                    // check dh token
                    if (!dic.ContainsKey("dh_token"))
                    {
                        RELog.LogError($"[Login]Not have dh_token");
                        return;
                    }

                    string dhToken = dic.ReadValue<string>("dh_token");
                    loginCompleteCallback?.Invoke(result, dhToken);
                }
                catch (Exception e)
                {
                    RELog.LogError($"[Login]{e}");
                    loginCompleteCallback?.Invoke(result, "");
                }
            }
            else
            {
                loginCompleteCallback?.Invoke(result, "");
            }
        }

        public void LogoutComplete(LoginType loginType, ULoginResult result, string msg)
        {
            logoutCompleteCallback?.Invoke(result);
        }

        public void BindComplete(ULoginResult result, string msg)
        {
        }

        public void SetLoginCallback(Action<ULoginResult, string> loginCallback)
        {
            loginCompleteCallback = loginCallback;
        }

        public void SetLogoutCallback(Action<ULoginResult> loginCallback)
        {
            logoutCompleteCallback = loginCallback;
        }
    }
}
#endif
