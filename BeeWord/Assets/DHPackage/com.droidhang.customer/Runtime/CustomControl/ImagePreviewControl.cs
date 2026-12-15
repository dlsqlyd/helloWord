using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

namespace DH.Customer
{
    public class ImagePreviewControl
    {
        public RawImage RawImage;
        public string AssetsAddress;

        private Texture loadedTexture;

        public async UniTaskVoid LoadImage()
        {
            if (!loadedTexture)
            {
                Object.Destroy(loadedTexture);
                loadedTexture = null;
            }

            Texture2D texture;
#if UNITY_EDITOR
            texture = new Texture2D(4, 4);
            texture.LoadImage(System.IO.File.ReadAllBytes(AssetsAddress));
#else
#if BEEWORD_DH_ONLINE
            using ( var request = UnityWebRequestTexture.GetTexture(AssetsAddress,true))
            {
                var rsp = await request.SendWebRequest();
                if (rsp.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogError(rsp.error);
                    return;
                }
                
                // Get downloaded asset bundle
                texture = DownloadHandlerTexture.GetContent(rsp);
            }
#else
            return;
#endif
#endif
            
            RawImage.texture = texture;
            // 防止同时加载几个图片
            if (!loadedTexture)
            {
                Object.Destroy(loadedTexture);
                loadedTexture = null;
            }
            loadedTexture = texture;
        }

        public void Release()
        {
            if (!loadedTexture)
            {
                Object.Destroy(loadedTexture);
                loadedTexture = null;
            }
        }
    }
}