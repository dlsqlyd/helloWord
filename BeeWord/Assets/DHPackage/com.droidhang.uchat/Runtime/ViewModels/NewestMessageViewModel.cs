using DH.UIFramework.Commands;
using DH.UIFramework.ViewModels;
using UChat;
using UnityEngine;

namespace DH.UChat
{
    public class NewestMessageViewModel : ViewModelBase
    {
        private Color playerNameColor = new Color(1, 224f/255f, 121f/255f);
        private Color contentColor = new Color(1,252f/255f, 224f/255f);
        
        public SimpleCommand OpenChatUICmd
        {
            get => openChatUICmd;
            set => Set(ref openChatUICmd, value);
        }
        
        public string ChatContent
        {
            get => chatContent;
            set => Set(ref chatContent, value);
        }
        
        private SimpleCommand openChatUICmd;
        private ChatViewModel chatViewModel;
        private ChannelType channelType;
        private ChatItemModel chatItem;
        private string chatContent;

        public NewestMessageViewModel(ChatViewModel chatVm)
        {
            chatViewModel = chatVm;
            
            OpenChatUICmd = new SimpleCommand(OpenChatUI);
            ChatContent = "";
        }

        public void OnReceiveMessage(ChannelType channelType, ChatItemModel chatItem)
        {
            this.chatItem = chatItem;
            this.channelType = channelType;
            RefreshChatContent();
        }

        public void OnChatContentChanged(long msgId)
        {
            if (chatItem != null && chatItem.ChatData != null && chatItem.ChatData.MessageId == msgId)
            {
                RefreshChatContent();
            }
        }

        private void OpenChatUI()
        {
            if (chatItem == null || !chatViewModel.ChatAdapter.CanEnterChannel(channelType))
            {
                return;
            }

            chatViewModel.SetShowList();
            if (channelType == ChannelType.Private)
            {
                chatViewModel.OpenPrivate(chatItem.GetPrivateChannelRoleId());
            }

            else
            {
                chatViewModel.Open(channelType);
            }
        }

        private void RefreshChatContent()
        {
            ChatContent = $"<color=#FFE079>{chatItem.ChatData.SenderDigest.NameWithGuildSimpleName}:</color><color=#FFFCE0>{chatItem.ChatContent}</color>";
        }
    }
}
