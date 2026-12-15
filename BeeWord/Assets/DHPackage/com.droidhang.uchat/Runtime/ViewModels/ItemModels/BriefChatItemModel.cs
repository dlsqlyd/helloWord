using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.RegularExpressions;
using DH.NativeCore.Platform;
using DH.UIFramework.Commands;
using DH.UIFramework.Observables;
using DHFramework;
using Google.Protobuf;
using UChat;
using UnityEngine;

namespace DH.UChat
{
    public class BriefChatItemModel : ObservableObject, ICircularScrollItem
    {
        public ChatRecordData ChatData
        {
            get => chatData;
            set => Set(ref chatData, value);
        }

        public bool SizeCalculated
        {
            get => sizeCalculated;
            set => Set(ref sizeCalculated, value);
        }

        public string ChatContent
        {
            get => chatContent;
            set
            {
                Set(ref chatContent, value);
            }
        }

        public bool TextSizeDirty
        {
            get => textSizeDirty;
            set
            {
                Set(ref textSizeDirty, value);
                
                if(value)
                {
                    CalculateItemSize();
                }
            }
        }

        public float ItemHeight
        {
            get => itemHeight;
            set
            {
                Set(ref itemHeight, value); 
                
                OnItemSizeChangedCallback?.Invoke(CircularItemIdx, value);
            }
        }

        public float ItemWidth
        {
            get => itemWidth;
            set => Set(ref itemWidth, value);
        }

        public int CircularItemIdx { get; set; }
        public Action<int, float> OnItemSizeChangedCallback { get; set; }

        public Vector2 ContentSize
        {
            get => contentSize;
            set => Set(ref contentSize, value);
        }

        public ChatViewModel OwnerChatVM => ownerChatVM;

        private ChatViewModel ownerChatVM;
        private ChatRecordData chatData;
        private string chatContent = string.Empty;
        private bool sizeCalculated = false;
        private bool textSizeDirty = true;
        private float itemHeight;
        private float itemWidth;
        private Vector2 contentSize;
        
        public BriefChatItemModel(ChatRecordData data, ChatViewModel vm)
        {
            ownerChatVM = vm;
            
            UpdateMessageInfo(data);
        }

        public void Release()
        {
            ChatData = null;
        }

        public void UpdateMessageInfo(ChatRecordData chatData)
        {
            ChatData = chatData;
            var content = string.Empty;
           
            if (chatData != null)
            {
                switch (chatData.CurChatType)
                {
                    case ChatType.Template:
                        content = ownerChatVM.ChatAdapter.GetSystemMessageContent(chatData.ChatContent);
                        break;
                    case ChatType.Share:
                        content = $"[{OwnerChatVM.ChatAdapter.GetTipContent("JoinRoomTitle")}]";
                        break;
                    default:
                    {
                        content = chatData.ChatContent;
                        break;
                    }
                }

                var playerTitle = string.Empty;
                var title = ChatData.SenderDigest.Title;
                if (int.TryParse(title, out var titleQlt))
                {
                    playerTitle = ownerChatVM.ChatAdapter.GetPlayerTitle(titleQlt);
                }

                var playerName = ChatData.SenderDigest != null ? ChatData.SenderDigest.NameWithGuildSimpleName : "";
                ChatContent = $"{playerTitle}<#6DC2EA>{playerName}</color>:<#F4E8DF>{content}</color>";
                TextSizeDirty = true;
            }
        }

        public void OnBindCallback(int itemIndex)
        {
        }
        
        public void CalculateItemSize()
        {
            var calculateTextSizeFunc = ownerChatVM.CalculateBriefTextSizeFunc;

            if (calculateTextSizeFunc != null && TextSizeDirty)
            {
                TextSizeDirty = false;
                ContentSize = calculateTextSizeFunc(ChatContent);
                if (ContentSize.x < 0 || ContentSize.y < 0)
                {
                    return;
                }

                SizeCalculated = false;
                ItemHeight = ContentSize.y;
                SizeCalculated = true;
            }
        }
    }
}
