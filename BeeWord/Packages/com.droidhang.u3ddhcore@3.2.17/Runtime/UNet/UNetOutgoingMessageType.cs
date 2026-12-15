namespace DH.UNet
{
    internal enum UNetOutgoingMessageType : byte
    {
        /// <summary>
        /// should never appear
        /// </summary>
        Error,
        
        UserData,
    }
}