using System;
using System.IO;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Bson;

namespace DH.Config
{
    public static partial class DataTableManager
    {
        private static async UniTaskVoid LoadTableWithCallback<T>(string configPath, Action<DataTable<T>> callback)
            where T : new()
        {
            var result = await LoadTableAsync<T>(configPath);
            callback?.Invoke(result);
        }

        public static async UniTask<DataTable<T>> LoadTableAsync<T>(string configPath) where T : new()
        {
            if (ConfigLoader == null)
            {
                throw new Exception("请先调用 DataTableManager.SetLoadAdapter 设置加载配置的Loader");
            }
            
            DataTable<T> dataContainer = null;
            try
            {
                if (CurSerializerType == SerializerType.Bson)
                {
                    var bytes = await ConfigLoader.LoadConfigBytesAsync(configPath);
                    if (bytes == null)
                    {
                        throw new Exception($"{configPath} 的配置读取失败");
                    }
                    
                    using (var stream = new MemoryStream(bytes))
                    {
                        using (var reader = new BsonReader(stream))
                        {
                            dataContainer = Serializer.Deserialize<DataTable<T>>(reader);
                        }
                        
                    }
                }
                else if (CurSerializerType == SerializerType.MsgPack)
                {
                    
#if !UNITY_2020_2_OR_NEWER

                    throw new NotImplementedException($"MsgPack 序列化，支支持Unity2020.2以上版本");

#else
                    var bytes = await ConfigLoader.LoadConfigBytesAsync(configPath);
                    if (bytes == null)
                    {
                        throw new Exception($"{configPath} 的配置读取失败");
                    }
                    
                    dataContainer = MessagePack.MessagePackSerializer.Deserialize<DataTable<T>>(bytes);
#endif
                }
                else
                {
                    var jsonStr = await ConfigLoader.LoadConfigTextAsync(configPath);
                    
                    if (string.IsNullOrEmpty(jsonStr))
                    {
                        throw new Exception($"{configPath} 的配置读取失败");
                    }
                    
                    using (JsonTextReader jsonTextReader = new JsonTextReader(new StringReader(jsonStr)))
                    {
                        dataContainer = Serializer.Deserialize<DataTable<T>>(jsonTextReader);
                    }
                }
            }
            catch (Exception e)
            {
                throw new Exception($"{configPath} 的配置读取失败\n{e.Message}\n{e.StackTrace}");
            }

            if (dataContainer == null)
            {
                throw new Exception($"{configPath} 的配置读取失败, dataContainer is null");
            }
            
            return dataContainer;
        }

        
        private static async UniTaskVoid LoadLocalizeTableWithCallback<T>(string configPath, Action<DataTable<T>> callback)
            where T : new()
        {
            var result = await LoadLocalizeTableAsync<T>(configPath);
            callback?.Invoke(result);
        }
        
        public static async UniTask<DataTable<T>> LoadLocalizeTableAsync<T>(string configPath) where T : new()
        {
            var localizedPath = string.Format(configPath, CurrentLanguage);
            return await LoadTableAsync<T>(localizedPath);
        }
        
    }
}