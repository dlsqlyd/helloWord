using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Threading;
using DHFramework;
using LitJson;
using UnityEngine;

namespace DH.HttpsDns
{
    public class TencentApiHttpsDns : IDnsResolver
    {
        private static readonly string
            RequestUrl = "https://119.29.29.99/d?dn={0}&token={1}&ttl=1";

        private static readonly string RequestToken = "201208214";
#if UNITY_EDITOR
        private static readonly string CacheFilePath = Application.persistentDataPath + "/Dns";
#else
        private static readonly string CacheFilePath = Application.persistentDataPath + "/Dns";
#endif
        private static readonly string CacheFileName = "tencentDns.json";

        private DnsCacheData cacheData;

        /// <summary>
        ///  同步阻塞函数，请勿在主线程调用
        /// </summary>
        /// <param name="hostName"></param>
        /// <param name="outTtl"></param>
        /// <returns></returns>
        public IPAddress[] ResolveDns(string hostName, out long outTtl)
        {
            long tempTtl = 0;
            if (IPAddress.TryParse(hostName, out var ip))
            {
                outTtl = 0;
                return new[] {ip};
            }

            var data = GetCacheDataItem(hostName);

            // no dns cache or TTL out of date
            if (data == null || DateTime.UtcNow.Ticks > data.expireTime)
            {
                var requestUrl = string.Format(RequestUrl, hostName, RequestToken);

                AutoResetEvent syncEvent = new AutoResetEvent(false);
                DHUtility.Http.SendRequest( HTTPMethods.Get,requestUrl, (statusCode, result,errorMsg) =>
                {
                    if (statusCode != 0)
                    {
                        syncEvent.Set();
                        return;
                    }

                    if (string.IsNullOrEmpty(result))
                    {
                        syncEvent.Set();
                        return;
                    }

                    try
                    {
                        var splitAddresses = result.Split(';');
                        long ttlValue = long.MaxValue;
                        data = new DnsCacheDataItem {url = hostName};

                        var addrContainer = new List<string>();
                        foreach (var addrItem in splitAddresses)
                        {
                            var splitResult = addrItem.Split(',');
                            if (splitResult.Length == 0)
                            {
                                continue;
                            }

                            var address = splitResult[0];
                            addrContainer.Add(address);
                            if (splitResult.Length != 2)
                            {
                                continue;
                            }

                            var ttlStr = splitResult[1];
                            long.TryParse(ttlStr, out var ttl);
                            if (ttlValue > ttl)
                            {
                                ttlValue = ttl;
                            }

                            tempTtl = ttlValue;
                        }

                        data.addresses = addrContainer.ToArray();
                        var expireTime = DateTime.UtcNow + TimeSpan.FromSeconds(ttlValue);
                        data.expireTime = expireTime.Ticks;
                        data.ParseIpAddress();

                        // save cached dns
                        if (cacheData.CacheDataItems.ContainsKey(hostName))
                        {
                            cacheData.CacheDataItems[hostName] = data;
                        }
                        else
                        {
                            cacheData.CacheDataItems.Add(hostName, data);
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

                bool reuslt = syncEvent.WaitOne(2000);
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

                DnsCacheData.EncryptSave(data, filePath);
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

                DnsCacheData.EncryptSave(data, filePath);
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

        public string ResolverName => nameof(TencentApiHttpsDns);

        public bool IgnoreHostName(string hostName)
        {
            return hostName == "dns.google";
        }
    }
}