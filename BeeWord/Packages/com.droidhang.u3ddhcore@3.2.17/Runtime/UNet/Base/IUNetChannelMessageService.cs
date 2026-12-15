using System.IO;
using DH.UNet.Impl;

namespace DH.UNet
{
    internal interface IUNetChannelMessageService
    {
        int ReadBodyLength(CircularBuffer circularBuffer);
        bool Serialize(UNetOutgoingMessage message, MemoryStream destination);
        bool Deserialize(UNetIncomingMessage message);
    }
}