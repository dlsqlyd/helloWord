using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace DHEditor.DHLogin
{
    [Serializable]
    public class IOSBuildSettings : ScriptableObject
    {
        [Serializable]
        public class BuildSetting
        {
            public string buildName;
            [Header("Basic")] public string bundleId;
            public bool isOrientationPortrait = true;
            public string appDisplayName;
            public string shuMeiAppId;
            public string shuMeiOrganization;
            public string shuMeiChannel;
            public string shuMeiPublicKey;

            [Header("Facebook")] public bool enableFB;
            public string facebookAppId;
            public string facebookDisplayName;

            [Header("SignWithAppleId")] public bool enableAppleId;

            [Header("Apple Pay")] public bool enableApplePay;

            //[Header("Google")] public bool enableGoogle;
        
            [Header("Firebase")] public bool enableFirebase;
        
            [Header("Appflyer")] public bool enableAppflyer;
            public string appsflyerDevKey;
            public string appleAppId;

            [Header("社区")] public bool enableCommunity;
            [Header("客服")] public bool enableAICS;
            [Header("远程通知")] public bool enableRemoteNotification;
            [Tooltip("通知证书是生产模式还是开发者模式")]
            public bool remoteNotificationDebugMode = false;

            [Header("ATT请求描述(如果配置了多语言，该描述将被多语言配置重载)")]
            public string iosAttRequestDesc = "ATT请求描述";
            public bool enableAutoAtt;
            
            [Header("iOS本地化文件存放目录")]
            public string nativeLocalizeDir = "NativeLocale/iOS";

            public bool enableBugly = false;
            public string buglyAppId;
            public string buglyAppKey;
            [Header("激活后调用MainThrowable会主动触发崩溃")]
            public bool debugBugly;

            public bool enableMobileLogin;
            [Header("易盾AppID用于手机号登陆")]
            public string yedunAppId;
        }

        public BuildSetting defaultBuildSetting;
        public List<BuildSetting> BuildSettings = new List<BuildSetting>();
    }
}