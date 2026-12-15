using System.Collections.Generic;
using DHFramework;

namespace DH.UChat
{
    public class ChatDataCacheManager : Singleton<ChatDataCacheManager>
    {
        private Dictionary<long, RoleDigestDataModel> playerInfos;
        
        protected override void Initialization()
        {
            playerInfos = new Dictionary<long, RoleDigestDataModel>();
        }

        protected override void Release()
        {
            playerInfos.Clear();
        }

        /// <summary>
        /// 是否已经更新过角色数据
        /// </summary>
        /// <param name="roleId"></param>
        /// <returns></returns>
        public bool CheckInfoUpdate(long roleId)
        {
            if (playerInfos.TryGetValue(roleId, out var roleData))
            {
                return roleData.Downloaded;
            }

            return false;
        }
        
        /// <summary>
        /// 更新信息
        /// </summary>
        /// <param name="roleDigest"></param>
        /// <param name="sendTime"></param>
        public void UpdateChatDigest(global::UChat.RoleDigest roleDigest, long sendTime = -1)
        {
            if (roleDigest == null)
            {
                DHLog.Debug("[UChat]ChatDataCacheManager.UpdateChatDigest roleDigest is nil");
                return;
            }

            if (sendTime < 0)
            {
                sendTime = DHUtility.GetGameTime(DHUtility.TicksType.S);
            }

            if (playerInfos.TryGetValue(roleDigest.Id, out var roleData))
            {
                if (roleData.UpdateTime > sendTime)
                {
                    return;
                }
                
                roleData.CopyPbData(roleDigest);
                roleData.UpdateTime = sendTime;
                roleData.Downloaded = true;
            }
            else
            {
                RoleDigestDataModel model = new RoleDigestDataModel();
                
                model.CopyPbData(roleDigest);
                model.UpdateTime = sendTime;
                playerInfos.Add(roleDigest.Id, model);
            }
        }
        
        /// <summary>
        /// 获取一个 DigestData
        /// </summary>
        /// <param name="roleID"></param>
        /// <returns></returns>
        public RoleDigestDataModel GetDigest(long roleID)
        {
            if (!playerInfos.TryGetValue(roleID, out var data))
            {
                var model = new RoleDigestDataModel {ReferenceCnt = 1, UpdateTime = 0, Id = roleID};
                playerInfos.Add(roleID, model);
                
                return model;
            }

            data.ReferenceCnt += 1;

            return data;
        }
        
        /// <summary>
        /// 回收一个 DigestData
        /// </summary>
        /// <param name="roleID"></param>
        public void RecycleDigest(long roleID)
        {
            if (!playerInfos.TryGetValue(roleID, out var data))
            {
                return;
            }

            data.ReferenceCnt -= 1;
            if (data.ReferenceCnt <= 0)
            {
                playerInfos.Remove(roleID);
            }
        }
    }
}