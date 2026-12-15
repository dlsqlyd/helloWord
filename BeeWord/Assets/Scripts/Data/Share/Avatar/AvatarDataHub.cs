using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;

namespace Slot.Data
{
    public class AvatarDataHub : BaseData 
    {

        private Dictionary<int, AvatarDataEntity> dicAvatarInfo;

        List<AvatarDataEntity> cacheList;

        //protected override void InitData() 
        //{
        //    base.InitData();
        //    if(dicAvatarInfo == null) dicAvatarInfo = new Dictionary<int, AvatarDataEntity>();
        //    else dicAvatarInfo.Clear();

        //}

        public override void HandleSync(RspSync syncData) 
        {
            InitAvatarEntities();
            var roleMgr = syncData.RoleMgr;
            foreach (var item in roleMgr.AvaterInfo)
            {
                AddAvatar(item.Key, item.Value.Cd);
            }
        }

        /// <summary>
        /// 添加头像数据
        /// </summary>
        public void AddAvatar(int avatarId, long cd, bool isNew = false)
        {
            bool b = dicAvatarInfo.TryGetValue(avatarId, out var entity);
            if(!b)
            {
                var cfg = ConfigCenter.HeadIconCfgColl.GetDataById(avatarId);
                entity = new AvatarDataEntity(cfg);
            }
            if(isNew && !entity.unLock)
                DataCenter.RedPointData.AddTriggerId(RPTrigerId.AvatarNew, 1);
            entity.SetNewFlag(isNew);
            entity.UpdateData(cd);
        }

        public void ResetAvatarNewFlag()
        {
            foreach (var avatarItem in dicAvatarInfo.Values)
            {
                avatarItem.SetNewFlag(false);
            }
        }

        public AvatarDataEntity GetAvatarEntity(int avatarId)
        {
            dicAvatarInfo.TryGetValue(avatarId, out var entity);
            return entity;
        }

        public List<AvatarDataEntity> GetAllEntities()
        {
            if (cacheList == null) cacheList = new List<AvatarDataEntity>();
            else cacheList.Clear();

            List<AvatarDataEntity> datas = new List<AvatarDataEntity>();
            foreach (var item in dicAvatarInfo)
            {
                cacheList.Add(item.Value);
            }

            cacheList.Sort((a, b)=> a.SortId().CompareTo(b.SortId()));
            return cacheList;
        }

        private void InitAvatarEntities()
        {
            dicAvatarInfo.Clear();
            var headCfgs = ConfigCenter.HeadIconCfgColl.DataItems;
            for (int i = 0; i < headCfgs.Count; i++)
            {
                var cfg = headCfgs[i];
                var entity = new AvatarDataEntity(cfg);
                dicAvatarInfo.Add(cfg.Id, entity);
            }
        }

        //protected override void InitEventListener()
        //{
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspChangeAvatar, HandleRspChangeAvatar);
        //}

        //protected override void RemoveEventListener()
        //{
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspChangeAvatar, HandleRspChangeAvatar);
        //}

        private void HandleRspChangeAvatar(IMessage message)
        {
            var data = message as RspChangeAvatar;
            if (data.Status == 0)
            {
                foreach (var item in dicAvatarInfo)
                {
                    item.Value.SetCurUseHead(data.AvatarId == item.Value.AvatarId);
                }
            }
        }

    }
}