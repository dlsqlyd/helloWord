using System.Diagnostics;
using DH.UNet.Utility;
#if DEBUG
using Debug = UnityEngine.Debug;
#endif

namespace DH.UNet.TCPService
{
    internal partial class TCPChannel
    {
        
        [Conditional("UNET_DEBUG")]
        private void LogDebug(string message)
        {
            if (ownerConnection.configuration.IsMessageTypeEnabled(UNetIncomingMessageType.DebugMessage))
            {
                message = $"[UNET_DEBUG] [{ownerConnection.UniqueIdentifier}] {message}";
                ReleaseMessage(ownerConnection.CreateLoggingMessage(UNetIncomingMessageType.DebugMessage, message));
            }
        }

        private void LogWarning(string message)
        {
            if (ownerConnection.configuration.IsMessageTypeEnabled(UNetIncomingMessageType.WarningMessage))
            {
#if UNET_DEBUG
                message = $"[UNET_DEBUG] [{ownerConnection.UniqueIdentifier}] {message}";          
#endif
                ReleaseMessage(ownerConnection.CreateLoggingMessage(UNetIncomingMessageType.WarningMessage, message));
            }
        }

        private void LogConnectStatusChange(UNetConnectStatus status, string message)
        {
#if UNET_DEBUG
            message = $"[UNET_DEBUG] [{ownerConnection.UniqueIdentifier}] {message}";          
#endif
            var statusMessage = ownerConnection.CreateLoggingMessage(UNetIncomingMessageType.StatusChange, message);
            statusMessage.ConnectStatus = status;
            ReleaseMessage(statusMessage);

            if (status == UNetConnectStatus.Connected)
            {
                connectTime = (UNetTime.Now - connectTime) * 1000;
                NetReporter.ReportConnectSuccess(ownerConnection.domainName,
                    remoteEndPoint.Address.ToString(), (int) ownerConnection.resolveDnsTime,
                    (int) connectTime,tryReconnectCount);
            }
        }

        private void LogError(string message)
        {
            if (ownerConnection.configuration.IsMessageTypeEnabled(UNetIncomingMessageType.ErrorMessage))
            {
#if UNET_DEBUG
                message = $"[DHLogDebug] [{ownerConnection.UniqueIdentifier}] {message}";          
#endif
                var incomingMessage =
                    ownerConnection.CreateLoggingMessage(UNetIncomingMessageType.ErrorMessage,
                        message);
                NetReporter.ReportNetworkError(incomingMessage,tryReconnectCount);
                ReleaseMessage(incomingMessage);
            }
        }

        private void LogError(int errorCode, string message)
        {
            if (!ownerConnection.configuration.IsMessageTypeEnabled(UNetIncomingMessageType.ErrorMessage)) 
                return;
            
#if UNET_DEBUG
            message = $"[UNET_DEBUG] [{ownerConnection.UniqueIdentifier}] {message}";          
#endif
            var incomingMessage = ownerConnection.CreateLoggingMessage(UNetIncomingMessageType.ErrorMessage, message);
            incomingMessage.ErrorCode = errorCode;
            incomingMessage.ServerAddress = remoteEndPoint.Address.ToString();
            incomingMessage.Port = remoteEndPoint.Port;
            NetReporter.ReportNetworkError(incomingMessage,tryReconnectCount);
            ReleaseMessage(incomingMessage);
        }
        
    }
}