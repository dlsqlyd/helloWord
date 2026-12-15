using System;
using System.Collections.Generic;
using DH.UIFramework.Commands;
using DH.UIFramework.Observables;
using DHFramework;
using Google.Protobuf;
using UChat;

namespace DH.UChat
{
    public partial class ChatViewModel
    {
        public void Share2ChatChannel(UChatShareType shareType, ChannelType channelType, object data, bool openDlg = true)
        {
            if (!initialized)
            {
                DHLog.Error("[ChatViewModel]please initialize ChatViewModel");
                return;
            }

            if (channelType == ChannelType.Private)
            {
                return;
            }

            if (openDlg && !enterChat)
            {
                chatAdapter.OpenDlg(UChatUIKey.ChatDlg, this, false);
            }

            Login();

            if (openDlg)
            {
                EnterChat = true;
            }
            
            CurrentChat = GetChatContentItemModel(chatChannels, (long) channelType);
            
            if (CurrentChat is ChannelContentItemModel channelChat)
            {
                channelChat.SendShareMessage(shareType, ChatType.Share, data);
            }
        }
        
        public void Share2PrivateChat(UChatShareType shareType, long roleId, object data)
        {
            if (!initialized)
            {
                DHLog.Error("[ChatViewModel]please initialize ChatViewModel");
                return;
            }
            
            OpenPrivate(roleId);
            
            CurrentChat.SendShareMessage(shareType, ChatType.Share, data);
        }
    }
}