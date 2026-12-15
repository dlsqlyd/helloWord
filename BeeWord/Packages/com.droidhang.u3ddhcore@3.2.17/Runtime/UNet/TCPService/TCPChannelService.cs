using System.Collections.Generic;
using System.Net;
using System.Threading;

namespace DH.UNet.TCPService
{
    internal partial class TCPChannelService : IUNetChannelService
    {
        private UNetConfiguration configuration;
        private Thread networkThread;
        
        /// <summary>
        /// 主线程同步
        /// </summary>
        private readonly AutoResetEvent mainThreadResetEvent;
        
        private readonly UNetSafeQueue<BaseCommandMethod> commandMethodQueue = new UNetSafeQueue<BaseCommandMethod>(2);

        public UNetServiceType ServiceType => configuration.ServiceType;

        public TCPChannelService()
        {
            mainThreadResetEvent = new AutoResetEvent(false);
        }

        ~TCPChannelService()
        {
            mainThreadResetEvent?.Dispose();
            quitEvent?.Dispose();
        }

        public void Start(UNetConfiguration configuration)
        {
            this.configuration = configuration;

            networkThread = new Thread(new ThreadStart(NetworkLoop))
            {
                IsBackground = true, 
                Name = configuration.ThreadName
            };
            
            networkThread.Start();
        }

        public void Shutdown()
        {
            var commandMethod = ShutdownMethod.DefaultInstance;
            commandMethod.ResetMethod();
            commandMethodQueue.Enqueue(commandMethod);

            quitEvent.Set();
            
            mainThreadResetEvent.WaitOne();
            
            quitFlag = true;
            
            quitEvent.Reset();
        }

        public void ConnectAsync(UNetConnectConfiguration configuration, string domainName, int port)
        {
            var commandMethod = ConnectDomainNameAysncMethod.DefaultInstance;
            commandMethod.ResetMethod();
            
            commandMethod.Configuration = configuration;
            commandMethod.DomainName = domainName;
            commandMethod.Port = port;
            commandMethodQueue.Enqueue(commandMethod);
            
            mainThreadResetEvent.WaitOne();
        }

        public void Connect(UNetConnectConfiguration configuration, string domainName, int port)
        {
            var commandMethod = ConnectDomainNameMethod.DefaultInstance;
            commandMethod.ResetMethod();
            
            commandMethod.Configuration = configuration;
            commandMethod.DomainName = domainName;
            commandMethod.Port = port;
            commandMethodQueue.Enqueue(commandMethod);
            
            mainThreadResetEvent.WaitOne();
        }

        public void Connect(UNetConnectConfiguration configuration, IPAddress ipAddress, int port)
        {
            var commandMethod = ConnectIPAddressMethod.DefaultInstance;
            commandMethod.ResetMethod();
            
            commandMethod.Configuration = configuration;
            commandMethod.IpAddress = ipAddress;
            commandMethod.Port = port;
            commandMethodQueue.Enqueue(commandMethod);
            
            mainThreadResetEvent.WaitOne();
        }

        public void Reconnect(string uniqueIdentifier)
        {
            var commandMethod = ReconnectMethod.DefaultInstance;
            commandMethod.ResetMethod();
            
            commandMethod.UniqueIdentifier = uniqueIdentifier;
            commandMethodQueue.Enqueue(commandMethod);
            
            mainThreadResetEvent.WaitOne();
        }

        public void Close(string uniqueIdentifier)    
        {
            var commandMethod = CloseMethod.DefaultInstance;
            commandMethod.ResetMethod();
            
            commandMethod.UniqueIdentifier = uniqueIdentifier;
            commandMethodQueue.Enqueue(commandMethod);
            
            mainThreadResetEvent.WaitOne();
        }

        public UNetConnectStatus GetConnectStatus(string uniqueIdentifier)
        {
            var commandMethod = GetConnectStatusMethod.DefaultInstance;
            commandMethod.ResetMethod();
            
            commandMethod.UniqueIdentifier = uniqueIdentifier;
            commandMethodQueue.Enqueue(commandMethod);
            
            mainThreadResetEvent.WaitOne();

            return commandMethod.Result;
        }

        public string GetConnectIP(string uniqueIdentifier)
        {
            var commandMethod = GetConnectIPMethod.DefaultInstance;
            commandMethod.ResetMethod();

            commandMethod.UniqueIdentifier = uniqueIdentifier;
            commandMethodQueue.Enqueue(commandMethod);
            
            mainThreadResetEvent.WaitOne();

            return commandMethod.Result;
        }

        public long GetConnectServerTimestamp(string uniqueIdentifier)
        {
            var commandMethod = GetConnectServerTimestampMethod.DefaultInstance;
            commandMethod.ResetMethod();

            commandMethod.UniqueIdentifier = uniqueIdentifier;
            commandMethodQueue.Enqueue(commandMethod);
            
            mainThreadResetEvent.WaitOne();

            return commandMethod.Result;
        }

        public IUNetOutgoingMessage CreateMessage(string uniqueIdentifier)
        {
            var commandMethod = CreateMessageMethod.DefaultInstance;
            commandMethod.ResetMethod();
            
            commandMethod.UniqueIdentifier = uniqueIdentifier;
            commandMethodQueue.Enqueue(commandMethod);
            
            mainThreadResetEvent.WaitOne();

            return commandMethod.Result;
        }

        public UNetSendResult Send(string uniqueIdentifier, IUNetOutgoingMessage message)
        {
            var commandMethod = SendMessageMethod.DefaultInstance;
            commandMethod.ResetMethod();
            
            commandMethod.UniqueIdentifier = uniqueIdentifier;
            commandMethod.Message = message;
            commandMethodQueue.Enqueue(commandMethod);
            
            mainThreadResetEvent.WaitOne();

            return commandMethod.Result;
        }

        public UNetSendResult Send(string uniqueIdentifier, byte group, byte cmd, byte[] data)
        {
            var commandMethod = SendRawMethod.DefaultInstance;
            commandMethod.ResetMethod();
            
            commandMethod.UniqueIdentifier = uniqueIdentifier;
            commandMethod.Group = group;
            commandMethod.CMD = cmd;
            commandMethod.Data = data;
            commandMethodQueue.Enqueue(commandMethod);
            
            mainThreadResetEvent.WaitOne();

            return commandMethod.Result;
        }

        public IUNetIncomingMessage ReadMessage(string uniqueIdentifier)
        {
            var commandMethod = ReadMessageMethod.DefaultInstance;
            commandMethod.ResetMethod();
            
            commandMethod.UniqueIdentifier = uniqueIdentifier;
            commandMethodQueue.Enqueue(commandMethod);
            
            mainThreadResetEvent.WaitOne();

            return commandMethod.Result;
        }
        
        /// <summary>
        /// 不使用主线程同步的方法读取消息
        /// 直接ConcurrentQueue的线程安全特性，直接读取消息
        /// </summary>
        /// <param name="uniqueIdentifier"></param>
        /// <returns></returns>
        public IUNetIncomingMessage ReadMessageAsync(string uniqueIdentifier)
        {
            return ReadMessageInternal(uniqueIdentifier);
        }

        public void RecycleMessage(string uniqueIdentifier, IUNetIncomingMessage message)
        {
            var commandMethod = RecycleMessageMethod.DefaultInstance;
            commandMethod.ResetMethod();
            
            commandMethod.UniqueIdentifier = uniqueIdentifier;
            commandMethod.Message = message;
            commandMethodQueue.Enqueue(commandMethod);
            
            mainThreadResetEvent.WaitOne();
        }

    }
}