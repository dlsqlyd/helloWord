using System;
using System.Security.Cryptography;
using System.Text;
using DHFramework;

namespace DH.Customer
{
    public partial class CustomerViewModel
    {
        public static string GetHMACBase64(String text, String key)
        {
            var enc = Encoding.UTF8;
            HMACSHA1 hmac = new HMACSHA1(enc.GetBytes(key));
            hmac.Initialize();

            byte[] buffer = enc.GetBytes(text);
            return Convert.ToBase64String(buffer);
        }
        
        public static String GetHMAC(String text, String key)
        {
            var enc = Encoding.UTF8;
            HMACSHA1 hmac = new HMACSHA1(enc.GetBytes(key));
            hmac.Initialize();

            byte[] buffer = enc.GetBytes(text);
            return BitConverter.ToString(hmac.ComputeHash(buffer)).Replace("-", "").ToLower();
        }
        
        private string GenerateToken()
        {
            var time = DHUtility.GetGameTime(DHUtility.TicksType.S);
            var payload = time.ToString();
            var signature = GetHMAC(payload, "dhgame");
                
            return  $"{payload}.{signature}";
        }

    }
}