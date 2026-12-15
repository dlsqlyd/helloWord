using DH.Config;
using UnityEngine;
using System;
using System.IO;
using Cysharp.Threading.Tasks;
using DH.Asset;
using DHFramework;

namespace SP.Framework
{
    public class ConfigLoader : ILoadConfigAdapter
    {
        public byte[] LoadConfigBytes(string configPath)
        {
#if UNITY_EDITOR
            var path = System.IO.Path.Combine("Assets/Scripts/Config/msgpack", configPath + ".bytes");
            var configFile = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>(path);

            if (!configFile)
            {
                throw new Exception($"{configPath} 的配置读取失败");
            }

            return configFile.bytes;
#else
            var configFile = ManagerCenter.ResMgr.LoadAssetSync<TextAsset>(configPath);

            if (!configFile)
            {
                throw new Exception($"{configPath} 的配置读取失败");
            }

            var bytes = configFile.bytes;
            ManagerCenter.ResMgr.Release(configFile);
            return bytes;
#endif
        }

        public string LoadConfigText(string configPath)
        {
#if UNITY_EDITOR
            var path = Path.Combine("Assets/Scripts/Config/json", configPath + ".json");
            var configFile = UnityEditor.AssetDatabase.LoadAssetAtPath<TextAsset>(path);

            if (!configFile)
            {
                throw new Exception($"{configPath} 的配置读取失败");
            }

            return configFile.text;
#else
            throw new Exception($"{configPath} 的配置读取失败 非editor模式下读取 msgpack");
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
#if UNITY_EDITOR
            return LoadConfigText(configPath);
#else
            throw new Exception($"{configPath} 的配置读取失败 非editor模式下读取 msgpack");
#endif
        }
    }
}