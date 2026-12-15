using DH.UIFramework.Observables;
using DHFramework;
using Google.Protobuf;
using UChat;

namespace DH.UChat
{
    public class ChatRecordData : ObservableObject, IReference
    {
        public long MessageId
        {
            get => messageId;
            set => messageId = value;
        }

        public ChatType CurChatType
        {
            get => curChatType;
            set => curChatType = value;
        }

        public string ChatContent
        {
            get => chatContent;
            set => chatContent = value;
        }

        public long Sender
        {
            get => sender;
            set => sender = value;
        }
        
        public long SendTime
        {
            get => sendTime;
            set => sendTime = value;
        }

        public RoleDigestDataModel SenderDigest
        {
            get => senderDigest;
            set => Set(ref senderDigest, value);
        }

        public long Receiver
        {
            get => receiver;
            set => receiver = value;
        }

        public ChannelType ChatChannelType
        {
            get => chatChannelType;
            set => chatChannelType = value;
        }

        public string CurrentChannelId
        {
            get => currentChannelId;
            set => currentChannelId = value;
        }

        public long AtId
        {
            get => atId;
            set => atId = value;
        }

        private long messageId = -1;
        private ChatType curChatType;
        private string chatContent;
        private long sendTime = 0;
        private long sender;
        private long receiver;
        private RoleDigestDataModel senderDigest;
        private ChannelType chatChannelType;
        private string currentChannelId;
        private long atId;

        public void Clear()
        {
            messageId = -1;
            curChatType = ChatType.Text;
            chatContent = "";
            sendTime = 0;
            sender = 0;
            receiver = 0;
            senderDigest = null;
            chatChannelType = ChannelType.None;
            currentChannelId = string.Empty;
            atId = 0;
        }

        public static ChatRecordData GetOneChatRecordData(IMessage message)
        {
            var data = ReferencePool.Acquire<ChatRecordData>();
            global::UChat.RoleDigest roleDigest = null;

            if (message is PrivateChatInfo privateChat)
            {
                data.MessageId = privateChat.MessageID;
                data.CurChatType = privateChat.ChatType;
                data.ChatContent = privateChat.ChatContent.ToStringUtf8();
                data.Sender = privateChat.Sender;
                data.SendTime = privateChat.SenderTime;
                roleDigest = privateChat.SenderDigest;
                data.Receiver = privateChat.Receiver;
            }
            else if (message is ChannelChatInfo channelChat)
            {
                data.MessageId = channelChat.MessageID;
                data.CurChatType = channelChat.ChatType;
                data.ChatContent = channelChat.ChatContent.ToStringUtf8();
                data.Sender = channelChat.Sender;
                data.SendTime = channelChat.SenderTime;
                roleDigest = channelChat.SenderDigest;
                data.ChatChannelType = channelChat.ChannelType;
                data.CurrentChannelId = channelChat.ChannelID;
                data.AtId = channelChat.At;
            }

            if (roleDigest != null && data.sender > 1)
            {
                if (data.MessageId > 0)
                {
                    ChatDataCacheManager.Instance.UpdateChatDigest(roleDigest, data.SendTime);
                }
                
                data.SenderDigest = ChatDataCacheManager.Instance.GetDigest(roleDigest.Id);
            }
            
            return data;
        }
    }
}
