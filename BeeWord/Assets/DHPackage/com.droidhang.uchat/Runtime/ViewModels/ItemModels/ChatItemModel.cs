using System;
using System.Collections.Generic;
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
    public class ChatItemModel : ObservableObject, ICircularScrollItem
    {
        public ChatItemType ItemType
        {
            get => itemType;
            set => Set(ref itemType, value);
        }

        public ChatRecordData ChatData
        {
            get => chatData;
            set => Set(ref chatData, value);
        }

        public bool FromSystem
        {
            get => fromSystem;
            set => Set(ref fromSystem, value);
        }

        public bool SizeCalculated
        {
            get => sizeCalculated;
            set => Set(ref sizeCalculated, value);
        }

        public bool Sending
        {
            get => sending;
            set => Set(ref sending, value);
        }

        public bool IsTranslating
        {
            get => isTranslating;
            set => Set(ref isTranslating, value);
        }

        public bool IsShowingFuncItem
        {
            get => isShowingFuncItem;
            set => Set(ref isShowingFuncItem, value);
        }

        public bool SendingError
        {
            get => sendingError;
            set => Set(ref sendingError, value);
        }

        public string ChatContent
        {
            get => chatContent;
            set
            {
                Set(ref chatContent, value);
                OnChatContentChanged();
            }
        }

        public string TranslateContent
        {
            get => translateContent;
            set => Set(ref translateContent, value);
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

        public bool GetOnlyLink
        {
            get => getOnlyLink;
            set => Set(ref getOnlyLink, value);
        }

        public Vector2 ContentSize
        {
            get => contentSize;
            set => Set(ref contentSize, value);
        }

        public Vector2 TranslatedContentSize
        {
            get => translatedContentSize;
            set => Set(ref translatedContentSize, value);
        }
        
        public SimpleCommand TranslateCmd
        {
            get => translateCmd;
            set => Set(ref translateCmd, value);
        }
        
        public SimpleCommand ClickHeaderCmd
        {
            get => clickHeaderCmd;
            set => Set(ref clickHeaderCmd, value);
        }
        
        public SimpleCommand HoldHeaderCmd
        {
            get => holdHeaderCmd;
            set => Set(ref holdHeaderCmd, value);
        }
        
        public SimpleCommand ShowLongPressMenuCmd
        {
            get => showLongPressMenuCmd;
            set => Set(ref showLongPressMenuCmd, value);
        }
        
        public SimpleCommand ReSendMessageCmd
        {
            get => reSendMessageCmd;
            set => Set(ref reSendMessageCmd, value);
        }
        
        public SimpleCommand ClickGuildNameCmd
        {
            get => clickGuildNameCmd;
            set => Set(ref clickGuildNameCmd, value);
        }
        
        public SimpleCommand ClickApplyGuildCmd
        {
            get => clickApplyGuildCmd;
            set => Set(ref clickApplyGuildCmd, value);
        }
        
        public SimpleCommand ClickHandleLinkCmd
        {
            get => clickHandleLinkCmd;
            set => Set(ref clickHandleLinkCmd, value);
        }

        public ChatViewModel OwnerChatVM => ownerChatVM;

        public UChatShareType ShareType => shareType;
        
        public RectTransform ContentBgRect { get; set; }

        public ShareJoinRoomData JoinRoomData { get; set; }

        private ChatItemType itemType = ChatItemType.Other;
        private ChatViewModel ownerChatVM;
        private ChatRecordData chatData;
        private bool fromSystem = false;
        private string chatContent = string.Empty;
        private string translateContent = string.Empty;
        private string translateAtStr = string.Empty;
        private bool sizeCalculated = false;
        private bool textSizeDirty = true;
        private bool sending = false;
        private bool isTranslating = false;
        private bool isShowingFuncItem = false;
        private bool sendingError = false;
        private float itemHeight;
        private float itemWidth;
        private bool getOnlyLink = false;
        private Vector2 contentSize;
        private Vector2 translatedContentSize;
        private Dictionary<string, object> paramData;
        private UChatShareType shareType = UChatShareType.Max;
        private RoleDigestDataModel paramPlayerDigestData;
        private List<ChatNetListenerHandle> addListenerList = new List<ChatNetListenerHandle>();
        private IMessage cacheSendMessage;
        private SimpleCommand translateCmd;
        private SimpleCommand clickHeaderCmd;
        private SimpleCommand holdHeaderCmd;
        private SimpleCommand showLongPressMenuCmd;
        private SimpleCommand reSendMessageCmd;
        private SimpleCommand clickGuildNameCmd;
        private SimpleCommand clickApplyGuildCmd;
        private SimpleCommand clickHandleLinkCmd;
        
        public ChatItemModel(ChatRecordData data, ChatViewModel vm)
        {
            ownerChatVM = vm;
            ContentBgRect = null;
            JoinRoomData = new ShareJoinRoomData(ownerChatVM);
            
            UpdateMessageInfo(data);
            
            TranslateCmd = new SimpleCommand(() =>
            {
                Translate();
                ownerChatVM.ChatAdapter.PlayClickSound();
            });
            
            ClickHeaderCmd = new SimpleCommand(() =>
            {
                if (ChatData.Sender == 1)
                {
                    return;
                }
                var showPrivateChat = chatData.ChatChannelType != ChannelType.Team;
                ownerChatVM.ChatAdapter.OpenPlayerInfo(ChatData.SenderDigest.Id, showPrivateChat);
                ownerChatVM.ChatAdapter.PlayClickSound();
            });
            
            HoldHeaderCmd = new SimpleCommand(() =>
            {
                if (ChatData.Sender == 1 || ItemType == ChatItemType.Self)
                {
                    return;
                }

                if(ownerChatVM.CurrentChat is ChannelContentItemModel channel)
                {
                    channel.OnAtOnePlayer(ChatData.SenderDigest);
                }
                
                ownerChatVM.ChatAdapter.PlayClickSound();
            });
            
            ShowLongPressMenuCmd = new SimpleCommand(() =>
            {
                if (ChatData.Sender == 1)
                {
                    return;
                }

                if (ChatData.CurChatType == ChatType.Meme ||
                    ChatData.CurChatType == ChatType.Share ||
                    ChatData.CurChatType == ChatType.Topic)
                {
                    return;
                }

                if (ContentBgRect)
                {
                    var isSelf = ItemType == ChatItemType.Self;
                    ownerChatVM.ItemFunctionVM.Open(ContentBgRect, this, isSelf);
                    ownerChatVM.ChatAdapter.PlayClickSound();
                }
            });
            
            ReSendMessageCmd = new SimpleCommand(() =>
            {
                SendingError = false;
                Sending = true;
                ownerChatVM.CurrentChat.ReSendMessage(cacheSendMessage);
                ownerChatVM.ChatAdapter.PlayClickSound();
            });
            
            ClickGuildNameCmd = new SimpleCommand(() =>
            {
                if (paramData != null && paramData.TryGetValue("guildId", out var guildId))
                {
                    ownerChatVM.ChatAdapter.OpenGuildCard((long)guildId);
                }
            });
            
            ClickApplyGuildCmd = new SimpleCommand(() =>
            {
                ownerChatVM.ChatAdapter.OnApplyGuild(paramData);
            });
            
            ClickHandleLinkCmd = new SimpleCommand(() =>
            {
                HandleContentLink();
            });
        }

        public void Release()
        {
            ReferencePool.Release(ChatData);
            chatData = null;
            
            UnRegisterServerMessage();
        }

        public void UpdateMessageInfo(ChatRecordData chatData)
        {
            if (ChatData != null)
            {
                ReferencePool.Release(ChatData);
            }
            
            ChatData = chatData;
            paramData = null;

            ItemType = chatData.Sender == ownerChatVM.LoginInfo.RoleID ? ChatItemType.Self : ChatItemType.Other;

            Sending = false;
            SendingError = false;

            //判断是否是系统消息，并影响翻译按钮是否显示
            if (chatData.CurChatType != ChatType.Text)
            {
                FromSystem = true;
            }

            if (chatData != null)
            {
                if (chatData.MessageId == -1)
                {
                    ItemType = ChatItemType.Timeline;
                    return;
                }
                
                switch (chatData.CurChatType)
                {
                    case ChatType.Template:
                        ChatContent = ownerChatVM.ChatAdapter.GetSystemMessageContent(chatData.ChatContent);
                        break;
                    case ChatType.Share:
                        try
                        {
                            paramData = DHUtility.Json.ToObject<Dictionary<string, object>>(chatData.ChatContent);

                            if (paramData != null)
                            {
                                if (paramData.TryGetValue("shareType", out var eType))
                                {
                                    shareType = (UChatShareType) ((long) eType);

                                    if (paramData.TryGetValue("data", out var data))
                                    {
                                        var shareForgeDic = DHUtility.Json.ToObject<Dictionary<string, object>>((string)data);
                                        
                                        if (shareForgeDic != null)
                                        {
                                            if (shareForgeDic.TryGetValue("roomId", out var roomId))
                                            {
                                                JoinRoomData.RoomId = (int)(long)roomId;
                                                JoinRoomData.Valid = false;

                                                OwnerChatVM.ShareHelper.UnRegisterRoomDirtyAction(RefreshRoomStatus);
                                                OwnerChatVM.ShareHelper.RegisterRoomDirtyAction(RefreshRoomStatus);
                                                OwnerChatVM.ChatAdapter.QueryRoomStatus(JoinRoomData.RoomId);
                                            }
                                        }
                                        
                                        ChatContent = OwnerChatVM.ChatAdapter.GetTipContent("JoinRoomTitle");
                                    }
                                }
                            }
                        }
                        catch (Exception e)
                        {
                            DHLog.Error($"[UChat] ChatItemMode parse message exception:{e}");
                        }
                        break;
                    default:
                    {
                        ChatContent = chatData.ChatContent;
                        CheckIsAllEmoji();

                        if (chatData.AtId > 0)
                        {
                            translateAtStr = Regex.Match(ChatContent, @" <link=.*</link> ").Value;
                        }
                        break;
                    }
                }

                if (ownerChatVM.ReceivedMsgChannel != ChannelType.None)
                {
                    ownerChatVM.NewestMessageVM.OnReceiveMessage(ownerChatVM.ReceivedMsgChannel, this);
                }
            }
        }

        public void SelfSendMessage(IMessage message)
        {
            Sending = true;
            cacheSendMessage = message;
        }

        public void OnSendError()
        {
            Sending = false;
            SendingError = true;
        }

        public void CopyChatContent()
        {
            var match = Regex.Match(ChatContent, "<color=#\\w+>(.*)</color>");
            if (match.Success)
            {
                var newStr = Regex.Replace(ChatContent, " <link=.*</link>", match.Groups[1].Value);
                DeviceUtility.CopyToClipboard(newStr);
            }
            else
            {
                DeviceUtility.CopyToClipboard(ChatContent);
            }
            
            OwnerChatVM.ChatAdapter.OnCopyContentSuccess();
            OwnerChatVM.ChatAdapter.PlayClickSound();
        }

        public void ReportChatContentFunc()
        {
            ownerChatVM.ReportPlayerVM.ReportPlayer(ChatData.MessageId);
            ownerChatVM.ChatAdapter.PlayClickSound();
        }

        public void HandleContentLink()
        {
            if (paramData != null)
            {
                ownerChatVM.ChatAdapter.HandleShareContent(paramData, shareType);
            }
        }
        
        public void OnBindCallback(int itemIndex)
        {
            ownerChatVM?.CurrentChat.OnReadChatItem(itemIndex);
        }
        
        public void CalculateItemSize()
        {
            if (ItemType == ChatItemType.Timeline)
            {
                ItemHeight = ChatItemSizeSettings.TimelineHeight;
                return;
            }
            
            if (ShareType == UChatShareType.JoinRoom)
            {
                ItemHeight = ChatItemSizeSettings.JoinRoomHeight;
                return;
            }
            
            var calculateTextSizeFunc = ownerChatVM.CalculateTextSizeFunc;

            if (calculateTextSizeFunc != null && TextSizeDirty)
            {
                TextSizeDirty = false;
                ContentSize = calculateTextSizeFunc(ChatContent);
                if (ContentSize.x < 0 || ContentSize.y < 0)
                {
                    return;
                }

                SizeCalculated = false;

                var translateContentSize = Vector2.zero;

                if (!string.IsNullOrEmpty(TranslateContent))
                {
                    translateContentSize = calculateTextSizeFunc(TranslateContent);
                    translateContentSize.y += ChatItemSizeSettings.TranslateAdditionHeight;
                }
                TranslatedContentSize = translateContentSize;

                var itemHeightOffset = ChatItemSizeSettings.ChatItemHeightOffset;
                var totalHeight = ContentSize.y + itemHeightOffset + TranslatedContentSize.y;
                
                ItemHeight = Mathf.Max(totalHeight, ChatItemSizeSettings.ChatItemMinHeight);
                SizeCalculated = true;
            }
        }

        public long GetPrivateChannelRoleId()
        {
            return ItemType == ChatItemType.Timeline ? chatData.Receiver : chatData.Sender;
        }

        public void RefreshChatItem()
        {
            if (JoinRoomData is { Valid: true })
            {
                OwnerChatVM.ChatAdapter.QueryRoomStatus(JoinRoomData.RoomId);
            }
        }

        private void RegisterServerMessage()
        {
            addListenerList.Clear();
            addListenerList.Add(ChatNetworkManager.Instance.AddListener((int) ChatProtoMsgType.MsgId.Translate,
                (responseData, requestData) =>
                {
                    OnTranslateContent(responseData);
                }));
        }

        private void UnRegisterServerMessage()
        {
            foreach (var listenerHandle in addListenerList)
            {
                ChatNetworkManager.Instance.RemoveListener(listenerHandle);
            }
            
            addListenerList.Clear();
        }

        private void Translate()
        {
            IsTranslating = true;
            var text = ChatContent;

            if (ChatData.AtId > 0)
            {
                text = ChatContent.Replace(translateAtStr, "</link>");
            }
            
            RegisterServerMessage();
            ChatNetworkManager.Instance.Send(ChatProtoMsgType.MsgId.Translate, new TranslateReq()
            {
                Text = text,
                Target = ownerChatVM.LoginInfo.Language,
                MessageID = ChatData.MessageId
            });
        }

        private void OnTranslateContent(IMessage message)
        {
            if (message is TranslateRsp reply)
            {
                if (reply.MessageID == ChatData.MessageId)
                {
                    UnRegisterServerMessage();
                    var errorCode = reply.Error.ErrCode;
                    
                    DHLog.Debug($"===ChatItemModel:OnTranslateContent errCode ==={errorCode}");
                    if (errorCode == 0)
                    {
                        TranslateContent = reply.Text;
                        if (ChatData.AtId > 0) //有替换掉地 @信息
                        {
                            TranslateContent = TranslateContent.Replace("</link>", translateAtStr);
                        }

                        TextSizeDirty = true;
                    }
                    else
                    {
                        ownerChatVM.OnError(errorCode, "[Chat][TranslateContent]");
                    }

                    IsTranslating = false;
                }
            }
        }

        private void CheckIsAllEmoji()
        {
            GetOnlyLink = false;
        }

        private void OnChatContentChanged()
        {
            ownerChatVM.NewestMessageVM.OnChatContentChanged(ChatData.MessageId);
        }

        private void RefreshRoomStatus(int roomId, bool valid)
        {
            if (JoinRoomData != null && JoinRoomData.RoomId == roomId)
            {
                JoinRoomData.Valid = valid;
            }
        }
    }
}
