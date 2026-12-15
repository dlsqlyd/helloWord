using System;
using System.Collections.Generic;
using System.Net;
using DH.HttpsDns;
using DH.UNet.TCPService;

namespace DH.UNet
{
    /// <summary>
    /// 单例
    /// 
    /// </summary>
    public sealed class UNetClient
    {
        /// <summary>
        /// 用于开启试验功能 Socket底层接收字节数为0或者发送字节数为0情况下自动重连功能
        /// </summary>
        public static bool ActiveZeroByteReconnect = false;
        
        internal const string UNetVersion = "1.0.0";
        
        private readonly Dictionary<UNetServiceType, IUNetChannelService> channelServices = new Dictionary<UNetServiceType, IUNetChannelService>(new UNetServiceTypeComparer());
        private readonly Dictionary<string, IUNetChannelService> loopUpServiceDic = new Dictionary<string, IUNetChannelService>();
        /// <summary>
        ///  init reference count +1
        ///  shutdown reference count -1
        ///  if reference count less equals 0 will actually shutdown all service
        /// </summary>
        private int referenceCount;
        
        #region Instance
        
        public static UNetClient Instance
        {
            get { return Nested.instance; }
        }

        private UNetClient()
        { }
        
        private class Nested
        {
            internal static readonly UNetClient instance = new UNetClient();
            
            static Nested()
            {
                
            }
        }
        
        #endregion

        public void Init()
        {
            referenceCount++;
        }

        public void Start()
        {
            
        }

        /// <summary>
        /// 关闭NetClient，会关闭所有连接，释放所有资源
        /// </summary>
        public void Shutdown()
        {
            referenceCount--;
            if (referenceCount > 0)
            {
                return;
            }

            foreach (var channelService in channelServices)
            {
                channelService.Value.Shutdown();
            }
                
            channelServices.Clear();
            loopUpServiceDic.Clear();
        }

        public void SetupService(UNetConfiguration configuration)
        {
            if (ContainChannelService(configuration.ServiceType))
            {
                return;
            }

            var service = CreateService(configuration);
            channelServices.Add(service.ServiceType, service);
        }
        
        public void Connect(UNetConnectConfiguration configuration, string domainName, int port)
        {
            if (loopUpServiceDic.ContainsKey(configuration.UniqueIdentifier))
            {
                return;
            }
            
            var service = GetChannelService(configuration.ServiceType);
            service.Connect(configuration, domainName, port);
            loopUpServiceDic.Add(configuration.UniqueIdentifier, service);
        }

        public void ConnectAsync(UNetConnectConfiguration configuration, string domainName, int port)
        {
            if (loopUpServiceDic.ContainsKey(configuration.UniqueIdentifier))
            {
                return;
            }
            
            var service = GetChannelService(configuration.ServiceType);
            service.ConnectAsync(configuration, domainName, port);
            loopUpServiceDic.Add(configuration.UniqueIdentifier, service);
        }

        /// <summary>
        /// 创建新的连接，和Close是对应的概念
        /// </summary>
        /// <param name="configuration"></param>
        /// <param name="ipAddress"></param>
        /// <param name="port"></param>
        public void Connect(UNetConnectConfiguration configuration, IPAddress ipAddress, int port)
        {
            if (loopUpServiceDic.ContainsKey(configuration.UniqueIdentifier))
            {
                return;
            }
            
            var service = GetChannelService(configuration.ServiceType);
            service.Connect(configuration, ipAddress, port);
            loopUpServiceDic.Add(configuration.UniqueIdentifier, service);
        }
        
        /// <summary>
        /// 手动开始重连，使用手动重连，必须关闭自动重连
        /// </summary>
        /// <param name="uniqueIdentifier"></param>
        public void Reconnect(string uniqueIdentifier)
        {
            var service = GetChannelService(uniqueIdentifier);
            service?.Reconnect(uniqueIdentifier);
        }
        
        /// <summary>
        /// 关闭Connect创建的连接，释放连接使用的资源；关闭后不可以再次使用此连接
        /// </summary>
        /// <param name="uniqueIdentifier"></param>
        public void Close(string uniqueIdentifier)
        {
            var service = GetChannelService(uniqueIdentifier);
            service?.Close(uniqueIdentifier);
            loopUpServiceDic.Remove(uniqueIdentifier);
        }

        /// <summary>
        /// 暂时不公有
        /// </summary>
        /// <param name="uniqueIdentifier"></param>
        /// <returns></returns>
        internal IUNetOutgoingMessage CreateMessage(string uniqueIdentifier)
        {
            var service = GetChannelService(uniqueIdentifier);
            return service?.CreateMessage(uniqueIdentifier);
        }

        /// <summary>
        /// 暂时不公有
        /// </summary>
        /// <param name="uniqueIdentifier"></param>
        /// <returns></returns>
        internal UNetSendResult Send(string uniqueIdentifier, IUNetOutgoingMessage message)
        {
            var service = GetChannelService(uniqueIdentifier);
            return service.Send(uniqueIdentifier, message);
        }

        public UNetSendResult Send(string uniqueIdentifier, byte group, byte cmd, byte[] data)
        {
            var service = GetChannelService(uniqueIdentifier);
            return service.Send(uniqueIdentifier, group, cmd, data);
        }

        public IUNetIncomingMessage ReadMessage(string uniqueIdentifier)
        {
            var service = GetChannelService(uniqueIdentifier);
            return service?.ReadMessage(uniqueIdentifier);
        }
        /// <summary>
        /// 不使用主线程同步的方法读取消息
        /// 直接ConcurrentQueue的线程安全特性，直接读取消息
        /// </summary>
        /// <param name="uniqueIdentifier"></param>
        /// <returns></returns>
        public IUNetIncomingMessage ReadMessageAsync(string uniqueIdentifier)
        {
            var service = GetChannelService(uniqueIdentifier);
            return service?.ReadMessageAsync(uniqueIdentifier);
        }
        
        public void RecycleMessage(string uniqueIdentifier, IUNetIncomingMessage message)
        {
            var service = GetChannelService(uniqueIdentifier);
            service?.RecycleMessage(uniqueIdentifier, message);
        }

        public UNetConnectStatus GetConnectStatus(string uniqueIdentifier)
        {
            var service = GetChannelService(uniqueIdentifier);
            if (service == null)
            {
                return UNetConnectStatus.InvalidConnect;
            }
            
            return service.GetConnectStatus(uniqueIdentifier);
        }
        
        /// <summary>
        /// 获取指定连接的服务器地址
        /// </summary>
        /// <param name="uniqueIdentifier">连接id</param>
        /// <returns>连接的远程服务器地址</returns>
        public string GetConnectIP(string uniqueIdentifier)
        {
            var service = GetChannelService(uniqueIdentifier);
            if(service == null)
            {
                return string.Empty;
            }
            
            return service.GetConnectIP(uniqueIdentifier);
        }
        
        /// <summary>
        /// 获取指定连接的UGate服务器时间戳；此时间戳，是上一次心跳包同步的；
        /// 注意：必须在连接状态下才可以获取到有效同步时间
        /// </summary>
        /// <param name="uniqueIdentifier">连接id</param>
        /// <returns>由心跳包同步的UGate服务器时间戳</returns>
        public long GetServerTimestamp(string uniqueIdentifier)
        {
            var service = GetChannelService(uniqueIdentifier);
            if(service == null)
            {
                return 0;
            }
            
            return service.GetConnectServerTimestamp(uniqueIdentifier);
        }

        private bool ContainChannelService(UNetServiceType serviceType)
        {
            return channelServices.ContainsKey(serviceType);
        }
        
        private IUNetChannelService GetChannelService(UNetServiceType serviceType)
        {
            if (!channelServices.TryGetValue(serviceType, out IUNetChannelService service))
            {
                Log.ULogClient.ReportInfo(Log.ULogClient.TagUNet,"GetChannelService","Invalid service type");
                throw new NotImplementedException($"{serviceType} not support.");
            }

            return service;
        }

        private IUNetChannelService GetChannelService(string uniqueIdentifier)
        {
            if (!loopUpServiceDic.TryGetValue(uniqueIdentifier, out IUNetChannelService service))
            {
                return null;
            }

            return service;
        }

        private IUNetChannelService CreateService(UNetConfiguration configuration)
        {
            IUNetChannelService service = null;
            switch (configuration.ServiceType)
            {
                case UNetServiceType.TCPService:
                    service = new TCPChannelService();
                    break;
                
                case UNetServiceType.UDPService:
                    throw new NotImplementedException();
                    
                case UNetServiceType.WebsocketService:
                    service = WebsocketServiceManager.Instance.WebSocketService;
                    break;
                
                default:
                    throw new NotImplementedException();
            }
            
            service.Start(configuration);

            return service;
        }
        
    }
}
