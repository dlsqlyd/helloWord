using System;
using System.Collections.Generic;
using DH.NativeCore.Platform;
using DH.NativeCore.Windows;
using DH.QQGames.Manager;
using DHFramework;
using UnityEngine;

namespace DH.NativeCore
{
    public partial class ULogin : MonoBehaviour
    {

        internal bool TryWindowsLogin()
        {
            var channel = WindowsChannelManager.Instance.channel;
            switch (channel)
            {
                case WindowsChannelManager.Channel.qqGames:
                    RequestQQGamesLogin();
                    return true;
            }

            return false;
        }
        
        /// <summary>
        /// QQ游戏大厅登录
        /// </summary>
        private void RequestQQGamesLogin()
        {
#if !UNITY_WEBGL
            var clientInfo = CreateClientInfo();
            var gameInfo = CreateGameInfo();
            Dictionary<string, object> loginReqArgs = new Dictionary<string, object>();
            loginReqArgs["third_plat"] = "qqlobby";
            loginReqArgs["third_uid"] = QQGamesManager.Instance.Id;
            loginReqArgs["third_token"] = QQGamesManager.Instance.Key;
            // 1 沙箱环境 0 非沙箱环境
            loginReqArgs["access_token"] = Usdk.UsdkInfo.environment == UsdkEnvironment.Sandbox ? "1" : "0";
            loginReqArgs["client"] = clientInfo;
            loginReqArgs["game"] = gameInfo;
            loginReqArgs["sub_plat"] = "qqgame";
            StartHttpRequestTimeoutTask(() => { OnHttpRequestTimeout("Request visitor login timeout."); });
            var loginReqArgsJson = DHUtility.Json.ToJson(loginReqArgs);
            DHLog.Debug("QQGamesLogin->" + loginReqArgsJson);
            Log.ULogClient.ReportInfo( Log.ULogClient.TagLogin, "QQGamesLogin",loginReqArgsJson);
            StartCoroutine(HttpPost(baseUrl + "/login/third", loginReqArgsJson, ReqComplete));
#endif
        }
    }
}