using System;
using System.Collections.Generic;
using DH.Foundations.Event;
using DH.Log;
using DH.NativeCore;
using DH.UNet.Utility;
using DHFramework.Json;
using Facebook.MiniJSON;
using UnityEngine;

namespace DH
{
    public partial class Usdk
    {
        internal static UNetUtility.RspVsn vsnData;
        public sealed class Config
        {
            /// bool值为true代表请求成功，string参数为配置的json字符串，例如：
            ///{
            ///     "cluster_type":0,             //集群类型：0普通 1审核 2测试
            ///     "ugate_addr":"xxxxxx",        //ugate地址
            ///     "vsn_addr":"xx",              //版本检查地址  
            ///     "upay_addr":"xx",             //upay地址
            ///     "uchat_addr":"xx",            //uchat地址
            ///     "community_addr":"xx",        //社区地址
            ///     "aics_ws_addr":"xx"           //客服地址
            ///     "aics_http_addr":"xxx"        //客服http地址
            /// }
            ///
            ///

            #region LoginCenter
            public const string ClusterType = "cluster_type";
            public const string UgateAddr = "ugate_addr";
            public const string VsnAddr = "vsn_addr";
            public const string UpayAddr = "upay_addr";
            public const string UchatAddr = "uchat_addr";
            public const string CommunityWebAddr = "community_web_addr";
            public const string CommunitySrvAddr = "community_srv_addr";
            public const string AicsWsAddr = "aics_ws_addr";
            public const string AicsHttpAddr = "aics_http_addr";
        
            //
            public const string Channel = "channel";
            public const string Language = "language";
            public const string ChannelTag = "channel_tag";
            public const string GameCode = "game_cd";

            #endregion

            internal static void ValidateLoginCenter()
            {
                if (UsdkInfo.environment != UsdkEnvironment.Sandbox)
                {
                    return;
                }

                if (string.IsNullOrEmpty(UsdkInfo.vsn))
                {
                    throw new Exception($"需要先调用Usdk初始化,无法正常请求LoginCenter配置数据；参考文档:{ReferenceDocUrl}");
                }
            }

            internal static void OnRequestLoginCenterCompleted(bool success, string json)
            {
                if (!success)
                {
                    ULogClient.ReportError("login_configure_fail",string.Empty,json);
                    return;
                }
            
                try
                {
                    loginCenterConfig = Json.Deserialize(json) as Dictionary<string,object>;
                    PayService.Instance.PayServerUrl = loginCenterConfig.ReadValue<string>(UpayAddr);
                    EventServiceCall.NativeSetConfigUrl(json);
                }
                catch (Exception e)
                {
                    ULogClient.ReportError("login_configure_fail",string.Empty,e.ToString());
                }
            }

            internal static void OnRequestVsnCompleted(UNetUtility.RspVsn vsn)
            {
                if (!vsn.isSuccess)
                {
                    ULogClient.ReportError("update_configure_fail",string.Empty,vsn.errorMsg);
                    return;
                }

                vsnData = vsn;
            }
        }
    }
}
