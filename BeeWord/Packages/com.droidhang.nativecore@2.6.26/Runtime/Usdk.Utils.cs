using System;
using Cysharp.Threading.Tasks;
using DHFramework;
using UnityEngine.Networking;

namespace DH
{
    /// <summary>
    /// 对项目组公开的服务
    /// </summary>
    public partial class Usdk
    {
        public static async UniTask<string> GetUrlEtagWrap(string url)
        {
            using (var request = UnityWebRequest.Head(url))
            {
                request.SetRequestHeader("If-None-Match", "");
                var op = await request.SendWebRequest();
                if (op == null)
                {
                    return string.Empty;
                }
            
                if (op.responseCode == 200)
                {
                    var etag = op.GetResponseHeader("etag");
                    return etag;
                }
                else
                {
                    return string.Empty;
                }
            }
        }
        
        
    }
}