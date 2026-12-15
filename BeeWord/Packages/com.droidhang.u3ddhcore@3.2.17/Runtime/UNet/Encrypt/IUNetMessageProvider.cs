namespace DH.UNet.Encrypt
{
    internal interface IUNetMessageProvider
    {
        byte[] Pack(byte[] buffer, string key);
        byte[] UnPack(byte[] buffer, string key);
    }
}