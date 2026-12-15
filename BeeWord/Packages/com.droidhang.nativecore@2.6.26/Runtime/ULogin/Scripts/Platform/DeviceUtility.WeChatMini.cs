using System;
using DH.Log;
using UnityEngine;

namespace DH.NativeCore.Platform
{
    public partial class DeviceUtility
    {
#if WECHAT_MINI && !UNITY_EDITOR && UNITY_WEBGL

        public static IDeviceUtility CurDevice { get; set; }

        /// <summary>
        /// 设置UlogClient模块的设备信息
        /// </summary>
        public static void SetUlogClientDeviceInfo(ref DeviceInfo deviceInfo)
        {
            deviceInfo.adid = GetGoogleAdvertisingID();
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
            return CurDevice.GetPlatform();
        }

        /// <summary>
        /// 返回当前系统语言
        /// </summary>
        /// <returns></returns>
        public static string GetLanguage()
        {
            return CurDevice.GetLanguage();
        }
        
        /// <summary>
        /// 获取idfv
        /// </summary>
        /// <returns></returns>
        public static string GetIDFV()
        {
            return CurDevice.GetIDFV();
        }

        /// <summary>
        /// ios 的idfa
        /// </summary>
        /// <returns></returns>
        public static string GetIDFAI()
        {
            return CurDevice.GetIDFAI();
        }

        /// <summary>
        /// 获取ip
        /// </summary>
        /// <returns></returns>
        public static string GetDeviceIP()
        {
            return CurDevice.GetDeviceIP();
        }
        
        /// <summary>
        /// 设备分辨率
        /// </summary>
        /// <returns></returns>
        public static string GetResolution()
        {
            return CurDevice.GetResolution();
        }
        
        /// <summary>
        /// 获取版本信息
        /// </summary>
        /// <returns></returns>
        public static string GetAppVersionName()
        {
            return CurDevice.GetAppVersionName();
        }
        
        /// <summary>
        /// 获取操作系统
        /// </summary>
        /// <returns></returns>
        public static string GetOS()
        {
            return CurDevice.GetOS();
        }
        
        /// <summary>
        /// 获取设备名字
        /// </summary>
        /// <returns></returns>
        public static string GetDeviceName()
        {
            return CurDevice.GetDeviceName();
        }
        
        /// <summary>
        /// 获取设备型号
        /// </summary>
        /// <returns></returns>
        public static string GetDeviceModel()
        {
            return CurDevice.GetDeviceModel();
        }
        
        /// <summary>
        /// 获取Google device token;
        /// device_token用的firebase里面的fcm id;
        /// 再fcm插件中实现了
        /// </summary>
        /// <returns></returns>
        public static string GetGoogleDeviceToken()
        {
            return CurDevice.GetGoogleDeviceToken();
        }
        
        /// <summary>
        /// 获取网络运营商
        /// </summary>
        /// <returns></returns>
        public static string GetNetOperator()
        {
            return CurDevice.GetNetOperator();
        }
        
        /// <summary>
        /// 获取联网方式
        /// 1:数据网络
        /// 2：wifi
        /// </summary>
        /// <returns></returns>
        public static int GetNetworkType()
        {
            return CurDevice.GetNetworkType();
        }
        
        /// <summary>
        /// 获取imei
        /// </summary>
        /// <returns></returns>
        public static string GetIMEI()
        {
            return CurDevice.GetIMEI();
        }
        
        /// <summary>
        /// 获取 androidid
        /// </summary>
        /// <returns></returns>
        public static string GetAndroidId()
        {
            return CurDevice.GetAndroidId();
        }
        
        /// <summary>
        /// 获取国家ISO
        /// </summary>
        /// <returns></returns>
        public static string GetCountry()
        {
            return CurDevice.GetCountry();
        }
        
        /// <summary>
        /// 获取Google广告id
        /// 再google登陆插件里面实现了
        /// </summary>
        /// <returns></returns>
        public static string GetGoogleAdvertisingID()
        {
            return CurDevice.GetGoogleAdvertisingID();
        }
        
        /// <summary>
        ///  获取appflyerid,
        ///  在appflyer插件中实现
        /// </summary>
        /// <returns></returns>
        public static string GetAppflyerID()
        {
            return CurDevice.GetAppflyerID();
        }

        /// <summary>
        /// appsflyer 使用的广告id
        /// </summary>
        /// <returns></returns>
        public static string GetAppflyerADID()
        {
            return CurDevice.GetAppflyerADID();
        }
        
        /// <summary>
        /// 获取OAID
        /// </summary>
        /// <returns></returns>
        public static string GetOAID()
        {
            return CurDevice.GetOAID();
        }
        
        /// <summary>
        /// 获取mac地址
        /// </summary>
        /// <returns></returns>
        public static string GetMacAddress()
        {
            return CurDevice.GetMacAddress();
        }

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
            return GetTotalSpace(path);
        }


        /// <summary>
        /// 获取路径下可以用空间大小(byte)
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static long GetAvailableSpace(string path)
        {
            return CurDevice.GetAvailableSpace(path);
        }

        /// <summary>
        /// 获取游戏应用的打开方式
        /// </summary>
        /// <returns>打开方式,0:ICON,1:通知</returns>
        public static ActivityStartType GetActivityStartFlag()
        {
            return CurDevice.GetActivityStartFlag();
        }

        /// <summary>
        /// 复制内容到剪贴板
        /// </summary>
        /// <returns></returns>
        public static void CopyToClipboard(string content)
        {
            CurDevice.CopyToClipboard(content);
        }

        /// <summary>
        /// 粘贴剪贴板内容到...
        /// </summary>
        /// <returns>复制的内容</returns>
        public static string PasteTextByClipboard()
        {
            return CurDevice.PasteTextByClipboard();
        }
#endif
    }
    
    
    public interface IDeviceUtility
    {
        /// <summary>
        /// 返回当前平台
        /// </summary>
        /// <returns>android平台返回：ANDROID; ios平台返回：IOS</returns>
        string GetPlatform();

        /// <summary>
        /// 返回当前系统语言
        /// </summary>
        /// <returns></returns>
        string GetLanguage();

        /// <summary>
        /// 获取idfv
        /// </summary>
        /// <returns></returns>
        string GetIDFV();

        /// <summary>
        /// ios 的idfa
        /// </summary>
        /// <returns></returns>
        string GetIDFAI();

        /// <summary>
        /// 获取ip
        /// </summary>
        /// <returns></returns>
        string GetDeviceIP();

        /// <summary>
        /// 设备分辨率
        /// </summary>
        /// <returns></returns>
        string GetResolution();

        /// <summary>
        /// 获取版本信息
        /// </summary>
        /// <returns></returns>
        string GetAppVersionName();

        /// <summary>
        /// 获取操作系统
        /// </summary>
        /// <returns></returns>
        string GetOS();

        /// <summary>
        /// 获取设备名字
        /// </summary>
        /// <returns></returns>
        string GetDeviceName();

        /// <summary>
        /// 获取设备型号
        /// </summary>
        /// <returns></returns>
        string GetDeviceModel();

        /// <summary>
        /// 获取Google device token;
        /// device_token用的firebase里面的fcm id;
        /// 再fcm插件中实现了
        /// </summary>
        /// <returns></returns>
        string GetGoogleDeviceToken();

        /// <summary>
        /// 获取网络运营商
        /// </summary>
        /// <returns></returns>
        string GetNetOperator();

        /// <summary>
        /// 获取联网方式
        /// 1:数据网络
        /// 2：wifi
        /// </summary>
        /// <returns></returns>
        int GetNetworkType();

        /// <summary>
        /// 获取imei
        /// </summary>
        /// <returns></returns>
        string GetIMEI();

        /// <summary>
        /// 获取 androidid
        /// </summary>
        /// <returns></returns>
        string GetAndroidId();

        /// <summary>
        /// 获取国家ISO
        /// </summary>
        /// <returns></returns>
        string GetCountry();

        /// <summary>
        /// 获取Google广告id
        /// 再google登陆插件里面实现了
        /// </summary>
        /// <returns></returns>
        string GetGoogleAdvertisingID();

        /// <summary>
        ///  获取appflyerid,
        ///  在appflyer插件中实现
        /// </summary>
        /// <returns></returns>
        string GetAppflyerID();

        /// <summary>
        /// appsflyer 使用的广告id
        /// </summary>
        /// <returns></returns>
        string GetAppflyerADID();

        /// <summary>
        /// 获取OAID
        /// </summary>
        /// <returns></returns>
        string GetOAID();

        /// <summary>
        /// 获取mac地址
        /// </summary>
        /// <returns></returns>
        string GetMacAddress();

        /// <summary>
        /// 获取路径下总空间大小(byte)
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        long GetTotalSpace(string path);


        /// <summary>
        /// 获取路径下可以用空间大小(byte)
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        long GetAvailableSpace(string path);

        /// <summary>
        /// 获取游戏应用的打开方式
        /// </summary>
        /// <returns>打开方式,0:ICON,1:通知</returns>
        ActivityStartType GetActivityStartFlag();

        /// <summary>
        /// 复制内容到剪贴板
        /// </summary>
        /// <returns></returns>
        void CopyToClipboard(string content);

        /// <summary>
        /// 粘贴剪贴板内容到...
        /// </summary>
        /// <returns>复制的内容</returns>
        string PasteTextByClipboard();

    }
    
}