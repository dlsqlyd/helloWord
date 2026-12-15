using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading;
using DH.UNet.Impl;
using DH.UNet.Utility;

namespace DH.UNet.TCPService
{
    internal partial class TCPConnection
    {
        private readonly Dictionary<IPAddress, IUNetChannel> waitingConnectChannels;
        private readonly List<IUNetChannel> verifyConnectedChannels;
        private readonly UNetSafeQueue<IUNetChannel> failedConnectedChannels = new UNetSafeQueue<IUNetChannel>(8);

        private void ConnectedChannelUpdate()
        {
            if (waitingConnectChannels.Count > 0) 
            {
                return;
            }
            
            masterChannel?.Update();
        }

        private void WaitingConnectChannelUpdate()
        {
            if (targetAddressList != null)
            {
                foreach (IPAddress ip in targetAddressList)
                {
                    ConnectInternal(ip, port);
                }

                targetAddressList = null;
            }
            
            if (waitingConnectChannels.Count <= 0)
            {
                return;
            }

            foreach (var channel in waitingConnectChannels)
            {
                channel.Value.Update();
            }
        }

        private void VerifyConnectedChannelUpdate()
        {
            if (verifyConnectedChannels.Count <= 0)
            {
                return;
            }
            
            masterChannel = verifyConnectedChannels[0];
            
            verifyConnectedChannels.Clear();
            
            //clear other channel
            foreach (var channel in waitingConnectChannels)
            {
                if (masterChannel == channel.Value)
                {
                    continue;
                }

                channel.Value.Close();
            }
                
            waitingConnectChannels.Clear();
            failedConnectedChannels.Clear();
        }

        internal void ChannelConnectVerifySuccess(IUNetChannel channel)
        {
            verifyConnectedChannels.Add(channel);
        }

        private void CreateDNSErrorMessage(string errorMsg,long resolveTime,string domain)
        {
            dnsErrorMessage = new UNetIncomingMessage(UNetIncomingMessageType.ErrorMessage)
            {
                ErrorCode = UNetErrorCode.DNSParseDomainNameError,
                ErrorMsg = errorMsg,
                Domain = domain,
                ResolveTime = resolveTime,
                ServerAddress = string.Empty,
            };

            NetReporter.ReportNetworkError(dnsErrorMessage,0);
        }

        private void FailedConnectedChannelUpdate()
        {
            if (waitingConnectChannels.Count <= 0)
            {
                return;
            }
            
            if (failedConnectedChannels.Count <= 0)
            {
                return;
            }

            while (failedConnectedChannels.Count > 0)
            {
                if (!failedConnectedChannels.TryDequeue(out var failedChannel))
                {
                    continue;
                }
                
                TCPChannel channel = failedChannel as TCPChannel;
                if (channel == null)
                {
                    continue;
                }

                if (!waitingConnectChannels.ContainsKey(channel.RemoteEndPoint.Address))
                {
                    continue;
                }

                if (waitingConnectChannels.Count <= 1)
                {
                    continue;
                }
                
                var targetChannel = waitingConnectChannels[channel.RemoteEndPoint.Address];
                waitingConnectChannels.Remove(channel.RemoteEndPoint.Address);
                if (masterChannel == targetChannel)
                {
                    masterChannel = waitingConnectChannels.Values.First();
                }
                
                targetChannel.Close();
            }
        }
        
        /// <summary>
        /// 创建连接的结果失败
        /// </summary>
        /// <param name="channel"></param>
        internal void ChannelConnectVerifyFailed(IUNetChannel channel)
        {
            if (channel == null)
            {
                return;
            }
            
            failedConnectedChannels.Enqueue(channel);
        }

        #region MasterChannel

        private void SetMasterChannel(TCPChannel channel)
        {
            if (masterChannel != null)
            {
                return;
            }
                
            masterChannel = channel;
        }

        #endregion
        
    }
}