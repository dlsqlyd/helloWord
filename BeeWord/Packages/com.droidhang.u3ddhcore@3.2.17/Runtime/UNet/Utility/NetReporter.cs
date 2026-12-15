using System.Collections.Generic;
using DH.Log;
using DHFramework;

namespace DH.UNet.Utility
{
    public static class NetReporter
    {
        public static void ReportNetworkError(IUNetIncomingMessage message,int reconnectTime)
        {
            switch (message.ErrorCode)
            {
                case UNetErrorCode.DNSParseDomainNameError:
                    ReportDnsError(message.Domain,message.ErrorMsg,message.ResolveTime);
                    break;
                
                case UNetErrorCode.ConnectFailed:
                    ReportGateFailed(message,reconnectTime);
                    break;

                case UNetErrorCode.OtherDeviceLogin:
                case UNetErrorCode.ServerKickNtfClient:
                    break;
                
                default:
                    ReportNetFailed(message,reconnectTime);
                    break;
            }
        }

        /// <summary>
        ///     -- 网关连接失败
        // gateFail = { event_code = "2100410002", event_name = "gate_fail", event_type = BIReporter.EVENT_TYPE.error },
        /// </summary>
        /// <param name="message"></param>
        /// <param name="reconnectTime"></param>
        public static void ReportGateFailed(IUNetIncomingMessage message,int reconnectTime)
        {
            Dictionary<string, object> eventInfo = new Dictionary<string, object>()
            {
                {"domain",message.Domain},
                {"extra",message.ErrorMsg},
                {"connect_ip",message.ServerAddress},
                {"resolve_time",-1},
                {"connect_time",-1},
                {"reconnect_time",reconnectTime},
            };
            ReportErrorEvent("2100410002","gate_fail",eventInfo);
        }

        /// <summary>
        ///   -- 自定义网络失败，使用errortype区分失败类型
        /// net_fail = { event_code = "2100410007", event_name = "net_fail", event_type = BIReporter.EVENT_TYPE.error },
        /// </summary>
        /// <param name="message"></param>
        /// <param name="reconnectTime"></param>
        public static void ReportNetFailed(IUNetIncomingMessage message,int reconnectTime)
        {
            Dictionary<string, object> eventInfo = new Dictionary<string, object>()
            {
                {"host",message.Domain},
                {"protocal","tcp"},
                {"errortype",message.ErrorCode.ToString()},
                {"port",message.Port.ToString()},
                {"extra",message.ErrorMsg},
                {"connect_ip",message.ServerAddress},
                {"resolve_time",-1},
                {"connect_time",-1},
                {"reconnect_time",reconnectTime},
            };
            ReportErrorEvent("2100410007","net_fail",eventInfo);
        }

        /// <summary>
        /// 线程安全API，用于上报Dns错误
        /// </summary>
        /// <param name="domain"></param>
        /// <param name="errorMsg"></param>
        /// <param name="resolveTime"></param>
        public static void ReportDnsError(string domain,string errorMsg,long resolveTime)
        {
            Dictionary<string, object> eventInfo = new Dictionary<string, object>()
            {
                {"domain",domain},
                {"extra",errorMsg},
                {"connect_ip",string.Empty},
                {"resolve_time",resolveTime}
            };
            
            ReportErrorEvent("2100410001","dns_fail",eventInfo);
        }

        public static void ReportConnectSuccess(string domain,string ip,int resolveTime,int connectTime,int reconnectTime)
        {
            Dictionary<string, object> eventInfo = new Dictionary<string, object>()
            {
                {"domain",domain},
                {"connect_ip",ip},
                {"resolve_time",resolveTime},
                {"connect_time",connectTime},
                {"reconnect_time",reconnectTime},
            };
            ReportInfoEvent(string.Empty,"gate_success",eventInfo);
        }
        
        public static void ReportInfoEvent(string code, string eventName, Dictionary<string,object> messageDic)
        {
            var logJson = DHUtility.Json.ToJson(messageDic);
            DHLog.Debug(logJson);
            ULogClient.ReportInfo(eventName,string.Empty,logJson);
        }

        public static void ReportErrorEvent(string code, string eventName, Dictionary<string,object> messageDic)
        {
            var logJson = DHUtility.Json.ToJson(messageDic);
            DHLog.Debug(logJson);
            ULogClient.ReportError(eventName,string.Empty,logJson);
        }
    }
}