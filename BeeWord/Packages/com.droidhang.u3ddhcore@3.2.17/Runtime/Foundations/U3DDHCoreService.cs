using System;
using System.Collections;
using System.Text;
using DH.Log;
using UnityEngine;
using UnityEngine.Networking;

namespace DH.Foundations
{
    public sealed class U3DDHCoreService : MonoBehaviour
    {
        private static U3DDHCoreService instance;

        public static U3DDHCoreService Instance
        {
            get
            {
                if (instance == null)
                {
                    GameObject obj = new GameObject("U3DDHCoreService");
                    instance = obj.AddComponent<U3DDHCoreService>();
                }

                return instance;
            }
        }

        private void Awake()
        {
            instance = this;
            
            DontDestroyOnLoad(gameObject);
        }

        private void OnDestroy()
        {
            instance = null;
        }

        internal void StartHttpRequest(string url, string json, Action<UnityWebRequest> postComplete, Action<UnityWebRequest> postError)
        {
            StartCoroutine(HttpPost(url, json, postComplete, postError));
        }
        
        private IEnumerator HttpPost(string url, string json, Action<UnityWebRequest> postComplete, Action<UnityWebRequest> postError)
        {
            //DHLog.Debug($"Start HttpPost json : {json}");
            
            if (string.IsNullOrEmpty(json))
            {
                yield break;
            }

            byte[] data = Encoding.UTF8.GetBytes(json);
            
            var httpRequest = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST);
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
            
            //DHLog.Debug($"End HttpPost");
        }
    }
}