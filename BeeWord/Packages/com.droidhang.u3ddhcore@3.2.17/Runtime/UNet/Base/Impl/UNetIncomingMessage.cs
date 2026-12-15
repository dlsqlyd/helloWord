namespace DH.UNet.Impl
{
    internal class UNetIncomingMessage : IUNetIncomingMessage
    {
        private UNetIncomingMessageType messageType;
        private int errorCode;
        private string errorMsg;
        internal byte[] buffer;
        
        public UNetIncomingMessageType MessageType
        {
            get => messageType;
            internal set { messageType = value; }
        }

        public int ErrorCode
        {
            get => errorCode;
            set => errorCode = value;
        }

        public string ErrorMsg
        {
            get => errorMsg;
            set => errorMsg = value;
        }
        
        public UNetConnectStatus ConnectStatus { get; internal set; }

        public long HeartbeatSyncTimestamp { get; internal set; }

        public string ServerAddress { get; internal set; }
        
        public string Domain { get; internal set; }
        
        public long ResolveTime { get; internal set; }

        public int Port { get; internal set; }
        public byte Version { get; internal set; }
        public bool IsCompress { get; internal set; }
        public uint Seq { get; internal set; }
        public byte Group { get; internal set; }
        public byte CMD { get; internal set; }
        public byte[] Data => buffer;
        
        internal UNetIncomingMessage(UNetIncomingMessageType type)
        {
            messageType = type;
        }

        internal void Reset()
        {
            messageType = UNetIncomingMessageType.Error;
            errorCode = -1;
            errorMsg = string.Empty;
            Version = 0;
            IsCompress = false;
            Seq = 0;
            Group = 0;
            CMD = 0;
            buffer = null;
        }

        internal void SetBuffer(byte[] data)
        {
            buffer = data;
        }
    }
}