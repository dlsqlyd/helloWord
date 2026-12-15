using System;
using System.Collections.Generic;
using DH.UChat;
using DHFramework;
using Slot.Game;
using UChat;

public static class ChatShareHelper
{
    /// <summary>
    /// 分享强化到聊天频道
    /// </summary>
    public static void ShareJoinRoom(int roomId)
    {
        var info = new Dictionary<string, object>
        {
            {"roomId", roomId}, 
        };
        
        DH.UChat.UChat.Instance.ShareData(UChatShareType.JoinRoom, ChatViewModel.WorldChannelType, DHUtility.Json.ToJson(info), false);
    }
}
