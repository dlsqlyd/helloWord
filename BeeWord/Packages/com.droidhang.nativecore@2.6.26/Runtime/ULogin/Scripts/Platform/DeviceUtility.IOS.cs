using System;
using System.Collections.Generic;
using UnityEngine;
using DH.NativeCore;
using DHFramework;
using DH.Log;

namespace DH.NativeCore.Platform
{
    public partial class DeviceUtility
    {
#if UNITY_IOS && !UNITY_EDITOR
         /// <summary>
        /// 设置UlogClient模块的设备信息
        /// </summary>
        public static void SetUlogClientDeviceInfo(ref DeviceInfo deviceInfo)
        {
            deviceInfo.adid = GetIDFAI();
            deviceInfo.android_id = GetAndroidId();
            deviceInfo.appsflyer_id = GetAppflyerID();
            deviceInfo.device_model = GetDeviceModel();
            deviceInfo.device_name = GetDeviceName();
            deviceInfo.device_token = GetGoogleDeviceToken();
            deviceInfo.sm_id = GetShuMeiDroidHangID();
            deviceInfo.idfv = GetIDFV();
            deviceInfo.imei = GetIMEI();
            deviceInfo.language = GetLanguage();
            deviceInfo.mac_address = GetMacAddress();
            deviceInfo.network_type = GetNetworkType().ToString();
            deviceInfo.os_version = GetOS();
            deviceInfo.app_version = Application.version;
            deviceInfo.oaid = GetOAID();
        }


        /// <summary>
        /// 返回当前平台
        /// </summary>
        /// <returns>android平台返回：ANDROID; ios平台返回：IOS</returns>
        public static string GetPlatform()
        {
            return "IOS";
        }

        /// <summary>
        /// 返回当前系统语言
        /// </summary>
        /// <returns></returns>
        public static string GetLanguage()
        {
            return DeviceUtilityIOSNative.GetIOSLocaleLang();
        }

        /// <summary>
        /// 获取idfv
        /// </summary>
        /// <returns></returns>
        public static string GetIDFV()
        {
            return DeviceUtilityIOSNative.GetIDFVIOS();
        }

        /// <summary>
        /// ios 的idfa
        /// </summary>
        /// <returns></returns>
        public static string GetIDFAI()
        {
            return DeviceUtilityIOSNative.GetIDFAIOS();
        }

        /// <summary>
        /// 获取ip
        /// </summary>
        /// <returns></returns>
        public static string GetDeviceIP()
        {
            return "";
        }

        /// <summary>
        /// 设备分辨率
        /// </summary>
        /// <returns></returns>
        public static string GetResolution()
        {
            return "";
        }

        /// <summary>
        /// 获取版本信息
        /// </summary>
        /// <returns></returns>
        public static string GetAppVersionName()
        {
            return Application.version;
        }

        /// <summary>
        /// 获取操作系统
        /// </summary>
        /// <returns></returns>
        public static string GetOS()
        {
            return SystemInfo.operatingSystem;
        }

        /// <summary>
        /// 获取设备名字
        /// </summary>
        /// <returns></returns>
        public static string GetDeviceName()
        {
            return SystemInfo.deviceName;
        }

        /// <summary>
        /// 获取设备型号
        /// </summary>
        /// <returns></returns>
        public static string GetDeviceModel()
        {
            return SystemInfo.deviceModel;
        }

        /// <summary>
        /// 获取Google device token;
        /// device_token用的firebase里面的fcm id;
        /// 再fcm插件中实现了
        /// </summary>
        /// <returns></returns>
        public static string GetGoogleDeviceToken()
        {
            return DeviceUtilityIOSNative.GetDeviceToken();
        }

        /// <summary>
        /// 获取网络运营商
        /// </summary>
        /// <returns></returns>
        public static string GetNetOperator()
        {
            return "";
        }

        /// <summary>
        /// 获取联网方式
        /// 1:数据网络
        /// 2：wifi
        /// </summary>
        /// <returns></returns>
        public static int GetNetworkType()
        {
            if (Application.internetReachability == NetworkReachability.ReachableViaCarrierDataNetwork)
            {
                return 1;
            }
            else if (Application.internetReachability == NetworkReachability.ReachableViaLocalAreaNetwork)
            {
                return 2;
            }
            else
            {
                return 2;
            }
        }

        /// <summary>
        /// 获取imei
        /// </summary>
        /// <returns></returns>
        public static string GetIMEI()
        {
            return "";
        }

        /// <summary>
        /// 获取 androidid
        /// </summary>
        /// <returns></returns>
        public static string GetAndroidId()
        {
            return "";
        }

        /// <summary>
        /// 获取国家ISO
        /// </summary>
        /// <returns></returns>
        public static string GetCountry()
        {
            return DeviceUtilityIOSNative.GetIOSLocaleCountry();
        }

        /// <summary>
        /// 获取Google广告id
        /// 再google登陆插件里面实现了
        /// </summary>
        /// <returns></returns>
        public static string GetGoogleAdvertisingID()
        {
            return "";
        }

        /// <summary>
        ///  获取appflyerid,
        ///  在appflyer插件中实现
        /// </summary>
        /// <returns></returns>
        public static string GetAppflyerID()
        {
            return DeviceUtilityIOSNative.GetAppsFlyerUIDIOS();
        }

        /// <summary>
        /// appsflyer 使用的广告id
        /// </summary>
        /// <returns></returns>
        public static string GetAppflyerADID()
        {
            return "";
        }

        /// <summary>
        /// 获取OAID
        /// </summary>
        /// <returns></returns>
        public static string GetOAID()
        {
            return "";
        }

        /// <summary>
        /// 获取mac地址
        /// </summary>
        /// <returns></returns>
        public static string GetMacAddress()
        {
            return "";
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public static string GetBundleId()
        {
            return Usdk.GetUsdkId();
        }

        /// <summary>
        /// 获取路径下总空间大小(byte)
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static long GetTotalSpace(string path)
        {
            return DeviceUtilityIOSNative.GetStorageTotalSpaceIOS();
        }


        /// <summary>
        /// 获取路径下可以用空间大小(byte)
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static long GetAvailableSpace(string path)
        {
            return DeviceUtilityIOSNative.GetStorageAvaiableSpaceIOS();
            
        }

        /// <summary>
        /// 获取游戏应用的打开方式
        /// </summary>
        /// <returns>打开方式,0:ICON,1:通知</returns>
        public static ActivityStartType GetActivityStartFlag(){
            int startFlag = DeviceUtilityIOSNative.GetApplicationOpenFlag();
            switch(startFlag)
            {
                case 0:
                    return ActivityStartType.Application;

                case 1:
                    return ActivityStartType.Notice;

                default:
                    return ActivityStartType.Application;
            }
        }

        /// <summary>
        /// 复制内容到剪贴板
        /// </summary>
        /// <returns></returns>
        public static void CopyToClipboard(string content)
        {
            DeviceUtilityIOSNative.CopyText2ClipboardIOS(content);
        }

        /// <summary>
        /// 粘贴剪贴板内容到...
        /// </summary>
        /// <returns>复制的内容</returns>
        public static string PasteTextByClipboard()
        {
            return DeviceUtilityIOSNative.GetTextFromClipboardIOS();
        }
#endif
        
#if UNITY_IOS && !UNITY_EDITOR && !MANAGED_DEVICEINFO
        #region OnceDroidHangID

        private const string OnceDroidHangID_Key = "DroidHang_Once_ShuMeiID";

        public static bool EnableOnceDHIdForInstall { get; internal set; }

        /// <summary>
        /// 获取一次性的Id，这个Id每次重新安装都会变化，这个id的结构为：{数美Id}-{当前utc时间的ticks}
        /// 如果项目需要每次安装都是新账号，就可以使用此种id
        /// </summary>
        /// <returns>当前这次安装的id</returns>
        public static string GetOnceDroidHangIDForInstall()
        {
            string currentId = DHUnityUtil.PlayerPrefs.GetString(OnceDroidHangID_Key, "");
            if (string.IsNullOrEmpty(currentId))
            {
                string dhId = GetShuMeiDroidHangID();
                long currentTicks = DateTime.UtcNow.Ticks;
                currentId = $"{dhId}-{currentTicks}";

                DHUnityUtil.PlayerPrefs.SetString(OnceDroidHangID_Key, currentId);
                DHUnityUtil.PlayerPrefs.Save();
            }

            DHLog.Debug($"GetOnceDroidHangIDForInstall : {currentId}");

            return currentId;
        }

        internal static string GetShuMeiDroidHangIDInternal()
        {
            if (EnableOnceDHIdForInstall)
            {
                return GetOnceDroidHangIDForInstall();
            }

            return GetShuMeiDroidHangID();
        }

        /// <summary>
        /// 获取数美-卓杭id
        /// </summary>
        /// <returns></returns>
        public static string GetShuMeiDroidHangID()
        {
            //从本地缓存中获取，如果没有则才使用原生层函数获取
            string smid = string.Empty;
            smid = DHUnityUtil.PlayerPrefs.GetString("ShuMeiID");
            if (!string.IsNullOrEmpty(smid))
            {
                DHLog.Debug($"iOS smid is->{smid}");
                return smid;
            }
            return DeviceUtilityIOSNative.GetSMServerIdIOS();
        }
        #endregion
#endif
    }
}