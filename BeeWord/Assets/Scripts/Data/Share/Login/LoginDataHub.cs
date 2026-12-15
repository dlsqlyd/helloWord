using System.Collections.Generic;
#if BEEWORD_DH_ONLINE
using DH.NativeCore;
#endif
using UnityEngine;
using Google.Protobuf;
using SP.Base;
using Qd.Proto;

namespace Slot.Data
{
    public class LoginDataHub : BaseData
    {
        public bool LoginAccount = false;

        public int CurrentServerId = -1;
        public List<int> ServerIdList = new List<int>();
        public List<int> ServerRoleIdList = new List<int>();

        //<sid, roleDigest>
#if BEEWORD_DH_ONLINE
        private Dictionary<int, DH.NativeCore.RoleDigest> serverRoleDic = new Dictionary<int, DH.NativeCore.RoleDigest>();
#endif
#if BEEWORD_DH_ONLINE
        private Dictionary<int, DH.NativeCore.Server> serverDic = new Dictionary<int, DH.NativeCore.Server>();
#endif

        private int recommendSid = -1;
        private const string LastLoginServerKey = "LAST_LOGIN_SERVER";

        protected override void InitEventListener()
        {
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspAccountAuth, HandleAccountAuth);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspAccountAuth, HandleAccountAuth);
        }

        #region 处理消息回调

        private void HandleAccountAuth(IMessage message)
        {
            var data = message as RspAccountAuth;
        }

#if BEEWORD_DH_ONLINE
        public void HandleServersAndRoles(RspServers data)
        {
            if (data.errno != 0)
            {
                RELog.LogError($"[Login] rspServersAndRoles error : {data.errno}");
                return;
            }

            if (data.servers.Length == 0)
            {
                RELog.LogError($"[Login] rspServersAndRoles 获取的服务器列表为空");
                return;
            }

#if BEEWORD_DH_ONLINE
            serverRoleDic.Clear();
#endif
            foreach (var roleInfo in data.roles)
            {
                if (!serverRoleDic.ContainsKey(roleInfo.sid))
                {
                    serverRoleDic.Add(roleInfo.sid, roleInfo);
                }
            }

            ServerIdList.Clear();
            ServerRoleIdList.Clear();
#if BEEWORD_DH_ONLINE
            serverDic.Clear();
#endif
            int recommendLevel = 0;
            uint cTime = 0;
            List<DH.NativeCore.Server> serverListTemp = new List<DH.NativeCore.Server>();

            foreach (var serverInfo in data.servers)
            {
                if (!serverDic.ContainsKey(serverInfo.sid))
                {
                    serverDic.Add(serverInfo.sid, serverInfo);
                    serverListTemp.Add(serverInfo);
                }

                if (serverInfo.sid < 10000 && (serverInfo.recommend > recommendLevel ||
                    (serverInfo.recommend == recommendLevel && serverInfo.ctime > cTime)))
                {
                    recommendSid = serverInfo.sid;
                    recommendLevel = serverInfo.recommend;
                    cTime = serverInfo.ctime;
                }
            }

            serverListTemp.Sort((DH.NativeCore.Server a, DH.NativeCore.Server b) =>
            {
                if (a.recommend != b.recommend)
                {
                    return -(a.recommend - b.recommend);
                }

                return -(int)(a.ctime - b.ctime);
            });

            foreach (var item in serverListTemp)
            {
                ServerIdList.Add(item.sid);
                if (serverRoleDic.ContainsKey(item.sid))
                {
                    ServerRoleIdList.Add(item.sid);
                }
            }

            LoginAccount = true;
            CheckDefaultServerId();
        }
#endif

        #endregion

#if BEEWORD_DH_ONLINE
        public DH.NativeCore.Server GetServerItem(int idx)
        {
            DH.NativeCore.Server serverInfo = null;

            if (idx < ServerIdList.Count)
            {
                serverDic.TryGetValue(ServerIdList[idx], out serverInfo);
            }

            return serverInfo;
        }
#endif

#if BEEWORD_DH_ONLINE
        public DH.NativeCore.Server GetServerDate(int sid)
        {
            serverDic.TryGetValue(sid, out var serverInfo);

            return serverInfo;
        }
#endif

#if BEEWORD_DH_ONLINE
        public DH.NativeCore.Server GetCurrentServerItem()
        {
            serverDic.TryGetValue(CurrentServerId, out var serverInfo);

            return serverInfo;
        }
#endif

        public int GetServerTotalCount()
        {
            return ServerIdList.Count;
        }


        public void SaveCurrentServerId()
        {
            SaveRecordServerId(CurrentServerId);
        }

        public int GetCurrentServerIdIndex()
        {
            return ServerIdList.IndexOf(CurrentServerId);
        }

        public bool IsHasRoleInCurrentServer()
        {
            return ServerRoleIdList.Contains(CurrentServerId);
        }

#if BEEWORD_DH_ONLINE
        public void SaveRole2CurrentServer(DH.NativeCore.RoleDigest role)
        {
            if (!ServerRoleIdList.Contains(CurrentServerId))
            {
                serverRoleDic.Add(CurrentServerId, role);
            }
        }
#endif

#if BEEWORD_DH_ONLINE
        public DH.NativeCore.RoleDigest GetServerRoleItem(int idx)
        {
            DH.NativeCore.RoleDigest serverInfo = null;

            if (idx < ServerRoleIdList.Count)
            {
                serverRoleDic.TryGetValue(ServerRoleIdList[idx], out serverInfo);
            }

            return serverInfo;
        }
#endif

#if BEEWORD_DH_ONLINE
        public DH.NativeCore.RoleDigest GetServerRoleDate(int sid)
        {
            serverRoleDic.TryGetValue(sid, out var serverInfo);

            return serverInfo;
        }
#endif

#if BEEWORD_DH_ONLINE
        public DH.NativeCore.RoleDigest GetRoleInCurrentServer()
        {
            serverRoleDic.TryGetValue(CurrentServerId, out var role);

            return role;
        }
#endif

        public int GetRoleTotalCount()
        {
            return ServerRoleIdList.Count;
        }

        public void Reset()
        {
            LoginAccount = false;
            CurrentServerId = -1;
#if BEEWORD_DH_ONLINE
            serverRoleDic.Clear();
#endif
#if BEEWORD_DH_ONLINE
            serverDic.Clear();
#endif
            ServerIdList.Clear();
            ServerRoleIdList.Clear();
        }

        private void CheckDefaultServerId()
        {
            var serverId = GetRecordServerId();

            if (serverId < 0 || !ServerIdList.Contains(serverId))
            {
                CurrentServerId = recommendSid > 0 ? recommendSid : -1;
            }
            else
            {
                CurrentServerId = serverId;
            }

            if (CurrentServerId >= 0)
            {
                SaveRecordServerId(CurrentServerId);
            }
        }

        #region 数据保存

        private void SaveRecordServerId(int id)
        {
            PlayerPrefs.SetInt(LastLoginServerKey, id);
            PlayerPrefs.Save();
        }

        private int GetRecordServerId()
        {
            return PlayerPrefs.GetInt(LastLoginServerKey, -1);
        }

        #endregion
    }
}