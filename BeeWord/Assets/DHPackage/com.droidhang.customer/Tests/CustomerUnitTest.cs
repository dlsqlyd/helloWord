#if BEEWORD_DH_ONLINE
using System;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

namespace DH.Customer.Tests
{
    public class CustomerUnitTest : MonoBehaviour
    {
        public class DoloresCustomerAdapter : ICustomerAdapter
        {
            public void Debug(string info)
            {
                UnityEngine.Debug.Log(info);
            }

            public void Toast(string message)
            {
                throw new NotImplementedException();
            }

            public string GetTipContent(string key, params object[] args)
            {
                return string.Empty;
            }

            public void OpenDlg<KSource>(UCustomerUIKey uiKey, KSource source) where KSource : class
            {
            }

            public void OpenMessageDlg(Action<bool> resultCallback,string messageKey)
            {
                DelayCallback(resultCallback).Forget();
            }

            public void ShowLoading(bool flag)
            {
                throw new NotImplementedException();
            }

            private async UniTaskVoid DelayCallback(Action<bool> resultCallback)
            {
                await UniTask.Delay(1000);
                resultCallback?.Invoke(true);
            }

            public void CloseDlg(UCustomerUIKey uiKey)
            {
            }

            public void PlayClickSound()
            {
            }

            public void OnRedPointRefresh(bool redPoint)
            {
                UnityEngine.Debug.Log($"[UCustomer][RedPoint] {redPoint}");
            }

            public void OnChatNetworkError(long errorCode)
            {
                UnityEngine.Debug.LogError(errorCode);
            }

            public void LogError(string errorInfo)
            {
                UnityEngine.Debug.LogError(errorInfo);
            }

            public void Release()
            {
                throw new System.NotImplementedException();
            }

            public void UseFontAsset(TMP_Text text)
            {
                throw new NotImplementedException();
            }
        }

        [ContextMenu(nameof(ConnectTest))]
        public void ConnectTest()
        {
            ConnectTestInternal().Forget();
        }
        
        [ContextMenu(nameof(UploadImageTest))]
        public void UploadImageTest()
        {
            UploadImage().Forget();
        }

        private async UniTaskVoid ConnectTestInternal()
        {
            await UCustomer.Instance.Init(new DoloresCustomerAdapter());
            UCustomer.Instance.OpenCustomer();
        }

        private async UniTaskVoid UploadImage()
        {
            var url = "https://oss-cn-hangzhou.aliyuncs.com";
            var accessKeyId = "";
            var accessKeySecret = "";
            var date = DateTime.Now.ToString("ddd, dd MMM yyy HH':'mm':'ss 'GMT'");
            var verb = "PUT";
            var bucketName = "aics-file-1253910622";
            var objectName = "testtool/test.png";
            var canonicalizedResource = $"/{bucketName}/{objectName}";
            var signData = $"{verb}{date}{canonicalizedResource}";
            var signature = CustomerViewModel.GetHMACBase64(signData, accessKeySecret);
            var authorization = $"OSS {accessKeyId}:{signature}";
            var data = System.IO.File.ReadAllBytes("GameAssets/UI/Image/announcement/announcement_banner.png");
            var request = UnityWebRequest.Put(url,data);
            request.SetRequestHeader("Authorization",authorization);
            request.SetRequestHeader("Content-Length",data.Length.ToString());
            var result = await request.SendWebRequest();
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(request.error);
            }
            else
            {
                Debug.Log("upload file success");
            }
        }
    }
}
#endif
