using System.Collections.Generic;
using DHFramework;
using Facebook.MiniJSON;
using LitJson;

namespace DH.NativeCore
{
    public sealed class RoleInfo
    {
        /// <summary>
        /// 必传参数
        /// 用户账号ID
        /// </summary>
        public string accountId = "";
        
        /// <summary>
        /// 必传参数
        /// 角色所在区服
        /// </summary>
        public string sid = "";

        /// <summary>
        /// 必传参数
        /// 角色所在服务器名称
        /// </summary>
        public string serverName = "";
        
        /// <summary>
        /// 必传参数
        /// 角色ID
        /// </summary>
        public string userId = "";
        
        /// <summary>
        /// 必传参数
        /// 角色名称
        /// </summary>
        public string userName = "";
        
        /// <summary>
        /// 必传参数
        /// 角色等级
        /// </summary>
        public string level = "";
        
        /// <summary>
        /// 必传参数
        /// 角色VIP等级
        /// </summary>
        public string vip = "";

        /// <summary>
        ///  若使用了社区功能，该参数必传
        ///  若未使用，该参数选填
        /// </summary>
        public string token = "";

        /// <summary>
        ///  游戏内头像编号
        ///  若使用了社区功能、客服功能，该参数必传
        ///  若未使用，该参数选填
        /// </summary>
        public string avatar = "";

        /// <summary>
        /// 必传参数
        /// 服务器在玩家登录时生成一个唯一的ID（格式为uid+13位时间戳 ）
        /// </summary>
        public string sessionId = "";

        /// <summary>
        ///  可选参数，请严格按照文档传入指定数据：https://dhgames2011.feishu.cn/docs/doccnnc0JKr6YMjdex3JP4sz2Ph#jBTKht
        /// </summary>
        [DHUtility.Json.JsonIgnore]
        public Dictionary<string, string> optional = new Dictionary<string, string>();


        static RoleInfo()
        {
            JsonMapper.RegisterExporter<RoleInfo>(ToJson);
        }
        
        private static void ToJson(RoleInfo info,JsonWriter writer)
        {
            writer.WriteObjectStart();
            var fields = info.GetType().GetFields();
            Dictionary<string,string> data = new Dictionary<string, string>();
            foreach (var field in fields)
            {
                if (field.IsDefined(typeof(DHUtility.Json.JsonIgnoreAttribute), false))
                {
                    continue;
                }
                
                writer.WritePropertyName(field.Name);
                writer.Write(field.GetValue(info).ToString());
            }

            foreach (var item in info.optional)
            {
                writer.WritePropertyName(item.Key);
                writer.Write(item.Value);
            }
            
            writer.WriteObjectEnd();
        }
    }
}