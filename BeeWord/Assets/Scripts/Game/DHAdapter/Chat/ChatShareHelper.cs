using System;
using System.Collections.Generic;
#if BEEWORD_DH_ONLINE
using DH.UChat;
#endif
using DHFramework;
using Slot.Game;
#if BEEWORD_DH_ONLINE
using UChat;
#endif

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
        
#if BEEWORD_DH_ONLINE
        DH.UChat.UChat.Instance.ShareData(UChatShareType.JoinRoom, ChatViewModel.WorldChannelType, DHUtility.Json.ToJson(info), false);
#endif
    }
}
