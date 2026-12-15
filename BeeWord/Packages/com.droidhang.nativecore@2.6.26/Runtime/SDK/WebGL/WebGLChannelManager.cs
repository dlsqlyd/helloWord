using System.Collections.Generic;
using System.IO;
using Cysharp.Threading.Tasks;
using DH.Foundations.Event;
using DHFramework;
using UnityEngine;
using UnityEngine.Scripting;

namespace DH.NativeCore.WebGL
{
    public sealed class WebGLChannelManager : Singleton<WebGLChannelManager>
    {
        /// <summary>
        /// 渠道参数
        /// </summary>
#if UNITY_WEBGL
        [Preserve]
#endif
        public class WebGLParameters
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
        /// 渠道基本信息,适用于WebGL平台
        /// </summary>
#if UNITY_WEBGL
        [Preserve]
#endif
        public class WebGLChannel : INativePlatformChannel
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

            public List<WebGLParameters> parameters = new List<WebGLParameters>();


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

        private readonly string channelConfigsFileName = "webgl_channel.json";
        
        private WebGLChannel channelConfigData;

        public async UniTask<bool> InitChannel(UsdkConfig config)
        {
            // 只再真机包时获取SDK参数
#if UNITY_WEBGL
            var loadResult = await LoadConfigFileContext();
            if (!loadResult || channelConfigData == null)
            {
                var isNull = channelConfigData == null ? "null" : "not null";
                DHLog.Error($"LoadConfigFileContext error: {loadResult.ToString()}, {isNull}");
                return false;
            }
            
            EventNativeHelper.nativeHelper?.SetupParams(channelConfigData, config);
#endif
            return true;
        }
        
        private async UniTask<bool> LoadConfigFileContext()
        {
            try
            {
                var filePath = Path.Combine(Application.streamingAssetsPath, channelConfigsFileName);
                var fileContent = await DHGameFileUtils.AsyncReadFileContent(filePath);
                if (string.IsNullOrEmpty(fileContent))
                {
                    return false;
                }
                
                DHLog.Debug($"jsonText->{fileContent}");
                channelConfigData = DHUtility.Json.ToObject<WebGLChannel>(fileContent);
                DHLog.Debug($"channelConfigData->{channelConfigData.version}");
            }
            catch (FileLoadException ex)
            {
                DHLog.Error($"配置文件无法读取，请找中台->{ex}");
                return false;
            }
            
            return true;
        }
        
    }
}