using System.Collections.Generic;
using TMPro;
using UChat;
using UnityEngine;
using UnityEngine.UI;

namespace DH.UChat
{
    public interface IChatAdapter
    {
        public void OpenDlg<KSource>(string uiPath, KSource source, bool fullScreen = true) where KSource : class;
        public void CloseDlg(string uiPath);
        public void PlayClickSound();
        public int GetCharacterLimit();
        public void OnChatNetworkError(long errorCode, string msg = "");
        public void OnRedPointRefresh(bool redPoint);
        public void OnChannelRedPointRefresh(ChannelType channelId, bool redPoint);
        public string GetTipContent(string key, params object[] param);
        public void OnBlockSuccess();
        public void OnCancelBlockSuccess();
        public void OnCopyContentSuccess();
        public void TipSelectReasonForReport();
        public void OnReportMessageSuccess();
        public void OnChangeChannelSuccess(SubsChannelInfo channel);
        public bool CanEnterChannel(ChannelType channel);
        public Camera GetUICamera();
        public bool CheckChatUnlock(long id);
        public void SetRoleHead(MaskableGraphic headImg, int icon);
        public string GetPlayerTitle(int title);
        public void SetPlayerTitle(TextMeshProUGUI playerTitle, int title);
        public void OpenPlayerInfo(long id, bool showPrivateChat = true);
        public void OpenGuildCard(long guildId);
        public void OnApplyGuild(Dictionary<string, object> param);
        public string GetGuildName(string name);
        public string GetSystemMessageContent(string jsonData);
        public string GetShareMessageContent(Dictionary<string, object> param, UChatShareType shareType, bool isSystem, string playerName);
        public void HandleShareContent(Dictionary<string, object> param, UChatShareType shareType);
        public bool CheckCanSendMessage(ChatContentItemModel itemVM, string content, float cd);
        public void RefreshTMPFont(GameObject obj);
        public MRDeviceInfo GetDeviceInfo();
        public void QueryRoomStatus(int roomId);
        public void JoinRoom(int roomId);
        public void Release();
    }
}
