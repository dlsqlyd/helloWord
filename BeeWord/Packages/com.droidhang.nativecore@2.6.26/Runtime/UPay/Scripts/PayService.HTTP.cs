using System;
using System.Collections;
using System.Text;
using DHFramework;
using UnityEngine;
using UnityEngine.Networking;

namespace DH.NativeCore
{
    public partial class PayService
    {
        private UnityWebRequest httpRequest;
        private Coroutine requestCoroutine;

        internal void HttpPost(string url, string json, Action<UnityWebRequest> postComplete, Action<UnityWebRequest> postError)
        {
            DHLog.Debug($"HttpPost is->{url}");
            if (string.IsNullOrEmpty(json))
            {
                return;
            }

            if (httpRequest != null)
            {
                return;
            }
            
            requestCoroutine = StartCoroutine(HttpPostInternal(url, json, postComplete, postError));
        }

        internal void StopHttpPost()
        {
            if (httpRequest == null)
            {
                return;
            }
            
            httpRequest.Dispose();
            httpRequest = null;
            
            if(requestCoroutine != null) 
                StopCoroutine(requestCoroutine);
        }
        
        private IEnumerator HttpPostInternal(string url, string json, Action<UnityWebRequest> postComplete, Action<UnityWebRequest> postError)
        {
            DHLog.Debug($"Start HttpPost json : {json}");
            
            if (string.IsNullOrEmpty(json))
            {
                requestCoroutine = null;
                yield break;
            }

            if (httpRequest != null)
            {
                requestCoroutine = null;
                yield break;
            }
            
            byte[] data = Encoding.UTF8.GetBytes(json);
            
            httpRequest = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST);
            httpRequest.chunkedTransfer = true;
            httpRequest.timeout = 30;
            httpRequest.SetRequestHeader("Content-Type", "application/json;charset=utf-8");
            httpRequest.uploadHandler = new UploadHandlerRaw(data);
            httpRequest.downloadHandler = new DownloadHandlerBuffer();
            
            yield return httpRequest.SendWebRequest();
            if (httpRequest.isDone)
            {
                postComplete?.Invoke(httpRequest);
            }
            else
            {
                postError?.Invoke(httpRequest);
            }
            
            httpRequest.Dispose();
            httpRequest = null;
            requestCoroutine = null;

            DHLog.Debug($"End HttpPost");
        }
        
    }
}