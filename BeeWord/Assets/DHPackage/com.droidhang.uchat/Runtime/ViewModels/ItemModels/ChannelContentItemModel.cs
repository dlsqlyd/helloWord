using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using DH.UIFramework.Commands;
using DH.UIFramework.Observables;
using DHFramework;
using Google.Protobuf;
using JetBrains.Annotations;
using UChat;

namespace DH.UChat
{
    public class ChannelContentItemModel : ChatContentItemModel
    {
        public string CurrentChannelId
        {
            get => currentChannelId;
            set => Set(ref currentChannelId, value);
        }
        public string CurrentChannelIdx
        {
            get => currentChannelIdx;
            set => Set(ref currentChannelIdx, value);
        }

        public ChannelInfo ChannelData
        {
            get => channelData;
            set => Set(ref channelData, value);
        }

        public SubChannelGroupItemModel CurrentGroup
        {
            get => currentGroup;
            set
            {
                if (currentGroup != null)
                {
                    currentGroup.Selected = false;
                }
                
                Set(ref currentGroup, value);
                currentGroup.Selected = true;
            }
        }
        
        public ObservableList<SubChannelGroupItemModel> ChannelGroups => channelGroups;

        public override SubChannelItemModel CurrentSubChannel
        {
            get => currentSubChannel;
            set
            {
                if (currentSubChannel != null)
                {
                    currentSubChannel.Selected = false;
                }
                
                Set(ref currentSubChannel, value);
                currentSubChannel.Selected = true;
            }
        }

        public bool ChannelsDirty
        {
            get => channelsDirty;
            set
            {
                Set(ref channelsDirty, value);

                if (value)
                {
                    ChannelsDirty = false;
                }
            }
        }

        public bool ChannelBlocked
        {
            get => channelBlocked;
            set
            {
                Set(ref channelBlocked, value);

                DHUnityUtil.PlayerPrefs.SetInt(GetChannelBlockKey(), value ? 1 : 0);
            }
        }

        public long CurrentChannelIndex
        {
            get => currentChannelIndex;
            set => Set(ref currentChannelIndex, value);
        }

        public bool Blocked => ClientCreate || !ownerChatVM.ChatAdapter.CheckChatUnlock(Id);

        public SystemNotice ChannelSystemNotice
        {
            get => channelSystemNotice;
            set => Set(ref channelSystemNotice, value);
        }

        public SimpleCommand CloseSwitchChannelCmd
        {
            get => closeSwitchChannelCmd;
            set => Set(ref closeSwitchChannelCmd, value);
        }
        
        public SimpleCommand CloseSystemNoticeCmd
        {
            get => closeSystemNoticeCmd;
            set => Set(ref closeSystemNoticeCmd, value);
        }
        
        public SimpleCommand BlockChannelCmd
        {
            get => blockChannelCmd;
            set => Set(ref blockChannelCmd, value);
        }

        private long atId;
        private string atContentText = "";
        private string atTmpContentText = "";
        private int atPlayerLenOffset = 0;
        private bool isBusy = false;
        private string currentChannelId;
        private string currentChannelIdx; //当前聊天频道 下标
        private ChannelInfo channelData;
        private ObservableList<SubChannelGroupItemModel> channelGroups;
        private SubChannelGroupItemModel currentGroup;
        private long currentChannelIndex;
        private bool channelsDirty = false;
        private bool channelBlocked = false;
        private string channelBlockKey = string.Empty;
        private SystemNotice channelSystemNotice;
        private SimpleCommand closeSwitchChannelCmd;
        private SimpleCommand closeSystemNoticeCmd;
        private SimpleCommand blockChannelCmd;
        
        public ChannelContentItemModel(long id, ChatViewModel chatVM, bool clientCreate, object param) : base(id, chatVM, clientCreate, null)
        {
            CanChangeChannel = false;
            channelGroups = new ObservableList<SubChannelGroupItemModel>();

            OpenChannelListCommand = new SimpleCommand(() =>
            {
                ownerChatVM.ChatAdapter.OpenDlg<ChannelContentItemModel>(UChatUIKey.SwitchChannelsDlg, this);
                ownerChatVM.ChatAdapter.PlayClickSound();
            });

            CloseSwitchChannelCmd = new SimpleCommand(() =>
            {
                CloseSwitchChannelUI();
                ownerChatVM.ChatAdapter.PlayClickSound();
            });

            CloseSystemNoticeCmd = new SimpleCommand(() =>
            {
                ChannelSystemNotice = null;
                ownerChatVM.ChatAdapter.PlayClickSound();
            });

            BlockChannelCmd = new SimpleCommand(() =>
            {
                ChannelBlocked = !ChannelBlocked;
                ownerChatVM.ChatAdapter.PlayClickSound();
            });

            RefreshChannelInfo((PushJoinChannelReq)param);
            ChannelRegisterServerMessage();
        }

        public void RefreshChannelInfo([CanBeNull] PushJoinChannelReq rspMsg)
        {
            if (rspMsg == null)
            {
                return;
            }
            
            DigestData = null;
            ChannelData = rspMsg.ChannelInfo;
            CurrentChannelId = rspMsg.ChannelID;
            CurrentChannelIdx = ""; //当前聊天频道 下标
            ChannelSystemNotice = rspMsg.SystemNotice;
            
            channelBlocked = DHUnityUtil.PlayerPrefs.GetInt(GetChannelBlockKey(), 0) == 1;
        }
        
        public void ReEnterCurChannel(PushJoinChannelReq rspMsg, bool create)
        {
            ownerChatVM.ChangingChannelType = ChannelType.None;
            ClearChatRecords();
            ShowNoContent = false;
            NoHistoryRecords = false;
            bFirstRequestRecord = true;
            recordsRequesting = false;
            RefreshChannelInfo(rspMsg);
            
            if (!create && ChannelData.ChannelType == ChatViewModel.WorldChannelType)
            {
                RequestChannelList();
            }

            ClientCreate = create;
            RequestRecordForFirst();
        }

        public override void SendShareMessage(UChatShareType shareType, ChatType chatType, object data)
        {
            atId = 0;
            base.SendShareMessage(shareType, chatType, data);
        }

        public void OnReceiveChatMessage(ChannelChatInfo message)
        {
            if (ChannelBlocked)
            {
                return;
            }
            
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
                if (!CheckMessageCanShow(message))
                {
                    return;
                }

                if (chatRecordsKeys.Contains(messageId))
                {
                    return;
                }

                chatRecordsKeys.Add(messageId);
                CheckAddTimelineVM(message.SenderTime);

                var itemModel = AddChatItemModel(message);
                OnReceiveOneMessage(itemModel);
                
                //聊天窗口未聚焦在当前频道，记录未读消息条数
                if (!ownerChatVM.EnterChat || ownerChatVM.CurrentChat.Id != Id)
                {
                    if(channelData.ChannelType != ChatViewModel.WorldChannelType)
                    {
                        MessageCount += 1;
                    }
                        
                    UITipMessageCount += 1;
                }
            }
        }

        public override void DeleteContentByID(long messageId)
        {
            
        }

        public override void DeleteContentByRoleID(long roleId)
        {
            
        }

        public override bool IsChannel()
        {
            return true;
        }

        public override bool CanLeaveChannel()
        {
            ChannelType channelType = (ChannelType) Id;

            return channelType != ChannelType.Zone && channelType != ChannelType.World && channelType != ChannelType.Guild;
        }

        public override void OnLeaveChannel()
        {
            ClientCreate = true;
            ShowNoContent = true;
            
            ClearChatRecords();
        }

        public void ChangeChannel(SubsChannelInfo channel)
        {
            if (isBusy)
            {
                return;
            }

            isBusy = true;

            ownerChatVM.ChangingChannelType = ChannelData.ChannelType;
            ChatNetworkManager.Instance.Send(ChatProtoMsgType.MsgId.ChangeChannel, new ChangeChannelReq()
            {
                OldChannelID = CurrentChannelId,
                JoinChannel = new ChannelInfo()
                {
                    ChannelType  = ChannelData.ChannelType,
                    Tag = channel.ChannelID,
                    Name = channel.Name,
                    Icon = channel.Icon,
                },
            }, message =>
            {
                isBusy = false;
                
                if (message is ChangeChannelRsp reply)
                {
                    var errorCode = reply.Error.ErrCode;

                    if (errorCode != 0)
                    {
                        ownerChatVM.OnError(errorCode, "[Chat][ChangeChannel]");
                        return;
                    }

                    ownerChatVM.ChangingChannelType = ChannelType.None;
                    ownerChatVM.ChatAdapter.OnChangeChannelSuccess(channel);
                    CloseSwitchChannelUI();
                }
            });
        }

        public void OnAtOnePlayer(RoleDigestDataModel playerDigest)
        {
            if (atId == 0)
            {
                atId = playerDigest.Id;
                atContentText = DHUtility.Format(" <link={0}><u><color=#026ce3>@{1}</color></u></link> ", playerDigest.Id, playerDigest.NameWithGuildSimpleName);
                atTmpContentText = DHUtility.Format(" ＜link={0}＞＜u＞＜color=#026ce3＞@{1}＜/color＞＜/u＞＜/link＞ ", playerDigest.Id, playerDigest.NameWithGuildSimpleName);
                atTmpContentText = atTmpContentText.Replace('<', '＜');
                atTmpContentText = atTmpContentText.Replace('>', '＞');
                atPlayerLenOffset = UChat.Instance.GetStringLength(atContentText) - UChat.Instance.GetStringLength(playerDigest.NameWithGuildSimpleName) - 1; //去掉@符号
                InputContent += atContentText;
                ownerChatVM.ActiveChatInputField();
            }
        }

        public override void OnSelected()
        {
            base.OnSelected();
        }

        public override void Release()
        {
            base.Release();
        }

        //过滤小表情
        protected override string FilterContent(string inputContent)
        {
            inputContent = base.FilterContent(inputContent);

            if (atId > 0)
            {
                //TODO 去掉正则表达式
            }
            
            return inputContent;
        }

        protected override void OnSendOneMessage(bool keepInputContent = false)
        {
            base.OnSendOneMessage(keepInputContent);

            if (!Blocked && !ShowSendMsgCd)
            {
                if (UChatConfig.SendMsgCd.TryGetValue(ChannelData.ChannelType, out var cd))
                {
                    SendMsgCd = cd;
                }
                else
                {
                    SendMsgCd = 0;
                }

                ShowSendMsgCd = SendMsgCd > 0;
            }

            if(!keepInputContent)
            {
                atId = 0;
            }
        }

        protected override bool CanEnterChatChannel()
        {
            if (ChannelData != null)
            {
                return ownerChatVM.ChatAdapter.CanEnterChannel(ChannelData.ChannelType);
            }

            return true;
        }

        protected override bool CheckMessageCanShow(IMessage chatRecord)
        {
            if (chatRecord is ChannelChatInfo message)
            {
                //TODO 消息红点屏蔽
            }

            return true;
        }
        
        protected override void OnInputEditorContentChanged(string newVal)
        {
            var isEmptyValue = string.IsNullOrWhiteSpace(newVal);
            var newStr = newVal;

            if (!isEmptyValue)
            {
                newStr = newStr.Replace('<', '＜');
                newStr = newStr.Replace('>', '＞');
                newStr = newStr.Replace(',', '，');
            }

            if (atId > 0)
            {
                if (isEmptyValue || newStr.IndexOf(atTmpContentText) < 0)
                {
                    newStr = Regex.Replace(newStr, @"＜link=.*＜/link＞", "");
                    atId = 0;
                    atPlayerLenOffset = 0;
                    atContentText = string.Empty;
                    atTmpContentText = String.Empty;
                }
                else
                {
                    newStr = newStr.Replace(atTmpContentText, atContentText);
                }
            }

            if (string.IsNullOrWhiteSpace(newStr))
            {
                InputContent = string.Empty;
            }
            else
            {
                newStr = UChat.Instance.LimitStringToLength(newStr, ownerChatVM.ChatAdapter.GetCharacterLimit() + atPlayerLenOffset);
                if (!newStr.Equals(newVal))
                {
                    inputContent = string.Empty;
                    InputContent = newStr;
                }
            }
        }

        protected override bool CanRequestHistoryRecords()
        {
            if (ClientCreate || ChannelBlocked)
            {
                return false;
            }

            return true;
        }
        
        private void CloseSwitchChannelUI()
        {
            ownerChatVM.ChatAdapter.CloseDlg(UChatUIKey.SwitchChannelsDlg);
        }

        private string GetChannelBlockKey()
        {
            if (string.IsNullOrEmpty(channelBlockKey))
            {
                channelBlockKey =  DHUtility.Format("ChannelBlockKey{0}", (int) ChannelData.ChannelType);
            }

            return channelBlockKey;
        }

        #region 消息部分

        private void ChannelRegisterServerMessage()
        {
            addListenerList.Clear();
            addListenerList.Add(ChatNetworkManager.Instance.AddListener((int) ChatProtoMsgType.MsgId.ChannelList,
                (responseData, requestData) =>
                {
                    OnChannelListResponse(responseData);
                }));
            
            addListenerList.Add(ChatNetworkManager.Instance.AddListener((int) ChatProtoMsgType.MsgId.ChannelRecord,
                (responseData, requestData) =>
                {
                    OnResponseRangeContent(responseData);
                }));
            
            addListenerList.Add(ChatNetworkManager.Instance.AddListener((int) ChatProtoMsgType.MsgId.PushSystemNotice,
                (responseData, requestData) =>
                {
                    OnReceiveSystemNotice(responseData);
                }));
            
            addListenerList.Add(ChatNetworkManager.Instance.AddListener((int) ChatProtoMsgType.MsgId.ChannelChat,
                (responseData, requestData) =>
                {
                    OnSendMessageResponse(responseData);
                }));
        }
        
        protected override void RequestRangeContent(long time, int beforeCount, int afterCount)
        {
            if (!CanRequestHistoryRecords())
            {
                return;
            }
            
            if (recordsRequesting)
            {
                return;
            }

            recordsRequesting = true;
            ChatNetworkManager.Instance.Send(ChatProtoMsgType.MsgId.ChannelRecord,
                new ChannelRecordReq()
                {
                    ChannelType = ChannelData.ChannelType,
                    ChannelID = CurrentChannelId,
                    Time = time,
                    Before = beforeCount,
                    After = afterCount
                });
        }
        
        protected override void SendMessage(string content, ChatType chatType, bool keepInputContent = false)
        {
            if (!CheckCanSendMsg(content, chatType))
            {
                return;
            }

            content = content.Replace(blankChar, "");
            clientSeq += 1;
            
            var byteString = ByteString.CopyFromUtf8(content);
            var chatItem = new ChannelChatInfo()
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
                ChannelType = ChannelData.ChannelType,
                ChannelID = CurrentChannelId,
                At = atId
            };
            
            var itemModel = AddChatItemModel(chatItem, false);
            
            var t = new ChannelChatReq()
            {
                ChatType = chatType,
                ChatContent = byteString,
                CheckContent = ByteString.CopyFromUtf8(GetCheckContent(chatType, content)),
                ChannelType = ChannelData.ChannelType,
                ChannelID = CurrentChannelId,
                ClientSeq = clientSeq,
                At = atId
            };

            itemModel.SelfSendMessage(t);
            sendingMessageDic.Add(clientSeq, itemModel);
            SendMessagePb(t);
            OnSendOneMessage(keepInputContent);
        }

        protected override void SendMessagePb(IMessage message)
        {
            if (message is ChannelChatReq req)
            {
                req.ChannelID = CurrentChannelId;
            }
            
            ChatNetworkManager.Instance.Send(ChatProtoMsgType.MsgId.ChannelChat, message);
        }

        protected override void SendHasReadMessage()
        {
            if (ClientCreate)
            {
                return;
            }

            if (ShowNoContent)
            {
                return;
            }
            
            ChatNetworkManager.Instance.Send(ChatProtoMsgType.MsgId.ReadChannel, new ReadChannelReq(){ChannelType = ChannelData.ChannelType, ChannelID = CurrentChannelId}, message =>
            {
                if (message is ReadChannelRsp reply && reply.Error != null)
                {
                    var errorCode = reply.Error.ErrCode;

                    if (errorCode != 0)
                    {
                        ownerChatVM.OnError(errorCode, "[Chat][SendHasReadMessage]");
                    }
                }
            });
        }

        private void RequestChannelList()
        {
            //ChatNetworkManager.Instance.Send(ChatProtoMsgType.MsgId.ChannelList, new ChannelListReq(){ChannelType = ChannelData.ChannelType}, null);
        }

        protected override void OnResponseRangeContent(IMessage message)
        {
            if (message is ChannelRecordRsp reply)
            {
                if (reply.ChannelType == ChannelData.ChannelType && reply.ChannelID.Equals(CurrentChannelId))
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

        protected override void OnSendMessageResponse(IMessage message)
        {
            if (message is ChannelChatRsp reply)
            {
                if (!reply.ChannelID.Equals(CurrentChannelId) || reply.ChannelType != channelData.ChannelType)
                {
                    return;
                }

                var errorCode = reply.Error.ErrCode;

                if (errorCode != 0)
                {
                    OnSendError(reply.ClientSeq);
                    ownerChatVM.OnError(errorCode, reply.Error.ErrContent);
                    return;
                }

                UpdateSendMessage(reply.ClientSeq, reply.MessageID, reply.ReplacedContent?.ToStringUtf8());
            }
        }

        private void OnChannelListResponse(IMessage message)
        {
            CanChangeChannel = false;
            
            if (message is ChannelListRsp reply && reply.Error != null)
            {
                var errorCode = reply.Error.ErrCode;

                if (errorCode != 0)
                {
                    ownerChatVM.OnError(errorCode, "[Chat][RequestChannelList]");
                    return;
                }

                if (reply.ChannelType != ChannelData.ChannelType)
                {
                    return;
                }

                foreach (var item in channelGroups)
                {
                    item.Release();
                }
                
                channelGroups.Clear();

                if (reply.Subs.Count == 0)
                {
                    return;
                }
                
                var group = new SubChannelGroupItemModel(this, 1);
                channelGroups.Add(group);
                var channelName = ownerChatVM.ChatAdapter.GetTipContent(ChannelData.ChannelType.ToString());
                channelName += ownerChatVM.ChatAdapter.GetTipContent("Channel");
                
                var idx = 0;
                
                foreach (var channelInfo in reply.Subs)
                {
                    ++idx;
                    var channelModel = new SubChannelItemModel(this, channelInfo);
                    channelModel.Name = DHUtility.Format("{0}-{1}", channelName, idx);

                    if (!group.TryAddChannelItem(channelModel))
                    {
                        group.RefreshGroupName();
                        var index = channelGroups.Count + 1;
                        
                        group = new SubChannelGroupItemModel(this, index);
                        group.TryAddChannelItem(channelModel);
                        channelGroups.Add(group);
                    }
                    
                    channelModel.RefreshSelectedState(group, channelInfo);
                    ChannelsDirty = true;
                }
                
                group.RefreshGroupName();
                group.IsLastItem = true;
                
                CanChangeChannel = channelGroups.Count > 0;
            }
        }

        private void OnReceiveSystemNotice(IMessage message)
        {
            if (message is PushSystemNoticeReq reply)
            {
                if (reply.Type == ChannelData.ChannelType)
                {
                    ChannelSystemNotice = reply.SystemNotice;
                }
            }
        }

        #endregion
    }
}
