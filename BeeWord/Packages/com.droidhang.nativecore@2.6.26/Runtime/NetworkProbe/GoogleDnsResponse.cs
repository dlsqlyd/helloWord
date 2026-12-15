namespace DH.NetworkProbe
{
    internal class IpAnswer
    {
        public int TTL;
        /// <summary>
        ///  ip address
        /// </summary>
        public string data;
        public string name;
        public int type;
    }
        
    internal class ResponseMessage
    {
        public int Status;
        public IpAnswer[] Answer;
    }
}