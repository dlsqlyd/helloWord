using System;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;

namespace Slot.Game
{
    class ProgramHash
    {
        // GenerateHMAC 生成 HMAC 签名
        private static string test = "aBcDeFgHiJkLmNoPqRsTuVwXyZ123456=";
        public static string GenerateHMAC(string data, string key)
        {
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(key)))
            {
                byte[] hashMessage = hmac.ComputeHash(Encoding.UTF8.GetBytes(data));
                return BitConverter.ToString(hashMessage).Replace("-", "").ToLower();
            }
        }

        public static void Main()
        {
            // 要发送的数据
            // string data = "levelId=1001&dmg=10000";
            string data = "levelId=1001&iswin=False";
            // 生成签名
            string signature = GenerateHMAC(data, test);
            // UnityEngine.Debug.LogError($"Generated Signature: {signature}, {true.ToString()}-{false.ToString().ToLower()}");

            // 将数据和签名发送到服务端
            // （此处省略网络通信部分）
        }


        public static string Hash(string data)
        {
            // 假设这是客户端的密钥

            // 生成签名
            string signature = GenerateHMAC(data, test);
            return signature;
        }
    }
}