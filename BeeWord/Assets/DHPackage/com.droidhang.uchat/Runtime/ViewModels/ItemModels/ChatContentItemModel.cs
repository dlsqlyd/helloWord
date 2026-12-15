using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DH.UIFramework.Commands;
using DH.UIFramework.Observables;
using DHFramework;
using Google.Protobuf;
using UChat;
using UnityEngine;
using UnityEngine.Scripting;

namespace DH.UChat
{
    public class ChatContentItemModel : ObservableObject
    {
        public long Id
        {
            get => id;
            set => Set(ref id, value);
        }
        
        public ObservableList<ChatItemModel> ChatRecords => chatRecords;
        public ObservableList<BriefChatItemModel> BriefChatRecords => briefChatRecords;

        public int MessageCount
        {
            get => messageCount;
            set
            {
                Set(ref messageCount, value);
                ownerChatVM?.RefreshRedPointState(Id, value);
            }
        }

        public int UITipMessageCount
        {
            get => uiTipMessageCount;
            set => Set(ref uiTipMessageCount, value);
        }

        public int TipsNewMsgCount
        {
            get => tipsNewMsgCount;
            set => Set(ref tipsNewMsgCount, value);
        }

        public bool ClientCreate
        {
            get => clientCreate;
            set => Set(ref clientCreate, value);
        }

        public bool ShowNoContent
        {
            get => showNoContent;
            set => Set(ref showNoContent, value);
        }

        public bool NoHistoryRecords
        {
            get => noHistoryRecords;
            set => Set(ref noHistoryRecords, value);
        }

        public string InputContent
        {
            get => inputContent;
            set => Set(ref inputContent, value);
        }

        public ChatTipsType TipsType
        {
            get => tipsType;
            set => Set(ref tipsType, value);
        }

        public int TipsAtMeChatIndex
        {
            get => tipsAtMeChatIndex;
            set => Set(ref tipsAtMeChatIndex, value);
        }

        public ChatItemModel NewestChatVM
        {
            get => newestChatVM;
            set => Set(ref newestChatVM, value);
        }

        public float SendMsgCd
        {
            get => sendMsgCd;
            set
            {
                Set(ref sendMsgCd, value);

                if (value < 0)
                {
                    SendMsgCd = 0;
                    ShowSendMsgCd = false;
                }
            }
        }

        public bool ShowSendMsgCd
        {
            get => showSendMsgCd;
            set => Set(ref showSendMsgCd, value);
        }

        public bool Selected
        {
            get => selected;
            set => Set(ref selected, value);
        }

        [Preserve]
        public string InputEditorContent
        {
            get => inputEditorContent;
            set
            {
                inputEditorContent = value;
                OnInputEditorContentChanged(value);
            }
        }

        public RoleDigestDataModel DigestData
        {
            get => digestData;
            set => Set(ref digestData, value);
        }

        public bool RecordsRequesting
        {
            get => recordsRequesting;
            set
            {
                recordsRequesting = value;
                recordsRequestTime = DHUtility.GetGameTime(DHUtility.TicksType.S);
            }
        }

        public SimpleCommand OnReleaseTopCallback
        {
            get => onReleaseTopCallback;
            set => Set(ref onReleaseTopCallback, value);
        }

        public SimpleCommand SendMsgCmd
        {
            get => sendMsgCmd;
            set => Set(ref sendMsgCmd, value);
        }

        public SimpleCommand JumpSpecificPositionCommand
        {
            get => jumpSpecificPositionCommand;
            set => Set(ref jumpSpecificPositionCommand, value);
        }

        public SimpleCommand SelectCmd
        {
            get => selectCmd;
            set => Set(ref selectCmd, value);
        }

        public SimpleCommand DeleteCmd
        {
            get => deleteCmd;
            set => Set(ref deleteCmd, value);
        }

        public SimpleCommand OpenChannelListCommand
        {
            get => openChannelListCommand;
            set => Set(ref openChannelListCommand, value);
        }

        public Action<bool> ShowJumpBottomTipAction
        {
            get => showJumpBottomTip;
            set => Set(ref showJumpBottomTip, value);
        }

        public bool CanChangeChannel
        {
            get => canChangeChannel;
            set => Set(ref canChangeChannel, value);
        }

        public virtual SubChannelItemModel CurrentSubChannel
        {
            get => currentSubChannel;
            set => currentSubChannel = value;
        }

        public bool EditingChannelItem
        {
            get => editingChannelItem;
            set => Set(ref editingChannelItem, value);
        }

        protected long id; //频道Id，对于私人频道是 RoleId，对于Channel是 ChannelType
        protected ChatViewModel ownerChatVM;
        protected int messageCount;
        protected ObservableList<ChatItemModel> chatRecords;
        protected ObservableList<BriefChatItemModel> briefChatRecords;
        protected ChatItemModel newestChatVM;
        protected HashSet<long> chatRecordsKeys;
        protected float sendMsgCd = 0f;
        protected bool showSendMsgCd = false;
        protected string inputContent = "";
        protected string inputEditorContent = "";
        protected long clientSeq = 0;
        protected Dictionary<long, ChatItemModel> sendingMessageDic; //<clientSeq, ChatItemModel> 正在发送的消息字典，发送时加入
        //selfSendingDic 和 sendingMessageVMDic 通过同一个messagid做交叉验证
        protected Dictionary<long, IMessage> selfSendingDic; //<messageId, MessagePb> 只有接收到消息的时候才加入
        protected Dictionary<long, ChatItemModel> sendingMessageVMDic; //<messageId, ChatItemModel>
        protected int uiTipMessageCount; //在未进入当前频道时有多少消息未读
        protected ChatTipsType tipsType = ChatTipsType.None;
        protected int tipsNewMsgCount = 0; // 在当前频道时有多少消息未读
        protected int tipsAtMeChatIndex = -1; // 最后一个At自己的ChatItem的index
        protected int hasReadItemIndex = -1; // 已读的item的index, 从0开始
        protected bool bFirstRequestRecord = true;
        protected bool bGetRecordForFirst = false;
        protected bool recordsRequesting = false;
        protected long recordsRequestTime = 0;
        protected bool noHistoryRecords = false;
        protected bool showNoContent = false;
        protected string blankChar; // 在iOS上输入中文时，在拼音还没有输入完，还未选好中文时，获取文本框的内容时 得到的是 拼音字符中间穿插特殊空格\u2006.
        protected bool clientCreate = false;
        protected bool canChangeChannel = false;
        protected SimpleCommand onReleaseTopCallback;
        protected SimpleCommand sendMsgCmd;
        protected SimpleCommand jumpSpecificPositionCommand;
        protected SimpleCommand openChannelListCommand;
        protected SimpleCommand selectCmd;
        protected SimpleCommand deleteCmd;
        protected Action<bool> showJumpBottomTip;
        protected DragState horizontalMoveState = DragState.None;
        protected SubChannelItemModel currentSubChannel = new SubChannelItemModel();
        protected List<ChatNetListenerHandle> addListenerList = new List<ChatNetListenerHandle>();
        protected List<IMessage> tmpRecordMessageList = new List<IMessage>();
        private List<ChatItemModel> tmpChatRecords = new List<ChatItemModel>();
        private bool selected = false;
        private RoleDigestDataModel digestData;
        private List<ObservableObject> toDeleteList;
        private bool editingChannelItem = false;

        protected ChatContentItemModel()
        {
        }

        public ChatContentItemModel(long id, ChatViewModel chatVM, bool clientCreate, object param)
        {
            Id = id;
            ownerChatVM = chatVM;
            blankChar = Encoding.UTF8.GetString(new byte[] {0xE2,0x80,0x86});
            chatRecords = new ObservableList<ChatItemModel>();
            briefChatRecords = new ObservableList<BriefChatItemModel>();
            newestChatVM = null;
            chatRecordsKeys = new HashSet<long>();
            this.clientCreate = clientCreate;
            ShowNoContent = clientCreate;
            
            if (!(this is ChannelContentItemModel))
            {
                DigestData = ChatDataCacheManager.Instance.GetDigest(Id);
            }
            
            sendingMessageDic = new Dictionary<long, ChatItemModel>();
            sendingMessageVMDic = new Dictionary<long, ChatItemModel>();
            selfSendingDic = new Dictionary<long, IMessage>();

            OnReleaseTopCallback = new SimpleCommand(() =>
            {
                if (noHistoryRecords)
                {
                    return;
                }
     
                if (chatRecords.Count > 0)
                {
                    var firstItemVM = GetFirstChatItemVM();
                    if (firstItemVM != null)
                    {
                        RequestRangeContent(firstItemVM.ChatData.SendTime, UChatConfig.PullMsgCount, 0);
                    }
                }
            });

            SendMsgCmd = new SimpleCommand(() =>
            {
                SendMessage(inputContent, ChatType.Text);
                ownerChatVM.ChatAdapter.PlayClickSound();
            });

            ShowJumpBottomTipAction = ShowJumpBottomTip;
            
            SelectCmd = new SimpleCommand(() =>
            {
                if (!CanEnterChatChannel())
                {
                    return;
                }

                if (Selected)
                {
                    return;
                }

                ownerChatVM.CurrentChat = this;
                ownerChatVM.ChatAdapter.PlayClickSound();
            });
            
            DeleteCmd = new SimpleCommand(() =>
            {
                ownerChatVM.RemovePrivateChat(Id);
                ownerChatVM.ChatAdapter.PlayClickSound();
            });
            
            JumpSpecificPositionCommand = new SimpleCommand(() =>
            {
                OnClickJumpChatItem();
                ownerChatVM.ChatAdapter.PlayClickSound();
            });
            
            DeleteCmd = new SimpleCommand(() =>
            {
                ownerChatVM.RemovePrivateChat(Id);
                ownerChatVM.ChatAdapter.PlayClickSound();
            });

            RegisterServerMessage();
        }

        public void OnReceiveChatMessage(PrivateChatInfo message)
        {
            var messageId = message.MessageID;
            if (message.Sender == ownerChatVM.LoginInfo.RoleID)
            {
                if (!selfSendingDic.ContainsKey(messageId))
                {
                    selfSendingDic.Add(messageId, message);
                    CheckReceiveMessage(messageId);
                }
            }
            else
            {
                if (!chatRecordsKeys.Contains(messageId))
                {
                    chatRecordsKeys.Add(messageId);
                    CheckAddTimelineVM(message.SenderTime);

                    var itemModel = AddChatItemModel(message);
                    OnReceiveOneMessage(itemModel);
                    
                    //聊天窗口未聚焦在当前频道，记录未读消息条数
                    if (!ownerChatVM.EnterChat || ownerChatVM.CurrentChat.Id != Id)
                    {
                        if (ownerChatVM.ChatRedPointSettingVm.TipPrivateChatMessage())
                        {
                            MessageCount += 1;
                        }
                        
                        UITipMessageCount += 1;
                    }
                }
            }
            
            if(chatRecords.Count > 0)
            {
                var count = chatRecords.Count - 1;
                NewestChatVM = chatRecords[count];
            }
        }

        public virtual void DeleteContentByID(long messageId)
        {
            var chatItem = chatRecords.Find(item => item.ChatData.MessageId == messageId);

            if (chatItem != null)
            {
                chatRecordsKeys.Remove(chatItem.ChatData.MessageId);
                chatRecords.Remove(chatItem);
                chatItem.Release();
            }
            
            var briefChatItem = briefChatRecords.Find(item => item.ChatData.MessageId == messageId);

            if (briefChatItem != null)
            {
                briefChatRecords.Remove(briefChatItem);
                briefChatItem.Release();
            }
        }

        public virtual void DeleteContentByRoleID(long roleId)
        {
            if (toDeleteList == null)
            {
                toDeleteList = new List<ObservableObject>();
            }
            
            toDeleteList.Clear();
            foreach (var item in chatRecords)
            {
                if (item.ChatData.SenderDigest != null && item.ChatData.SenderDigest.Id == roleId)
                {
                    toDeleteList.Add(item);
                }
            }

            foreach (var item in toDeleteList)
            {
                var chatItem = item as ChatItemModel;
                chatRecords.Remove(chatItem);
                if(chatItem != null)
                {
                    chatItem.Release();
                    chatRecordsKeys.Remove(chatItem.ChatData.MessageId);
                }
            }
            
            toDeleteList.Clear();
            foreach (var item in briefChatRecords)
            {
                if (item.ChatData.SenderDigest != null && item.ChatData.SenderDigest.Id == roleId)
                {
                    toDeleteList.Add(item);
                }
            }

            foreach (var item in toDeleteList)
            {
                var briefItem = item as BriefChatItemModel;
                briefChatRecords.Remove(briefItem);
                briefItem?.Release();
            }
        }

        public virtual void OnSelected()
        {
            Selected = true;
            MessageCount = 0;
            UITipMessageCount = 0;
            TipsNewMsgCount = 0;

            if (tipsType != ChatTipsType.NewAtMeMessage)
            {
                tipsType = ChatTipsType.None;
            }

            RequestRecordForFirst();
            HasReadNewest();
            ownerChatVM.Jump2SpecificChatItem(-1);
        }
        
        public void OnUnSelected()
        {
            Selected = false;
            InputContent = "";
            CheckCacheChatRecords();
        }

        public void ReSendMessage(IMessage message)
        {
            SendMessagePb(message);
        }

        public void OnReadChatItem(int itemIndex)
        {
            var hasNewMsg = TipsNewMsgCount > 0;

            var sendReadMsg = false;
            if (itemIndex > hasReadItemIndex)
            {
                sendReadMsg = true;
                hasReadItemIndex = itemIndex;
                TipsNewMsgCount = chatRecords.Count - 1 - itemIndex;
            }
            
            //读到了At自己的消息就取消at的提示
            if (TipsAtMeChatIndex == itemIndex)
            {
                OnReadAtMeMessage();
            }

            if (hasNewMsg && TipsNewMsgCount == 0)
            {
                TipsType = ChatTipsType.None;
            }

            if (sendReadMsg && TipsNewMsgCount == 0)
            {
                SendHasReadMessage();
            }
        }

        public void RefreshAllChatRecords()
        {
            foreach (var record in chatRecords)
            {
                record.RefreshChatItem();   
            }
        }

        public ChatItemModel GetLastChatItemVM()
        {
            return chatRecords.Count > 0 ? chatRecords[^1] : null;
        }
        
        public virtual void SendShareMessage(UChatShareType shareType, ChatType chatType, object data)
        {
            if (ClientCreate)
            {
                return;
            }

            InputContent = string.Empty;

            var shareData = new Dictionary<string, object>();
            shareData.Add("shareType", (int) shareType);

            if (data is IMessage message)
            {
                shareData.Add("data", message.ToByteArray());
            }
            else
            {
                shareData.Add("data", data);
            }
            
            SendMessage(DHUtility.Json.ToJson(shareData), chatType);
        }

        public virtual bool CanLeaveChannel()
        {
            return true;
        }

        public virtual void OnLeaveChannel()
        {
        }

        public virtual bool IsChannel()
        {
            return false;
        }
        
        public virtual void Release()
        {
            MessageCount = 0;
            ClearChatRecords();
            UnRegisterServerMessage();

            if (DigestData != null)
            {
                ChatDataCacheManager.Instance?.RecycleDigest(DigestData.Id);
            }
        }

        /// <summary>
        /// 过滤小表情 TODO
        /// </summary>
        /// <param name="inputContent"></param>
        /// <returns></returns>
        protected virtual string FilterContent(string inputContent)
        {
            return inputContent;
        }

        protected virtual void OnSendOneMessage(bool keepInputContent = false)
        {
            ShowNoContent = false;
            ownerChatVM.Jump2SpecificChatItem(-1);

            if (!keepInputContent)
            {
                InputContent = "";
            }
        }

        protected virtual bool CanEnterChatChannel()
        {
            return true;
        }

        protected virtual bool CheckMessageCanShow(IMessage message)
        {
            return true;
        }

        protected virtual void OnInputEditorContentChanged(string newVal)
        {
            if (string.IsNullOrEmpty(newVal))
            {
                InputContent = string.Empty;
                return;
            }
            
            var newStr = newVal;

            if (!string.IsNullOrWhiteSpace(newStr))
            {
                newStr = newStr.Replace('<', '＜');
                newStr = newStr.Replace('>', '＞');
                newStr = newStr.Replace(',', '，');
            }

            if (!newStr.Equals( newVal ))
            {
                inputContent = string.Empty;
                InputContent = newStr;
            }
        }

        protected virtual bool CanRequestHistoryRecords()
        {
            if (ClientCreate)
            {
                return false;
            }

            return true;
        }

        protected ChatItemModel GetFirstChatItemVM()
        {
            ChatItemModel firstItemVM = null;
            if (chatRecords.Count > 0)
            {
                firstItemVM = chatRecords[0];
                
                if (firstItemVM.ItemType == ChatItemType.Timeline)
                {
                    if (chatRecords.Count > 1)
                    {
                        firstItemVM = chatRecords[1];
                    }
                    else
                    {
                        DHLog.Error("No! Only one chat timeline item");
                    }
                }
            }

            return firstItemVM;
        }

        protected bool CheckCanSendMsg(string content, ChatType chatType)
        {
            if (!ownerChatVM.ChatAdapter.CheckCanSendMessage(this, content, sendMsgCd))
            {
                return false;
            }
            
            if (clientCreate)
            {
                return false;
            }

            return true;
        }

        protected string GetCheckContent(ChatType chatType, string inputContent)
        {
            if (chatType != ChatType.Text)
            {
                return "";
            }

            // 检测文本
            var content = FilterContent(inputContent);
            return content;
        }

        protected void CheckAddTimelineVM(long sendTime)
        {
            if (chatRecords.Count > 0)
            {
                var lastChatItemVM = chatRecords[chatRecords.Count - 1];
                if (lastChatItemVM.ChatData.SendTime > 0 && lastChatItemVM.ChatData.SendTime < sendTime - UChatConfig.ShowTimelineSpan)
                {
                    var itemModel = AddChatItemModel(null);
                    itemModel.ChatData.SendTime = sendTime;
                }
            }
        }

        protected ChatItemModel AddChatItemModel(IMessage message, bool addRecords = true)
        {
            var chatInfo = ParseChatRecordMessage(message);
            var itemModel = new ChatItemModel(chatInfo, ownerChatVM);

            if (addRecords)
            {
                chatRecords.Add(itemModel);
                
                if(message != null)
                {
                    briefChatRecords.Add(new BriefChatItemModel(chatInfo, ownerChatVM));
                    CheckCacheBriefChatRecords();
                }
            }

            return itemModel;
        }

        protected void InsertItemVMHead(List<IMessage> messageList)
        {
            if (messageList.Count == 0)
            {
                NoHistoryRecords = true;
                ShowNoContent = chatRecords.Count() == 0;
            }
            else
            {
                long firstTime = -1;

                if (chatRecords.Count > 0)
                {
                    var firstItem = GetFirstChatItemVM();

                    if (firstItem != null)
                    {
                        firstTime = firstItem.ChatData.SendTime;
                    }
                }

                tmpChatRecords.Clear();
                var tmpBriefVMList = new List<BriefChatItemModel>();
                var lastSendTime = firstTime;

                foreach (var message in messageList)
                {
                    if (!CheckMessageCanShow(message))
                    {
                        continue;
                    }

                    var chatData = ParseChatRecordMessage(message);

                    if (chatRecordsKeys.Contains(chatData.MessageId))
                    {
                        continue;
                    }

                    chatRecordsKeys.Add(chatData.MessageId);
                    if (chatData.SenderDigest == null || chatData.Sender == 1)
                    {
                        var digest = ownerChatVM.GetSystemDigest();
                        ChatDataCacheManager.Instance.UpdateChatDigest(digest);
            
                        chatData.SenderDigest = ChatDataCacheManager.Instance.GetDigest(digest.Id);
                    }

                    if (firstTime < 0 || chatData.SendTime < firstTime)
                    {
                        // 先检查要不要加timeline
                        if (lastSendTime > 0 && lastSendTime - chatData.SendTime > UChatConfig.ShowTimelineSpan)
                        {
                            var timeData = ParseChatRecordMessage(null);
                            timeData.SendTime = lastSendTime;
                            var timeLineVM = new ChatItemModel(timeData, ownerChatVM);
                            tmpChatRecords.Insert(0, timeLineVM);
                        }
                        
                        var itemVM = new ChatItemModel(chatData, ownerChatVM);
                        
                        tmpChatRecords.Insert(0, itemVM);
                        lastSendTime = chatData.SendTime;
                        
                        if (firstTime < 0 && tmpBriefVMList.Count < UChatConfig.BriefChatItemCount)
                        {
                            var briefItemVM = new BriefChatItemModel(chatData, ownerChatVM);
                            tmpBriefVMList.Insert(0, briefItemVM);
                        }
                    }
                }
                
                if (tmpChatRecords.Count > 0)
                {
                    chatRecords.InsertRange(0, tmpChatRecords);
                }
                
                if (tmpBriefVMList.Count > 0)
                {
                    briefChatRecords.InsertRange(0, tmpBriefVMList);
                }

                if (bGetRecordForFirst)
                {
                    bGetRecordForFirst = false;
                    ownerChatVM.Jump2SpecificChatItem(-1);

                    if (Selected)
                    {
                        HasReadNewest();
                    }

                    var lastIdx = chatRecords.Count - 1;

                    if (lastIdx >= 0)
                    {
                        NewestChatVM = chatRecords[lastIdx];

                        if (this is ChannelContentItemModel channel)
                        {
                            if (channel.ChannelData.ChannelType == ChatViewModel.WorldChannelType)
                            {
                                ownerChatVM.NewestMessageVM.OnReceiveMessage(ChatViewModel.WorldChannelType, newestChatVM);
                            }
                        }
                    }
                }
                else
                {
                    if (TipsAtMeChatIndex >= 0)
                    {
                        TipsAtMeChatIndex += tmpChatRecords.Count;
                    }
                    
                    hasReadItemIndex += tmpChatRecords.Count;
                }
                
                ShowNoContent = false;
            }
        }

        protected ChatRecordData ParseChatRecordMessage(IMessage message)
        {
            return ChatRecordData.GetOneChatRecordData(message);
        }

        protected void UpdateSendMessage(long clientSeq, long messageID, string replacedContent)
        {
            HasReadNewest();

            if (sendingMessageDic.TryGetValue(clientSeq, out var chatItemVM))
            {
                chatItemVM.ChatData.MessageId = messageID;
                sendingMessageDic.Remove(clientSeq);

                //这个时候还没有收到服务器消息的推送
                if (!selfSendingDic.TryGetValue(messageID, out var message))
                {
                    if (!sendingMessageVMDic.ContainsKey(messageID))
                    {
                        sendingMessageVMDic.Add(messageID, chatItemVM);
                    }

                    return;
                }

                var chatInfo = ParseChatRecordMessage(message);
                ownerChatVM.ReceivedMsgChannel = chatItemVM.ChatData.ChatChannelType;
                chatItemVM.UpdateMessageInfo(chatInfo);

                if (!string.IsNullOrEmpty(replacedContent))
                {
                    chatItemVM.ChatData.ChatContent = replacedContent;
                }
                
                ownerChatVM.ReceivedMsgChannel = ChannelType.None;
                selfSendingDic.Remove(messageID);
                
                OnSendMessageSuccess(chatItemVM);
                
                if(message != null)
                {
                    briefChatRecords.Add(new BriefChatItemModel(chatInfo, ownerChatVM));
                    CheckCacheBriefChatRecords();
                }
            }
        }

        protected void CheckReceiveMessage(long messageId)
        {
            if (sendingMessageVMDic.TryGetValue(messageId, out var chatItemVM))
            {
                sendingMessageVMDic.Remove(messageId);

                if (selfSendingDic.TryGetValue(messageId, out var senderMessage))
                {
                    chatItemVM.UpdateMessageInfo(ParseChatRecordMessage(senderMessage));
                    selfSendingDic.Remove(messageId);
                    
                    OnSendMessageSuccess(chatItemVM);
                }
            }
        }

        protected void OnSendError(long clientSeq)
        {
            if (sendingMessageDic.TryGetValue(clientSeq, out var chatItemVM))
            {
                chatItemVM.OnSendError();
            }
        }

        protected void OnReceiveOneMessage(ChatItemModel itemModel)
        {
            if (TipsType == ChatTipsType.BackBottom)
            {
                TipsType = ChatTipsType.NewMessage;
            }

            if (TipsType != ChatTipsType.None)
            {
                TipsNewMsgCount += 1;
            }

            if (itemModel.ChatData.AtId == ownerChatVM.LoginInfo.RoleID)
            {
                if (hasReadItemIndex < chatRecords.Count - 1)
                {
                    TipsAtMeChatIndex = chatRecords.Count - 1;
                    TipsType = ChatTipsType.NewAtMeMessage;
                }
            }

            ShowNoContent = false;

            if (ownerChatVM.CurrentChat != null && ownerChatVM.CurrentChat.Id != Id)
            {
                CheckCacheChatRecords();
            }
        }

        protected void HasReadNewest()
        {
            if (chatRecords == null || hasReadItemIndex == chatRecords.Count - 1)
            {
                return;
            }
            
            hasReadItemIndex = chatRecords.Count - 1;
            SendHasReadMessage();
        }

        protected void ClearChatRecords()
        {
            foreach (var itemModel in chatRecords)
            {
                itemModel.Release();
            }
            
            chatRecords.Clear();
            chatRecordsKeys.Clear();
            sendingMessageDic.Clear();
            sendingMessageVMDic.Clear();
            selfSendingDic.Clear();
        }

        protected void ShowJumpBottomTip(bool show)
        {
            if (TipsType == ChatTipsType.None)
            {
                if (show)
                {
                    TipsType = ChatTipsType.BackBottom;
                }
            }
            else if (TipsType == ChatTipsType.BackBottom || TipsType == ChatTipsType.NewMessage)
            {
                if (!show)
                {
                    TipsType = ChatTipsType.None;
                    TipsNewMsgCount = 0;
                }
            }
        }

        private void OnClickJumpChatItem()
        {
            if (TipsType == ChatTipsType.BackBottom || TipsType == ChatTipsType.NewMessage)
            {
                ownerChatVM.Jump2SpecificChatItem(-1);
                TipsNewMsgCount = 0;
                TipsType = ChatTipsType.None;
            }
            else if (TipsType == ChatTipsType.NewAtMeMessage)
            {
                ownerChatVM.Jump2SpecificChatItem(TipsAtMeChatIndex);
                OnReadAtMeMessage();
            }
        }

        private void OnReadAtMeMessage()
        {
            if (TipsNewMsgCount > 0)
            {
                TipsType = ChatTipsType.NewMessage;
            }
            else if (!ownerChatVM.IsShowingLastChatItem())
            {
                TipsType = ChatTipsType.BackBottom;
            }
            else
            {
                TipsType = ChatTipsType.None;
            }

            TipsAtMeChatIndex = -1;
        }

        private void CheckCacheChatRecords()
        {
            if (chatRecords == null)
            {
                return;
            }

            var maxCount = UChatConfig.CacheMessageCount;
            var curCount = chatRecords.Count;

            if (curCount > maxCount)
            {
                var removeCount = curCount - maxCount;
                for (int i = 0; i < removeCount; ++i)
                {
                    var item = chatRecords[0];
                    chatRecords.RemoveAt(0);

                    if (item.ChatData.MessageId > 0)
                    {
                        chatRecordsKeys.Remove(item.ChatData.MessageId);
                    }
                }
                
                var firstVM = chatRecords[0];

                if (firstVM.ItemType == ChatItemType.Timeline)
                {
                    chatRecords.RemoveAt(0);
                }

                NoHistoryRecords = false;
            }
        }
        
        private void CheckCacheBriefChatRecords()
        {
            if (briefChatRecords == null)
                return;

            var maxCount = UChatConfig.BriefChatItemCount;
            var curCount = briefChatRecords.Count;

            if (curCount > maxCount)
            {
                var removeCount = curCount - maxCount;

                for (var i = 0; i < removeCount; ++i)
                {
                    var item = briefChatRecords[0];
                    briefChatRecords.RemoveAt(0);
                    item.Release();
                }
            }
        }
        
        #region 消息部分

        protected void RegisterServerMessage()
        {
            addListenerList.Clear();
            addListenerList.Add(ChatNetworkManager.Instance.AddListener((int) ChatProtoMsgType.MsgId.PrivateRecord,
                (responseData, requestData) =>
                {
                    OnResponseRangeContent(responseData);
                }));
            
            addListenerList.Add(ChatNetworkManager.Instance.AddListener((int) ChatProtoMsgType.MsgId.PrivateChat,
                (responseData, requestData) =>
                {
                    OnSendMessageResponse(responseData);
                }));
        }

        protected void UnRegisterServerMessage()
        {
            foreach (var listenerHandle in addListenerList)
            {
                ChatNetworkManager.Instance.RemoveListener(listenerHandle);
            }
            
            addListenerList.Clear();
        }

        protected void RequestRecordForFirst()
        {
            if (!CanRequestHistoryRecords())
            {
                return;
            }

            if (bFirstRequestRecord)
            {
                bFirstRequestRecord = false;
                bGetRecordForFirst = true;

                var reqCount = UChatConfig.PullMsgCount;
                var reqTime = DHUtility.GetGameTime(DHUtility.TicksType.S);

                if (chatRecords.Count > 0)
                {
                    var firstItemVM = GetFirstChatItemVM();

                    if (firstItemVM != null)
                    {
                        reqTime = firstItemVM.ChatData.SendTime;
                    }
                }

                reqCount -= chatRecords.Count;
                if (reqCount > 0)
                {
                    RequestRangeContent(reqTime, reqCount, 0);
                }
            }
        }

        protected virtual void RequestRangeContent(long time, int beforeCount, int afterCount)
        {
            if (recordsRequesting)
            {
                return;
            }

            recordsRequesting = true;
            ChatNetworkManager.Instance.Send(ChatProtoMsgType.MsgId.PrivateRecord,
                new PrivateRecordReq()
                {
                    Receiver = Id,
                    Time = time,
                    Before = beforeCount,
                    After = afterCount
                });
        }
        
        protected virtual void SendMessage(string content, ChatType chatType, bool keepInputContent = false)
        {
            if (!CheckCanSendMsg(content, chatType))
            {
                return;
            }

            content = content.Replace(blankChar, "");
            clientSeq += 1;

            var byteString = ByteString.CopyFromUtf8(content);
            var chatItem = new PrivateChatInfo()
            {
                MessageID = 0,
                ChatType = chatType,
                ChatContent = byteString,
                Sender = ownerChatVM.LoginInfo.RoleID,
                SenderTime = DHUtility.GetGameTime(DHUtility.TicksType.S),
                SenderDigest = new global::UChat.RoleDigest()
                {
                    Id = ownerChatVM.LoginInfo.RoleID,
                    Name = ownerChatVM.PlayerName,
                },
                Receiver = Id,
            };
            
            var itemModel = AddChatItemModel(chatItem, false);

            var t = new PrivateChatReq()
            {
                ChatType = chatType,
                ChatContent = byteString,
                CheckContent = ByteString.CopyFromUtf8(GetCheckContent(chatType, content)),
                Receiver = Id,
                ClientSeq = clientSeq
            };

            itemModel.SelfSendMessage(t);
            sendingMessageDic.Add(clientSeq, itemModel);
            SendMessagePb(t);
            OnSendOneMessage(keepInputContent);
        }

        protected void OnSendMessageSuccess(ChatItemModel itemModel)
        {
            CheckAddTimelineVM(itemModel.ChatData.SendTime);
            chatRecords.Add(itemModel);
        }

        protected virtual void SendMessagePb(IMessage message)
        {
            ChatNetworkManager.Instance.Send(ChatProtoMsgType.MsgId.PrivateChat, message);
        }

        protected virtual void SendHasReadMessage()
        {
            if (ClientCreate)
            {
                return;
            }
            
            ChatNetworkManager.Instance.Send(ChatProtoMsgType.MsgId.PrivateRead, new PrivateReadReq(){RoleID = Id}, message =>
            {
                if (message is PrivateReadRsp reply)
                {
                    var errorCode = reply.Error.ErrCode;

                    if (errorCode != 0)
                    {
                        ownerChatVM.OnError(errorCode, "[Chat][SendHasReadMessage]");
                    }
                }
            });
        }

        protected virtual void OnResponseRangeContent(IMessage message)
        {
            if (message is PrivateRecordRsp reply)
            {
                if (reply.Receiver == Id)
                {
                    recordsRequesting = false;
                    var errorCode = reply.Error.ErrCode;

                    if (errorCode == 0)
                    {
                        tmpRecordMessageList.Clear();
                        tmpRecordMessageList.AddRange(reply.Info);
                        InsertItemVMHead(tmpRecordMessageList);
                    }
                    else
                    {
                        ownerChatVM.OnError(errorCode, "[Chat][RequestPrivateContent]");
                    }
                }
            }
        }

        protected virtual void OnSendMessageResponse(IMessage message)
        {
            if (message is PrivateChatRsp reply)
            {
                if (reply.Receiver != Id)
                {
                    return;
                }

                var errorCode = reply.Error.ErrCode;

                if (errorCode != 0)
                {
                    OnSendError(reply.ClientSeq);
                    ownerChatVM.OnError(errorCode, "[Chat][SendMessage]");
                    return;
                }

                UpdateSendMessage(reply.ClientSeq, reply.MessageID, reply.ReplacedContent?.ToStringUtf8());

                if (!IsChannel())
                {
                    ownerChatVM.SortPrivateChatVms();
                }
            }
        }

        #endregion

        public void Update(float elapseSeconds, float realElapseSeconds)
        {
            if (ShowSendMsgCd)
            {
                SendMsgCd -= elapseSeconds;
            }

            if (recordsRequesting)
            {
                if (DHUtility.GetGameTime(DHUtility.TicksType.S) - recordsRequestTime > UChatConfig.MessageTimeout)
                {
                    recordsRequesting = false;
                }
            }
        }

        public void Setup(MonoBehaviour owner)
        {
        }
    }
}