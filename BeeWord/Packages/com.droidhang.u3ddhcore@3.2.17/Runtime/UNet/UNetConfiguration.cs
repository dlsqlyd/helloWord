namespace DH.UNet
{
    public sealed class UNetConfiguration
    {
        private UNetServiceType serviceType = UNetServiceType.TCPService;
        public UNetServiceType ServiceType
        {
            get => serviceType;
            set => serviceType = value;
        }

        private string threadName = "Service Thread";
        public string ThreadName
        {
            get => threadName;
            set => threadName = value;
        }
        
        public UNetConfiguration()
        {
            
        }
        
    }
}