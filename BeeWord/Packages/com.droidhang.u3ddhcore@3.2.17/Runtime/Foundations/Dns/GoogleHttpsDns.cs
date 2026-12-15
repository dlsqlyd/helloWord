using System;
using System.IO;
using System.Net;
using System.Threading;
using DHFramework;
using LitJson;
using UnityEngine;

namespace DH.HttpsDns
{
    public class GoogleHttpDns : IDnsResolver
    {
        internal class Answer
        {
            public int TTL;
            /// <summary>
            ///  ip address
            /// </summary>
            public string data;
            public string name;
            public int type;
        }
        
        internal class ReponseMessage
        {
            public int Status;
            public Answer[] Answer;
        }

        private static readonly string
            RequestUrl = "https://dns.google/resolve?name={0}";

#if UNITY_EDITOR
        private static readonly string CacheFilePath = Application.persistentDataPath + "/Dns";
#else
        private static readonly string CacheFilePath = Application.persistentDataPath + "/Dns";
#endif
        private static readonly string CacheFileName = "googleDns.json";
        
        private DnsCacheData cacheData;

        /// <summary>
        ///  同步阻塞函数，请勿在主线程调用
        /// </summary>
        /// <param name="url"></param>
        /// <returns></returns>
        public IPAddress[] ResolveDns(string hostName,out long outTtl)
        {
            long tempTtl = 0;
            if (IPAddress.TryParse(hostName, out var ip))
            {
                outTtl = 0;
                return new []{ip};
            }

            var data = GetCacheDataItem(hostName);

            // no dns cache or TTL out of date
            if (data == null || DateTime.UtcNow.Ticks > data.expireTime)
            {
                var requestUrl = string.Format(RequestUrl, hostName);
                
                AutoResetEvent syncEvent = new AutoResetEvent(false);
                DHUtility.Http.SendRequest(HTTPMethods.Get,requestUrl, (statusCode,result,errorMsg) =>
                {
                    if (statusCode != 0)
                    {
                        syncEvent.Set();
                        return;
                    }

                    try
                    {
                        var jsonData = JsonMapper.ToObject<ReponseMessage>(result);
                        if (jsonData.Status == 0 && jsonData.Answer.Length > 0)
                        {
                            var  expireTime = DateTime.Now.Ticks + jsonData.Answer[0].TTL * 100000;
                            data = new DnsCacheDataItem {url = hostName};
                            data.expireTime = expireTime;
                            data.addresses = new string[jsonData.Answer.Length];
                            for (int index = 0; index < jsonData.Answer.Length; index++)
                            {
                                data.addresses[index] = jsonData.Answer[index].data;
                            }
                            tempTtl = jsonData.Answer[0].TTL;
                            data.ParseIpAddress();
                        }
                        
                        // save cached dns
                        if (cacheData.CacheDataItems.ContainsKey(hostName))
                        {
                            cacheData.CacheDataItems[hostName] = data;
                        }
                        else
                        {
                            cacheData.CacheDataItems.Add(hostName,data);
                        }
                        
                        SaveCacheData();
                    }
                    catch (Exception e)
                    {
                        throw e;
                    }
                    finally
                    {
                        syncEvent.Set();
                    }
                });

                bool reuslt = syncEvent.WaitOne(20000);
            }

            if (data?.ipAddresses == null)
            {
                outTtl = 0;
                return null;
            }

            outTtl = tempTtl;
            return data.ipAddresses;
        }

        private DnsCacheDataItem GetCacheDataItem(string host)
        {
            var filePath = Path.Combine(CacheFilePath, CacheFileName);
            // try load from cache file
            if (File.Exists(filePath))
            {
                var data = DnsCacheData.Decrypt(filePath);
                cacheData = JsonMapper.ToObject<DnsCacheData>(data);
                foreach (var dataItem in cacheData.CacheDataItems)
                {
                    dataItem.Value.ParseIpAddress();
                }
            }
            else
            {
                cacheData = new DnsCacheData();
                var data = JsonMapper.ToJson(cacheData);
                // prepare output directory if needed
                if (!Directory.Exists(CacheFilePath))
                {
                    Directory.CreateDirectory(CacheFilePath);
                }

                DnsCacheData.EncryptSave(data,filePath);
            }

            if (cacheData != null)
            {
                cacheData.CacheDataItems.TryGetValue(host, out var data);
                return data;
            }

            return null;
        }

        private void SaveCacheData()
        {
            try
            {
                var filePath = Path.Combine(CacheFilePath, CacheFileName);
                var data = JsonMapper.ToJson(cacheData);
                // try load from cache file
                if (!File.Exists(filePath))
                {
                    // prepare output directory if needed
                    if (!Directory.Exists(CacheFilePath))
                    {
                        Directory.CreateDirectory(CacheFilePath);
                    }

                }
                DnsCacheData.EncryptSave(data,filePath);
            }
            catch (Exception e)
            {
               Debug.LogException(e);
            }

        }

        public IPAddress[] ResolveAddresses(string hostName, out long ttl)
        {
            return ResolveDns(hostName, out ttl);
        }

        public string ResolverName => nameof(GoogleHttpDns);
        public bool IgnoreHostName(string hostName)
        {
            return hostName == "dns.google";
        }
    }
}
