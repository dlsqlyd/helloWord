using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace DH.HttpsDns
{
    /// <summary>
    /// 域名解析成功
    /// </summary>
    internal sealed class DnsSuccessJson
    {
        /// <summary>
        /// 域名
        /// </summary>
        public string domain;
        /// <summary>
        /// 域名解析耗时(ms),获取不到则为-1
        /// </summary>
        public long resolve_time;
        /// <summary>
        /// 错误堆栈信息，没有则为空
        /// </summary>
        public string extra;
        /// <summary>
        /// 域名解析的结果
        /// </summary>
        public string answer;
        /// <summary>
        /// 使用的什么解析，localDns：本地运营商dns服务器，tencentHttpDns: 腾讯云httpdns，googleHttpDns: google httpdns
        /// </summary>
        public string resolve_type;
        /// <summary>
        /// 缓存时间
        /// </summary>
        public string ttl;

        public DnsSuccessJson()
        {
            domain = "";
            resolve_time = -1;
            extra = "";
            answer = "";
            resolve_type = "";
            ttl = "";
        }
    }
    
    /// <summary>
    /// DNS解析后TCP连接成功
    /// </summary>
    internal sealed class ConnectSuccessJson
    {
        /// <summary>
        /// 域名
        /// </summary>
        public string domain;
        /// <summary>
        /// 域名解析耗时(ms),获取不到则为-1
        /// </summary>
        public long resolve_time;
        /// <summary>
        /// 客户端真正连接的IP地址，即域名解析地址,获取不到则为空
        /// </summary>
        public string connect_ip;
        /// <summary>
        /// 连接耗时(ms),获取不到则为-1
        /// </summary>
        public long connect_time;
        /// <summary>
        /// 比如错误堆栈信息，没有则为空  
        /// </summary>
        public string extra;

        public ConnectSuccessJson()
        {
            domain = "";
            resolve_time = -1;
            connect_ip = "";
            connect_time = -1;
            extra = "";
        }
    }
    
    /// <summary>
    /// DNS解析后TCP连接失败
    /// </summary>
    internal sealed class ConnectFailJson
    {
        /// <summary>
        /// 域名
        /// </summary>
        public string domain;
        /// <summary>
        /// 域名解析耗时(ms),获取不到则为-1
        /// </summary>
        public long resolve_time;
        /// <summary>
        /// 客户端真正连接的IP地址，即域名解析地址,获取不到则为空
        /// </summary>
        public string connect_ip;
        /// <summary>
        /// 连接耗时(ms),获取不到则为-1
        /// </summary>
        public long connect_time;
        /// <summary>
        /// 错误堆栈信息，没有则为空  
        /// </summary>
        public string error_type;
        /// <summary>
        /// 错误堆栈信息，没有则为空
        /// </summary>
        public string extra;
        /// <summary>
        /// ping 连接IP耗时（ms）
        /// </summary>
        public string ping;
        /// <summary>
        /// mtr connect_ip的结果
        /// </summary>
        public string mtr_info;
        
        public ConnectFailJson()
        {
            domain = "";
            resolve_time = -1;
            connect_ip = "";
            connect_time = -1;
            error_type = "";
            extra = "";
            ping = "";
            mtr_info = "";
        }
    }

    internal class DnsCacheDataItem
    {
        public string url;
        public long expireTime;
        public string[] addresses;

        internal IPAddress[] ipAddresses;

        public void ParseIpAddress()
        {
            List<IPAddress> ipAddresses = new List<IPAddress>();
            for (int index = 0; index < addresses.Length; index++)
            {
                if (!IPAddress.TryParse(addresses[index], out var ipAddress))
                {
                    continue;
                }

                ipAddresses.Add(ipAddress);
            }

            this.ipAddresses = ipAddresses.ToArray();
        }
    }

    internal class DnsCacheData
    {
        public Dictionary<string, DnsCacheDataItem> CacheDataItems = new Dictionary<string, DnsCacheDataItem>();

        private const string PubicKey = "12345678";
        private const string SecretKey = "23452345";
        private static byte[] secretkeyByte = null;
        private static byte[] publickeybyte = null;

        private static void PrepareEncrypt()
        {
            if (secretkeyByte != null)
            {
                return;
            }

            secretkeyByte = System.Text.Encoding.UTF8.GetBytes(SecretKey);
            publickeybyte = System.Text.Encoding.UTF8.GetBytes(PubicKey);
        }

        public static void EncryptSave(string textToEncrypt, string filePath)
        {
            try
            {
                PrepareEncrypt();
                var inputByteArray = System.Text.Encoding.UTF8.GetBytes(textToEncrypt);
                using (var fileStream = new FileStream(filePath, FileMode.OpenOrCreate))
                {
                    using (DESCryptoServiceProvider des = new DESCryptoServiceProvider())
                    {
                        using (var  cs = new CryptoStream(fileStream, des.CreateEncryptor(publickeybyte, secretkeyByte), CryptoStreamMode.Write))
                        {
                            cs.Write(inputByteArray, 0, inputByteArray.Length); 
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message, ex.InnerException);
            }
        }

        public static string Decrypt(string filePath)
        {
            string result;
            try
            {
                PrepareEncrypt();
                using (var fileStream = new FileStream(filePath, FileMode.Open))
                {
                    using (DESCryptoServiceProvider des = new DESCryptoServiceProvider())
                    {
                        using (var cs = new CryptoStream(fileStream, des.CreateDecryptor(publickeybyte, secretkeyByte),
                            CryptoStreamMode.Read))
                        {
                            StreamReader reader = new StreamReader(cs);
                            result = reader.ReadToEnd();
                        }
                    }
                }
            }
            catch (Exception ae)
            {
                throw new Exception(ae.Message, ae.InnerException);
            }

            return result;
        }
    }
}