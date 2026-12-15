using System;

namespace DH.UNet.Impl
{
    internal class UNetOutgoingMessage : IUNetOutgoingMessage
    {
        private UNetOutgoingMessageType messageType;
        private byte group;
        private byte cmd;
        private uint seq;
        private byte[] data;
        private int packDataLength;

        internal UNetOutgoingMessageType MessageType
        {
            get => messageType;
            set => messageType = value;
        }

        internal byte Group
        {
            get => group;
            set => group = value;
        }

        internal byte Cmd
        {
            get => cmd;
            set => cmd = value;
        }

        public uint Seq
        {
            get => seq;
            set => seq = value;
        }

        internal byte[] Data
        {
            get => data;
            set => data = value;
        }

        internal int PackDataLength
        {
            get => packDataLength;
            set => packDataLength = value;
        }

        public void Encode(byte group, byte cmd, byte[] data)
        {
            this.group = group;
            this.cmd = cmd;

            packDataLength = data.Length;
            // if (packDataLength <= 0)
            // {
            //     //invalid data length
            //     return;
            // }

            if (this.data == null)
            {
                this.data = new byte[0];
            }

            if (this.data.Length < packDataLength)
            {
                Array.Resize(ref this.data, packDataLength);
            }

            for (int i = 0; i < this.data.Length; i++)
            {
                this.data[i] = i < packDataLength ? data[i] : (byte)0;
            }
        }
        
        public void Reset()
        {
            group = 0;
            cmd = 0;
            seq = 0;
            packDataLength = 0;
        }
        
    }
}