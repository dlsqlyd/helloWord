using Qd.Proto;
using Slot.Config;
using Google.Protobuf;
using System.Collections.Generic;
using SP.Base;
using UnityEngine;

namespace Slot.Data
{
    /// <summary>
    /// 用于存储其他玩家的信息
    /// </summary>
    public class PlayerInfoDataHub : BaseData
    {
        Dictionary<int, PlayerInfoEntity> playerInfoCache = new Dictionary<int, PlayerInfoEntity>();

        public void Add(PlayerInfoEntity entity)
        {
            playerInfoCache[entity.roleId] = entity;
        }

        public PlayerInfoEntity Get(int roleId)
        {
            return playerInfoCache.TryGetValue(roleId, out PlayerInfoEntity value) ? value : null;
        }

        public bool TryGetValue(int roleId, out PlayerInfoEntity value)
        {
            return playerInfoCache.TryGetValue(roleId, out value);
        }

        protected override void ClearData() 
        { 
            playerInfoCache?.Clear();
        }
    }
}