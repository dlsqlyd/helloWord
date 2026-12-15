using System.Collections;
using System.Collections.Generic;
using UChat;
using UnityEngine;

namespace DH.UChat
{
    //登录聊天服务器状态
    public enum ChatNetworkState
    {
        None = 0,
        Connecting = 1,
        Disconnect = 2,
        Reconnecting = 3,
        Connected = 4,
    }

    // 聊天登录状态
    public enum ChatLoginState
    {
        None = 0,
        LoggingIn = 1,
        LoggedIn = 2,
        Logout = 3,
        LogError = 4,
    }
    
    public enum ChatTipsType 
    {
        None = 1, // 不给提示
        BackBottom = 2, // 回到底部
        NewMessage = 3, // 有未读的新消息
        NewAtMeMessage = 4 // 有@自己的新消息
    }
    
    public enum ChatItemType {
        Self = 1, // 自己发出的消息
        Other = 2, // 接收到别人的消息
        Timeline = 3, // 时间线
    }
    
    public enum DragState {
        None = 1, //默认状态
        Moving = 2, //移动中
        End = 3, //完成状态
    }
    
    public class UChatUIKey
    {
        public const string ChatDlg = "Chat/ChatDlg";
        public const string SwitchChannelsDlg = "";
        public const string MaskListDlg = "Chat/BlockPlayerDlg";
        public const string ChatRedPointSettingDlg = "";
        public const string ChatItemFunctionPage = "Chat/ChatItemFunctionDlg";
        public const string ChatReportPage = "Chat/ChatReportPage";
    }

    public enum UChatShareType
    {
        JoinRoom = 0,
        Max = 999,
    }

    public static class UChatConfig
    {
        public const int BriefChatItemCount = 5;
        public const int MessageTimeout = 10;
        public const int CacheMessageCount = 100;
        public const int PullMsgCount = 20;
        public const int ReportInputMaxCharCount = 100;
        public const int InputMaxCharCount = 300;
        public const int ChineseInputMaxCharCount = 50;
        // 频道分组时每组最多包含频道个数
        public const int ChannelNumPerGroup = 10;
        public const int ShowTimelineSpan = 300; //显示时间线的间隔，单位s

        public static readonly Dictionary<ChannelType, float> SendMsgCd = new Dictionary<ChannelType, float>()
        {
            {ChannelType.World, 3},
            {ChannelType.Guild, 1},
            {ChannelType.Zone, 3},
            {ChannelType.Recruit, 86400},
        };
    }

    public static class ReportConfig
    {
        public static readonly Dictionary<string, int> ReportList = new Dictionary<string, int>()
        {
            {"JunkAds", 1},
            {"AttackAndAbuse", 2},
            {"Swiping", 3},
            {"Illegal", 4},
            {"Obscene", 5},
            {"Other", 6},
        };
    }

    public static class ChatItemSizeSettings
    {
        public static Vector2 ChatContentBgWidthOffset = new Vector2(30, 30); //聊天内容背景比聊天文本大的Offset
        public const float ChatItemHeightOffset = 300-150; //聊天Item相对聊天内容Text高度的offset
        public const float ChatItemMinHeight = 230; //聊天Item最小高度
        
        public const int TranslateAdditionHeight = 20; //有了翻译后Item高度额外多出的offset（扣除翻译文本的高度的）
        
        public const int TimelineHeight = 35;
        public const float JoinRoomHeight = 280f;
    }

    public static class ChatUnityExtenstion
    {
        public static T GetOrAddComponent<T>(this GameObject gameObject) where T : UnityEngine.Component
        {
            // Get the component if it exists
            T component = gameObject.GetComponent<T>();
            if (component != null)
                return component;

            // Add the component
            return gameObject.AddComponent<T>();
        }
    }
}