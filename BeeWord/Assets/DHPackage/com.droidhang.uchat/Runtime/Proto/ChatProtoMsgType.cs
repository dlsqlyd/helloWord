using System.Collections.Generic;
using UChat;
using System;

namespace DH.UChat
{
    public class ChatProtoMsgType
    {
        public enum MsgId
        {
            SecretKey = 0,
            Login = 1002,
            PrivateChat = 2001,
            PrivateRecord = 2002,
            PrivateList = 2003,
            ClosePrivate = 2004,
            PrivateDigest = 2005,
            PrivateRead = 2006,
            ChannelChat = 3001,
            ChannelRecord = 3002,
            Subscribe = 3003,
            Unsubscribe = 3004,
            ChannelList = 3005,
            ChangeChannel = 3006,
            ReadChannel = 3007,
            PushPrivateChat = 4001,
            PushChannelChat = 4002,
            PushJoinChannel = 4003,
            PushLeaveChannel = 4004,
            PushShieldMessage = 4005,
            PushShieldRole = 4006,
            PushSystemNotice = 4007,
            PushDigest = 4008,
            PushChannelInfo = 4009,
            ShieldRole = 5001,
            UnShieldRole = 5002,
            ShieldRoleList = 5003,
            Report = 6001,
            Translate = 6002,
        }

        public static Dictionary<MsgId, string> FromMsgId = new Dictionary<MsgId, string>
        {
            {MsgId.SecretKey, "SecretKey"},
            {MsgId.Login, "Login"},
            {MsgId.PrivateChat, "PrivateChat"},
            {MsgId.PrivateRecord, "PrivateRecord"},
            {MsgId.PrivateList, "PrivateList"},
            {MsgId.ClosePrivate, "ClosePrivate"},
            {MsgId.PrivateDigest, "PrivateDigest"},
            {MsgId.PrivateRead, "PrivateRead"},
            {MsgId.ChannelChat, "ChannelChat"},
            {MsgId.ChannelRecord, "ChannelRecord"},
            {MsgId.Subscribe, "Subscribe"},
            {MsgId.Unsubscribe, "Unsubscribe"},
            {MsgId.ChannelList, "ChannelList"},
            {MsgId.ChangeChannel, "ChangeChannel"},
            {MsgId.ReadChannel, "ReadChannel"},
            {MsgId.PushPrivateChat, "PushPrivateChat"},
            {MsgId.PushChannelChat, "PushChannelChat"},
            {MsgId.PushJoinChannel, "PushJoinChannel"},
            {MsgId.PushLeaveChannel, "PushLeaveChannel"},
            {MsgId.PushShieldMessage, "PushShieldMessage"},
            {MsgId.PushShieldRole, "PushShieldRole"},
            {MsgId.PushSystemNotice, "PushSystemNotice"},
            {MsgId.PushDigest, "PushDigest"},
            {MsgId.PushChannelInfo, "PushChannelInfo"},
            {MsgId.ShieldRole, "ShieldRole"},
            {MsgId.UnShieldRole, "UnShieldRole"},
            {MsgId.ShieldRoleList, "ShieldRoleList"},
            {MsgId.Report, "Report"},
            {MsgId.Translate, "Translate"},
        };

        public static Dictionary<MsgId, Type> ReqChatMsgMsgDict = new Dictionary<MsgId, Type>
        {
            {MsgId.SecretKey, typeof(SecretKeyReq)},
            {MsgId.Login, typeof(LoginReq)},
            {MsgId.PrivateChat, typeof(PrivateChatReq)},
            {MsgId.PrivateRecord, typeof(PrivateRecordReq)},
            {MsgId.PrivateList, typeof(PrivateListReq)},
            {MsgId.ClosePrivate, typeof(ClosePrivateReq)},
            {MsgId.PrivateRead, typeof(PrivateReadReq)},
            {MsgId.ChannelChat, typeof(ChannelChatReq)},
            {MsgId.ChannelRecord, typeof(ChannelRecordReq)},
            {MsgId.Subscribe, typeof(SubscribeReq)},
            {MsgId.Unsubscribe, typeof(UnsubscribeReq)},
            {MsgId.ChannelList, typeof(ChannelListReq)},
            {MsgId.ChangeChannel, typeof(ChangeChannelReq)},
            {MsgId.ReadChannel, typeof(ReadChannelReq)},
            {MsgId.ShieldRole, typeof(ShieldRoleReq)},
            {MsgId.UnShieldRole, typeof(UnShieldRoleReq)},
            {MsgId.ShieldRoleList, typeof(ShieldRoleListReq)},
            {MsgId.Report, typeof(ReportReq)},
            {MsgId.Translate, typeof(TranslateReq)},
            {MsgId.PrivateDigest, typeof(PrivateDigestReq)}
        };

        public static Dictionary<MsgId, Type> RsqChatMsgMsgDict = new Dictionary<MsgId, Type>
        {
            {MsgId.SecretKey, typeof(SecretKeyRsp)},
            {MsgId.Login, typeof(LoginRsp)},
            {MsgId.PrivateChat, typeof(PrivateChatRsp)},
            {MsgId.PrivateRecord, typeof(PrivateRecordRsp)},
            {MsgId.PrivateList, typeof(PrivateListRsp)},
            {MsgId.ClosePrivate, typeof(ClosePrivateRsp)},
            {MsgId.PrivateRead, typeof(PrivateReadRsp)},
            {MsgId.ChannelChat, typeof(ChannelChatRsp)},
            {MsgId.ChannelRecord, typeof(ChannelRecordRsp)},
            {MsgId.Subscribe, typeof(SubscribeRsp)},
            {MsgId.Unsubscribe, typeof(UnsubscribeRsp)},
            {MsgId.ChannelList, typeof(ChannelListRsp)},
            {MsgId.ChangeChannel, typeof(ChangeChannelRsp)},
            {MsgId.ReadChannel, typeof(ReadChannelRsp)},
            {MsgId.ShieldRole, typeof(ShieldRoleRsp)},
            {MsgId.UnShieldRole, typeof(UnShieldRoleRsp)},
            {MsgId.ShieldRoleList, typeof(ShieldRoleListRsp)},
            {MsgId.Report, typeof(ReportRsp)},
            {MsgId.Translate, typeof(TranslateRsp)},
            {MsgId.PrivateDigest, typeof(PrivateDigestRsp)},
            {MsgId.PushPrivateChat, typeof(PushPrivateChatReq)},
            {MsgId.PushChannelChat, typeof(PushChannelChatReq)},
            {MsgId.PushJoinChannel, typeof(PushJoinChannelReq)},
            {MsgId.PushLeaveChannel, typeof(PushLeaveChannelReq)},
            {MsgId.PushShieldMessage, typeof(PushShieldMessageReq)},
            {MsgId.PushShieldRole, typeof(PushShieldRoleReq)},
            {MsgId.PushSystemNotice, typeof(PushSystemNoticeReq)},
            {MsgId.PushDigest, typeof(RoleDigest)},
            {MsgId.PushChannelInfo, typeof(ChannelInfo)},
        };
    }
}