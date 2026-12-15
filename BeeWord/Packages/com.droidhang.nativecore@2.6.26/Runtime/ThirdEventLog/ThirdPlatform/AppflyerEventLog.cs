using System;
using System.Collections.Generic;
using DHFramework;

namespace DH.NativeCore
{
    public static class AppflyerEventLog
    {
        internal const int ThirdPlatformId = 10003;

        /// <summary>
        /// 记录事件
        /// </summary>
        /// <param name="eventName">事件名</param>
        [Obsolete(Usdk.ThirdEvent.EventApiObsolete + "TrackEvent")]
        public static void TrackEvent(string eventName)
        {
            Usdk.ThirdEvent.TrackEvent(eventName,new []{Usdk.ThirdEvent.Appsflyer});
        }
        
        /// <summary>
        /// 记录事件
        /// </summary>
        /// <param name="eventName">事件名</param>
        /// <param name="eventValue">事件体</param>
        [Obsolete(Usdk.ThirdEvent.EventApiObsolete + "TrackEvent")]
        public static void TrackEvent(string eventName, Dictionary<string, object> eventValue)
        {
            string eventValueJson =DHUtility.Json.ToJson(eventValue);
            Usdk.ThirdEvent.TrackEvent(eventName,eventValueJson,new []{Usdk.ThirdEvent.Appsflyer});
        }
    }

    public static class AppflyerEventLogForLua
    {
        /// <summary>
        /// 记录事件
        /// </summary>
        /// <param name="eventName">事件名</param>
        [Obsolete(Usdk.ThirdEvent.EventApiObsolete + "TrackEvent")]
        public static void TrackEvent(string eventName)
        {
            Usdk.ThirdEvent.TrackEvent(eventName,new []{Usdk.ThirdEvent.Appsflyer});
        }

        /// <summary>
        /// 记录事件
        /// </summary>
        /// <param name="eventName">事件名</param>
        /// <param name="eventValue">事件体，字典类型的json数据，例如{"name":"test name", "age":12}；不可以为null</param>
        [Obsolete(Usdk.ThirdEvent.EventApiObsolete + "TrackEvent")]
        public static void TrackEvent(string eventName, string eventValueJson)
        {
            Usdk.ThirdEvent.TrackEvent(eventName,eventValueJson,new []{Usdk.ThirdEvent.Appsflyer});
        }
    }
}