using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using DH.Log;
using DH.NativeCore;
using DH.NetworkProbe.CustomHttpHandler;
using DH.NetworkProbe.LogData;
using DHFramework;
#if !DISABLE_BESTHTTP
using DHBestHttp;
using HTTPMethods = DHBestHttp.HTTPMethods;
#endif

namespace DH.NetworkProbe
{
    public static class NetworkProbeTask
    {
        private static readonly HttpClient Client = new HttpClient(new CustomDnsHandler(ResolveAddress)
        {
            UseProxy = false,
        });

        private static readonly string
            GoogleRequestUrl = "https://dns.google/resolve?name={0}";
        private static readonly string
            TencentRequestUrl = "https://119.29.29.99/d?dn={0}&token=201208214&ttl=1";

        private static float TimeoutInSec = 10;
        private const long TicksPerMillisecond = 10000;
        private static readonly ConcurrentDictionary<string, List<string>> ResolvedAddresses = new ConcurrentDictionary<string, List<string>>();

        private static string ResolveAddress(string host)
        {
            if (ResolvedAddresses.TryGetValue(host, out var addresses))
            {
                return addresses.Count > 0 ? addresses[0] : host;
            }
            else
            {
                return host;
            }
        }

        private static void ReportInfo(string type,string name, object obj)
        {
            ULogClient.ReportInfo(type,name,DHUtility.Json.ToJson(obj));
        }
        
        /// <summary>
        /// 处理网络探测所有任务
        /// 1. 获取登录中心网络探测配置
        /// 2. Dns解析
        /// 3. Http探测
        /// 4. Tcp探测
        /// </summary>
        public static void StartTask()
        {
#if !DISABLE_BESTHTTP
            HTTPManager.Setup();
#else
            return;
#endif
            var loginCenter = ULogin.GetLoginCenterUrl();
            int randomValue = UnityEngine.Random.Range(0, 100);
            Task.Run(async () =>
            {
                try
                {
                    var configJson = await RequestConfig($"{loginCenter}/detect");
                    if (string.IsNullOrEmpty(configJson))
                    {
                        return;
                    }

                    var response = DHUtility.Json.ToObject<ResponseData>(configJson);
                    var config = DHUtility.Json.ToObject<ConfigData>(response.data);
                    if (!config.Enable)
                    {
                        return;
                    }

                    if (randomValue > config.Weight)
                    {
                        return;
                    }

                    if (config.Timeout != 0)
                    {
                        TimeoutInSec = config.Timeout;
                    }

                    await DoDnsResolveTask(GetAllDomain(config));

                    if (config.EnableHttp)
                    {
                        await DoHttpCheckTask(config);
                    }

                    if (config.EnableTcp)
                    {
                        await DoTcpCheckTask(config);
                    }
                }
                catch (Exception e)
                {
                    ReportInfo(nameof(NetworkProbeTask), "Crash", e.ToString());
                }
                finally
                {
                    Client.Dispose();
                    DHLog.Debug("Network probe task completed");
                }
               
            });
        }
        
        private static async Task DoDnsResolveTask(List<string> domains)
        {
            for (int index = 0; index < domains.Count; index++)
            {
                var domain = domains[index];
                await SystemDnsResolve(domain);
                await GoogleDnsResolve(domain);
                await TencentDnsResolve(domain);
            }
        }

        private static async Task DoHttpCheckTask(ConfigData configData)
        {
            foreach (var item in configData.HttpUrls)
            {
                await CheckHttpStatus(item);
            }
        }

        private static async Task DoTcpCheckTask(ConfigData configData)
        {
            foreach (var item in configData.TcpServers)
            {
                await CheckTcpStatus(item);
            }
        }

        private static List<string> GetAllDomain(ConfigData configData)
        {
            List<string> domains = new List<string>();
            foreach (var url in configData.HttpUrls)
            {
                var uri = new Uri(url);
                if (domains.Contains(uri.Host))
                {
                    continue;
                }
                
                domains.Add(uri.Host);
            }

            foreach (var item in configData.TcpServers)
            {
                var split = item.Split(':');
                if (split.Length != 2)
                {
                    continue;
                }
                
                if (domains.Contains(split[0]))
                {
                    continue;
                }
                
                domains.Add(split[0]);
            }

            return domains;
        }

        private static async Task<string> RequestConfig(string url)
        {
            long startTime = DateTime.Now.Ticks;
            try
            {
                var uri = new Uri(url);
                Client.Timeout = TimeSpan.FromSeconds(TimeoutInSec);
                // Get the http headers first to examine the content length
                var result = await Client.GetStringAsync(url);
                ReportInfo(nameof(NetworkProbeTask),nameof(RequestConfig),new HttpLogData()
                {
                    Domain = uri.Host,
                    RemoteIp = string.Empty,
                    Code = 0,
                    ErrorMsg = string.Empty,
                    ResolveTime = (int)((DateTime.Now.Ticks - startTime)/TicksPerMillisecond)
                });
                return result;
            }
            catch (TaskCanceledException e)
            {
                var uri = new Uri(url);
                ReportInfo(nameof(NetworkProbeTask),nameof(RequestConfig),new HttpLogData()
                {
                    Domain = uri.Host,
                    RemoteIp = string.Empty,
                    Code = 1,
                    ErrorMsg = e.Message,
                    ResolveTime = (int)((DateTime.Now.Ticks - startTime)/TicksPerMillisecond)
                });

                return string.Empty;
            }
            catch (Exception e)
            {
                var uri = new Uri(url);
                ReportInfo(nameof(NetworkProbeTask),nameof(RequestConfig),new HttpLogData()
                {
                    Domain = uri.Host,
                    RemoteIp = string.Empty,
                    Code = -1,
                    ErrorMsg = e.InnerException != null ? e.InnerException.Message : e.Message,
                    ResolveTime = (int)((DateTime.Now.Ticks - startTime)/TicksPerMillisecond)
                });

                return string.Empty;
            }
        }

        private static async Task CheckTcpStatus(string remotePoint)
        {
            var split = remotePoint.Split(':');
            if (split.Length != 2)
            {
                return;
            }
            
            var domain = split[0];
            if (!ResolvedAddresses.TryGetValue(domain, out var addressList))
            {
                return;   
            }

            if (addressList.Count == 0)
            {
                return;
            }

            if (!IPAddress.TryParse(addressList[0], out var ipAddress))
            {
                return;
            }
            
            if (!int.TryParse(split[1], out var port))
            {
                return;
            }

            await CreateTcpConnectTask(new IPEndPoint(ipAddress,port), domain, addressList[0]);
        }

        private static Task CreateTcpConnectTask(IPEndPoint remotePoint,string domain,string remoteIp)
        {
           return Task.Run(() =>
            {
                long startTime = DateTime.Now.Ticks;
                try
                {
                    var socket = new Socket(remotePoint.AddressFamily, SocketType.Stream,
                        ProtocolType.Tcp);
                    ManualResetEvent mre = new ManualResetEvent(false);
                    IAsyncResult result =
                        socket.BeginConnect(remotePoint, (res) => mre.Set(), null);
                    bool success = mre.WaitOne(TimeSpan.FromSeconds(TimeoutInSec));
                    ReportInfo(nameof(NetworkProbeTask),"CheckTcp",new TcpLogData()
                    {
                        Domain = domain,
                        RemoteIp = remoteIp,
                        Code = success ? 0 : 1,
                        ErrorMsg = success ? string.Empty : "Timeout",
                        ConnectTime = (int)((DateTime.Now.Ticks - startTime)/TicksPerMillisecond)
                    });
                }
                catch (Exception e)
                {
                    ReportInfo(nameof(NetworkProbeTask),"CheckTcp",new TcpLogData()
                    {
                        Domain = domain,
                        RemoteIp = remoteIp,
                        Code = -1,
                        ErrorMsg = e.Message,
                        ConnectTime = (int)((DateTime.Now.Ticks - startTime)/TicksPerMillisecond)
                    });
                }
            });
        }

        private static ConfigData CreateTestData()
        {
            return new ConfigData()
            {
                Enable = true,
                EnableHttp = true,
                EnableTcp = true,
                Weight = 100,
                HttpUrls = new string[] {"https://client-test.dev-dh.com:40031"},
                TcpServers = new string[] {"client-test.dev-dh.com:40011"},
            };
        }
        
        private static async Task CheckHttpStatus(string url)
        {
            long startTime = DateTime.Now.Ticks;
            var request = new HttpRequestMessage() {RequestUri = new Uri(url)};
            var host = request.RequestUri.Host;
            try
            {
                Client.Timeout = TimeSpan.FromSeconds(TimeoutInSec);
                using (var response = await Client.SendAsync(request,
                    HttpCompletionOption.ResponseHeadersRead))
                {
                    ReportInfo(nameof(NetworkProbeTask), "CheckHttp", new HttpLogData()
                    {
                        Code = (int) response.StatusCode,
                        Domain = host,
                        RemoteIp = request.RequestUri.Host,
                        ResolveTime =
                            (int) ((DateTime.Now.Ticks - startTime) / TicksPerMillisecond),
                        ErrorMsg = response.ReasonPhrase,
                    });
                }
            }
            catch (TaskCanceledException e)
            {
                ReportInfo(nameof(NetworkProbeTask),"CheckHttp",new HttpLogData()
                {
                    Code = 1,
                    Domain = host,
                    RemoteIp = request.RequestUri.Host,
                    ResolveTime = (int)((DateTime.Now.Ticks - startTime)/TicksPerMillisecond),
                    ErrorMsg = e.Message,
                });
            }
            catch (Exception e)
            {
                ReportInfo(nameof(NetworkProbeTask),"CheckHttp",new HttpLogData()
                {
                    Code = -1,
                    Domain = host,
                    RemoteIp = request.RequestUri.Host,
                    ResolveTime = (int)((DateTime.Now.Ticks - startTime)/TicksPerMillisecond),
                    ErrorMsg = e.Message,
                });
            }
        }

        private static Task SystemDnsResolve(string domain)
        {
            return Task.Run(() =>
            {
                long startTime = DateTime.Now.Ticks;
                try
                {
                    ManualResetEvent mre = new ManualResetEvent(false);
                    IAsyncResult result = Dns.BeginGetHostAddresses(domain, (res) => mre.Set(), null);
                    bool success = mre.WaitOne(TimeSpan.FromSeconds(TimeoutInSec));
                    if (success)
                    {
                        var targetAddressList = Dns.EndGetHostAddresses(result);
                        var ipAddresses = new string[targetAddressList.Length];
                        for (int index = 0; index < ipAddresses.Length; index++)
                        {
                            ipAddresses[index] = targetAddressList[index].ToString();

                            if (!ResolvedAddresses.TryGetValue(domain, out var addressList))
                            {
                                addressList = new List<string>();
                                ResolvedAddresses.TryAdd(domain, addressList);
                            }

                            if (!addressList.Contains(ipAddresses[index]))
                            {
                                addressList.Add(ipAddresses[index]);
                            }
                        }
            
                        ReportInfo(nameof(NetworkProbeTask),nameof(CustomDnsResolve),new DnsLogData()
                        {
                            Mode = "System",
                            Domain = domain,
                            IpAddresses = ipAddresses,
                            Code = 0,
                            ErrorMsg = string.Empty,
                            ResolveTime = (int)((DateTime.Now.Ticks - startTime)/TicksPerMillisecond)
                        });
                    }
                    else
                    {
                        ReportInfo(nameof(NetworkProbeTask),nameof(CustomDnsResolve),new DnsLogData()
                        {
                            Mode = "System",
                            Domain = domain,
                            IpAddresses = new string[0],
                            Code = 1,
                            ErrorMsg = "Timeout",
                            ResolveTime = (int)((DateTime.Now.Ticks - startTime)/TicksPerMillisecond)
                        });
                    }
                }
                catch (Exception e)
                {
                    ReportInfo(nameof(NetworkProbeTask),nameof(CustomDnsResolve),new DnsLogData()
                    {
                        Mode = "System",
                        Domain = domain,
                        IpAddresses = new string[0],
                        Code = -1,
                        ErrorMsg = e.InnerException != null ? e.InnerException.Message : e.Message,
                        ResolveTime = (int)((DateTime.Now.Ticks - startTime)/TicksPerMillisecond)
                    });
                }
            });
        }

        private static async Task GoogleDnsResolve(string domain)
        {
            long startTime = DateTime.Now.Ticks;
            try
            {
                var json = await CustomDnsResolve(domain, GoogleRequestUrl, "Google");
                var message = DHUtility.Json.ToObject<ResponseMessage>(json);
                var ipAddresses = new string[message.Answer.Length];
                for (int index = 0; index < ipAddresses.Length; index++)
                {
                    ipAddresses[index] = message.Answer[index].data;

                    if (!ResolvedAddresses.TryGetValue(domain, out var addressList))
                    {
                        addressList = new List<string>();
                        ResolvedAddresses.TryAdd(domain, addressList);
                    }

                    if (!addressList.Contains(ipAddresses[index]))
                    {
                        addressList.Add(ipAddresses[index]);
                    }
                }
                
                ReportInfo(nameof(NetworkProbeTask),nameof(CustomDnsResolve),new DnsLogData()
                {
                    Mode = "Google",
                    Domain = domain,
                    IpAddresses = ipAddresses,
                    Code = 0,
                    ErrorMsg = string.Empty,
                    ResolveTime = (int)((DateTime.Now.Ticks - startTime)/TicksPerMillisecond)
                });
            }
            catch (NullReferenceException e)
            {
                ReportInfo(nameof(NetworkProbeTask),nameof(CustomDnsResolve),new DnsLogData()
                {
                    Mode = "Google",
                    Domain = domain,
                    IpAddresses = new string[0],
                    Code = -1,
                    ErrorMsg = "Google dns resolve failed",
                    ResolveTime = (int)((DateTime.Now.Ticks - startTime)/TicksPerMillisecond)
                });
            }
            catch (Exception e)
            {
                ReportInfo(nameof(NetworkProbeTask),nameof(CustomDnsResolve),new DnsLogData()
                {
                    Mode = "Google",
                    Domain = domain,
                    IpAddresses = new string[0],
                    Code = -1,
                    ErrorMsg = e.InnerException != null ? e.InnerException.Message : e.Message,
                    ResolveTime = (int)((DateTime.Now.Ticks - startTime)/TicksPerMillisecond)
                });
            }
        }
        
        private static async Task TencentDnsResolve(string domain)
        {
            long startTime = DateTime.Now.Ticks;
            // HttpClient Mono模式下不支持ip的https SSL验证，只能使用BestHttp库
            var result = await BestHttpDnsResolve(domain, TencentRequestUrl, "Tencent");
            var splitAddresses = result.Split(';');
            if (splitAddresses.Length == 0)
            {
                ReportInfo(nameof(NetworkProbeTask),nameof(CustomDnsResolve),new DnsLogData()
                {
                    Mode = "Tencent",
                    Domain = domain,
                    IpAddresses = new string[0],
                    Code = -1,
                    ErrorMsg = "Tencent dns resolve failed",
                    ResolveTime = (int)((DateTime.Now.Ticks - startTime)/TicksPerMillisecond)
                });
                return;
            }
            
            var addrContainer = new List<string>();
            foreach (var addrItem in splitAddresses)
            {
                var splitResult = addrItem.Split(',');
                if (splitResult.Length == 0)
                {
                    continue;
                }

                var address = splitResult[0];
                // 无效的ip地址
                if (string.IsNullOrEmpty(address) || address == "0" || !address.Contains("."))
                {
                    continue;
                }
                
                addrContainer.Add(address);
                
                if (!ResolvedAddresses.TryGetValue(domain, out var addressList))
                {
                    addressList = new List<string>();
                    ResolvedAddresses.TryAdd(domain, addressList);
                }

                if (!addressList.Contains(address))
                {
                    addressList.Add(address);
                }
            }
            
            ReportInfo(nameof(NetworkProbeTask),nameof(CustomDnsResolve),new DnsLogData()
            {
                Mode = "Tencent",
                Domain = domain,
                IpAddresses = addrContainer.ToArray(),
                Code = 0,
                ErrorMsg = string.Empty,
                ResolveTime = (int)((DateTime.Now.Ticks - startTime)/TicksPerMillisecond)
            });
        }

        private static async Task<string> BestHttpDnsResolve(string domain, string url, string mode)
        {
#if !DISABLE_BESTHTTP
            long startTime = DateTime.Now.Ticks;
            try
            {
                var req = new HTTPRequest(new Uri(string.Format(url,domain)), HTTPMethods.Get);
                req.Timeout = TimeSpan.FromSeconds(TimeoutInSec);
                var result = await req.GetAsStringAsync();
                return result;
            }
            catch (TaskCanceledException e)
            {
                ReportInfo(nameof(NetworkProbeTask),nameof(CustomDnsResolve),new DnsLogData()
                {
                    Mode = mode,
                    Domain = domain,
                    IpAddresses = new string[0],
                    Code = 1,
                    ErrorMsg = e.Message,
                    ResolveTime = (int)((DateTime.Now.Ticks - startTime)/TicksPerMillisecond)
                });

                return string.Empty;
            }
            catch (Exception e)
            {
                ReportInfo(nameof(NetworkProbeTask),nameof(CustomDnsResolve),new DnsLogData()
                {
                    Mode = mode,
                    Domain = domain,
                    IpAddresses = new string[0],
                    Code = -1,
                    ErrorMsg = e.InnerException != null ? e.InnerException.Message : e.Message,
                    ResolveTime = (int)((DateTime.Now.Ticks - startTime)/TicksPerMillisecond)
                });

                return string.Empty;
            }
#else
            return string.Empty;
#endif
        }
        

        private static async Task<string> CustomDnsResolve(string domain,string url,string mode)
        {
            long startTime = DateTime.Now.Ticks;
            try
            {
                Client.Timeout = TimeSpan.FromSeconds(TimeoutInSec);
                // Get the http headers first to examine the content length
                var result = await Client.GetStringAsync(string.Format(url,domain));
                return result;
            }
            catch (TaskCanceledException e)
            {
                ReportInfo(nameof(NetworkProbeTask),nameof(CustomDnsResolve),new DnsLogData()
                {
                    Mode = mode,
                    Domain = domain,
                    IpAddresses = new string[0],
                    Code = 1,
                    ErrorMsg = e.Message,
                    ResolveTime = (int)((DateTime.Now.Ticks - startTime)/TicksPerMillisecond)
                });

                return string.Empty;
            }
            catch (Exception e)
            {
                ReportInfo(nameof(NetworkProbeTask),nameof(CustomDnsResolve),new DnsLogData()
                {
                    Mode = mode,
                    Domain = domain,
                    IpAddresses = new string[0],
                    Code = -1,
                    ErrorMsg = e.InnerException != null ? e.InnerException.Message : e.Message,
                    ResolveTime = (int)((DateTime.Now.Ticks - startTime)/TicksPerMillisecond)
                });

                return string.Empty;
            }
        }
    }
}