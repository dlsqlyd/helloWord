using System;
using DH.UIFramework.Commands;
using DH.UIFramework.Observables;
using DHFramework;
using Google.Protobuf;
using UChat;

namespace DH.UChat
{
    public partial class ChatViewModel
    {
        public ObservableList<BlockPlayerItemModel> BlockPlayers => blockPlayers;

        public SimpleCommand OpenBlockPlayerListCmd
        {
            get => openBlockPlayerListCmd;
            set => Set(ref openBlockPlayerListCmd, value);
        }

        public SimpleCommand CloseBlockMsgCmd
        {
            get => closeBlockMsgCmd;
            set => Set(ref closeBlockMsgCmd, value);
        }
        
        private ObservableList<BlockPlayerItemModel> blockPlayers;
        private SimpleCommand openBlockPlayerListCmd;
        private SimpleCommand closeBlockMsgCmd;
        private bool sendingBlockMsg = false;
        
        public void InitBlockPlayerPart()
        {
            blockPlayers = new ObservableList<BlockPlayerItemModel>();
            
            OpenBlockPlayerListCmd = new SimpleCommand(() =>
            {
                chatAdapter.OpenDlg(UChatUIKey.MaskListDlg, this, false);
                chatAdapter.PlayClickSound();
            });
            
            CloseBlockMsgCmd = new SimpleCommand(() =>
            {
                chatAdapter.CloseDlg(UChatUIKey.MaskListDlg);
                chatAdapter.PlayClickSound();
            });
        }

        public void BlockPlayer(long roleId, Action<long, string> successCallback)
        {
            if (sendingBlockMsg)
            {
                return;
            }

            sendingBlockMsg = true;
            //TODO 加入断线事件
            ChatNetworkManager.Instance.Send(ChatProtoMsgType.MsgId.ShieldRole, new ShieldRoleReq(){RoleID = roleId},
                message =>
                {
                    sendingBlockMsg = false;
                    
                    if (message is ShieldRoleRsp reply)
                    {
                        var errorCode = reply.Error.ErrCode;
                        if (errorCode == 0)
                        {
                            OnBlockPlayer(reply.RoleID);
                            CheckPlayerDigest(reply.RoleID);
                        }
                        else
                        {
                            OnError(errorCode, "[Chat][BlockPlayer]");
                        }

                        successCallback?.Invoke(errorCode, reply.Error.ErrContent);

                        //TODO 取消加入断线事件
                    }
                });
        }

        public void UnBlockPlayer(long roleId, Action<long, string> successCallback, Action failCallback = null)
        {
            if (sendingBlockMsg)
            {
                return;
            }
            
            sendingBlockMsg = true;
            
            //TODO 加入断线事件
            ChatNetworkManager.Instance.Send(ChatProtoMsgType.MsgId.UnShieldRole, new UnShieldRoleReq(){RoleID = roleId},
                message =>
                {
                    sendingBlockMsg = false;
                    
                    if (message is UnShieldRoleRsp reply)
                    {
                        var errorCode = reply.Error.ErrCode;
                        if (errorCode == 0)
                        {
                            OnCancelBlockPlayer(reply.RoleID);
                        }
                        else
                        {
                            OnError(errorCode, "[Chat][UnblockPlayer]");
                        }
                        
                        if (successCallback != null)
                        {
                            successCallback(reply.Error.ErrCode, reply.Error.ErrContent);
                        } 
                    }
                }, failCallback);
        }

        public bool CheckPlayerBlocked(long roleId)
        {
            var vm = blockPlayers.Find(item => item.Id == roleId);
            return vm != null;
        }
        
        private void RequestBlockPlayerList()
        {
            sendingBlockMsg = false;
            
            ChatNetworkManager.Instance.Send(ChatProtoMsgType.MsgId.ShieldRoleList, new ShieldRoleListReq(), message =>
            {
                if (message is ShieldRoleListRsp reply)
                {
                    var errorCode = reply.Error.ErrCode;
                    if (errorCode == 0)
                    {
                        ClearBlockPlayer();
                        DHLog.Debug($"[Chat][RequestBlockPlayerList]count:{reply.Digest.Count}");

                        foreach (var roleDigest in reply.Digest)
                        {
                            ChatDataCacheManager.Instance.UpdateChatDigest(roleDigest);
                            var blockVM = new BlockPlayerItemModel(roleDigest.Id, this);
                            
                            blockPlayers.Add(blockVM);
                        }
                    }
                    else
                    {
                        OnError(errorCode, "[Chat][RequestBlockPlayerList]");
                    }
                }
            });
        }
        
        private void OnBlockPlayer(long id)
        {
            var blockVM = blockPlayers.Find(item => item.RoleDigest.Id == id);

            if (blockVM == null)
            {
                blockVM = new BlockPlayerItemModel(id, this);
                blockPlayers.Add(blockVM);
            }
            
            chatAdapter.OnBlockSuccess();
        }

        private void OnCancelBlockPlayer(long id)
        {
            var player = blockPlayers.Find(item => item.RoleDigest.Id == id);

            if (player != null)
            {
                player.Release();
                blockPlayers.Remove(player);
            }

            chatAdapter.OnCancelBlockSuccess();
        }
        
        private void ClearBlockPlayer()
        {
            sendingBlockMsg = false;
            
            foreach (var item in blockPlayers)
            {
                item.Release();
            }
            
            blockPlayers.Clear();
        }
    }
}