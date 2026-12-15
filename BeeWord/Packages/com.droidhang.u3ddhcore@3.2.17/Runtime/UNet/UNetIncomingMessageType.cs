using System;

namespace DH.UNet
{
    [Flags]
    public enum UNetIncomingMessageType
    {
        /// <summary>
        /// should never appear
        /// </summary>
        Error = 0,
        
        /// <summary>
        /// connect status changed
        /// </summary>
        StatusChange = 1 << 0,
        
        /// <summary>
        /// application data
        /// </summary>
        Data = 1 << 2,
        
        DebugMessage = 1 << 3,
        WarningMessage = 1 << 4,
        ErrorMessage = 1 << 5,
        
        HeartBeatMessage = 1 << 6,
        //ReconnectMessage = 1 << 7,
    }
}