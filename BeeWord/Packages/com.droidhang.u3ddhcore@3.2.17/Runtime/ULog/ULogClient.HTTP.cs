using System;
using System.Collections.Generic;
using System.Threading;
using DHFramework;
using Facebook.MiniJSON;

namespace DH.Log
{
    /// <summary>
    /// 服务器交互类
    /// </summary>
    public sealed partial class ULogClient
    {
        internal struct RequestIdentifier
        {
            public int Category;
            public long DbId;
            public long ErrorCode;
            /// <summary>
            ///  only used in flexible strategy
            /// </summary>
            public bool ForceDeleteSql;

            public override string ToString()
            {
                return $"Category:{Category} DbId:{DbId} ErrorCode:{ErrorCode}";
            }

            public bool CheckIsInteralError()
            {
                return ErrorCode == (int) LogErrorCode.InvalidParameters
                       || ErrorCode == (int) LogErrorCode.AccessDenied
                       || ErrorCode == (int) LogErrorCode.InternalError
                       || ErrorCode == (int) LogErrorCode.ExceedMaxDataSizeLimit;
            }
        }

        public enum LogErrorCode
        {
            Ok = 0, //成功
            InternalError = 101, //服务内部错误（出现此错误码请及时联系李晓炎）
            InvalidParameters = 102, //请求参数出错（缺少header字段或者post参数格式不正确）
            AccessDenied = 103, //拒绝访问（Authorization校验不通过或者Date校验不通过）
            ExceedMaxDataSizeLimit = 104 //单条日志大小超过限制，目前限定值为1MB，超过此值会报错
        }

        private const int NetworkError = -1;
        private const int ParseRspFailed = -2;
        private const int PostDataSuccess = 0;

        private const string Ok = "Ok";
        private const string InternalError = "InternalError";
        private const string InvalidParameters = "InvalidParameters";
        private const string AccessDenied = "AccessDenied";
        private const string ExceedMaxDataSizeLimit = "ExceedMaxDataSizeLimit";

        //重连参数
        // 模拟情况下不使用该参数
#pragma warning disable CS0649
        private long reTime;
#pragma warning restore CS0649
        
        private int cdTime = 5;
        
        
        //重构参数
        private RequestIdentifier requestIdentifier;
        private Action<RequestIdentifier, string> actionGetComplete;
        private Action<RequestIdentifier> actionPostComplete;
        private object httpRequest;
        private Dictionary<string, string> header = new Dictionary<string, string>();

        /// <summary>
        /// 检测HttpPost连接状态
        /// </summary>
        /// <returns>HttpPost是否可用</returns>
        internal bool CheckHttpPostState()
        {
            if (httpRequest != null)
            {
                return false;
            }
            //时间判定(是否在当前时间范围内)
            if (reTime > DateTime.UtcNow.Ticks)
            {
                return false;
            }

            return true;
        }

        private void StackingTime(bool isAdd)
        {
            cdTime = isAdd ? cdTime += 5 : 5;
        }

        /// <summary>
        /// Unity异步协程Get
        /// </summary>
        /// <param name="url"></param>
        /// <param name="postComplete"></param>
        /// <param name="postError"></param>
        internal void UnitySendMsgByHttpGet(string url, RequestIdentifier identifier, Action<RequestIdentifier,string> getComplete)
        {

            Debug($"Start DHLog HttpGet url->{url},identifier->{identifier.ErrorCode}");
            
            requestIdentifier = identifier;
            actionGetComplete = getComplete;
            
            if (httpRequest != null)
            {
                return;
            }

            //-------------------Header-------------------
            string tick =
                DatabaseManager.GetGameTime(DatabaseManager.TicksType.S).ToString("0000");
            
            header.Clear();
            header.Add("X-Ulog-Date", tick);
            //加密
            header.Add("Authorization", DHUtility.MD5Tick(tick));

            //-------------------Header-------------------


            httpRequest = DHUtility.Http.SendRequest(HTTPMethods.Get,url,header,GetFinished);
        }

        internal void GetFinished(int statusCode,string result,string errorMessage)
        {
            if (statusCode == 0)
            {
                requestIdentifier.ErrorCode = ErrorCode(result, out var rspData);
                Debug(
                    $"UnitySendMsgByHttpGet get value is->{result},ErrorCode->{requestIdentifier.ErrorCode}");
            }
            else
            {
                requestIdentifier.ErrorCode = statusCode;
            }

            actionGetComplete?.Invoke(requestIdentifier, result);
            httpRequest = null;
            Debug("End DHLog HttpGet");
        }


        /// <summary>
        /// Unity异步协程Post
        /// </summary>
        /// <param name="url"></param>
        /// <param name="json"></param>
        /// <param name="postComplete"></param>
        /// <param name="postError"></param>
        /// <param name="deleteJson"></param>
        internal bool UnitySendMsgByHttpPost(string url, string json, RequestIdentifier identifier,
            Action<RequestIdentifier> postComplete)
        {

            actionPostComplete = postComplete;
            requestIdentifier = identifier;
            
            if (string.IsNullOrEmpty(json))
            {
                Error("UnitySendMsgByHttpPost Log Json is Empty");
                return false;
            }
            
            if (httpRequest != null)
            {
                Warning("Have a request sending");
                return false;
            }

            //开始发送
            Debug(
                $"Start DHLog HttpPost url is->{url}, RequestIdentifier ErrorCode->{identifier.ErrorCode},json is->{json}");
            //-------------------Header-------------------

            //格式化
            header.Clear();
            header.Add("Content-Type", "application/x-www-form-urlencoded");
            string tick =
                DatabaseManager.GetGameTime(DatabaseManager.TicksType.S).ToString("0000");
            header.Add("X-Ulog-Date", tick);
            //加密
            header.Add("Authorization", DHUtility.MD5Tick(tick));
            //-------------------Header-------------------

#if ULOG_SIM_NET
            ThreadPool.QueueUserWorkItem(SimulateHttpPostCallback);
            
#else
            httpRequest = DHUtility.Http.SendUrlEncodedRequest(HTTPMethods.Post, url, header, json, PostFinished);
#endif
            
            return true;
        }

        private void SimulateHttpPostCallback(object state)
        {
            AutoResetEvent autoReset = new AutoResetEvent(false);
            WaitHandle.WaitAny(new WaitHandle[] {autoReset}, 500);
            PostFinished(0,null,null);
        }
        
        /// <summary>
        /// Post完成回调
        /// </summary>
        /// <param name="req"></param>
        /// <param name="rsp"></param>
        internal void PostFinished(int statusCode,string result,string errorMsg)
        {
            //Debug($"PostFinished req is->{req.GetFormFields()[0].Text}");
#if ULOG_SIM_NET
            requestIdentifier.ErrorCode = 0;
#else
            if (statusCode == 0)
            {
                StackingTime(false);
                reTime = DateTime.UtcNow.Ticks;
                requestIdentifier.ErrorCode = ErrorCode(result, out var rspData);
            }
            else
            {
                StackingTime(true);
                reTime = DateTime.UtcNow.AddSeconds(cdTime).Ticks;
                requestIdentifier.ErrorCode = statusCode;
            }
#endif
            actionPostComplete?.Invoke(requestIdentifier);
            httpRequest = null;
            Debug("End DHLog HttpPost");
        }
        

        /// <summary>
        /// BI rsp返回码处理
        /// </summary>
        /// <param name="rsp"></param>
        /// <param name="okCallBack"></param>
        /// <param name="isReport"></param>
        /// <exception cref="NotImplementedException"></exception>
        private int ErrorCode(string rsp, out Dictionary<string, object> rspData, bool isReport = false)
        {
            rspData = Json.Deserialize(rsp) as Dictionary<string, object>;
            if (rspData == null)
            {
                Error("InitMsgComplete ipAddressDic is null");
                return ParseRspFailed;
            }

            LogErrorCode errorCode = (LogErrorCode) Convert.ToInt32(rspData["error_code"]);

            switch (errorCode)
            {
                case LogErrorCode.Ok:
                    Debug($"{rsp}:{Ok}");
                    break;
                case LogErrorCode.InternalError:
                    if (isReport)
                    {
                        Debug($"error:{rsp} {InternalError}:{errorCode}");
                        break;
                    }

                    Error($"error:{rsp} {InternalError}:{errorCode}");
                    break;
                case LogErrorCode.InvalidParameters:
                    if (isReport)
                    {
                        Debug($"error:{rsp} {InvalidParameters}:{errorCode}");
                        break;
                    }

                    Error($"error:{rsp} {InvalidParameters}:{errorCode}");
                    break;
                case LogErrorCode.AccessDenied:
                    if (isReport)
                    {
                        Debug($"error:{rsp} {AccessDenied}:{errorCode}");
                        break;
                    }

                    Error($"error:{rsp} {AccessDenied}:{errorCode}");
                    break;
                case LogErrorCode.ExceedMaxDataSizeLimit:
                    if (isReport)
                    {
                        Debug($"error:{rsp} {ExceedMaxDataSizeLimit}:{errorCode}");
                        break;
                    }

                    Error($"error:{rsp} {ExceedMaxDataSizeLimit}:{errorCode}");
                    break;
                default:
                    throw new NotImplementedException("Don have this undefined error code");
            }

            return (int) errorCode;
        }
    }
}