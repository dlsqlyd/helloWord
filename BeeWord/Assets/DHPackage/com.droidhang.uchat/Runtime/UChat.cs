using System;
using System.Collections.Generic;
using System.Text;
using Cysharp.Threading.Tasks;
using DH.Asset;
using DHFramework;
using TMPro;
using UChat;

namespace DH.UChat
{
    public class UChat : Singleton<UChat>, IGameFrameworkComponent
    {
        public ChatViewModel ChatVM => chatViewModel;
        public IChatAdapter ChatAdapter { get; set; }
        
        private bool envInitialized = false;
        
        // private string osFontPath = "Chat/Font/addressableassetsdata_sdf";

        private ChatViewModel chatViewModel;
        private static StringBuilder cachedStringBuilder = new StringBuilder();

        public async UniTask Init(IChatAdapter chatAdapter)
        {
            if (!envInitialized)
            {
                envInitialized = true;
            }

            if (chatViewModel != null)
            {
                return;
            }


            chatViewModel = new ChatViewModel();
            ChatAdapter = chatAdapter;
            
            await chatViewModel.Init(chatAdapter);
            GameFramework.Instance.GetModule<UChat>();
        }

        /// <summary>
        /// 限制字符串到指定长度
        /// </summary>
        /// <param name="inputStr">原字符串</param>
        /// <param name="maxLen">最大长度，小于等于0表示不限制长度</param>
        /// <returns></returns>
        public string LimitStringToLength(string inputStr, int maxLen)
        {
            if (string.IsNullOrEmpty(inputStr) || maxLen <= 0 || inputStr.Length <= maxLen)
            {
                return inputStr;
            }

            var strLen = inputStr.Length;
            var lastChar = inputStr[strLen - 1];
            
            if (Char.IsHighSurrogate(lastChar)) //相当于最后的完整字还没输入完，直接返回
            {
                return inputStr;
            }
            
            int len = 0;
            int i;
            
            cachedStringBuilder.Length = 0;

            for (i = 0; i < strLen; ++i)
            {
                cachedStringBuilder.Append(inputStr[i]);
                
                if (Char.IsHighSurrogate(inputStr[i]))
                {
                    cachedStringBuilder.Append(inputStr[i + 1]);
                    ++i;
                }

                ++len;

                if (len == maxLen)
                {
                    break;
                }
            }

            if (i >= strLen)
            {
                return inputStr;
            }
            
            return cachedStringBuilder.ToString();
        }

        public int GetStringLength(string inputStr)
        {
            var strLen = inputStr.Length;
            var len = 0;
            
            for (int i = 0; i < strLen; ++i)
            {
                if (Char.IsHighSurrogate(inputStr[i]))
                {
                    continue;
                }

                ++len;
            }
            return len;
        }

        public void LoginChatServer()
        {
            chatViewModel?.Login();
        }

        public void Open(ChannelType channelType = ChannelType.None, List<long> showList = null)
        {
            chatViewModel?.SetShowList(showList);
            chatViewModel?.Open(channelType);
        }

        public void OpenPrivate(long playerId)
        {
            chatViewModel?.SetShowList(null);
            chatViewModel?.OpenPrivate(playerId);
        }
        
        /// <summary>
        /// 分享数据
        /// </summary>
        /// <param name="shareType">数据的类型</param>
        /// <param name="channel">分享到的频道类型</param>
        /// <param name="data">数据的json字串或pb协议，由项目组自己管理</param>
        public void ShareData(UChatShareType shareType, ChannelType channel, object data, bool openDlg = true)
        {
            chatViewModel?.Share2ChatChannel(shareType, channel, data, openDlg);
        }
        
        /// <summary>
        /// 分享数据
        /// </summary>
        /// <param name="shareType">数据的类型</param>
        /// <param name="roleId">分享到的玩家Id</param>
        /// <param name="data">数据的json字串或pb协议，由项目组自己管理</param>
        public void ShareData2PrivateChat(UChatShareType shareType, long roleId, object data)
        {
            chatViewModel?.Share2PrivateChat(shareType, roleId, data);
        }

        /// <summary>
        /// 拉黑玩家
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name="callback"></param>
        public void BlockPlayer(long roleId, Action<long, string> callback)
        {
            chatViewModel?.BlockPlayer(roleId, callback);
        }

        /// <summary>
        /// 取消拉黑玩家
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name="callback"></param>
        public void UnBlockPlayer(long roleId, Action<long, string>  callback)
        {
            chatViewModel?.UnBlockPlayer(roleId, callback);
        }

        /// <summary>
        /// 取消拉黑玩家
        /// </summary>
        /// <param name="roleId"></param>
        /// <param name="callback"></param>
        public bool IsPlayerBlocked(long roleId)
        {
            return chatViewModel != null && chatViewModel.CheckPlayerBlocked(roleId);
        }

        /// <summary>
        /// 获取聊天总的红点的状态
        /// </summary>
        /// <returns></returns>
        public bool GetChatRedPoint()
        {
            return chatViewModel != null && chatViewModel.RedPoint;
        }

        public void Update(float elapseSeconds, float realElapseSeconds)
        {
            if (!envInitialized)
            {
                return;
            }
            
            if (chatViewModel != null)
            {
                chatViewModel.Update(elapseSeconds, realElapseSeconds);
            }
            
            ChatNetworkManager.Instance.Update(elapseSeconds, realElapseSeconds);
        }

        public void Shutdown()
        {

        }

        protected override void Release()
        {
            if (chatViewModel == null)
            {
                return;
            }
            
            Shutdown();
            ChatNetworkManager.Instance.Dispose();
            chatViewModel.Release();
            chatViewModel = null;
            ChatDataCacheManager.Instance.Dispose();

            envInitialized = false;
        }
    }
}