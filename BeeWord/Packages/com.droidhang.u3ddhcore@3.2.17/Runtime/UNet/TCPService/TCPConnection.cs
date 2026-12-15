using System.Runtime.CompilerServices;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using DH.UNet.Impl;
using DH.UNet.Utility;

namespace DH.UNet.TCPService
{
    internal partial class TCPConnection : IUNetConnection
    {
        private class ConnectData
        {
            public DateTime startTime;
            public string domainName;
        }

        private IUNetChannel masterChannel;
        private volatile IPAddress[] targetAddressList;
        private volatile int port;
        /// <summary>
        /// 异步Dns解析时超时控制
        /// </summary>
        private double startDnsResolveTime = 0;
        private volatile bool resolvingDns = false;
        /// <summary>
        /// 缓存域名用于数据上报
        /// </summary>
        internal string domainName;
        /// <summary>
        /// 缓存dns解析时间用于日志上报
        /// </summary>
        internal double resolveDnsTime = 0;
        
        private UNetIncomingMessage dnsErrorMessage = null;
        internal readonly UNetConnectConfiguration configuration;
        
        public string UniqueIdentifier => configuration.UniqueIdentifier;

        public UNetConnectStatus ConnectStatus
        {
            get
            {
                var status = masterChannel?.ConnectStatus ?? UNetConnectStatus.InvalidConnect;
                return status;
            }   
        }

        public IPEndPoint IpEndPoint
        {
            get
            {
                var ip = masterChannel?.RemoteEndPoint;
                return ip;
            }
        }

        public long ServerTimestamp
        {
            get
            {
                var serverTimestamp = masterChannel?.ServerTimestamp ?? 0;
                return serverTimestamp;
            }
        }

        public TCPConnection(UNetConnectConfiguration configuration)
        {
            this.configuration = configuration;

            waitingConnectChannels = new Dictionary<IPAddress, IUNetChannel>();
            verifyConnectedChannels = new List<IUNetChannel>();

            InitializeMessagePools();
        }

        ~TCPConnection()
        {
            
        }

        public void Update()
        {
            FailedConnectedChannelUpdate();
            
            ConnectedChannelUpdate();

            WaitingConnectChannelUpdate();
            
            VerifyConnectedChannelUpdate();
            
            UpdateDnsTimer();
        }

        public void Reconnect()
        {
            masterChannel?.Reconnect();
        }

        public void Connect(string domainName, int port)
        {
            this.domainName = domainName;
            
            IPAddress[] targetAddressList = null;
            long resolveTime = (long)(configuration.ConnectTimeout * 1000);
            startDnsResolveTime = UNetTime.Now;
            try
            {
                ManualResetEvent mre = new ManualResetEvent(false);
                IAsyncResult result = Dns.BeginGetHostAddresses(domainName, (res) => mre.Set(), null);
                bool success = mre.WaitOne(TimeSpan.FromSeconds(configuration.ConnectTimeout));
                if (success)
                {
                    targetAddressList = Dns.EndGetHostAddresses(result);
                }
                else
                {
                    // 直接上报日志，若存在备用ip地址的情况下，该错误不影响整体流程,因此不抛出DnsError
                    NetReporter.ReportDnsError(domainName,$"DNS parse domainName timeout",resolveTime);
                    targetAddressList = UNetConnectConfiguration.DefaultIPAddresses;
                }
            }
            catch (SocketException socketException)
            {
                resolveTime = (long) ((UNetTime.Now - startDnsResolveTime) * 1000);
                CreateDNSErrorMessage($"DNS parse domainName error : {socketException}",resolveTime,domainName);
                return;
            }
            catch (Exception e)
            {
                resolveTime = (long) ((UNetTime.Now - startDnsResolveTime) * 1000);
                CreateDNSErrorMessage($"DNS parse domainName error : {e}",resolveTime,domainName);
                return;
            }

            if (targetAddressList == null || targetAddressList.Length <= 0)
            {
                CreateDNSErrorMessage($"DNS parse domainName error : address list is empty.",resolveTime,domainName);
                return;
            }

            resolveDnsTime = resolveTime;
            
            foreach (IPAddress ip in targetAddressList)
            {
                ConnectInternal(ip, port);
            }
        }

        public void ConnectAsync(string domainName, int port)
        {
            try
            {
                this.domainName = domainName;
                this.port = port;
                resolvingDns = true;
                startDnsResolveTime = UNetTime.Now;
                
                ConnectData data = new ConnectData()
                {
                    startTime = DateTime.UtcNow,
                    domainName = domainName,
                };
                var result = Dns.BeginGetHostEntry(domainName,new AsyncCallback(OnHostEntryResolved),data);
            }
            catch (SocketException socketException)
            {
                CreateDNSErrorMessage($"DNS async parse domainName error : {socketException}",-1,domainName);
            }
            catch (Exception e)
            {
                CreateDNSErrorMessage($"DNS async parse domainName error : {e}",-1,domainName);
            }
        }

        private void OnHostEntryResolved(IAsyncResult result)
        {
            // 防止重入
            if (!resolvingDns)
            {
                return;
            }
            
            resolvingDns = false;
            
            IPAddress[] targetAddressList = null;
            long resolveTime = (long)(configuration.ConnectTimeout * 1000);;
            try
            {
                if (result != null)
                {
                    ConnectData data = result.AsyncState as ConnectData;
                    var deltaTime = DateTime.UtcNow - data.startTime;
                    resolveTime = (long) (deltaTime.TotalMilliseconds);
                    
                    targetAddressList = Dns.EndGetHostEntry(result).AddressList;
                    DHFramework.DHLog.Debug($"Async resolved {data.domainName} use time {deltaTime.TotalSeconds} seconds");
                }
                else
                {
                    NetReporter.ReportDnsError(domainName,$"DNS parse domainName timeout",resolveTime);
                    // DNS解析超时，使用默认配置ip
                    targetAddressList = UNetConnectConfiguration.DefaultIPAddresses;
                }
            }
            catch (SocketException socketException)
            {
                CreateDNSErrorMessage($"DNS async parse domainName error : {socketException}",resolveTime,domainName);
                return;
            }
            catch (Exception e)
            {
                CreateDNSErrorMessage($"DNS  async parse domainName error : {e}",resolveTime,domainName);
                return;
            }

            if (targetAddressList == null || targetAddressList.Length <= 0)
            {
                CreateDNSErrorMessage($"DNS parse domainName error : address list is empty.",resolveTime,domainName);
                return;
            }

            resolveDnsTime = resolveTime;
            this.targetAddressList = targetAddressList;
        }

        /// <summary>
        /// DNS解析超时计算
        /// </summary>
        private void UpdateDnsTimer()
        {
            if (!resolvingDns)
            {
                return;
            }

            if (UNetTime.Now - startDnsResolveTime > configuration.ConnectTimeout)
            {
                long resolveTime = (long)(configuration.ConnectTimeout * 1000);
                OnHostEntryResolved(null);
            }
        }
        
        public void Connect(IPAddress ipAddress, int port)
        {
            ConnectInternal(ipAddress, port);
        }

        private void ConnectInternal(IPAddress ipAddress, int port)
        {
            bool isContains = waitingConnectChannels.ContainsKey(ipAddress);
                //already contains
            if (isContains)
            {
                return;
            }

            var remoteEndPoint = new IPEndPoint(ipAddress, port);
            var channel = new TCPChannel(this, remoteEndPoint);
            channel.Connect(ipAddress, port);
            waitingConnectChannels.Add(ipAddress, channel);
                
            //设置master channel
            SetMasterChannel(channel);
        }

        public void Close()
        {
            masterChannel?.Close();
            masterChannel = null;
            
            if (waitingConnectChannels.Count <= 0)
            {
                return;
            }
                
            //clear all waiting connect channel
            foreach (var channel in waitingConnectChannels)
            {
                channel.Value.Close();
            }
            waitingConnectChannels.Clear();
            failedConnectedChannels.Clear();
        }

        public IUNetOutgoingMessage CreateMessage()
        {
            IUNetOutgoingMessage message = CreateOutgoingMessage(UNetOutgoingMessageType.UserData);
            return message; 
        }

        public UNetSendResult Send(IUNetOutgoingMessage message)
        {
            // waiting dns resolve
            if(masterChannel == null)
            {
                return UNetSendResult.FailedNotConnected;
            }

            var result = masterChannel.Send(message);
            return result;
        }

        public UNetSendResult Send(byte group, byte cmd, byte[] data)
        {
            if(masterChannel == null)
            {
                return UNetSendResult.FailedNotConnected;
            }
            
            var result = masterChannel.Send(group, cmd, data);
            return result;
        }

        public IUNetIncomingMessage ReadMessage()
        {
            IUNetIncomingMessage message = null;
            if (dnsErrorMessage != null)
            {
                message = dnsErrorMessage;
                dnsErrorMessage = null;
                return message;
            }
            
            // waiting dns resolve
            if(masterChannel == null)
            {
                return null;
            }

            message = masterChannel.ReadMessage();
            return message;
        }

        public void RecycleMessage(IUNetIncomingMessage message)
        {
            Recycle((UNetIncomingMessage)message);
        }
        
    }
}