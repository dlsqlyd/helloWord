using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using DH.NativeCore;
using DH.Log;
using DHFramework;

namespace DH.NativeCore.Platform
{
    public partial class DeviceUtility
    { 
#if UNITY_EDITOR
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
            deviceInfo.app_version = Usdk.GetApplicationVersion();
            deviceInfo.oaid = GetOAID();
        }

        public static void SetUlogClientUserInfo()
        {
            UserInfo userInfo = new UserInfo();
            userInfo.bundle_id = GetBundleId();
            userInfo.platform = GetPlatform();
            Log.ULogClient.Instance.SetUserInfo(userInfo);
        }

        /// <summary>
        /// 返回当前平台
        /// </summary>
        /// <returns>android平台返回：ANDROID; ios平台返回：IOS</returns>
        public static string GetPlatform()
        {
            if (deviceTestInfoDic.TryGetValue("platform", out var itemValue))
            {
                return itemValue.ToString();
            }
#if UNITY_IOS
            return "IOS";
#elif UNITY_STANDALONE_WIN
            return "PC";
#else
            return "ANDROID";
#endif
        }

        /// <summary>
        /// 返回当前系统语言，格式: zh_CN
        /// </summary>
        /// <returns></returns>
        public static string GetLanguage()
        {
            try
            {
#if UNITY_EDITOR_OSX
                return "zh_CN";
#endif
                return CultureInfo.CurrentCulture.Name.Replace("-","_");
            }
            catch
            {
                // ignored
            }

            return "zh_CN";
        }

        /// <summary>
        /// 获取idfv
        /// </summary>
        /// <returns></returns>
        public static string GetIDFV()
        {
            if (deviceTestInfoDic.TryGetValue("idfv", out var itemValue))
            {
                return itemValue.ToString();
            }

            return "";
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
            if (deviceTestInfoDic.TryGetValue("ip", out var itemValue))
            {
                return itemValue.ToString();
            }

            return "";
        }

        /// <summary>
        /// 设备分辨率
        /// </summary>
        /// <returns></returns>
        public static string GetResolution()
        {
            if (deviceTestInfoDic.TryGetValue("resolution", out var itemValue))
            {
                return itemValue.ToString();
            }

            return "";
        }

        /// <summary>
        /// 获取版本信息
        /// </summary>
        /// <returns></returns>
        public static string GetAppVersionName()
        {
            if (deviceTestInfoDic.TryGetValue("app_version", out var itemValue))
            {
                return itemValue.ToString();
            }

            return Application.version;
        }

        /// <summary>
        /// 获取操作系统
        /// </summary>
        /// <returns></returns>
        public static string GetOS()
        {
            if (deviceTestInfoDic.TryGetValue("os_version", out var itemValue))
            {
                return itemValue.ToString();
            }

            return SystemInfo.operatingSystem;
        }

        /// <summary>
        /// 获取设备名字
        /// </summary>
        /// <returns></returns>
        public static string GetDeviceName()
        {
            if (deviceTestInfoDic.TryGetValue("dvice_name", out var itemValue))
            {
                return itemValue.ToString();
            }

            return SystemInfo.deviceName;
        }

        /// <summary>
        /// 获取设备型号
        /// </summary>
        /// <returns></returns>
        public static string GetDeviceModel()
        {
            if (deviceTestInfoDic.TryGetValue("device_model", out var itemValue))
            {
                return itemValue.ToString();
            }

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
            if (deviceTestInfoDic.TryGetValue("device_token", out var itemValue))
            {
                return itemValue.ToString();
            }

            return "";
        }

        /// <summary>
        /// 获取网络运营商
        /// </summary>
        /// <returns></returns>
        public static string GetNetOperator()
        {
            if (deviceTestInfoDic.TryGetValue("NetOperator", out var itemValue))
            {
                return itemValue.ToString();
            }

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
            if (deviceTestInfoDic.TryGetValue("network_type", out var itemValue))
            {
                return int.Parse(itemValue.ToString());
            }

            return 2;
        }

        /// <summary>
        /// 获取imei
        /// </summary>
        /// <returns></returns>
        public static string GetIMEI()
        {
            if (deviceTestInfoDic.TryGetValue("imei", out var itemValue))
            {
                return itemValue.ToString();
            }

            return "";
        }

        /// <summary>
        /// 获取 androidid
        /// </summary>
        /// <returns></returns>
        public static string GetAndroidId()
        {
            if (deviceTestInfoDic.TryGetValue("android_id", out var itemValue))
            {
                return itemValue.ToString();
            }

            return "";
        }

        /// <summary>
        /// 获取国家ISO
        /// </summary>
        /// <returns></returns>
        public static string GetCountry()
        {
            if (deviceTestInfoDic.TryGetValue("country", out var itemValue))
            {
                return itemValue.ToString();
            }

            try
            {
                var culture = CultureInfo.CurrentCulture.Name;
                return culture.Split('-')[1];
            }
            catch
            {
                // ignored
            }

            return "CN";
        }

        /// <summary>
        /// 获取Google广告id
        /// 再google登陆插件里面实现了
        /// </summary>
        /// <returns></returns>
        public static string GetGoogleAdvertisingID()
        {
            if (deviceTestInfoDic.TryGetValue("adid", out var itemValue))
            {
                return itemValue.ToString();
            }

            return "";
        }

        /// <summary>
        ///  获取appflyerid,
        ///  在appflyer插件中实现
        /// </summary>
        /// <returns></returns>
        public static string GetAppflyerID()
        {
            if (deviceTestInfoDic.TryGetValue("appsflyer_id", out var itemValue))
            {
                return itemValue.ToString();
            }

            return "";
        }

        /// <summary>
        /// appsflyer 使用的广告id
        /// </summary>
        /// <returns></returns>
        public static string GetAppflyerADID()
        {
            if (deviceTestInfoDic.TryGetValue("advertising_id", out var itemValue))
            {
                return itemValue.ToString();
            }

            return "";
        }

        /// <summary>
        /// 获取OAID
        /// </summary>
        /// <returns></returns>
        public static string GetOAID()
        {
            if (deviceTestInfoDic.TryGetValue("reserved_2", out var itemValue))
            {
                return itemValue.ToString();
            }

            return "";
        }

        /// <summary>
        /// 获取mac地址
        /// </summary>
        /// <returns></returns>
        public static string GetMacAddress()
        {
            if (deviceTestInfoDic.TryGetValue("mac_address", out var itemValue))
            {
                return itemValue.ToString();
            }

            return "";
        }

        public static string GetBundleId()
        {
            if (deviceTestInfoDic.TryGetValue("bundle_id", out var itemValue))
            {
                return itemValue.ToString();
            }

            return Usdk.GetUsdkId();
        }

        /// <summary>
        /// 获取路径下总空间大小(byte)
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static long GetTotalSpace(string path)
        {
#if UNITY_EDITOR || UNITY_STANDALONE_OSX || UNITY_STANDALONE_WIN
            try
            {
                DriveInfo info = new DriveInfo(path);
                return info.TotalSize;
            }
            catch
            {
                // ignored
            }
#endif

            return long.MaxValue;
        }


        /// <summary>
        /// 获取路径下可以用空间大小(byte)
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static long GetAvailableSpace(string path)
        {
#if UNITY_EDITOR || UNITY_STANDALONE_OSX || UNITY_STANDALONE_WIN
            try
            {
                DriveInfo info = new DriveInfo(path);
                return info.AvailableFreeSpace;
            }
            catch
            {
                // ignored
            }
#endif
            return long.MaxValue;
        }

        /// <summary>
        /// 获取游戏应用的打开方式
        /// </summary>
        /// <returns>打开方式,0:ICON,1:通知</returns>
        public static ActivityStartType GetActivityStartFlag()
        {
            return ActivityStartType.Application;
        }

        /// <summary>
        /// 复制内容到剪贴板
        /// </summary>
        /// <returns></returns>
        public static void CopyToClipboard(string content)
        {
            TextEditor textEditor = new TextEditor();
            textEditor.text = content;
            textEditor.OnFocus();
            textEditor.Copy();
        }

        /// <summary>
        /// 粘贴剪贴板内容到...
        /// </summary>
        /// <returns>复制的内容</returns>
        public static string PasteTextByClipboard()
        {
            string str = string.Empty;
            TextEditor textEditor = new TextEditor();
            textEditor.Paste();
            str = textEditor.text;

            return str;
        }
#endif

#if MANAGED_DEVICEINFO || UNITY_EDITOR || WECHAT_MINI || UNITY_WEBGL

        #region OnceDroidHangID

        public const string CurrentDevAccountID_Key = "CurrentDevAccount_ID";
        internal const string OnceDroidHangID_Key = "DroidHang_Once_ShuMeiID";
        /// <summary>
        /// 测试信息填充类，测试时使用，项目不要使用
        /// </summary>
        public static Dictionary<string, object> deviceTestInfoDic =
            new Dictionary<string, object>();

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
                string ticks = $"-{currentTicks}";
                currentId = $"{dhId}-{currentTicks}";

                DHUnityUtil.PlayerPrefs.SetString(OnceDroidHangID_Key, ticks);
                DHUnityUtil.PlayerPrefs.Save();
            }
            else if (currentId.Length > 0 && currentId[0] == '-')
            {
                currentId = DHUtility.Format("{0}{1}", GetShuMeiDroidHangID(), currentId);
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
        /// 获取数美-卓杭id，每个设备一个id，再次安装后也不会变化；sdk 3.0.6版本以后数美id每次启动会变化
        /// 注意和 GetOnceDroidHangID() 进行区分
        /// 
        /// ！！！注意，设备唯一性对于WebGL不适用，因为SystemInfo.deviceUniqueIdentifier返回空值！！！
        /// 
        /// </summary>
        /// <returns></returns>
        public static string GetShuMeiDroidHangID()
        {
            if (deviceTestInfoDic.TryGetValue("dhid", out var itemValue))
            {
                return itemValue.ToString();
            }

            //从本地缓存中获取，如果没有则才使用原生层函数获取
            string smid = string.Empty;
            smid = DHUnityUtil.PlayerPrefs.GetString("ShuMeiID");
            if (!string.IsNullOrEmpty(smid))
            {
                return smid;
            }

            var currentDHId = DHUnityUtil.PlayerPrefs.GetString(CurrentDevAccountID_Key, "");
            if (!string.IsNullOrEmpty(currentDHId))
            {
                return currentDHId;
            }

#if (WECHAT_MINI || UNITY_WEBGL) && !UNITY_EDITOR
            return DHUtility.Format("2DH{0}", Guid.NewGuid().ToString().Replace('-', 'D'));
#else
            return DHUtility.Format("2DH{0}", SystemInfo.deviceUniqueIdentifier.Replace('-', 'D'));
#endif
        }

        #endregion

#endif
    }
}