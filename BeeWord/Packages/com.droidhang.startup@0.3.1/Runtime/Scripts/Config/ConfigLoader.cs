using DH.Config;
using UnityEngine;
using System;
using System.IO;
using Cysharp.Threading.Tasks;
using DH.Asset;

namespace DH.Launch
{
    public class ConfigLoader : ILoadConfigAdapter
    {
        public byte[] LoadConfigBytes(string configPath)
        {
            TextAsset configFile = AssetsManager.LoadAssetSync<TextAsset>(configPath);

            if (!configFile)
            {
                throw new Exception($"{configPath} 的配置读取失败");
            }

            var bytes = configFile.bytes;
            AssetsManager.Release(configFile);

            return bytes;
        }

        public string LoadConfigText(string configPath)
        {
#if UNITY_EDITOR
            var path = System.IO.Path.Combine("Assets/Scripts/Config/json", configPath + ".json");
            var configFile = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>(path);

            if (!configFile)
            {
                throw new Exception($"{configPath} 的配置读取失败");
            }

            return configFile.text;
#else
            throw new Exception($"{configPath} 的配置读取失败 非editor模式下读取bson");
#endif
        }

        public async UniTask<byte[]> LoadConfigBytesAsync(string configPath)
        {
            TextAsset configFile = await AssetsManager.LoadAssetAsync<TextAsset>(configPath);
            if (!configFile)
            {
                throw new Exception($"{configPath} 的配置读取失败");
            }
            
            var bytes = configFile.bytes;
            AssetsManager.Release(configFile);

            return bytes;
        }

        public async UniTask<string> LoadConfigTextAsync(string configPath)
        {
            TextAsset configFile = await AssetsManager.LoadAssetAsync<TextAsset>(configPath);

            if (!configFile)
            {
                throw new Exception($"{configPath} 的配置读取失败");
            }

            var text = configFile.text;
            AssetsManager.Release(configFile);
            
            return text;
        }
    }
}