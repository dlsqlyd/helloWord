using System;
using System.IO;
using System.Text;
using Cysharp.Threading.Tasks;
using DH.Foundations.FileSystem;
using UnityEngine.Networking;

namespace DH.NativeCore
{
    public class DHGameFileUtils
    {
        public static string SyncReadFileContent(string filePath)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            var androidFileSystemStream = new AndroidFileSystemStream(filePath, FileSystemAccess.Read, false);
            byte[] data = new byte[androidFileSystemStream.Length];
            androidFileSystemStream.Read(data, 0, data.Length);
            var strData = Encoding.UTF8.GetString(data);
            androidFileSystemStream.Close();
            return strData;
#else
            return File.ReadAllText(filePath);
#endif
        }

        public static async UniTask<string> AsyncReadFileContent(string filePath)
        {
            try
            {
#if (UNITY_WEBGL || WECHAT_MINI) && !UNITY_EDITOR
                var request = UnityWebRequest.Get(filePath);
                var op = await request.SendWebRequest();
                return op.downloadHandler.text;
#else
                return SyncReadFileContent(filePath);
#endif
            }
            catch (Exception e)
            {
                return "";
            }
        }
    }
}