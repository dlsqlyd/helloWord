using UnityEngine;
using System;
using System.Collections.Generic;
using DH.NativeCore;
using DH.Log;
using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("DH.WindowsSDK")]
[assembly: InternalsVisibleTo("DH.MiniGame")]
namespace DH.NativeCore.Platform
{
    public partial class DeviceUtility
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        // 传入类的完整包名
        private static readonly AndroidJavaClass androidJavaClass;

        static DeviceUtility()
        {
            androidJavaClass =
 new AndroidJavaClass("com.dh.usdk.interactive.unity.DeviceUtilForUnity");
        }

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
            return androidJavaClass.CallStatic<string>("getPlatFrom");
        }

        /// <summary>
        /// 返回当前系统语言
        /// </summary>
        /// <returns></returns>
        public static string GetLanguage()
        {
            return androidJavaClass.CallStatic<string>("getSystemLanguage");
        }
        
        /// <summary>
        /// 获取idfv
        /// </summary>
        /// <returns></returns>
        public static string GetIDFV()
        {
            return androidJavaClass.CallStatic<string>("getIDfv");
        }

        /// <summary>
        /// ios 的idfa
        /// </summary>
        /// <returns></returns>
        public static string GetIDFAI()
        {
            return "";
        }

        /// <summary>
        /// 获取ip
        /// </summary>
        /// <returns></returns>
        public static string GetDeviceIP()
        {
            return androidJavaClass.CallStatic<string>("getDeviceIP");
        }
        
        /// <summary>
        /// 设备分辨率
        /// </summary>
        /// <returns></returns>
        public static string GetResolution()
        {
            return androidJavaClass.CallStatic<string>("getResolution");
        }
        
        /// <summary>
        /// 获取版本信息
        /// </summary>
        /// <returns></returns>
        public static string GetAppVersionName()
        {
            return androidJavaClass.CallStatic<string>("getAppVersionName");
        }
        
        /// <summary>
        /// 获取操作系统
        /// </summary>
        /// <returns></returns>
        public static string GetOS()
        {
            return androidJavaClass.CallStatic<string>("getOS");
        }
        
        /// <summary>
        /// 获取设备名字
        /// </summary>
        /// <returns></returns>
        public static string GetDeviceName()
        {
            return androidJavaClass.CallStatic<string>("getDeviceName");
        }
        
        /// <summary>
        /// 获取设备型号
        /// </summary>
        /// <returns></returns>
        public static string GetDeviceModel()
        {
            return androidJavaClass.CallStatic<string>("getDeviceModel");
        }
        
        /// <summary>
        /// 获取Google device token;
        /// device_token用的firebase里面的fcm id;
        /// 再fcm插件中实现了
        /// </summary>
        /// <returns></returns>
        public static string GetGoogleDeviceToken()
        {
            return androidJavaClass.CallStatic<string>("getGoogleDeviceToken");
        }
        
        /// <summary>
        /// 获取网络运营商
        /// </summary>
        /// <returns></returns>
        public static string GetNetOperator()
        {
            return androidJavaClass.CallStatic<string>("getNetOperator");
        }
        
        /// <summary>
        /// 获取联网方式
        /// 1:数据网络
        /// 2：wifi
        /// </summary>
        /// <returns></returns>
        public static int GetNetworkType()
        {
            return androidJavaClass.CallStatic<int>("getNetworkType");
        }
        
        /// <summary>
        /// 获取imei
        /// </summary>
        /// <returns></returns>
        public static string GetIMEI()
        {
            return androidJavaClass.CallStatic<string>("getIMEI");
        }
        
        /// <summary>
        /// 获取 androidid
        /// </summary>
        /// <returns></returns>
        public static string GetAndroidId()
        {
            return androidJavaClass.CallStatic<string>("getAndroidId");
        }
        
        /// <summary>
        /// 获取国家ISO
        /// </summary>
        /// <returns></returns>
        public static string GetCountry()
        {
            return androidJavaClass.CallStatic<string>("getCountry");
        }
        
        /// <summary>
        /// 获取Google广告id
        /// 再google登陆插件里面实现了
        /// </summary>
        /// <returns></returns>
        public static string GetGoogleAdvertisingID()
        {
            return androidJavaClass.CallStatic<string>("getGoogleAdvertisingID");
        }
        
        /// <summary>
        ///  获取appflyerid,
        ///  在appflyer插件中实现
        /// </summary>
        /// <returns></returns>
        public static string GetAppflyerID()
        {
            return androidJavaClass.CallStatic<string>("getAppflyerID");
        }

        /// <summary>
        /// appsflyer 使用的广告id
        /// </summary>
        /// <returns></returns>
        public static string GetAppflyerADID()
        {
            return androidJavaClass.CallStatic<string>("getAppflyerADID");
        }
        
        /// <summary>
        /// 获取OAID
        /// </summary>
        /// <returns></returns>
        public static string GetOAID()
        {
            return androidJavaClass.CallStatic<string>("getOAId");
        }
        
        /// <summary>
        /// 获取mac地址
        /// </summary>
        /// <returns></returns>
        public static string GetMacAddress()
        {
            return androidJavaClass.CallStatic<string>("getMacAddress");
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
            return androidJavaClass.CallStatic<long>("getTotalSpace", path);
        }


        /// <summary>
        /// 获取路径下可以用空间大小(byte)
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static long GetAvailableSpace(string path)
        {
            return androidJavaClass.CallStatic<long>("getAvaiableSpace", path);
        }

        /// <summary>
        /// 获取游戏应用的打开方式
        /// </summary>
        /// <returns>打开方式,0:ICON,1:通知</returns>
        public static ActivityStartType GetActivityStartFlag(){
            int startFlag = androidJavaClass.CallStatic<int>("nativeActivityStartFlag");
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
            androidJavaClass.CallStatic("setContentToClipboard",content);
        }

        /// <summary>
        /// 粘贴剪贴板内容到...
        /// </summary>
        /// <returns>复制的内容</returns>
        public static string PasteTextByClipboard()
        {
            return androidJavaClass.CallStatic<string>("getContentFromClipboard");
        }
#endif
#if UNITY_ANDROID && !UNITY_EDITOR && !MANAGED_DEVICEINFO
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
                Debug.Log($"Android smid is->{smid}");
                return smid;
            }
            return androidJavaClass.CallStatic<string>("getShuMeiDroidHangID");
        }
    #endregion
#endif
    }
}