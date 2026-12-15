#if DH_CONFIG_EXAMPLE
using System;
using DH.Asset;
using UnityEngine;

namespace DH.Config.Editor.UnitTest
{
    public class AssetsConfigLoader : DH.Config.ILoadConfigAdapter
    {
        public byte[] LoadConfigBytes(string configPath)
        {
            TextAsset configFile = AssetsManager.LoadAssetSync<TextAsset>(configPath);

            if (!configFile)
            {
                throw new Exception($"{configPath} 的配置读取失败");
            }

            return configFile.bytes;
        }

        public string LoadConfigText(string configPath)
        {
            TextAsset configFile = AssetsManager.LoadAssetSync<TextAsset>(configPath);

            if (!configFile)
            {
                throw new Exception($"{configPath} 的配置读取失败");
            }

            return configFile.text;
        }
    }
}
#endif
