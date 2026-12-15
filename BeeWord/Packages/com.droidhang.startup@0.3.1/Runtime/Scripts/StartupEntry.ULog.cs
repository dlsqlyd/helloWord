using System.Collections.Generic;
using DH.Log;
using DHFramework;

namespace DH.Launch
{
    public partial class StartupEntry
    {
        private readonly BIDataEntity dataEntity = new BIDataEntity();
        private readonly string emptyEventInfo = DHUtility.Json.ToJson(new Dictionary<string, string>());

        public void SendULogEvent(string eventCode, string eventName, string eventInfo = "")
        {
            ULogClient.ReportEvent("event", eventName, eventCode, string.IsNullOrEmpty(eventInfo) ? emptyEventInfo : eventInfo);
        }

        /// <summary>
        /// 上报引导事件 guideState: 1触发   2完成
        /// </summary>
        public void SendGuideEvent(int index, int guideState)
        {
            //UnityEngine.Debug.LogError($"index:  {index}    guideState:{guideState}");

            string eventInfo = DHUtility.Json.ToJson(new Dictionary<string,string>(){{"guide_id",index.ToString()},{"sub_guide_id",string.Empty},{ "guide_state", guideState.ToString()}  });
            ULogClient.ReportEvent("event", "guide", "2100210018", eventInfo);
        }
    }
}