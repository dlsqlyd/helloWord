using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using DHFramework;
using LitJson;
using Debug = UnityEngine.Debug;

namespace DH.HttpsDns
{
    public enum DnsArea
    {
        Global,
        ChinaMainland,
    }
    internal interface IDnsResolver
    {
        IPAddress[] ResolveAddresses(string hostName,out long ttl);
        string ResolverName { get; }

        bool IgnoreHostName(string hostName);
    }

    internal class DnsManager
    {
        #region Instance
        
        internal static DnsManager Instance
        {
            get { return Nested.instance; }
        }

        private DnsManager()
        {
            Init(DnsArea.Global);
            DHUtility.Http.SetDnsResolver(this.ResolveAddress);
        }
        
        private class Nested
        {
            internal static readonly DnsManager instance = new DnsManager();
            
            static Nested()
            {
                
            }
        }
        
        #endregion

        private bool init;
        private List<IDnsResolver> dnsResolvers = new List<IDnsResolver>();
        private DnsSuccessJson dnsSuccessJson = new DnsSuccessJson();
        private ConnectSuccessJson  connectSuccessJson = new ConnectSuccessJson();
        private ConnectFailJson connectFailJson = new ConnectFailJson();
        
        private long dnsTime = 0;
        private long connectTime = 0;

        private void ReportDnsError(string message)
        {
            Log.ULogClient.ReportError( Log.ULogClient.TagDNS, "ReportDnsError",message);
            Debug.Log(message);
        }
        
        private void ReportDnsSuccess(string message)
        {
            Log.ULogClient.ReportInfo(Log.ULogClient.TagDNS, "ReportDnsSuccess",message);
            Debug.Log(message);
        }
        
        private void ReportHttpConnectSuccess(string message)
        {
            Log.ULogClient.ReportInfo(Log.ULogClient.TagDNS, "ReportHttpConnectSuccess",message);
            Debug.Log(message);
        }
        
        private void ReportHttpConnectError(string message)
        {
            Log.ULogClient.ReportError( Log.ULogClient.TagDNS, "ReportHttpConnectError",message);
            Debug.Log(message);
        }

        internal void Init(DnsArea area)
        {
            if (!init)
            {
                init = true;
            }
    
            dnsResolvers.Clear();
            if (area == DnsArea.Global)
            {
                dnsResolvers.Add(new GoogleHttpDns());
            }
            dnsResolvers.Add(new TencentApiHttpsDns());
        }

         internal bool ResolveAddress(string url,Func<IPAddress[],int,string> Task)
        {
            if (string.IsNullOrEmpty(url))
            {
                //Log.ULogClient.SendNativeInfoToBI("Url must set", Log.ULogClient.TagDNS, "ResolveAddress(string url,Func<IPAddress[],int,bool> Task)");
                throw new Exception("Url must set");
            }

            if (Task == null)
            {
                //Log.ULogClient.SendNativeInfoToBI("Address task is null", Log.ULogClient.TagDNS, "ResolveAddress(string url,Func<IPAddress[],int,bool> Task)");
                throw new Exception("Address task is null");
            }

            var uri = new Uri(url);
            return ResolveAddress(uri.Host,uri.Port,Task);
        }
        
        internal bool ResolveAddress(string hostname, int port,Func<IPAddress[],int,string> Task)
        {
            if (Task == null)
            {
                Log.ULogClient.ReportError(Log.ULogClient.TagDNS, "","ResolveAddress(string hostname, int port,Func<IPAddress[],int,bool> Task)");
                throw new Exception("Address task is null");
            }
            string result = "";
            if (IPAddress.TryParse(hostname, out var ip))
            {
                result = Task.Invoke(new []{ip}, port);
                if (!string.IsNullOrEmpty(result))
                {
                    return true;
                }
            }

            try
            {
                var addresses = Dns.GetHostAddresses(hostname);
                // try do connect task
                try
                {
                    result = Task.Invoke(addresses, port);
                }
                catch (Exception e)
                {
                    ReportHttpConnectError(e.Message);
                }
              
                if (!string.IsNullOrEmpty(result))
                {
                    //ReportDnsSuccess("local dns resolve success");
                    return true;
                }

                int count = dnsResolvers.Count;
                for (int index = 0; index < count; index++)
                {
                    var resolver = dnsResolvers[index];
                    if (resolver.IgnoreHostName(hostname))
                    {
                        continue;
                    }
                    //-------------------解析开始--------------------
                    Stopwatch swDns = new Stopwatch();
                    swDns.Start();
                    addresses = resolver.ResolveAddresses(hostname,out long ttl);
                    if (addresses == null || addresses.Length == 0)
                    {
                        continue;
                    }
                    swDns.Stop();
                    TimeSpan spDns = swDns.Elapsed;
                    dnsTime = spDns.Milliseconds;
                    //发送Dns解析成功数据
                    dnsSuccessJson.domain = hostname;
                    dnsSuccessJson.resolve_time = dnsTime;
                    dnsSuccessJson.answer = result;
                    dnsSuccessJson.resolve_type = resolver.ResolverName;
                    dnsSuccessJson.ttl = ttl.ToString();
                    string dnsJson = JsonMapper.ToJson(dnsSuccessJson);
                    ReportDnsSuccess(dnsJson);
                    //-------------------解析结束--------------------
                    // try do connect task
                    //-------------------连接开始--------------------
                    Stopwatch swConnect = new Stopwatch();
                    swConnect.Start();
                    result = Task.Invoke(addresses, port);
                    swConnect.Stop();
                    TimeSpan spConnect = swConnect.Elapsed;
                    connectTime = spConnect.Milliseconds;
                    //-------------------连接结束--------------------
                    if (!string.IsNullOrEmpty(result))
                    {
                        //组合连接成功数据
                        connectSuccessJson.domain = hostname;
                        connectSuccessJson.connect_ip = result;//addresses[index].ToString();
                        connectSuccessJson.resolve_time = dnsTime;
                        connectSuccessJson.connect_time = connectTime;
                        connectSuccessJson.extra = "";
                        string connectSuccess = JsonMapper.ToJson(connectSuccessJson);
                        ReportHttpConnectSuccess(connectSuccess);
                        //ReportDnsSuccess($"{resolver.ResolverName} dns resolve {hostname} success");
                        break;
                    }
                    else
                    {
                        //组合连接失败数据
                        connectFailJson.domain = hostname;
                        connectFailJson.connect_ip = result;
                        connectFailJson.resolve_time = dnsTime;
                        connectFailJson.connect_time = connectTime;
                        connectFailJson.extra = "result is null,so ConnectFail";
                        connectFailJson.ping = connectTime.ToString();
                        connectFailJson.mtr_info = result;
                        string connectFail = JsonMapper.ToJson(connectSuccessJson);
                        ReportDnsError(connectFail);
                        break;
                    }
                }
            }
            catch (SocketException socketException)
            {
               ReportDnsError($"DNS parse domainName {hostname} error : {socketException}");
            }
            catch (Exception e)
            {
                ReportDnsError($"DNS parse domainName {hostname} error : {e}");
            }

            return !string.IsNullOrEmpty(result);
        }
    }
}
