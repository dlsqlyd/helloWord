using System;
using System.Collections.Generic;

namespace DH.Customer
{
    public class CustomerProtoMsgType
    {
        public enum MsgId
        {
            SecretKey = 0,
        }

        public static Dictionary<MsgId, string> FromMsgId = new Dictionary<MsgId, string>
        {
            //{MsgId.SecretKey, "SecretKey"},
        };

        public static Dictionary<MsgId, Type> ReqCustomerMsgMsgDict = new Dictionary<MsgId, Type>
        {
            //{MsgId.SecretKey, typeof(SecretKeyReq)},
     
        };

        public static Dictionary<MsgId, Type> RsqCustomerMsgMsgDict = new Dictionary<MsgId, Type>
        {
            //{MsgId.SecretKey, typeof(SecretKeyRsp)},
          
        };
    }
}