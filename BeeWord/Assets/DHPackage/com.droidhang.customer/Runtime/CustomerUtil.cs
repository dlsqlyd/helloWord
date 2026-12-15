using System;
using System.Text;
using UnityEngine.Networking;

namespace DH.Customer
{
    public static class CustomerUtil
    {
        public static UnityWebRequest CreatePost(string url,string postJson)
        {
#if BEEWORD_DH_ONLINE
            var data = Encoding.UTF8.GetBytes(postJson);
            var httpRequest = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST)
            {
                timeout = 10
            };

            httpRequest.SetRequestHeader("Content-Type", "application/json;charset=utf-8");
            httpRequest.uploadHandler = new UploadHandlerRaw(data);
            httpRequest.downloadHandler = new DownloadHandlerBuffer();

            return httpRequest;
#else
            throw new NotSupportedException("Customer HTTP is disabled.");
#endif
        }
        
        public static DateTime ConvertFromUnixTimestamp(double timestamp)
        {
            DateTime origin = DateTime.UnixEpoch;
            return origin.AddSeconds(timestamp);
        }
    }
}