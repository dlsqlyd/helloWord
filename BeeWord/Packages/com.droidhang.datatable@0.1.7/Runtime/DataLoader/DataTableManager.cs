using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Bson;

#if UNITY_2020_2_OR_NEWER
using MessagePack;
using MessagePack.Formatters;
using MessagePack.Resolvers;
#endif

namespace DH.Config
{
    public static partial class DataTableManager
    {
        public enum SerializerType
        {
            Json,
            Bson,
            MsgPack,
        }
        
        private static readonly JsonSerializer Serializer = new JsonSerializer();

#if WECHAT_MINI
        private static string CurrentLanguage = "cn";
#else
        private static string CurrentLanguage = "en";
#endif
        private static SerializerType curSerializerType = SerializerType.Bson;
        public static SerializerType CurSerializerType
        {
            get => curSerializerType;
            set => curSerializerType = value;
        }

        private static ILoadConfigAdapter ConfigLoader;
        private static List<WeakReference<ILocalizeBase>> LanguageChangedEventList = new List<WeakReference<ILocalizeBase>>();

        /// <summary>
        /// 设置是否使用bson
        /// </summary>
        /// <param name="use"></param>
        [Obsolete("使用CurSerializerType替代")]
        public static void SetUseBson(bool use)
        {
            CurSerializerType = use ? SerializerType.Bson : SerializerType.Json;
        }

        /// <summary>
        /// 是否使用bson
        /// </summary>
        /// <param name="use"></param>
        [Obsolete("使用CurSerializerType替代")]
        public static bool GetUseBson()
        {
            return CurSerializerType == SerializerType.Bson;
        }

#if UNITY_2020_2_OR_NEWER
        /// <summary>
        /// 设置MessagePack的resolver
        /// </summary>
        /// <param name="resolver">外部代码生成的resolver</param>
        public static void SetMessagePackSerializerOptions(IFormatterResolver resolver)
        {
            StaticCompositeResolver.Instance.Register( new IMessagePackFormatter[]
            {
                NullableStringFormatter.Instance,

            }, new IFormatterResolver[]{
                resolver,
                MessagePack.Unity.UnityResolver.Instance,
                MessagePack.Unity.Extension.UnityBlitWithPrimitiveArrayResolver.Instance,
                StandardResolver.Instance
            });
            MessagePackSerializer.DefaultOptions = MessagePackSerializerOptions.Standard.WithResolver(StaticCompositeResolver.Instance);
        }
#endif

        /// <summary>
        /// 设置加载配置文件的loader
        /// </summary>
        /// <param name="adapter"></param>
        public static void SetLoadAdapter(ILoadConfigAdapter adapter)
        {
            ConfigLoader = adapter;
        }

        /// <summary>
        /// 设置加载配置文件的loader
        /// </summary>
        /// <param name="adapter"></param>
        public static ILoadConfigAdapter GetLoadAdapter()
        {
            return ConfigLoader;
        }
        
        /// <summary>
        /// 加载配置文件并解析数据列表
        /// </summary>
        /// <param name="configPath">配置路径</param>
        /// <typeparam name="T">对象类型</typeparam>
        /// <returns>函数数据列表的对象</returns>
        public static DataTable<T> LoadTable<T>(string configPath) where T : new()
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
                    var bytes = ConfigLoader.LoadConfigBytes(configPath);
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
                    var bytes = ConfigLoader.LoadConfigBytes(configPath);
                    if (bytes == null)
                    {
                        throw new Exception($"{configPath} 的配置读取失败");
                    }
                    
                    dataContainer = MessagePack.MessagePackSerializer.Deserialize<DataTable<T>>(bytes);
#endif
                }
                else
                {
                    var jsonStr = ConfigLoader.LoadConfigText(configPath);
                    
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

        public static void LoadTableAsyncWithCallback<T>(string configPath, Action<DataTable<T>> callback) where T : new()
        {
            LoadTableWithCallback(configPath, callback).Forget();
        }

        /// <summary>
        /// 加载多语言配置文件并解析数据列表
        /// </summary>
        /// <param name="configPath">配置路径</param>
        /// <typeparam name="T">对象类型</typeparam>
        /// <returns>函数数据列表的对象</returns>
        
        public static DataTable<T> LoadLocalizeTable<T>(string configPath) where T : new()
        {
            var localizedPath = string.Format(configPath, CurrentLanguage);
            return LoadTable<T>(localizedPath);
        }

        public static void LoadLocalizeTableAsyncWithCallback<T>(string configPath, Action<DataTable<T>> callback) where T : new()
        {
            LoadLocalizeTableWithCallback<T>(configPath, callback).Forget();
        }

        /// <summary>
        /// 语言类型改变时调用的函数，需要传入当前的语言名称
        /// </summary>
        /// <param name="language">语言名称：cn, en...</param>
        /// <exception cref="GameFrameworkException"></exception>
        public static void LanguageChanged(string language)
        {
            if (string.IsNullOrEmpty(language))
            {
                throw new Exception("需要传入当前的语言名称（\"cn\", \"en\"...)");
            }
            
            CurrentLanguage = language;
            
            List<WeakReference<ILocalizeBase>> willRemoveList = new List<WeakReference<ILocalizeBase>>();
            
            foreach (var weakReference in LanguageChangedEventList)
            {
                if (weakReference.TryGetTarget(out var localizeObj))
                {
                    localizeObj.OnLanguageChanged();
                }
                else
                {
                    willRemoveList.Add(weakReference);
                }
            }

            foreach (var reference in willRemoveList)
            {
                LanguageChangedEventList.Remove(reference);
            }
        }

        /// <summary>
        /// 由读取多语言配置的脚本自动调用，监听语言改变
        /// </summary>
        /// <param name="localizeObj"></param>
        internal static void AddLanguageChangedEvent(ILocalizeBase localizeObj)
        {
            LanguageChangedEventList.Add(new WeakReference<ILocalizeBase>(localizeObj));
        }
    }
}
