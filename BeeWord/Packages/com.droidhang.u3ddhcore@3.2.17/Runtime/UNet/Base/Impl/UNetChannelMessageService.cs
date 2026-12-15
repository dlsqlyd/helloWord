using System;
using System.IO;
using System.Net;
using DH.UNet.Encrypt.Impl;
using DH.UNet.Impl;
using UnityEngine;
using zlib;

namespace DH.UNet.UNet.Base.Impl
{
    /// <summary>
    /// @TODO GC
    /// </summary>
    internal class UNetChannelMessageService : IUNetChannelMessageService
    {
        private readonly bool isLittleEndian;
        private readonly bool isCompress;

        private Rc4Encrypt encrypt;
        
        /// <summary>
        /// 数据包的头部长度，version + Compress + Seq + Group + Cmd 共8位
        /// </summary>
        private int HeaderLength => 8;
        
        /// <summary>
        /// 数据包头部长度，使用int类型表示，四个字节
        /// </summary>
        private int HeaderLengthBytesSize => 4;

        public UNetChannelMessageService()
        {
            isLittleEndian = BitConverter.IsLittleEndian;
            isCompress = false;
        }

        public void SetEncrypt(Rc4Encrypt encrypt)
        {
            this.encrypt = encrypt;
        }
        
        public int ReadBodyLength(CircularBuffer circularBuffer)
        {
            int bodyLength = 0;
            if (circularBuffer.HowManyCanRead >= HeaderLengthBytesSize)
            {
                byte[] head = circularBuffer.Read(HeaderLengthBytesSize);
                bodyLength = BitConverter.ToInt32(head, 0);
                if (isLittleEndian)
                {
                    bodyLength = IPAddress.NetworkToHostOrder(bodyLength);
                }
                if (bodyLength <= 0)
                {
                    bodyLength = -1;
                }
            }
            return bodyLength;
        }

        public bool Serialize(UNetOutgoingMessage message, MemoryStream destination)
        {
            try
            {
                //first write data package size, packageSize = header.length + data.length
                byte[] packageLengthData = null;
                int packageLength = message.PackDataLength + HeaderLength;
                if (isLittleEndian)
                {
                    packageLengthData = BitConverter.GetBytes(IPAddress.HostToNetworkOrder(packageLength));
                }
                else
                {
                    packageLengthData = BitConverter.GetBytes(packageLength);
                }

                destination.Write(packageLengthData, 0, packageLengthData.Length);

                var realSendBuffer = SerializeRaw(message);

                //is need encrypt
                if (message.Group != 0 || message.Cmd != 0)
                {
                    if (encrypt == null)
                    {
                        throw new NotImplementedException("Serialize Error! Rc4Encrypt is null");
                    }

                    realSendBuffer = encrypt.EncryptBytes(realSendBuffer);
                }

                destination.Write(realSendBuffer, 0, realSendBuffer.Length);
                return true;
                
            }
            catch (Exception)
            {
                return false;
            }
        }

        internal byte[] SerializeRaw(UNetOutgoingMessage message)
        {
            int packageLength = message.PackDataLength + HeaderLength;
            
            //create send buffer
            byte[] realSendBuffer = new byte[packageLength];

            //write head data
            byte version = 1;
            byte compress = (byte)(isCompress ? 1 : 0);
            realSendBuffer[0] = version;
            realSendBuffer[1] = compress;
            realSendBuffer[2] = message.Group;
            realSendBuffer[3] = message.Cmd;
            byte[] seqBytes = null;
            if (isLittleEndian)
            {
                seqBytes = BitConverter.GetBytes(IPAddress.HostToNetworkOrder(message.Seq));
            }
            else
            {
                seqBytes = BitConverter.GetBytes(message.Seq);
            }
            
            Array.Copy(seqBytes, 4, realSendBuffer, 4, 4);
            //seqBytes.CopyTo(realSendBuffer, 4);
            
            //write data
            Array.Copy(message.Data, 0, realSendBuffer, HeaderLength, message.PackDataLength);

            return realSendBuffer;
        }

        /// <summary>
        /// @TODO Array GC
        /// </summary>
        /// <param name="message"></param>
        /// <returns></returns>
        public bool Deserialize(UNetIncomingMessage message)
        {
            try
            {
                message.buffer = encrypt.DecryptBytes(message.buffer);

                DeserializeRaw(message);
                if (message.IsCompress)
                {
                    message.buffer = DeCompressBuffer(message.buffer);
                }

                return true;
                
            }
            catch (Exception)
            {
                return false;
            }
        }

        internal void DeserializeRaw(UNetIncomingMessage message)
        {
            //head
            message.Version = message.buffer[0];
            message.IsCompress = message.buffer[1] != 0;
            message.Group = message.buffer[2];
            message.CMD = message.buffer[3];

            var seq = BitConverter.ToInt32(message.buffer, 4);
            if (isLittleEndian)
            {
                message.Seq = (uint) IPAddress.NetworkToHostOrder(seq);
            }
            else
            {
                message.Seq = (uint) seq;
            }

            //data, @TODO only copy
            Array.Reverse(message.buffer);
            Array.Resize(ref message.buffer, message.buffer.Length - HeaderLength);
            Array.Reverse(message.buffer);
        }

        private byte[] DeCompressBuffer(byte[] byteArray)
        {
            using (MemoryStream outMemoryStream = new MemoryStream())
            {
                using (ZOutputStream outZStream = new ZOutputStream(outMemoryStream))
                {
                    using (Stream inMemoryStream = new MemoryStream(byteArray))
                    {
                        byte[] buffer = new byte[inMemoryStream.Length];
                        int len;
                        while ((len = inMemoryStream.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            outZStream.Write(buffer, 0, len);
                        }
                        outZStream.Flush();
                        outZStream.finish();
                        return outMemoryStream.ToArray();
                    }
                }
            }
        }

        private byte[] CompressBuffer(byte[] byteArray)
        {
            using (MemoryStream outMemoryStream = new MemoryStream())
            {
                using (ZInputStream zInputStream = new ZInputStream(outMemoryStream))
                {
                    using (Stream inMemoryStream = new MemoryStream(byteArray))
                    {
                        byte[] buffer = new byte[inMemoryStream.Length];
                        int len;
                        while ((len = inMemoryStream.Read(buffer, 0, buffer.Length)) > 0)
                        {
                            zInputStream.Read(buffer, 0, len);
                        }

                        inMemoryStream.Flush();
                        return outMemoryStream.ToArray();
                    }
                }
            }
        }
        
    }
}