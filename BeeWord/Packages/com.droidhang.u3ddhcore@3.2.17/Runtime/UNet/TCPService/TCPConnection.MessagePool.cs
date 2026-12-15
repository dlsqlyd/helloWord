using DH.UNet.Impl;

namespace DH.UNet.TCPService
{
    internal partial class TCPConnection
    {
        private UNetSafeQueue<UNetIncomingMessage> incomingMessagesPool;
        private UNetSafeQueue<UNetOutgoingMessage> outgoingMessagePool;
        
        private void InitializeMessagePools()
        {
            //finally from configuration
            incomingMessagesPool = new UNetSafeQueue<UNetIncomingMessage>(configuration.MessagePoolCapacity);
            outgoingMessagePool = new UNetSafeQueue<UNetOutgoingMessage>(configuration.MessagePoolCapacity);
        }

        internal UNetOutgoingMessage CreateOutgoingMessage(UNetOutgoingMessageType msgType)
        {
            UNetOutgoingMessage outgoingMessage = null;
            if (outgoingMessagePool == null || !outgoingMessagePool.TryDequeue(out outgoingMessage))
            {
                outgoingMessage = new UNetOutgoingMessage();
            }
            
            outgoingMessage.Reset();
            outgoingMessage.MessageType = msgType;

            return outgoingMessage;
        }

        internal void Recycle(UNetOutgoingMessage message)
        {
            if (outgoingMessagePool == null || message == null)
                return;
            
            UNetException.Assert(outgoingMessagePool.Contains(message) == false, "Recyling already recycled outgoing message! Thread race?");
            
            message.Reset();
            if (outgoingMessagePool.Count < configuration.MessagePoolCapacity)
            {
                outgoingMessagePool.Enqueue(message);
            }
        }
        
        #region Incoming message
        
        internal UNetIncomingMessage CreateIncomingMessage(UNetIncomingMessageType msgType, byte[] data)
        {
            UNetIncomingMessage incomingMessage = null;
            if (incomingMessagesPool == null || !incomingMessagesPool.TryDequeue(out incomingMessage))
            {
                incomingMessage = new Impl.UNetIncomingMessage(msgType);
            }
            else
            {
                incomingMessage.MessageType = msgType;
            }
            
            incomingMessage.SetBuffer(data);

            return incomingMessage;
        }

        internal UNetIncomingMessage CreateLoggingMessage(UNetIncomingMessageType msgType, string message)
        {
            var incomingMessage = CreateIncomingMessage(msgType, null);
            incomingMessage.ErrorMsg = message;
            var remotePoint = masterChannel?.RemoteEndPoint;
            incomingMessage.ServerAddress = remotePoint?.Address.ToString() ?? domainName;
            incomingMessage.Port = port;
            return incomingMessage;
        }

        private void Recycle(UNetIncomingMessage message)
        {
            if (incomingMessagesPool == null || message == null)
                return;
            
            UNetException.Assert(incomingMessagesPool.Contains(message) == false, "Recyling already recycled incoming message! Thread race?");
            
            message.Reset();
            if (incomingMessagesPool.Count < configuration.MessagePoolCapacity)
            {
                incomingMessagesPool.Enqueue(message);
            }
        }

        #endregion

    }
}