using System.Runtime.InteropServices;

namespace DH.NativeCore.Platform
{
    public static class DeviceUtilityIOSNative
    {
#if UNITY_IOS && !UNITY_EDITOR
        [DllImport ("__Internal")]
        private static extern string getIOSLocaleCountry();
        
        [DllImport ("__Internal")]
        private static extern string getIOSLocaleLang();
        
        [DllImport ("__Internal")]
        private static extern long getStorageAvaiableSpaceIOS();

        [DllImport ("__Internal")]
        private static extern long getStorageTotalSpaceIOS();
        
        [DllImport ("__Internal")]
        private static extern string getIDFAIOS();
        
        [DllImport ("__Internal")]
        private static extern string getIDFVIOS();
        
        [DllImport ("__Internal")]
        private static extern string getUUIDIOS();
        
        [DllImport ("__Internal")]
        private static extern string getAppsFlyerUIDIOS();
        
        [DllImport ("__Internal")]
        private static extern string getSMServerIdIOS();

        [DllImport ("__Internal")]
        private static extern int getApplicationOpenFlag();
        
        [DllImport ("__Internal")]
        private static extern void copyText2ClipboardIOS(string text);
        
        [DllImport ("__Internal")]
        private static extern string getTextFromClipboardIOS();
        
        [DllImport ("__Internal")]
        private static extern string getDeviceToken();
#endif

        public static string GetIOSLocaleCountry()
        {
#if UNITY_IOS && !UNITY_EDITOR
            return getIOSLocaleCountry();
#else
            return "";
#endif
        }

        public static string GetIOSLocaleLang()
        {
#if UNITY_IOS && !UNITY_EDITOR
            return getIOSLocaleLang();
#else
            return "";
#endif
        }

        public static long GetStorageAvaiableSpaceIOS()
        {
#if UNITY_IOS && !UNITY_EDITOR
            return getStorageAvaiableSpaceIOS();
#else
            return 0;
#endif
        }

        public static long GetStorageTotalSpaceIOS()
        {
#if UNITY_IOS && !UNITY_EDITOR
            return getStorageTotalSpaceIOS();
#else
            return 0;
#endif
        }

        public static string GetIDFAIOS()
        {
#if UNITY_IOS && !UNITY_EDITOR
            return getIDFAIOS();
#else
            return "";
#endif
        }

        public static string GetIDFVIOS()
        {
#if UNITY_IOS && !UNITY_EDITOR
            return getIDFVIOS();
#else
            return "";
#endif
        }

        public static string GetUUIDIOS()
        {
#if UNITY_IOS && !UNITY_EDITOR
            return getUUIDIOS();
#else
            return "";
#endif
        }

        public static string GetAppsFlyerUIDIOS()
        {
#if UNITY_IOS && !UNITY_EDITOR
            return getAppsFlyerUIDIOS();
#else
            return "";
#endif
        }

        public static string GetSMServerIdIOS()
        {
#if UNITY_IOS && !UNITY_EDITOR
            return getSMServerIdIOS();
#else
            return "";
#endif
        }

        public static int GetApplicationOpenFlag()
        {
#if UNITY_IOS && !UNITY_EDITOR
            return getApplicationOpenFlag();
#else
            return 0;
#endif
        }
        
        public static void CopyText2ClipboardIOS(string text)
        {
#if UNITY_IOS && !UNITY_EDITOR
            copyText2ClipboardIOS(text);
#else
            
#endif
        }

        public static string GetTextFromClipboardIOS()
        {
#if UNITY_IOS && !UNITY_EDITOR
            return getTextFromClipboardIOS();
#else
            return "";
#endif
        }

        public static string GetDeviceToken()
        {
#if UNITY_IOS && !UNITY_EDITOR
            return getDeviceToken();
#else
            return "";
#endif
        }
        
    }
}