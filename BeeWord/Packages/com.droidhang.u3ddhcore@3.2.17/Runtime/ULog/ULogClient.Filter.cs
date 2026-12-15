using Cysharp.Threading.Tasks;
using DHFramework;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine.Networking;

namespace DH.Log
{
    public partial class ULogClient
    {
        private const string SandboxConfigPath = "https://bi-log-config.dhgames.com/log_config/switch_dev.json";
        private const string ProductionConfigPath = "https://bi-log-config.dhgames.com/log_config/switch_prd.json";

        private HashSet<string> ignoreEventCodes = new HashSet<string>();

        /// <summary>
        /// 必须在初始化完成后执行
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        private async UniTask RequestFilterConfig(bool sandbox)
        {
            string path = sandbox ? SandboxConfigPath : ProductionConfigPath;
            var webRequest = UnityWebRequest.Get(path);
            var op = await webRequest.SendWebRequest();
            var jsonData = op.downloadHandler.text;
            ignoreEventCodes.Clear();
            try
            {
                var configData = DHUtility.Json.ToObject<Dictionary<string,object>>(jsonData);
                if (!configData.TryGetValue(InitInfo.GameCd,out var data))
                {
                    return;
                }

                var codeFilterMap = data as Dictionary<string,object>;
                if(codeFilterMap == null)
                {
                    return;
                }

                foreach(var key in codeFilterMap)
                {
                    var bundleIds = key.Value as List<object>;
                    if(bundleIds == null)
                    {
                        continue;
                    }

                    foreach(var item in bundleIds)
                    {
                        if(item.ToString() == "*")
                        {
                            ignoreEventCodes.Add(key.Key);
                            break;
                        }

                        if(item.ToString() == InitInfo.BundleID)
                        {
                            ignoreEventCodes.Add(key.Key);
                            break;
                        }
                    }
                }

#if DH_DEBUG
                var stringBuilder = new StringBuilder();
                foreach(var key in ignoreEventCodes)
                {
                    stringBuilder.Append($" {key}");
                }

                UnityEngine.Debug.Log($"Current ignored event {stringBuilder}");
#endif
            }
            catch(Exception e)
            {
                UnityEngine.Debug.LogError(e);
            }
        }
    }
}
