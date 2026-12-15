using System;
using System.Collections;
using System.Collections.Generic;
using DH.NativeCore.Platform;
using DH.Log;
using UnityEngine;

namespace DH.NativeCore
{
    public partial class ULogin
    {
        /// <summary>
        /// 根据服务器返回的游客绑定平台，转化为客户端制定平台
        /// </summary>
        /// <param name="bind_third_plat"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private LoginType ConvertToBindPlatform(string bind_third_plat)
        {
            
            var bindPlat = LoginType.None;
            switch (bind_third_plat)
            {
                case "google":
                    bindPlat = LoginType.Google;
                    break;
                    
                case "facebook":
                    bindPlat = LoginType.Facebook;
                    break;
                
                case "ios":
                    bindPlat = LoginType.AppleId;
                    break;
                //手机登录暂时不支持绑定
                case "phone":
                    bindPlat = LoginType.MobileAuto;
                    break;
                    
                default:
                    throw new NotImplementedException($"Invalid bind result : {bind_third_plat}");
            }

            return bindPlat;
        }
        
        /// <summary>
        /// convert login type to facebook/google platform id
        /// </summary>
        /// <param name="loginType"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private int ConvertLoginTypeToNativePlatformId(LoginType loginType)
        {
            switch (loginType)
            {
                case LoginType.Facebook:
                    return 10002;
                
                case LoginType.Google:
                    return 10001;
                
                case LoginType.AppleId:
                    return 60001;
                
                case LoginType.MobileAuto:
                    return 10007;
                
                default:
                    throw new NotImplementedException("Invalid LoginType {loginType}");
            }
        }
        
        /// <summary>
        /// convert facebook/google platform id to name
        /// </summary>
        /// <param name="platformId"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        private string ConvertThirdPlatformIdToName(long platformId)
        {
            switch (platformId)
            {
                case 10001:
                    return "google";
                
                case 10002:
                    return "facebook";
                
                case 60001:
                    return "ios";
                
                default:
                    return "unknown";
            }
        }
        
        /// <summary>
        /// Game Info
        /// </summary>
        /// <param name="adid"></param>
        /// <param name="deviceToken"></param>
        /// <returns></returns>
        internal Dictionary<string, string> CreateGameInfo()
        {
            Dictionary<string, string> gameInfo = new Dictionary<string, string>();
            gameInfo["adid"] = DeviceUtility.GetGoogleAdvertisingID();
            gameInfo["idfv"] = DeviceUtility.GetIDFV();
            gameInfo["appsflyer_id"] = DeviceUtility.GetAppflyerID();
            gameInfo["advertising_id"] = DeviceUtility.GetAppflyerADID();
            gameInfo["device_token"] = DeviceUtility.GetGoogleDeviceToken();
            gameInfo["reserved_2"] = DeviceUtility.GetOAID();
            gameInfo["bundle_id"] = DeviceUtility.GetBundleId();
            gameInfo["app_version"] = DeviceUtility.GetAppVersionName();
            gameInfo["platform"] = DeviceUtility.GetPlatform();
            var subPackage = Usdk.CallFunction(Usdk.Utility.GetTouTiaoId,"{\"plugins\":[\"event_toutiao\"]}");
            gameInfo["sub_package"] = subPackage;
            gameInfo["language"] = Usdk.UsdkInfo.language;
            gameInfo["channel"] = Usdk.UsdkInfo.channel;
            gameInfo["game_cd"] = Usdk.UsdkInfo.gameCode;
            return gameInfo;
        }

        /// <summary>
        /// Client Info
        /// </summary>
        /// <returns></returns>
        internal Dictionary<string, string> CreateClientInfo()
        {
            Dictionary<string, string> clientInfo = new Dictionary<string, string>();
            
            clientInfo["imei"] = DeviceUtility.GetIMEI();
            clientInfo["android_id"] = DeviceUtility.GetAndroidId();
            clientInfo["dhid"] = DeviceUtility.GetShuMeiDroidHangIDInternal();
            clientInfo["mac_address"] = DeviceUtility.GetMacAddress();
            clientInfo["device_model"] = DeviceUtility.GetDeviceModel();
            clientInfo["dvice_name"] = DeviceUtility.GetDeviceName();
            clientInfo["os_version"] = DeviceUtility.GetOS();
            clientInfo["network_type"] = DeviceUtility.GetNetworkType().ToString();
            clientInfo["session_id"] = ULogClient.Instance.ClientSessionID;
            clientInfo[nameof(SessionDeviceInfo.hotupdate_version)] = ULogClient.Instance.InitInfo.SessionDeviceInfo.hotupdate_version;
            clientInfo[nameof(DeviceInfo.extend)] = ULogClient.Instance.GetExtendDataJson();
            
            return clientInfo;
        }
        
        
        
        #region Timeout Task
        
        private void StartTimeoutTask(IEnumerator task)
        {
            StartCoroutine(task);
        }
        
        private void StopTimeoutTask(IEnumerator task)
        {
            if (task == null)
            {
                return;
            }
            
            StopCoroutine(task);
        }
        
        private IEnumerator CreateTimeoutTask(float second, Action onTimeoutAction)
        {
            yield return new WaitForSecondsRealtime(second);
            
            onTimeoutAction?.Invoke();
        }
        
        #endregion

        
    }
}