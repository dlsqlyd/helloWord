using System.IO;
using System;
using System.Security.Cryptography;

namespace BGame.Battle
{
    public static class MD5Tool
    {
        /// <summary>
        /// 不建议使用有bug
        /// </summary> 
        public static string GetFileMD5(string filePath)
        {
            try
            {
                FileInfo fileTmp = new FileInfo(filePath);
                if (fileTmp.Exists)
                {
                    FileStream fs = new FileStream(filePath, FileMode.Open);
                    int len = (int)fs.Length;
                    byte[] data = new byte[len];
                    fs.Close();

                    return GetMD5(data);
                }
                return "";
            }
            catch (FileNotFoundException e)
            {
                return "";
            }
        }

        //public static string GetObjectMD5(object obj)
        //{
        //    if (obj == null)
        //    {
        //        Debug.LogError("obj is Null !");
        //        return "";
        //    }

        //    return GetMD5(ByteTool.Object2Bytes(obj));
        //}

        public static int GetStringToHash(string content)
        {
            return GetHashMD5(System.Text.Encoding.Default.GetBytes(content));
        }

        public static string GetMD5(byte[] data)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            byte[] result = md5.ComputeHash(data);
            string fileMD5 = "";
            foreach (byte b in result)
            {
                fileMD5 += Convert.ToString(b, 16);
            }
            if (!String.IsNullOrEmpty(fileMD5))
            {
                return fileMD5;
            }

            return "";
        }

        public static string GetFileMD5New(string filePath)
        {
            using (var md5 = MD5.Create())
            {
                using (var stream = File.OpenRead(filePath))
                {
                    var hash = md5.ComputeHash(stream);
                    return BitConverter.ToString(hash).Replace("-", "").ToUpperInvariant();
                }
            }
        }

        public static int GetHashMD5(byte[] data)
        {
            MD5 md5 = MD5.Create();
            byte[] result = md5.ComputeHash(data);
            int count = result.Length;
            int hashCode = count;
            for (int i = 0; i < count; i++)
            {
                hashCode += Convert.ToInt32(result[i]);
            }
            return hashCode;
        }

        public static int ToHash(this string content)
        {
            return GetStringToHash(content);
        }
    }
}