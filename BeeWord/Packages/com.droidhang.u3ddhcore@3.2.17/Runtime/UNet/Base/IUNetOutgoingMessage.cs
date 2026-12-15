namespace DH.UNet
{
    public interface IUNetOutgoingMessage
    {
        void Encode(byte group, byte cmd, byte[] data);
        void Reset();
    }
}