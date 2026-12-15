using System;
using System.Collections.Generic;
using DHFramework;

namespace DH.NativeCore
{
    public static class FirebaseEventLog
    {
        internal const int ThirdPlatformId = 10004;
        
        /// <summary>
        /// 统计事件
        /// </summary>
        /// <param name="eventName">事件名</param>
        [Obsolete(Usdk.ThirdEvent.EventApiObsolete + "TrackEvent")]
        public static void TrackEvent(string eventName)
        {
            Usdk.ThirdEvent.TrackEvent(eventName,new []{Usdk.ThirdEvent.Firebase});
        }
        
        /// <summary>
        /// 统计事件
        /// </summary>
        /// <param name="eventName">事件名</param>
        /// <param name="eventValue">事件体</param>
        [Obsolete(Usdk.ThirdEvent.EventApiObsolete + "TrackEvent")]
        public static void TrackEvent(string eventName, Dictionary<string, object> eventValue)
        {
            string eventValueJson = DHUtility.Json.ToJson(eventValue);
            Usdk.ThirdEvent.TrackEvent(eventName,eventValueJson,new []{Usdk.ThirdEvent.Firebase});
        }
    }

    public static class FirebaseEventLogForLua
    {
        /// <summary>
        /// 统计事件
        /// </summary>
        /// <param name="eventName">事件名</param>
        [Obsolete(Usdk.ThirdEvent.EventApiObsolete + "TrackEvent")]
        public static void TrackEvent(string eventName)
        {
            Usdk.ThirdEvent.TrackEvent(eventName,new []{Usdk.ThirdEvent.Firebase});
        }

        /// <summary>
        /// 统计事件
        /// </summary>
        /// <param name="eventName">事件名</param>
        /// <param name="eventValue">事件体, 字典类型的Json字符串，例如{"Key1":"StringValue","key2":12}，不可以为null</param>
        [Obsolete(Usdk.ThirdEvent.EventApiObsolete + "TrackEvent")]
        public static void TrackEvent(string eventName, string eventValueJson)
        {
            Usdk.ThirdEvent.TrackEvent(eventName,eventValueJson,new []{Usdk.ThirdEvent.Firebase});
        }
    }
    
    
}