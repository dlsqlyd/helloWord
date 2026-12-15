#if !DISABLE_BESTHTTP
using DHBestHttp.WebSocket;
#endif

using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using DHFramework;
using UnityEngine;


namespace DH.QQGames.Manager.Channel
{
#if !UNITY_WEBGL
    /// <summary>
    /// 和大厅交互进程通信
    /// </summary>
    public class QQGamesChannel
    {
        public enum WorkState
        {
            None,
            Connecting,
            Connected,
            Disconnect,
        }
#if !DISABLE_BESTHTTP
        private WebSocket webSocket;
#endif
        private string url;
        private volatile WorkState workState;
        private int port;
        private string openid;
        private int maxReCount;

        private Dictionary<string, Action<string>> cmdCallback =
            new Dictionary<string, Action<string>>();

        private UnityThreadModule threadModule = new UnityThreadModule();

        public void Initialization(int port, string openid)
        {
            this.port = port;
            this.openid = openid;
            url = $"ws://localhost:{port}/websocket/{openid}";
            DHLog.Debug($"[{nameof(QQGamesChannel)}] {nameof(Initialization)} Initialization... url->{url}");
#if !DISABLE_BESTHTTP
            if (webSocket != null)
            {
                DHLog.Debug($"[{nameof(QQGamesChannel)}] {nameof(Initialization)} Initialization is not null");
                Release();
            }
            
            webSocket = new WebSocket(new Uri(url));
            webSocket.OnOpen += OnOpen;
            webSocket.OnMessage += OnMessage;
            webSocket.OnError += OnError;
            webSocket.OnClosed += OnClosed;
#else
            throw new NotSupportedException("Need define DISABLE_BESTHTTP");
#endif

            Connect();
        }

        /// <summary>
        /// 保持到Unity主线程
        /// </summary>
        public void Update()
        {
            //主线程同步
            threadModule.Update(0, 0);
        }

        public void Connect()
        {
#if !DISABLE_BESTHTTP
            DHLog.Debug($"[{nameof(QQGamesChannel)}] {nameof(Connect)} Connecting... webSocket->{workState}");
            webSocket?.Open();
#endif
            workState = WorkState.Connecting;
        }

        public void ReConnect()
        {
#if !DISABLE_BESTHTTP
            DHLog.Debug(
                $"[{nameof(QQGamesChannel)}] {nameof(ReConnect)} ReConnecting... IsOpen->{webSocket.IsOpen},maxReCount->{maxReCount}");
            if (maxReCount > 2)
            {
                DHLog.Debug($"[{nameof(QQGamesChannel)}] {nameof(ReConnect)} ReConnecting count is max->{maxReCount}");
                return;
            }
            if (!webSocket.IsOpen)
            {
                maxReCount++;
                Initialization(port, openid);
            }
#endif
        }

        public void Close()
        {
#if !DISABLE_BESTHTTP
            DHLog.Debug(
                $"[{nameof(QQGamesChannel)}] [{nameof(Close)}] ,isOpen->{webSocket.IsOpen}");
            webSocket?.Close();
#endif
        }

        public void SendMessage(string cmd, string callbackCmd, Action<string> callback)
        {
            DHLog.Debug(
                $"[{nameof(QQGamesChannel)}] [{nameof(SendMessage)}] cmd->{cmd},callbackCmd->{callbackCmd},workState->{workState}");
            if (workState == WorkState.Disconnect)
            {
                ReConnect();
                callback?.Invoke(string.Empty);
                return;
            }

            if (workState == WorkState.Connecting)
            {
                callback?.Invoke(string.Empty);
                return;
            }
#if !DISABLE_BESTHTTP
            webSocket?.Send(cmd);
#endif
            if (!string.IsNullOrEmpty(callbackCmd))
            {
                cmdCallback.Add(callbackCmd, callback);
            }
        }

        public void Release()
        {
            Close();
#if !DISABLE_BESTHTTP
            webSocket.OnOpen = null;
            webSocket.OnMessage = null;
            webSocket.OnError = null;
            webSocket.OnClosed = null;
            webSocket = null;
#endif
        }
#if !DISABLE_BESTHTTP
        private void OnClosed(WebSocket websocket, ushort code, string message)
        {
            DHLog.Debug($"[{nameof(QQGamesChannel)}] [{nameof(OnClosed)}] workState->{workState},message->{message},code->{code}");
            workState = WorkState.Disconnect;
        }

        private void OnError(WebSocket websocket, string reason)
        {
            string errorMsg = string.Empty;
            if (websocket.InternalRequest.Response != null)
                errorMsg =
                    $"Status Code from Server: {websocket.InternalRequest.Response.StatusCode} and Message: {websocket.InternalRequest.Response.Message}";
            //此处开始重新连接
            ReConnect();
            DHLog.Debug($"[{nameof(QQGamesChannel)}] [{nameof(OnError)}] workState->{workState}");
            Debug.LogError(reason);
        }

        private void OnMessage(WebSocket websocket, string message)
        {
            DHLog.Debug($"[{nameof(QQGamesChannel)}] [{nameof(OnMessage)}] message->{message}");
            threadModule.RunOnMainThread(() =>
            {
                var data = DHUtility.Json.ToObject<Dictionary<string, object>>(message);
                string cmd = data["cmd"].ToString();
                if (cmdCallback.TryGetValue(cmd, out var callback))
                {
                    callback.Invoke(message);
                    cmdCallback.Remove(cmd);
                }
            });
        }

        private void OnOpen(WebSocket websocket)
        {
            DHLog.Debug($"[{nameof(QQGamesChannel)}] [{nameof(OnOpen)}] succeed connected  workState->{workState}");
            workState = WorkState.Connected;
            //建立连接后重连次数置位
            maxReCount = 0;
        }
#endif
    }
#endif
}