using System;
using System.Collections.Generic;
using System.Text;
using DHFramework;

namespace DH.Log
{
    public partial class ULogClient
    {
        private static readonly string InfoLogType = "info";
        private static readonly string InfoLogCode = "2101110001";
        private static readonly string InfoLogName = "user_define_info";
        
        private static readonly string WaringLogType = "warning";
        private static readonly string WaringLogCode = "2101010001";
        private static readonly string WaringLogName = "user_define_warning";
        
        private static readonly string ErrorLogType = "error";
        private static readonly string ErrorLogCode = "2100410009";
        private static readonly string ErrorLogName = "user_define_error";
        
        private static readonly string FatalLogType = "fatal";
        private static readonly string FatalLogCode = "2100310004";
        private static readonly string FatalLogName = "user_define_fatal";

        internal sealed class LogEntity : IReference
        {
            internal sealed class EventValueInternal<T> : IReference
            {
                public T event_info;
                public void Clear()
                {
                    event_info = default(T);
                }
            }
            
            public string event_type;
            public string event_name;
            public string event_code;
            public string create_ts;
            public string game_cd;
            public string event_value;

            public void Clear()
            {
               
            }

            public string ConvertToJson(NormalInfoEntity eventInfo)
            {
                var eventValue = ReferencePool.Acquire<EventValueInternal<NormalInfoEntity>>();
                eventValue.event_info = eventInfo;
                game_cd = Instance.InitInfo.GameCd;
                create_ts = DHUtility.GetGameTime(DHUtility.TicksType.NS).ToString();
                event_value = DHUtility.Json.ToJson(eventValue);
                ReferencePool.Release(eventValue);
                return DHUtility.Json.ToJson(this);
            }

            public string ConvertToJson(string eventInfo)
            {
                var eventValue = ReferencePool.Acquire<EventValueInternal<Dictionary<string, object>>>();
                eventValue.event_info = DHUtility.Json.ToObjectBeta<Dictionary<string,object>>(eventInfo);
                game_cd = Instance.InitInfo.GameCd;
                create_ts = DHUtility.GetGameTime(DHUtility.TicksType.NS).ToString();
                event_value = DHUtility.Json.ToJson(eventValue);
                ReferencePool.Release(eventValue);
                return DHUtility.Json.ToJson(this);
            }
        }

        internal sealed class NormalInfoEntity : IReference
        {
            public string type;
            public string name;
            public string extra;

            public void Clear()
            {

            }
        }
    }
}