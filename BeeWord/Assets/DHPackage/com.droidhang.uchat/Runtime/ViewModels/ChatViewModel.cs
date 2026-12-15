using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DH.UIFramework.Commands;
using DH.UIFramework.Observables;
using DH.UIFramework.ViewModels;
using DHFramework;
using Google.Protobuf;
using UChat;
using UnityEngine;
using UnityEngine.Scripting;

namespace DH.UChat
{
    public partial class ChatViewModel : ViewModelBase
    {
        public IChatAdapter ChatAdapter => chatAdapter;

        public ChatContentItemModel WorldChannelChat
        {
            get => worldChannelChat;
            set
            {
                Set(ref worldChannelChat, value);
            }
        }

        public ChatContentItemModel CurrentChat
        {
            get => currentChat;
            set
            {
                if (currentChat != null)
                {
                    currentChat.OnUnSelected();
                }

                Set(ref currentChat, value);

                if (value == null)
                {
                    return;
                }

                if (EnterChat)
                {
                    currentChat.OnSelected();
                }

                {
                    //表示选中了私聊页签
                    if (currentChat is ChannelContentItemModel channel && channel.ChannelData.ChannelType == ChannelType.Private)
                    {
                        SetPrivateChatChannelEditState(false);
                        
                        if (privateChatChannels.Count > 0)
                        {
                            CurrentChat = privateChatChannels[0];
                        }
                        
                        return;
                    }
                }

                var privateChannel = GetChatContentItemModel(chatChannels, (long) ChannelType.Private);
                if (privateChannel != null)
                {
                    if (!currentChat.IsChannel() && !privateChannel.Selected)
                    {
                        privateChannel.Selected = true;
                    }
                    else if (currentChat is ChannelContentItemModel channel && channel.ChannelData.ChannelType != ChannelType.Private)
                    {
                        privateChannel.Selected = false;
                    }
                }
            }
        }

        public bool EnterChat
        {
            get => enterChat;
            set
            {
                Set(ref enterChat, value);

                if (value)
                {
                    currentChat?.OnSelected();
                }
            }
        }

        public bool RedPoint
        {
            get => redPoint;
            set
            {
                Set(ref redPoint, value);
                chatAdapter.OnRedPointRefresh(redPoint);
            }
        }

        public ChatRedPointSettingModel ChatRedPointSettingVm
        {
            get => chatRedPointSettingVM;
            set => Set(ref chatRedPointSettingVM, value);
        }

        public SimpleCommand OnCloseDlgCmd
        {
            get => onCloseDlgCmd;
            set => Set(ref onCloseDlgCmd, value);
        }

        public SimpleCommand OpenRedSettingCmd
        {
            get => openRedSettingCmd;
            set => Set(ref openRedSettingCmd, value);
        }

        public SimpleCommand OpenMessageSetCmd
        {
            get => openMessageSetCmd;
            set => Set(ref openMessageSetCmd, value);
        }

        public ChatItemFunctionViewModel ItemFunctionVM
        {
            get => itemFunctionVM;
            set => Set(ref itemFunctionVM, value);
        }

        public ReportPlayerViewModel ReportPlayerVM
        {
            get => reportPlayerVM;
            set => Set(ref reportPlayerVM, value);
        }

        public NewestMessageViewModel NewestMessageVM
        {
            get => newestMessageVM;
            set => Set(ref newestMessageVM, value);
        }

        public SimpleCommand BeginEditPrivateCmd
        {
            get => beginEditPrivateCmd;
            set => Set(ref beginEditPrivateCmd, value);
        }

        public SimpleCommand EndEditPrivateCmd
        {
            get => endEditPrivateCmd;
            set
            {
                Set(ref endEditPrivateCmd, value);
            }
        }

        public bool EditingPrivateChannel
        {
            get => editingPrivateChannel;
            set
            {
                Set(ref editingPrivateChannel, value);
            }
        }

        public ChatShareHelper ShareHelper { get; set; }
        
        [Preserve]
        public Func<bool> IsShowingLastChatItemFunc { get; set; }
        
        [Preserve]
        public Action<int> Jump2SpecificItemAction { get; set; }
        
        [Preserve]
        public Action ActiveChatInputFieldAction { get; set; }

        public ObservableList<ChatContentItemModel> PrivateChatChannels => privateChatChannels;
        public ObservableList<ChannelContentItemModel> ChatShowChannels => chatShowChannels;
        public ObservableList<ChannelContentItemModel> SettingsBlockChannels => settingsBlockChannels;

        [Preserve]
        public Func<string, Vector2> CalculateTextSizeFunc { get; set; }
        public Func<string, Vector2> CalculateBriefTextSizeFunc { get; set; }

        public ChannelType ChangingChannelType { get; set; }
        public ChannelType ReceivedMsgChannel { get; set; }
        
        public const ChannelType WorldChannelType = ChannelType.World; //对于世界频道是哪个类型 Zone

        private bool initialized = false;
        private bool enterChat = false;
        private ObservableList<ChatContentItemModel> privateChatChannels = new ();
        private ObservableList<ChannelContentItemModel> chatChannels = new ();
        private ObservableList<ChannelContentItemModel> chatShowChannels = new ();
        private ObservableList<ChannelContentItemModel> settingsBlockChannels = new ();
        private ChatContentItemModel currentChat;
        private ChatContentItemModel worldChannelChat;
        private ReportPlayerViewModel reportPlayerVM;
        private NewestMessageViewModel newestMessageVM;
        private IChatAdapter chatAdapter;
        private bool requestingPrivateList = false;
        private bool redPoint = false;
        private Dictionary<long, int> redPointState;
        private ChatConfirmViewModel confirmVM;
        private ChatItemFunctionViewModel itemFunctionVM;
        private ChatRedPointSettingModel chatRedPointSettingVM;
        private SimpleCommand onCloseDlgCmd;
        private SimpleCommand openRedSettingCmd;
        private SimpleCommand openMessageSetCmd;
        private SimpleCommand beginEditPrivateCmd;
        private SimpleCommand endEditPrivateCmd;
        private bool editingPrivateChannel = false;

        public async UniTask Init(IChatAdapter chatAdapter)
        {
            if (initialized)
            {
                DHLog.Error("[ChatViewModel]Try to initialize ChatViewModel multiple times");
                return;
            }

            initialized = true;
            this.chatAdapter = chatAdapter;
            InitBlockPlayerPart();
            InitLoginPart();
            
            CurrentChat = null;
            ReceivedMsgChannel = ChannelType.None;
            reportPlayerVM = new ReportPlayerViewModel(this);
            newestMessageVM = new NewestMessageViewModel(this);
            redPointState = new Dictionary<long, int>();
            confirmVM = new ChatConfirmViewModel();
            ItemFunctionVM = new ChatItemFunctionViewModel(this);
            ChatRedPointSettingVm = new ChatRedPointSettingModel();
            ShareHelper = new ChatShareHelper(this);
            
            BeginEditPrivateCmd = new SimpleCommand(() =>
            {
                SetPrivateChatChannelEditState(true);
                chatAdapter.PlayClickSound();
            });
            
            EndEditPrivateCmd = new SimpleCommand(() =>
            {
                SetPrivateChatChannelEditState(false);
                chatAdapter.PlayClickSound();
            });

            OnCloseDlgCmd = new SimpleCommand(() =>
            {
                enterChat = false;
                CurrentChat = null;
                ChatShowChannels.Clear();
                chatAdapter.CloseDlg(UChatUIKey.ChatDlg);
                chatAdapter.PlayClickSound();
            });

            OpenRedSettingCmd = new SimpleCommand(() =>
            {
                chatAdapter.OpenDlg(UChatUIKey.ChatRedPointSettingDlg, ChatRedPointSettingVm);
                chatAdapter.PlayClickSound();
            });

            OpenMessageSetCmd = new SimpleCommand(() =>
            {
                chatAdapter.OpenDlg(UChatUIKey.ChatRedPointSettingDlg, ChatRedPointSettingVm);
                chatAdapter.PlayClickSound();
            });

            CreateChannelVMForStart(WorldChannelType, "World", "1");
            CreateChannelVMForStart(ChannelType.Team, "Team", "2");
            CreateChannelVMForStart(ChannelType.Private, "Private", "3");
            CreateChannelVMForStart(ChannelType.Guild, "Guild", "4");
        }

        public void Update(float elapseSeconds, float realElapseSeconds)
        {
            for(int i = 0;i < chatChannels.Count;++i)
            {
                chatChannels[i].Update(elapseSeconds, realElapseSeconds);
            }
        }

        public void Release()
        {
            foreach (var itemModel in privateChatChannels)
            {
                itemModel.Release();
            }
            
            privateChatChannels.Clear();
            
            foreach (var itemModel in chatChannels)
            {
                itemModel.Release();
            }
            
            chatChannels.Clear();
            
            ClearBlockPlayer();
            UnRegisterServerMessageEvent();
            ChatNetworkManager.Instance?.Dispose();
            chatAdapter.Release();
            chatAdapter = null;
            initialized = false;
            confirmVM.Release();
            confirmVM = null;
            reportPlayerVM.Release();
            reportPlayerVM = null;
            itemFunctionVM.Release();
            itemFunctionVM = null;
        }
        
        public void SetShowList(List<long> showList = null)
        {
            chatShowChannels.Clear();
            
            if (showList == null)
            {
                chatShowChannels.Add(GetChatContentItemModel(chatChannels, (long)WorldChannelType));
                chatShowChannels.Add(GetChatContentItemModel(chatChannels, (long)ChannelType.Guild));
                //chatShowChannels.Add(GetChatContentItemModel(chatChannels, (long)ChannelType.Private)); // 不需要私聊功能
            }
            else
            {
                foreach (var channelId in showList)
                {
                    var channel = GetChatContentItemModel(chatChannels, channelId);
                    if (channel == null)
                    {
                        continue;
                    }
                    
                    chatShowChannels.Add(channel);
                }
            }
        }
        
        public void Open(ChannelType channelType = ChannelType.None)
        {
            if (!initialized)
            {
                DHLog.Error("[ChatViewModel]please initialize ChatViewModel");
                return;
            }

            if (channelType == ChannelType.None)
            {
                channelType = WorldChannelType;
            }

            chatAdapter.OpenDlg(UChatUIKey.ChatDlg, this, false);
            Login();
            EnterChat = true;

            var targetChannel = GetChatContentItemModel(chatChannels, (long) channelType);

            if (targetChannel != null)
            {
                CurrentChat = targetChannel;
            }

            if (WorldChannelChat != null)
            {
                WorldChannelChat.RefreshAllChatRecords();
            }
        }

        public void OpenPrivate(long roleId)
        {
            if (!initialized)
            {
                DHLog.Error("[ChatViewModel]please initialize ChatViewModel");
                return;
            }

            if (roleId == loginInfo.RoleID)
            {
                DHLog.Error("[ChatViewModel]try to open private chat with self roleID");
                return;
            }

            var privateChatContent = OnAddPrivateChat(roleId,  new RoleDigest(){Id = roleId});
            if (privateChatContent == null)
            {
                DHLog.Error("[ChatViewModel]加入一个私人列表失败");
                return;
            }

            CurrentChat = privateChatContent;

            if (!enterChat)
            {
                chatAdapter.OpenDlg(UChatUIKey.ChatDlg, this, false);
            }

            EnterChat = true;
            Login();
            
            SetPrivateChatChannelEditState(false);
        }
        
        public void RefreshRedPointState(long id, int count)
        {
            if (!redPointState.ContainsKey(id))
            {
                redPointState.Add(id, count);
            }
            else
            {
                redPointState[id] = count;
            }

            var state = false;
            foreach (var stateKeyPair in redPointState)
            {
                if (stateKeyPair.Key == (long)WorldChannelType)
                {
                    continue;
                }
                
                if (!EnterChat || currentChat == null || currentChat.Id != stateKeyPair.Key)
                {
                    if (stateKeyPair.Value > 0)
                    {
                        state = true;
                        break;
                    }
                }
            }
            
            RedPoint = state;
            
            foreach (var stateKeyPair in redPointState)
            {
                if (stateKeyPair.Key < (int)ChannelType.Private)
                {
                    chatAdapter.OnChannelRedPointRefresh((ChannelType)stateKeyPair.Key, stateKeyPair.Value > 0);
                }
            }
            
            //私聊频道不随着其他频道的刷新而刷新
            var channelChatVM = GetChatContentItemModel(chatChannels, id);

            if (channelChatVM == null)
            {
                if (CurrentChat == null || 
                    !(CurrentChat is ChannelContentItemModel channel) || channel.ChannelData.ChannelType != ChannelType.Private)
                {
                    var hasSet = false;
                    
                    foreach (var stateKeyPair in redPointState)
                    {
                        var checkChannel = GetChatContentItemModel(chatChannels, stateKeyPair.Key);

                        if (checkChannel == null && stateKeyPair.Value > 0)
                        {
                            SetPrivateRedPoint(true);
                            hasSet = true;
                            break;
                        }
                    }

                    if (!hasSet)
                    {
                        SetPrivateRedPoint(false);
                    }
                }
            }
        }

        public void SetPrivateRedPoint(bool privateState)
        {
            var privateChannel = GetChatContentItemModel(chatChannels, (long) ChannelType.Private);
            if (privateChannel != null)
            {
                privateChannel.MessageCount = privateState ? 1 : 0;
                privateChannel.UITipMessageCount = privateState ? 1 : 0;
            }
        }
        
        public void RemovePrivateChat(long roleId)
        {
            ChatNetworkManager.Instance.Send(ChatProtoMsgType.MsgId.ClosePrivate, new ClosePrivateReq() {Receiver = roleId}, message =>
                {
                    if (message is ClosePrivateRsp reply)
                    {
                        var errorCode = reply.Error.ErrCode;
                        if (errorCode == 0)
                        {
                            RemoveChatContentItemModel(privateChatChannels, reply.Receiver);
                            UpdateCurrentChat(reply.Receiver);
                        }
                        else
                        {
                            OnError(errorCode, "[Chat][RemovePrivateChat]");
                        }
                    }
                });
        }

        public void Jump2SpecificChatItem(int chatIdx)
        {
            Jump2SpecificItemAction?.Invoke(chatIdx);
        }

        public void ActiveChatInputField()
        {
            ActiveChatInputFieldAction?.Invoke();
        }

        public bool IsShowingLastChatItem()
        {
            return IsShowingLastChatItemFunc == null || IsShowingLastChatItemFunc();
        }
        
        public global::UChat.RoleDigest GetSystemDigest()
        {
            var digest = new global::UChat.RoleDigest()
            {
                Id = 1,
                Name = chatAdapter.GetTipContent("System"),
                Level = 99,
                Icon = ""
            };

            return digest;
        }

        private void CreateChannelVMForStart(ChannelType channelType, string channelName, string channelId)
        {
            var channelInfo = new PushJoinChannelReq()
            {
                ChannelID = channelId,
                ChannelInfo = new ChannelInfo()
                {
                  ChannelType  = channelType,
                  Tag = channelType.ToString(),
                  Name = channelName,
                  Icon = "world_icon",
                },
                Notice = false,
                SystemNotice = new SystemNotice()
                {
                    Content = ByteString.Empty,
                    Time = DHUtility.GetGameTime(DHUtility.TicksType.S) - 10
                }
            };

            UpdateChatChannel(channelInfo, true);
        }

        public void OnError(long errorCode, string titleStr)
        {
            if (!enterChat)
            {
                return;
            }

            if (errorCode == (long)ErrorCode.ErrTalkCd)
            {
                chatAdapter.OnChatNetworkError(errorCode, titleStr);
            }
            else
            {
                chatAdapter.OnChatNetworkError(errorCode);
            }

            if (errorCode < 0 && errorCode > -9999)
            {
                DHLog.Error($"{titleStr}errorCode:{errorCode}");

                //TODO BI上报
                // var extra = $"errorCode={errorCode}, titleStr={titleStr}");
                // var event_info = new Dictionary<string, string>()
                // {
                //     {"error_type", "chat_network_error"},
                //     {"extra", extra},
                // };
                //
                // BIReporter.Report(BIReporter.EVENT.userDefineError, event_info);
            }
        }

        public void SortPrivateChatVms()
        {
            var tmpVmList = new List<ChatContentItemModel>();
            foreach (var itemModel in privateChatChannels)
            {
                tmpVmList.Add(itemModel);
            }
            tmpVmList.Sort(PrivateChannelComparer);

            privateChatChannels.Clear();
            
            foreach (var itemModel in tmpVmList)
            {
                privateChatChannels.Add(itemModel);
            }
        }
        
        private T GetChatContentItemModel<T>(ObservableList<T> chatContentItemModelList, long id) where T : ChatContentItemModel
        {
            return chatContentItemModelList.Find(chatVM => chatVM.Id == id);
        }

        private void RemoveChatContentItemModel<T>(ObservableList<T> chatContentItemModelList, long id) where T : ChatContentItemModel
        {
            var chatVM = GetChatContentItemModel(chatContentItemModelList, id);
            
            if (chatVM != null)
            {
                chatVM.OnLeaveChannel();
                if (chatVM.CanLeaveChannel())
                {
                    chatVM.Release();
                    chatContentItemModelList.Remove(chatVM);
                }
            }
        }

        private void UpdateCurrentChat(long id)
        {
            if (currentChat != null && currentChat.Id == id)
            {
                if (currentChat.IsChannel())
                {
                    if (ChatShowChannels.Count > 0)
                    {
                        CurrentChat = ChatShowChannels[0];
                    }
                    else
                    {
                        CurrentChat = null;
                        DHLog.Error("[Chat]退出了最后一个聊天频道,聊天频道列表为空了");
                    }
                }
                else
                {
                    if (privateChatChannels.Count > 0)
                    {
                        CurrentChat = privateChatChannels[0];
                    }
                    else
                    {
                        CurrentChat = null;
                        DHLog.Error("[Chat]退出了最后一个聊天频道,聊天频道列表为空了");
                    }
                }
            }
        }
        
        private ChatContentItemModel OnAddPrivateChat(long id, global::UChat.RoleDigest roleDigest, bool isNew = false)
        {
            var privateChatVM = GetChatContentItemModel(privateChatChannels, id);
            if (privateChatVM == null)
            {
                privateChatVM = new ChatContentItemModel(id, this, false, roleDigest);
                
                privateChatChannels.Insert(0, privateChatVM);
                CheckPlayerDigest(id);
            }else if (isNew)
            {
                privateChatChannels.Remove(privateChatVM);
                privateChatChannels.Insert(0, privateChatVM);
            }

            if (CurrentChat != null && CurrentChat.Id == id)
            {
                CurrentChat = privateChatVM;
            }
            
            SortPrivateChatVms();

            return privateChatVM;
        }

        private ChannelContentItemModel UpdateChatChannel(PushJoinChannelReq channel, bool createForInit)
        {
            long id = (long)channel.ChannelInfo.ChannelType;
            var channelChatVM = GetChatContentItemModel(chatChannels, id);

            if (channelChatVM == null)
            {
                channelChatVM = new ChannelContentItemModel(id, this, createForInit, channel);
                chatChannels.Add(channelChatVM);
            }
            else
            {
                channelChatVM.ReEnterCurChannel(channel, createForInit);
            }

            if (!createForInit && CurrentChat == null && channel.ChannelInfo.ChannelType == WorldChannelType ||
                CurrentChat != null && CurrentChat.Id == id)
            {
                CurrentChat = channelChatVM;
            }
            
            if (!createForInit && WorldChannelChat == null && channel.ChannelInfo.ChannelType == WorldChannelType)
            {
                WorldChannelChat = channelChatVM;
            }

            if (channel.Notice)
            {
                channelChatVM.MessageCount = 1;
                channelChatVM.UITipMessageCount = 1;
            }

            return channelChatVM;
        }

        private void SetPrivateChatChannelEditState(bool editing)
        {
            EditingPrivateChannel = editing;
            
            foreach (var chatChannel in privateChatChannels)
            {
                chatChannel.EditingChannelItem = editing;
            }
        }

        private int PrivateChannelComparer(ChatContentItemModel lhs, ChatContentItemModel rhs)
        {
            if (lhs.UITipMessageCount == rhs.UITipMessageCount)
            {
                var lhsRecord = lhs.GetLastChatItemVM();
                var rhsRecord = rhs.GetLastChatItemVM();

                if (lhsRecord == null || rhsRecord == null)
                    return 0;

                return rhsRecord.ChatData.SendTime.CompareTo(lhsRecord.ChatData.SendTime);
            }

            return rhs.UITipMessageCount.CompareTo(lhs.UITipMessageCount);
        }
        
        #region 消息请求

        private void RequestPrivateChatChannels()
        {
            if (requestingPrivateList)
            {
                return;
            }
            
            foreach (var chatChannel in privateChatChannels)
            {
                chatChannel.Release();
            }

            privateChatChannels.Clear();
            requestingPrivateList = true;
            
            ChatNetworkManager.Instance.Send(ChatProtoMsgType.MsgId.PrivateList, new PrivateListReq(),
                message =>
                {
                    requestingPrivateList = false;
                    if (message is PrivateListRsp reply)
                    {
                        if (reply.Error.ErrCode != 0)
                        {
                            OnError(reply.Error.ErrCode, "[Chat][RequestPrivateChatChannels]");
                            return;
                        }

                        foreach (var info in reply.Infos)
                        {
                            var digest = info.Digest;
                            ChatDataCacheManager.Instance.UpdateChatDigest(digest);

                            var privateChatVM = OnAddPrivateChat(digest.Id, digest);
                            if (ChatRedPointSettingVm.TipPrivateChatMessage())
                            {
                                privateChatVM.MessageCount = (int)info.Notice;
                            }

                            privateChatVM.UITipMessageCount = (int) info.Notice;
                        }

                        chatAdapter.OnRedPointRefresh(redPoint);
                        SortPrivateChatVms();
                    }
                });
        }

        private void CheckPlayerDigest(long id)
        {
            if (!ChatDataCacheManager.Instance.CheckInfoUpdate(id))
            {
                ChatNetworkManager.Instance.Send(ChatProtoMsgType.MsgId.PrivateDigest, new PrivateDigestReq(){RoleID = id});
            }
        }

        #endregion

        #region  push 过来的消息

        private void OnAddChatChannel(IMessage message)
        {
            if (message is PushJoinChannelReq channel)
            {
                UpdateChatChannel(channel, false);
            }
        }

        private void OnRemoveChatChannel(IMessage message)
        {
            if (message is PushLeaveChannelReq channel)
            {
                if (ChangingChannelType == channel.Type)
                {
                    return;
                }

                long id = (long) channel.Type;
                RemoveChatContentItemModel(chatChannels, id);
                RemoveChatContentItemModel(chatShowChannels, id);
                
                UpdateCurrentChat(id);
            }
        }

        private void OnReceivePrivateChatMessage(IMessage message)
        {
            if (message is PushPrivateChatReq privateChat)
            {
                var chatContent = privateChat.ChatInfo;
                ChatContentItemModel privateChatVM = null;
                
                if (chatContent.SenderDigest.Id == loginInfo.RoleID)
                {
                    privateChatVM = OnAddPrivateChat(chatContent.Receiver, null);
                }
                else
                {
                    privateChatVM = OnAddPrivateChat(chatContent.Sender, chatContent.SenderDigest);
                }

                ChatDataCacheManager.Instance.UpdateChatDigest(chatContent.SenderDigest, chatContent.SenderTime);
                ReceivedMsgChannel = ChannelType.Private;
                privateChatVM.OnReceiveChatMessage(chatContent);
                ReceivedMsgChannel = ChannelType.None;

                SortPrivateChatVms();
            }
        }

        private void OnReceiveChatMessage(IMessage message)
        {
            if (message is PushChannelChatReq channelChat)
            {
                var chatContent = channelChat.ChatInfo;
                var chatChannelVM = GetChatContentItemModel(chatChannels, (long) chatContent.ChannelType);
                
                if (chatChannelVM == null)
                {
                    DHLog.Error($"[Chat]还没有加入聊天类型为 {chatContent.ChannelType} 的频道，怎么就接收到消息了");
                    return;
                }

                if (chatContent.SenderDigest == null || chatContent.Sender == 1)
                {
                    chatContent.SenderDigest = GetSystemDigest();
                }

                ChatDataCacheManager.Instance.UpdateChatDigest(chatContent.SenderDigest, chatContent.SenderTime);
                
                ReceivedMsgChannel = chatContent.ChannelType;
                chatChannelVM.OnReceiveChatMessage(chatContent);
                ReceivedMsgChannel = ChannelType.None;
            }
        }

        private void DeleteContentByID(IMessage message)
        {
            if (message is PushShieldMessageReq shieldMsg)
            {
                var channelChatVM = chatChannels.Find(chatVM => chatVM.CurrentChannelId.Equals(shieldMsg.ChannelID));
                channelChatVM?.DeleteContentByID(shieldMsg.MessageID);

                var privateChatVM = GetChatContentItemModel(privateChatChannels, shieldMsg.RoleID);
                privateChatVM?.DeleteContentByID(shieldMsg.MessageID);
            }
        }

        private void DeleteContentByRoleID(IMessage message)
        {
            if (message is PushShieldRoleReq shieldMsg)
            {
                foreach (var chatChannel in chatChannels)
                {
                    chatChannel.DeleteContentByRoleID(shieldMsg.RoleID);
                }
                
                foreach (var chatChannel in privateChatChannels)
                {
                    chatChannel.DeleteContentByRoleID(shieldMsg.RoleID);
                }
            }
        }

        private void OnUpdateRoleInfo(IMessage message)
        {
            if (message is PrivateDigestRsp reply)
            {
                if (reply.Error.ErrCode == 0)
                {
                    ChatDataCacheManager.Instance.UpdateChatDigest(reply.Digest);
                }
                else
                {
                    OnError(reply.Error.ErrCode, "OnUpdateRoleInfo");
                }
            }
        }

        private void OnPushRoleInfo(IMessage message)
        {
            if (message is global::UChat.RoleDigest digest)
            {
                ChatDataCacheManager.Instance.UpdateChatDigest(digest);
            }
        }

        private void OnPushChannelInfo(IMessage message)
        {
            if (message is ChannelInfo channelInfo)
            {
                var id = channelInfo.ChannelType;
                var channelChatVM = GetChatContentItemModel(chatChannels, (long)id);

                if (channelChatVM != null)
                {
                    channelChatVM.ChannelData = channelInfo;
                }
            }
        }

        #endregion
    }
}