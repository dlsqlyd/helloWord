using System;
using System.Collections.Generic;
using DH.Foundations.Event;
using DHFramework;
using Facebook.MiniJSON;
using UnityEngine;

namespace DH.NativeCore
{
    [ClassRegist]
    public class DHGameActivityService : MonoBehaviour
    {
        private class MessageHandler
        {
            private readonly Dictionary<string, Action<string>> messageHandlers;

            internal int Count => messageHandlers.Count;

            internal MessageHandler()
            {
                messageHandlers = new Dictionary<string, Action<string>>();
            }
            
            internal void AddNativeMessageHandle(string handleName, Action<string> handle)
            {
                if (messageHandlers.ContainsKey(handleName))
                {
                    DHLog.Debug($"Already exist native message handle {handleName}");
                    return;
                }
            
                messageHandlers.Add(handleName, handle);
            }

            internal void RemoveNativeMessageHandle(string handleName)
            {
                if (!messageHandlers.ContainsKey(handleName))
                {
                    DHLog.Debug($"Don't exist native message handle {handleName}");
                    return;
                }

                messageHandlers.Remove(handleName);
            }

            internal bool ContainsKey(string handleName)
            {
                return messageHandlers.ContainsKey(handleName);
            }

            internal bool TryGet(string handleName, out Action<string> handle)
            {
                return messageHandlers.TryGetValue(handleName, out handle);
            }
        }
        
        private Dictionary<int, MessageHandler> messageHandlers;
        
#if UNITY_ANDROID && !UNITY_EDITOR
        private const string JavaClassName = "com.unity3d.player.UnityPlayer";
        private static AndroidJavaObject nativeJavaObject;
#endif
        
        private static DHGameActivityService instance;
        public static DHGameActivityService Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject obj = new GameObject("DHGameActivityService");
                    instance = obj.AddComponent<DHGameActivityService>();
                }
                
                return instance;
            }
        }

        private void Awake()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (nativeJavaObject == null)
            {
                AndroidJavaClass loginJavaClass = new AndroidJavaClass(JavaClassName);
                nativeJavaObject = loginJavaClass.GetStatic<AndroidJavaObject>("currentActivity");
            }
#endif
            messageHandlers = new Dictionary<int, MessageHandler>();
            
            instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            nativeJavaObject.Dispose();
            nativeJavaObject = null;
#endif
            
            instance = null;
        }
        
        internal void CallNativeMethod(string methodName, params object[] args)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (args == null || args.Length <= 0)
            {
                nativeJavaObject.Call(methodName);
            }
            else
            {
                nativeJavaObject.Call(methodName, args);
            }
#else
            
#endif
        }
        
        internal void AddNativeMessageHandle(int pluginId, string handleName, Action<string> handle)
        {
            if (!messageHandlers.TryGetValue(pluginId, out var messageHandler))
            {
                messageHandler = new MessageHandler();
                
                messageHandlers.Add(pluginId, messageHandler);
            }

            if (messageHandler.ContainsKey(handleName))
            {
                DHLog.Debug($"Already have native message handle {handleName}");
                return;
            }
            
            messageHandler.AddNativeMessageHandle(handleName, handle);
        }

        internal void RemoveNativeMessageHandle(int pluginId, string handleName)
        {
            if (!messageHandlers.TryGetValue(pluginId, out var messageHandler))
            {
                DHLog.Debug($"Don't exist native message handle {pluginId}, {handleName}");
                return;
            }
            
            if (!messageHandler.ContainsKey(handleName))
            {
                DHLog.Debug($"Don't exist native message handle {pluginId}, {handleName}");
                return;
            }

            messageHandler.RemoveNativeMessageHandle(handleName);
            if (messageHandler.Count > 0)
            {
                return;
            }

            messageHandlers.Remove(pluginId);
        }
        
        /// <summary>
        /// 安卓原生回调
        /// </summary>
        /// <param name="jsonArgs"></param>
        // private void NativeNotifyCallback(string jsonArgs)
        // {
        //     DHLog.Debug($"NativeNotifyCallback : jsonArgs={jsonArgs}");
        //
        //     var argsDic = Json.Deserialize(jsonArgs) as Dictionary<string, object>;
        //     int pluginId = (int)argsDic.ReadValue<long>("pluginId");
        //     string methodName = argsDic.ReadValue<string>("method"); 
        //     string args = argsDic.ReadValue<string>("argsJson");
        //     
        //     DHLog.Debug($"NativeNotifyCallback : pluginId ={pluginId}, method = {methodName}, args = {args}");
        //     
        //     if (!messageHandlers.TryGetValue(pluginId, out var methodHandler))
        //     {
        //         DHLog.Warning($"Invalid method pluginId : {pluginId}, {methodName}, args : {args}");
        //         return;
        //     }
        //
        //     if (!methodHandler.TryGet(methodName, out var method))
        //     {
        //         DHLog.Warning($"Invalid method name : {pluginId}, {methodName}, args : {args}");
        //         return;
        //     }
        //
        //     foreach (var dic in EventRegisterManager.Instance.EventDic)
        //     {
        //         //触发回调
        //         EventDispatcher.TriggerEvent(dic.Key, args);
        //     }
        //
        //     //method.Invoke(args);
        // }
        
    }
}