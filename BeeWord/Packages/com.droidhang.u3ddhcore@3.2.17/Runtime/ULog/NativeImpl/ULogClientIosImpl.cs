#if UNITY_IOS && !UNITY_EDITOR
using System.Runtime.InteropServices;
using AOT;
using DHFramework;

namespace DH.Log
{
    public class ULogClientIosImpl
    {
        private const string Tag = "sdk_log";
        /// <summary>
        /// typedef void (*SendEvent) (char* tag,char* funcName,char* data);
        ///
        /// void NativeSetupAndroidLogImpl(SendEvent sendEvent,SendEvent cacheSend,SendEvent flexibleSend, SendWarningEvent warningEvent)
        /// {
        ///     
        /// }
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate void SendEvent(string tag, string funcName, string data);

        /// <summary>
        /// typedef void (*WarningEvent) (char* tag,char* funcName,char* data,char* code);
        ///
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate void WarningEvent(string tag, string funcName, string data, string code);
      
        /// <summary>
        /// typedef void (*ReportEvent) (char* tag,char* funcName,char* data,char* code);
        /// 用于上报标准BI event事件，需要向BI申请单独的eventCode
        /// </summary>
        [UnmanagedFunctionPointer(CallingConvention.Cdecl)]
        private delegate void ReportEvent(string tag, string funcName, string data, string code);

        [DllImport("__Internal")]
        private static extern void NativeSetupiOSLogImpl(SendEvent sendEvent, SendEvent cacheSend,
            SendEvent flexibleSend, WarningEvent warningEvent, ReportEvent reportEvent);

        public static void SetupIosLogImpl()
        {
            NativeSetupiOSLogImpl(SendHighEvent, SendCacheEvent, SendFlexibleEvent, SendWarningEvent, SendReportEvent);
        }

        [MonoPInvokeCallback(typeof(SendEvent))]
        private static void SendHighEvent(string tag, string funcName, string data)
        {
            string subTag = DHUtility.Format("{0}:{1}", tag, funcName);
            ULogClient.ReportInfo(Tag, subTag, data);
        }

        [MonoPInvokeCallback(typeof(SendEvent))]
        private static void SendCacheEvent(string tag, string funcName, string data)
        {
            string subTag = DHUtility.Format("{0}:{1}", tag, funcName);
             ULogClient.ReportInfo(Tag, subTag, data);
        }

        [MonoPInvokeCallback(typeof(SendEvent))]
        private static void SendFlexibleEvent(string tag, string funcName, string data)
        {
             string subTag = DHUtility.Format("{0}:{1}", tag, funcName);
             ULogClient.ReportInfo(Tag, subTag, data);
        }

        [MonoPInvokeCallback(typeof(WarningEvent))]
        private static void SendWarningEvent(string tag, string funcName, string data, string code)
        {
             string subTag = DHUtility.Format("{0}:{1}", tag, funcName);
             ULogClient.ReportErrorWithCode("sdk_error",subTag,code, data);
        }

        [MonoPInvokeCallback(typeof(ReportEvent))]
        private static void SendReportEvent(string eventType, string eventName, string eventCode, string json)
        {
           ULogClient.ReportEvent(eventType,eventName, eventCode, json);
        }
    }
}
#endif