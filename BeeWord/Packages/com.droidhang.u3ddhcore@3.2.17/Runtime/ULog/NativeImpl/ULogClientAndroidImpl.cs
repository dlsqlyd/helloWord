using DHFramework;
using System;
using UnityEngine;

namespace DH.Log
{
    public class ULogClientAndroidImpl 
#if UNITY_ANDROID && !UNITY_EDITOR
: AndroidJavaProxy
#endif
    {
        private const string Tag = "sdk_log";
        public ULogClientAndroidImpl() 
#if UNITY_ANDROID && !UNITY_EDITOR
: base("com.dh.ulibrary.model.ulog.IULogClient")
#endif
        {
        }

        public void sendEvent(string tag, string funcName, string eventJson)
        {
            string subTag = DHUtility.Format("{0}:{1}", tag, funcName);
            ULogClient.ReportInfo(Tag, subTag, eventJson);
        }

        public void sendCacheEvent(string tag, string funcName, string eventJson)
        {
            string subTag = DHUtility.Format("{0}:{1}", tag, funcName);
            ULogClient.ReportInfo(Tag, subTag, eventJson);
        }

        public void sendFlexibleEvent(string tag, string funcName, string eventJson)
        {
            string subTag = DHUtility.Format("{0}:{1}", tag, funcName);
            ULogClient.ReportInfo(Tag, subTag, eventJson);
        }

        public void sendWarningEvent(string tag, string funcName, string code, string eventJson)
        {
            string subTag = DHUtility.Format("{0}:{1}", tag, funcName);
            ULogClient.ReportErrorWithCode("sdk_error",subTag,code, eventJson);
        }

        public void sendReportEvent(string eventType, string eventName, string eventCode, string json)
        {
            ULogClient.ReportEvent(eventType, eventName, eventCode, json);
        }

        private static bool androidImplInit;

        public static void SetupAndroidLogImpl()
        {
            if (androidImplInit)
            {
                return;
            }

            try
            {
                ULogClient.Debug("Begin set android log impl");
#if UNITY_ANDROID && !UNITY_EDITOR
                var javaObject = new AndroidJavaClass("com.dh.ulibrary.model.ulog.ULogClient");
                javaObject.CallStatic("setClient",new ULogClientAndroidImpl());
#endif
                androidImplInit = true;
                ULogClient.Debug("End set android log imp");
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }
    }
}