
using System;
using System.Collections.Generic;
using System.IO;
using DH.Foundations;
using DH.UNet.InternalService;
using DHFramework.Json;
using Facebook.MiniJSON;
using UnityEngine.Networking;

namespace DH.UNet.Utility
{
    public sealed class UNetUtility
    {
        #region Check Vsn
        
        /// <summary>
        /// vsn 请求参数
        /// </summary>
        public class ReqVsn
        {
            public string vsn { get; set; }
            public string appName{ get; set; }
            public int sid{ get; set; }

            internal string ToJson()
            {
                Dictionary<string, object> argsDic = new Dictionary<string, object>();
                argsDic.Add("vsn", vsn);
                argsDic.Add("appName", appName);
                argsDic.Add("sid", sid);

                return Json.Serialize(argsDic);
            }
        }
        
        //vsn 返回参数
        public class RspVsn
        {
            /// <summary>
            /// 是否请求成功
            /// </summary>
            public bool isSuccess { get; set; }
            
            /// <summary>
            /// 请求失败后的错误消息；成功时，没有此消息
            /// </summary>
            public string errorMsg { get; set; }
            
            public string vsn{ get; set; }
            public List<string> cdnUrl{ get; set; }
            public string md5{ get; set; }
            public string storeUrl{ get; set; }
            public bool disableApkDownload { get; set; }
            public string speedCheckFile { get; set; }

            internal void FromJson(string json)
            {
                Dictionary<string, object> argsDic = Json.Deserialize(json) as Dictionary<string, object>;
                vsn = argsDic.ReadValue<string>("vsn");
                md5 = argsDic.ReadValue<string>("md5");
                storeUrl = argsDic.ReadValue<string>("storeUrl");
                disableApkDownload = argsDic.ReadValue<bool>("disableApkDownload");
                speedCheckFile = argsDic.ReadValue<string>("speedCheckFile");
                
                var cdnUrlObjs = argsDic.ReadValue<List<object>>("cdnUrl");
                if (cdnUrlObjs != null)
                {
                    cdnUrl = new List<string>();
                    foreach (object urlObj in cdnUrlObjs)
                    {
                        cdnUrl.Add(urlObj.ToString());
                    }
                }
                
            }

            public override string ToString()
            {
                Dictionary<string, object> argsDic = new Dictionary<string, object>();
                argsDic.Add("vsn", vsn);
                argsDic.Add("cdnUrl", cdnUrl);
                argsDic.Add("md5", md5);
                argsDic.Add("storeUrl", storeUrl);
                argsDic.Add("disableApkDownload", disableApkDownload);
                argsDic.Add("speedCheckFile",speedCheckFile);

                return Json.Serialize(argsDic);
            }
        }
        
   
        /// <summary>
        /// 请求服务器的vsn信息
        /// </summary>
        /// <param name="url">目标服务器的域名，例如：http://xxx.xxx.xx</param>
        /// <param name="port">端口号</param>
        /// <param name="reqVsn">请求的参数信息，和pb协议需要的参数信息一样</param>
        /// <param name="rspVsnCallback">服务器返回结果回调</param>
        /// <param name="retryCount">重试次数</param>
        /// <param name="timeout"></param>
        public static void RequestVsn(string url, int port, ReqVsn reqVsn, Action<RspVsn> rspVsnCallback,
            int retryCount = 0,float timeout = 6)
        {
            RequestVsnInternal(url, port, reqVsn, rspVsnCallback, retryCount, timeout);
        }

        internal static void RequestVsnInternal(string url, int port, ReqVsn reqVsn, Action<RspVsn> rspVsnCallback,
            int retryCount = 0, float timeout = 6)
        {
            if (reqVsn == null)
            {
                rspVsnCallback?.Invoke(new RspVsn(){isSuccess = false});
                return;
            }

            string argsJson = reqVsn.ToJson();

            /*url = $"{url}:{port}/cgi_comm/client_update";
            
            U3DDHCoreService.Instance.StartHttpRequest(url, argsJson, 
                (request) => { ResponseVsnComplete(request, rspVsnCallback);},
                (request) => { ResponseVsnError(request, rspVsnCallback); });*/
            // group 3 cmd 1 protobuf protocol
            // group 3 cmd 2 json protocol
            RpcService.Instance.SendRequest(url,port,3,2,argsJson,
                (message)=>ResponseVsnCompleted(message,rspVsnCallback),retryCount,timeout);
        }
        
        private static void ResponseVsnCompleted(RpcService.ResponseMessage message,Action<RspVsn> callback)
        {
            var rspVsn = new RspVsn();
            if (message.isSuccess && !string.IsNullOrEmpty(message.payload))
            {
                rspVsn.FromJson(message.payload);
            }

            rspVsn.isSuccess = message.isSuccess;
            rspVsn.errorMsg = message.errorMsg;
            
            callback(rspVsn);
        }

        private static void ResponseVsnComplete(UnityWebRequest request, Action<RspVsn> rspVsnCallback)
        {
            RspVsn rspVsn = new RspVsn();
            
            if (request.isHttpError)
            {
                rspVsn.isSuccess = false;
                rspVsn.errorMsg = request.error;
                rspVsnCallback(rspVsn);
                return;
            }

            if (request.isNetworkError)
            {
                rspVsn.isSuccess = false;
                rspVsn.errorMsg = request.error;
                rspVsnCallback(rspVsn);
                return;
            }
            
            string responseJson = request.downloadHandler.text;
            if (string.IsNullOrEmpty(responseJson))
            {
                rspVsn.isSuccess = false;
                rspVsn.errorMsg = "Empty response message.";
                rspVsnCallback(rspVsn);
                return;
            }

            rspVsn.FromJson(responseJson);
            rspVsn.isSuccess = true;
            rspVsn.errorMsg = string.Empty;
            
            rspVsnCallback(rspVsn);
        }

        private static void ResponseVsnError(UnityWebRequest request, Action<RspVsn> rspVsnCallback)
        {
            RspVsn rspVsn = new RspVsn {isSuccess = false, errorMsg = request.error};

            if (string.IsNullOrEmpty(rspVsn.errorMsg))
            {
                rspVsn.errorMsg = "rsp vsn request error.";
            }
            rspVsnCallback(rspVsn);
        }
        
        #endregion

    }
}