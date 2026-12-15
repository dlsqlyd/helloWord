using System.Collections.Generic;

namespace DH.UNet
{
    public enum UNetServiceType
    {
        Invalid = 0,
        TCPService = 1,
        UDPService = 2,
        WebsocketService = 3,
    }

    internal class UNetServiceTypeComparer : IEqualityComparer<UNetServiceType>
    {
        public bool Equals(UNetServiceType x, UNetServiceType y)
        {
            return (int)x == (int)y;
        }

        public int GetHashCode(UNetServiceType obj)
        {
            return (int) obj;
        }
    }
}