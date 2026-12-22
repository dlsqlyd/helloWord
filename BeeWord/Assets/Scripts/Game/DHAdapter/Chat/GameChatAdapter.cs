#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
#if BEEWORD_DH_ONLINE
using System;
using System.Collections.Generic;
#if BEEWORD_DH_ONLINE
using DH.UChat;
#endif
using DH.UIFramework;
using DHFramework;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using TMPro;
using UChat;
using UnityEngine;
using UnityEngine.UI;

public class GameChatAdapter : IChatAdapter
{
    public void OpenDlg<KSource>(string uiPath, KSource source, bool fullScreen = true) where KSource : class
    {
        var callback = new Action<BaseUI>(dlg =>
        {
            var dlgView = dlg.GetComponent<BaseView>();

            if (dlgView != null)
            {
                dlgView.Create();
            }

            dlg.SetDataContext(source);
        });
        
        if (fullScreen)
        {
            ManagerCenter.UiMgr.OpenUI<UChatDlgBaseFullScreen>(uiPath, callback);
        }
        else
        {
            ManagerCenter.UiMgr.OpenUI<UChatDlgBase>(uiPath, callback);
        }
    }

    public void CloseDlg(string uiPath)
    {
        var dlg = ManagerCenter.UiMgr.GetUI(uiPath);

        if (dlg)
        {
            var dlgView = dlg.GetComponent<BaseView>();

            if (dlgView != null)
            {
                dlgView.SetDataContext(null);
                dlgView.Release();
            }
            
            ManagerCenter.UiMgr.CloseUI(uiPath, isRelease: true);
        }
    }

    public void PlayClickSound()
    {
        //TODO
    }

    public int GetCharacterLimit()
    {
        return UChatConfig.ChineseInputMaxCharCount;
    }

    public void OnChatNetworkError(long errorCode, string msg = "")
    {
        var key = errorCode.ToString();
        if (!UChatI18NConfig.KeyMap.ContainsKey(key))
        {
            key = "NetworkError";
        }

        var errorTip = string.IsNullOrEmpty(msg) ? GetTipContent(key): GetTipContent(key, msg);
        ShowToast(errorTip);
    }
    
    public void OnRedPointRefresh(bool redPoint)
    {
        DHLog.Debug($"[UChat][RedPoint] {redPoint}");

        Slot.Game.ChatGuildBridge.RefreshRedPoint(redPoint);
    }
    
    public void OnChannelRedPointRefresh(ChannelType channelId, bool redPoint)
    {
        DHLog.Debug($"[UChat][RedPoint] {channelId}, {redPoint}");

        Slot.Game.ChatGuildBridge.OnChannelRedPointRefresh(channelId, redPoint);
    }

    public string GetTipContent(string key, params object[] args)
    {
        if (UChatI18NConfig.KeyMap.TryGetValue(key, out var i18NItem))
        {
            return Slot.Config.ConfigCenter.GetGlobalString(i18NItem.I18NKey, args);
        }
        
        return key;
    }

    public void OnBlockSuccess()
    {
        ShowToast(GetTipContent("BlockSuccess"));
    }


    public void OnCancelBlockSuccess()
    {
        ShowToast(GetTipContent("UnBlockSuccess"));
    }

    public void OnCopyContentSuccess()
    {
        ShowToast(GetTipContent("OnCopyContentSuccess"));
    }

    public void TipSelectReasonForReport()
    {
        ShowToast(GetTipContent("TipSelectReason"));
    }

    public void OnReportMessageSuccess()
    {
        ShowToast(GetTipContent("OnReportMessageSuccess"));
    }

    public void OnChangeChannelSuccess(SubsChannelInfo channel)
    {
        var tipContent = GetTipContent("OnChangeChannelSuccess");
        ShowToast(tipContent);
    }

    public bool CanEnterChannel(ChannelType channel)
    {
        if (channel == ChannelType.Guild)
        {
            var hasGuild = DataCenter.GuildData.HaveGuild;
            if (!hasGuild)
            {
                ShowToast(GetTipContent("NotInGuild"));
            }
            return hasGuild;
        }
        
        return true;
    }

    public bool CheckChatUnlock(long id)
    {
        return true;
    }

    public void SetRoleHead(MaskableGraphic headImg, int icon)
    {
        if (headImg is CircleImage cImg)
        {
            ChatGuildBridge.SetRoleHead(cImg, icon);
        }
        else if (headImg is Image img)
        {
            ChatGuildBridge.SetRoleHead(img, icon);
        }
    }

    public string GetPlayerTitle(int title)
    {
        return ChatGuildBridge.GetRoleTitle(title, out var titleQlt);
    }

    public void SetPlayerTitle(TextMeshProUGUI playerTitle, int title)
    {
        GameUtils.SetTitle(null, title, playerTitle, true, false, false, true);
    }

    public void OpenPlayerInfo(long roleId, bool showPrivateChat = true)
    {
        GameUtils.OpenPlayerSimpleInfo((int)roleId);
    }

    public void OpenGuildCard(long guildId)
    {
    }

    public void OnApplyGuild(Dictionary<string, object> paramData)
    {
        if (paramData != null && paramData.TryGetValue("data", out var guildData))
        {
            var guildInfo = (Dictionary<string, object>)guildData;

            if (guildInfo != null)
            {
                if (guildInfo.TryGetValue("guildId", out var idObj) )
                {
                    //TODO
                    //UIManager.Instance.OpenDlg(UIConfigKey.GuildInfoDlg, (long)idObj);
                    PlayClickSound();
                }
            }
        }
    }

    public string GetGuildName(string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return GetTipContent("Guild");
        }

        return name;
    }

    public string GetSystemMessageContent(string jsonData)
    {
        return "";
    }

    public string GetShareMessageContent(Dictionary<string, object> param, UChatShareType shareType, bool isSystem, string playerName)
    {
        //if (param.TryGetValue("data", out var data))
        //{
        //    switch (shareType)
        //    {
        //        case UChatShareType.ForgeHelp:
        //            var heroData = DHUtility.Json.ToObject<HeroData>((string)data);

        //            if (heroData != null)
        //            {
        //                return DHUtility.Format("<link=id:{0}>[ {1} ]</link>", heroData.Id, HeroHelper.GetHeroName(heroData.Id, heroData.Step));
        //            }
        //            break;
        //    }
        //}
        
        return "";
    }

    public void HandleShareContent(Dictionary<string, object> param, UChatShareType shareType)
    {
        //if (param.TryGetValue("data", out var data))
        //{
        //    switch (shareType)
        //    {
        //        case UChatShareType.ForgeHelp:
        //            var heroData = DHUtility.Json.ToObject<HeroData>((string)data);

        //            if (heroData != null)
        //            {
        //                UIManager.Instance.OpenDlg(UIConfigKey.HeroDetailsDlg, heroData);
        //            }
        //            break;
        //    }
        //}
    }

    public bool CheckCanSendMessage(ChatContentItemModel itemVM, string content, float cd)
    {
        var networkState = ChatNetworkManager.Instance.NetworkState;
        if (networkState != ChatNetworkState.Connected)
        {
            DH.UChat.UChat.Instance.LoginChatServer();
            ShowToast(GetTipContent("ChatServerDisconnect"));

            return false;
        }

        var starComplete = FunctionOpenController.Instance.IsUnlock((int)FunctionType.Chat, true);
        if (!starComplete)
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(content))
        {
            ShowToast(GetTipContent("NoInputContent"));
            return false;
        }
        
        if (cd > 0)
        {
            ShowToast(GetTipContent("ChatTimeLimit", DHUtility.Format("{0:N2}s", cd)));
            return false;
        }
        
        return true;
    }

    public void RefreshTMPFont(GameObject obj)
    {
#if UNITY_WEBGL && Mr_MiNi
        GameCenter.MrAdapter.RefreshTMPFont(obj);
#endif
    }

    public Camera GetUICamera()
    {
        return ReUiMgrAdapter.UICamera;
    }

    public MRDeviceInfo GetDeviceInfo()
    {
        var serverInfo = DataCenter.LoginData.GetCurrentServerItem();
        
        return new MRDeviceInfo()
        {
            Platform = "wxGame",
            ServerId = serverInfo.sid.ToString(),
            ServerName = serverInfo.name,
#if !UNITY_EDITOR && UNITY_WEBGL && Mr_MiNi
            GameCode = DH.MiniGame.MrMini.LoginManager.MrGameCode,
            Uid = DH.MiniGame.MrMini.LoginManager.Instance.UserId,
#else
            GameCode = "",
            Uid = ""
#endif
        };
    }

    public void QueryRoomStatus(int roomId)
    {
        //BattleController.Instance.SendSelectCooperates(roomId, (id, valid) =>
        //{
        //    DH.UChat.UChat.Instance.ChatVM.ShareHelper.DispatchRoomDirty(id, valid);
        //});
    }

    public void JoinRoom(int roomId)
    {
        //BattleController.Instance.SendJoinCooperate(roomId, (id, valid) =>
        //{
        //    DH.UChat.UChat.Instance.ChatVM.ShareHelper.DispatchRoomDirty(id, valid);
        //});
    }

    public void Release()
    {
        
    }

    private void ShowToast(string content)
    {
        ManagerCenter.UiMgr.ShowToast(content);
    }
}
#endif

#endif  // [disabled]
