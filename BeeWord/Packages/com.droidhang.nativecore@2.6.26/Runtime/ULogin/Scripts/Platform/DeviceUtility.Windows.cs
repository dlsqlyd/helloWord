using UnityEngine;
using System;
using DHFramework;
using System.Collections.Generic;
using DH.NativeCore;
using System.Globalization;
using System.IO;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using DH.Log;
using DH.QQGames.Manager;

namespace DH.NativeCore.Platform
{
    public partial class DeviceUtility
    {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR

        static DeviceUtility()
        {
            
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

        private static string GetGclidMd5()
        {
            var md5 = PlayerPrefs.GetString("GCLID", string.Empty);
            if (!string.IsNullOrEmpty(md5))
            {
                return md5;
            }
            
            var commandLineArgs = Environment .GetCommandLineArgs();
            for (int i = 0; i < commandLineArgs.Length; i++)
            {
                if (commandLineArgs[i].Contains("gclid="))
                {
                    md5 = Regex.Replace(commandLineArgs[i], "gclid=", "");
                    // 启动器在没有获取到gclid的情况下，会传入none字符串
                    if (md5 == "none")
                    {
                        md5 = string.Empty;
                    }
                }
            }

            if (!string.IsNullOrEmpty(md5))
            {
                PlayerPrefs.SetString("GCLID", md5);
                PlayerPrefs.Save();
            }

            return md5;
        }

        /// <summary>
        /// 返回当前平台
        /// </summary>
        /// <returns>android平台返回：ANDROID; ios平台返回：IOS windows平台返回:pc</returns>
        public static string GetPlatform()
        {
            return "PC";
        }

        /// <summary>
        /// 返回当前系统语言
        /// </summary>
        /// <returns></returns>
        public static string GetLanguage()
        {
            try
            {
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
            return "";
        }
        
        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetSystemMetrics(int nIndex);
        private static int SM_CXSCREEN = 0; //主屏幕分辨率宽度
        private static int SM_CYSCREEN = 1; //主屏幕分辨率高度
        
        /// <summary>
        /// 设备分辨率
        /// </summary>
        /// <returns></returns>
        public static string GetResolution()
        {
            return $"{GetSystemMetrics(SM_CXSCREEN)}*{GetSystemMetrics(SM_CYSCREEN)}";
        }
        
        /// <summary>
        /// 获取版本信息
        /// </summary>
        /// <returns></returns>
        public static string GetAppVersionName()
        {
            return Usdk.GetApplicationVersion();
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
            return "";
        }
        
        /// <summary>
        /// 获取网络运营商
        /// </summary>
        /// <returns></returns>
        public static string GetNetOperator()
        {
            return "wifi";
        }
        
        /// <summary>
        /// 获取联网方式
        /// 1:数据网络
        /// 2：wifi
        /// 3:有线网络
        /// </summary>
        /// <returns></returns>
        public static int GetNetworkType()
        {
            //如果是笔记本电脑需要判断是用的wifi还是有线网络
            return 3;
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
            return "";
        }
        
        /// <summary>
        ///  获取appflyerid,
        ///  在appflyer插件中实现
        /// </summary>
        /// <returns></returns>
        public static string GetAppflyerID()
        {
            return GetGclidMd5();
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
        
        //返回描述本地计算机上的网络接口的对象(网络接口也称为网络适配器)。
        public static NetworkInterface[] NetCardInfo()
        {
            return NetworkInterface.GetAllNetworkInterfaces();
        }

        ///<summary>
        /// 通过NetworkInterface读取网卡Mac
        ///</summary>
        ///<returns></returns>
        public static string GetMacByNetworkInterface()
        {
            NetworkInterface[] interfaces = NetworkInterface.GetAllNetworkInterfaces();
            foreach (NetworkInterface ni in interfaces)
            {
                return BitConverter.ToString(ni.GetPhysicalAddress().GetAddressBytes());
            }
            return "";
        }
        
        /// <summary>
        /// 获取mac地址
        /// </summary>
        /// <returns></returns>
        public static string GetMacAddress()
        {
            return GetMacByNetworkInterface();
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
            try
            {
                DriveInfo info = new DriveInfo(path);
                return info.TotalSize;
            }
            catch
            {
                // ignored
            }

            return long.MaxValue;
        }


        /// <summary>
        /// 获取路径下可以用空间大小(byte)
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        public static long GetAvailableSpace(string path)
        {
            try
            {
                DriveInfo info = new DriveInfo(path);
                return info.AvailableFreeSpace;
            }
            catch
            {
                // ignored
            }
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
        
        
        
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR && !MANAGED_DEVICEINFO
 #region OnceDroidHangID
        public const string CurrentDevAccountID_Key = "CurrentDevAccount_ID";
        private const string OnceDroidHangID_Key = "DroidHang_Once_ShuMeiID";
        
        public static bool EnableOnceDHIdForInstall { get; internal set; }

        /// <summary>
        /// 获取一次性的Id，这个Id每次重新安装都会变化，这个id的结构为：{数美Id}-{当前utc时间的ticks}
        /// 如果项目需要每次安装都是新账号，就可以使用此种id
        /// </summary>
        /// <returns>当前这次安装的id</returns>
        public static string GetOnceDroidHangIDForInstall()
        {
            string currentId = PlayerPrefs.GetString(OnceDroidHangID_Key, "");
            if (string.IsNullOrEmpty(currentId))
            {
                string dhId = GetShuMeiDroidHangID();
                long currentTicks = DateTime.UtcNow.Ticks;
                currentId = $"{dhId}-{currentTicks}";
                
                PlayerPrefs.SetString(OnceDroidHangID_Key, currentId);
                PlayerPrefs.Save();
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
            smid = PlayerPrefs.GetString("ShuMeiID");
            if (!string.IsNullOrEmpty(smid))
            {
                return smid;
            }

            var currentDHId = PlayerPrefs.GetString(CurrentDevAccountID_Key, "");
            if (!string.IsNullOrEmpty(currentDHId))
            {
                return currentDHId;
            }

            return DHUtility.Format("2DH{0}", SystemInfo.deviceUniqueIdentifier.Replace('-', 'D'));
        }
    #endregion
#endif
    }
}