using System;
using DHFramework;
using UnityEngine;

namespace DH.Foundations.Event
{
    /// <summary>
    /// 供外部调用的Event类
    /// </summary>
    internal class EventServiceCall
    {

        internal const string CallGameObject = "EventServiceCallback";

        /// <summary>
        /// 调用触发Event单参数
        /// </summary>
        /// <param name="eventName"></param>
        /// <param name="arg"></param>
        internal static void CallService(string eventName, string arg = "")
        {
            DHLog.Debug($"CallService args eventName is->{eventName},arg is->{arg}");
            EventDispatcher.TriggerEvent(eventName, arg);
        }
        
        /// <summary>
        /// 检测事件是否存在
        /// </summary>
        /// <param name="eventName"></param>
        /// <returns></returns>
        internal static bool ContainsService(string eventName)
        {
            return EventDispatcher.ContainsEvent(eventName);
        }
        
        /// <summary>
        /// 调用触发Event双参数
        /// </summary>
        /// <param name="eventName"></param>
        /// <param name="arg1"></param>
        /// <param name="arg2"></param>
        internal static void CallService(string eventName, string arg1, string arg2)
        {
            EventDispatcher.TriggerEvent(eventName, arg1, arg2);
        }

        /// <summary>
        /// 注册Event，底层会判断是否重复注册
        /// </summary>
        /// <param name="eventName"></param>
        /// <param name="handler"></param>
        internal static void RegisterEvent<T>(string eventName, Action<T> handler)
        {
            EventDispatcher.RegEventListener(eventName, handler);
        }

        /// <summary>
        /// 回收Event，底层会判断是否重复回收
        /// </summary>
        /// <param name="eventName"></param>
        /// <param name="handler"></param>
        internal static void UnRegisterEvent<T>(string eventName, Action<T> handler)
        {
            EventDispatcher.UnRegEventListener(eventName, handler);
        }
        
        /// <summary>
        /// 原生层初始化函数
        /// </summary>
        /// <param name="paramJson"></param>
        internal static void NativeCallInit(string paramJson)
        {
            EventNativeHelper.CallNativeInit(paramJson, CallGameObject,
                EventCall.NativeInit + "Callback");
        }
        
        /// <summary>
        /// 原生层初始化函数
        /// </summary>
        /// <param name="paramJson"></param>
        internal static void NativeCallUpdateInitData(string paramJson)
        {
            EventNativeHelper.CallNativeUpdateInitData(paramJson);
        }

        /// <summary>
        /// 原生层创建角色
        /// </summary>
        /// <param name="roleInfo"></param>
        internal static void NativeCreateRole(string roleInfo)
        {
            EventNativeHelper.NativeCreateRole(roleInfo);
        }

        /// <summary>
        /// 原生层进入游戏
        /// </summary>
        /// <param name="roleInfo"></param>
        internal static void NativeEnterGame(string roleInfo)
        {
            EventNativeHelper.NativeEnterGame(roleInfo);
        }
        
        /// <summary>
        /// 原生层角色升级
        /// </summary>
        /// <param name="roleInfo"></param>
        internal static void NativeLevelUp(string roleInfo)
        {
            EventNativeHelper.NativeLevelUp(roleInfo);
        }

        internal static void NativeSetConfigUrl(string configJson)
        {
            EventNativeHelper.NativeSetConfigUrl(configJson);
        }

        /// <summary>
        /// 原生层调用和回调函数
        /// </summary>
        /// <param name="funName">需要调用的原生函数名</param>
        /// <param name="paramJson">Json参数</param>
        /// <param name="gameobjecName">游戏对象名称</param>
        /// <param name="callbackFunc">回调名称</param>
        internal static void NativeCallFuncWithCallback(string funName, string paramJson)
        {
            EventNativeHelper.CallFuncWithCallback(funName, paramJson, CallGameObject,
                funName + "Callback");
        }
        
        internal static void NativeCallFuncWithCallback(string funName)
        {
            EventNativeHelper.CallFuncWithCallback(funName,string.Empty, CallGameObject,
                funName + "Callback"); 
        }

        internal static string NativeCallFuncReturn(string funName)
        {
            return EventNativeHelper.CallNativeMethodWithReturn(funName);
        }
        
        
        internal static string NativeCallWithReturn(string funName, string paramJson)
        {
            return EventNativeHelper.CallNativeMethodWithReturn(funName,paramJson); 
        }
        
        /// <summary>
        /// 原生层调用函数
        /// </summary>
        internal static string NativeCallWithReturn(string funName)
        {
            return EventNativeHelper.CallNativeMethodWithReturn(funName,string.Empty);
        }
        
    }
}