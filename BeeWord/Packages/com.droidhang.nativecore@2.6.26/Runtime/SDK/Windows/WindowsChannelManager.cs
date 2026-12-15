using DH.Foundations.Event;
using DH.NativeCore.QQGame;
using DHFramework;
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace DH.NativeCore.Windows
{
    /// <summary>
    /// 渠道参数
    /// </summary>
    public class WindowsParameters
    {
        public string custom_field;
        public string key;
        public string value;
        public bool hidden;
        public string type;
        public string label;
        public string desc;
        public string options;
    }

    /// <summary>
    /// 渠道基本信息,适用于Windows平台
    /// </summary>
    public class WindowsChannel : INativePlatformChannel
    {
        /// <summary>
        /// 环境
        /// </summary>
        public string ext;

        /// <summary>
        /// 版本号
        /// </summary>
        public string version;

        public string group;

        /// <summary>
        /// 渠道名称
        /// </summary>
        public string name;

        public List<WindowsParameters> parameters = new List<WindowsParameters>();


        public string GetValueByKey(string key)
        {
            var value = string.Empty;
            parameters.ForEach(item =>
            {
                if (item.key.Equals(key))
                {
                    value = item.value;
                }
            });
            return value;
        }
    }

    public class EnumDescriptionAttribute : Attribute
    {
        private string _value;

        public EnumDescriptionAttribute(string value)
        {
            _value = value;
        }

        public string Value
        {
            get => _value;
        }
    }

    /// <summary>
    /// Windows渠道管理类
    /// </summary>
    public class WindowsChannelManager : Singleton<WindowsChannelManager>
    {
        private readonly string channelConfigsFileName = "windows_channel.json";

        [Flags]
        public enum Channel
        {
            [EnumDescription("official")] official = 1 << 0,
            [EnumDescription("qqGames")] qqGames = 1 << 1,
        }

        public Channel channel { get; private set; }

        private WindowsChannel channelConfigData;

        public void InitChannel(UsdkConfig config)
        {
            // 只再真机包时获取SDK参数
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            LoadConfigFileContext();

#if UNITY_EDITOR_WIN
            if (channelConfigData == null)
            {
                return;
            }
#endif

            //区分渠道
            var channelName = GetCurrentChannelName();
            var channelEnum = Enum.Parse(typeof(Channel), channelName);
            channel = channelEnum is Channel ? (Channel) channelEnum : (Channel) 0;
            DHLog.Debug($"[{nameof(WindowsChannelManager)}] {nameof(InitChannel)} channel->{channel}");

            switch (channel)
            {
                case Channel.official:
                    EventNativeHelper.nativeHelper?.SetupParams(channelConfigData,config);
                    break;
                case Channel.qqGames:
                    InitQqGamesChannel(config);
                    break;
            }
#endif
        }

        internal IPayStore CreatePayController()
        {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN && !UNITY_WEBGL
            IPayStore payController = EventNativeHelper.nativeHelper?.CreatePayController();
            switch (channel)
            {
                case Channel.qqGames:
                    payController = QQGamesPayController.Instance;
                    break;
            }
            return payController;
#else
            throw new NotImplementedException("Only support windows standlone");
#endif

        }

        private void InitQqGamesChannel(UsdkConfig config)
        {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR_WIN
            //打开游戏进程需要30s内连接游戏大厅
            int.TryParse(GetValueByKey("gameId"), out DH.QQGames.Manager.QQGamesManager.Instance.GameId);
            int.TryParse(GetValueByKey("appId"), out DH.QQGames.Manager.QQGamesManager.Instance.AppId);
            DH.QQGames.Manager.QQGamesManager.Instance.GameCode = config.gameCode;
            DH.QQGames.Manager.QQGamesManager.Instance.Initialization();
#endif

        }


        private void LoadConfigFileContext()
        {
            try
            {
                var filePath = Path.Combine(Application.streamingAssetsPath, channelConfigsFileName);
                if (!File.Exists(filePath))
                {
                    // 方便后续Editor进行测试，忽略项目组Editor模式下未放置配置文件的错误
#if UNITY_EDITOR_WIN
                    return;
#endif

                    throw new IOException(
                        $"{nameof(WindowsChannelManager)} {nameof(LoadConfigFileContext)} 配置文件不存在，请联系中台");
                }

                var fileContent = DHGameFileUtils.SyncReadFileContent(filePath);
                DHLog.Debug($"jsonText->{fileContent}");
                channelConfigData = DHUtility.Json.ToObject<WindowsChannel>(fileContent); 
                return;
            }
            catch (FileLoadException ex)
            {
                DHLog.Error($"配置文件无法读取，请找中台->{ex}");
            }

            return;
        }

        public string GetCurrentChannelName()
        {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            if (channelConfigData == null)
            {
                DHLog.Debug(
                    $"[{nameof(WindowsChannelManager)}] {nameof(GetCurrentChannelName)} Not Exists this object");
                return string.Empty;
            }

            return channelConfigData.name;
#else
            throw new NotImplementedException("Only support windows standlone");
#endif
        }

        public WindowsChannel LoadChannelConfigFile(string channelName)
        {
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR_WIN
            if (channelConfigData.name.Equals(channelName))
            {
                return channelConfigData;
            }

            return null;
#else
            throw new NotImplementedException("Only support windows standlone");
#endif
        }

        private string GetValueByKey(string key)
        {
            var value = string.Empty;
            channelConfigData.parameters.ForEach(item =>
            {
                if (item.key.Equals(key))
                {
                    value = item.value;
                }
            });
            return value;
        }
    }
}