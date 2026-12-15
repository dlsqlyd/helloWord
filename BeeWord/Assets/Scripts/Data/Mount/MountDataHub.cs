using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;

namespace Slot.Data
{
    //坐骑数据结构
    public class MountDataHub : BaseData
    {
        public MountEntity MountEntity { get; set; }
        private IDictionary<int, Qd.Proto.MountPer> mountPers;
        public IDictionary<int, Qd.Proto.MountPer> MountPers => mountPers;
        public override void HandleSync(RspSync syncData)
        {
            MountEntity = null;
            mountPers = syncData.MountMgr.Mounts;
            if(syncData.MountMgr.MountSlot.CfgId != 0)
                MountEntity = new MountEntity(syncData.MountMgr.MountSlot);
            CheckRed();
        }

        public bool IsUnlock(int id)
        {
            return mountPers.ContainsKey(id);
        }

        public int IsUnlockCase(int id)
        {
          /*  MountsCfg mountsCfg = ConfigCenter.MountsCfgColl.GetDataById(id);
            if (mountsCfg.UnlockCondition != null)
            {
                long count = DataCenter.BagData.GetItemNum(mountsCfg.UnlockCondition[0].Id);
                if (count < mountsCfg.UnlockCondition[0].Count)
                {
                    return 1;
                }
            }
            else if (mountsCfg.UnlockCondition2 != 0)
            {
                if (DataCenter.MountData.MountEntity.StarLv < mountsCfg.UnlockCondition2)
                {
                    return 2;
                }
            }
            else if (mountsCfg.UnlockCondition3 != 0)
            {
                if (DataCenter.MountData.MountEntity.Lv < mountsCfg.UnlockCondition3)
                {
                    return 3;
                }
            }*/
            return 0;
        }

        public bool IsOpen()
        {
            return true;//DataUtils.CheckModuleIsOpen((int)FunctionType.Mount);
        }

        //判断红点
        public void CheckRed()
        {
          /*  if (!IsOpen())
                return;
            if (MountEntity == null)
                return;
            //可以升级或者升阶
          
            //可以解锁
            bool isUnlock = false;
            var mounts = ConfigCenter.MountsCfgColl.DataItems;
            foreach (var mount in mounts)
            {
                if (IsUnlock(mount.Id))
                    continue;
                int unlockIndex = IsUnlockCase(mount.Id);
                if(unlockIndex == 0)
                {
                    isUnlock = true;
                    break;
                }
            } */
         
        }

      /*  protected override void InitEventListener()
        {
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUnlockMount, HandleUnlockMount);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpLvMount, HandleUpLvMount);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpStageMount, HandleUpStarMount);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWearMount, HandleWearMount);
            DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUnlockMount, HandleUnlockMount);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpLvMount, HandleUpLvMount);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpStageMount, HandleUpStarMount);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWearMount, HandleWearMount);
            DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
        }

        private void HandleItemNumChange(int id)
        {
            if(id == ItemConst.MountUPLv || id == ItemConst.MountUPStar)
            {
                CheckRed();
                return;
            }
            var mounts = ConfigCenter.MountsCfgColl.DataItems;
            foreach (var mount in mounts)
            {
                if (mount.UnlockCondition == null)
                    continue;
                if (mount.UnlockCondition[0].Id == id)
                {
                    CheckRed();
                    break;
                }
            }
        }

        private void HandleUnlockMount(IMessage message)
        {
            RspUnlockMount rspUnlockMount = message as RspUnlockMount;
            if (rspUnlockMount.Status != 0)
                return;
            MountsCfg mountsCfg = ConfigCenter.MountsCfgColl.GetDataById(rspUnlockMount.Id);
            if(mountsCfg.UnlockCondition != null)
            {
                foreach(var item in mountsCfg.UnlockCondition)
                    DataCenter.BagData.ReduceItem(item.Id, item.Count);
            }
            mountPers.Add(rspUnlockMount.Id, new MountPer());
            DataCenter.RoleData.SendSyncCampDigest();
            CheckRed();
        }

        private void HandleUpLvMount(IMessage message)
        {
            RspUpLvMount rspUpLvMount = message as RspUpLvMount;
            if (rspUpLvMount.Status != 0)
                return;
            MountsLevelCfg mountsLevelCfg = ConfigCenter.MountsLevelCfgColl.GetDataById(rspUpLvMount.NowLv);
            if (mountsLevelCfg != null && mountsLevelCfg.StrengthCost != null && mountsLevelCfg.StrengthCost.Count > 0)
            {
                for (int i = 0; i < mountsLevelCfg.StrengthCost.Count;i++)
                {
                    DataCenter.BagData.ReduceItem(mountsLevelCfg.StrengthCost[i].Id, mountsLevelCfg.StrengthCost[i].Count);
                }
            }
            MountEntity.SetLv(rspUpLvMount.NowLv);
            DataCenter.RoleData.SendSyncCampDigest();
            CheckRed();
            DataEvent.GiftLimitContainer.TriggerEvent(GiftEventType.GiftLimit, GiftDataHub.GiftLimitType.MountUP, rspUpLvMount.NowLv);
            DataEvent.ActivityAgencyTaskContainer.TriggerEvent(ActivityAgencyEventType.DoTask, ActivityAgencyTaskType.MountUpgradeTimesTask, 1);
        }

        private void HandleUpStarMount(IMessage message)
        {
            RspUpStageMount rspUpStar = message as RspUpStageMount;
            if (rspUpStar.Status != 0)
                return;
            MountsGradeCfg mountsGrade = ConfigCenter.MountsGradeCfgColl.GetDataById(rspUpStar.NowStar);
            if (mountsGrade != null && mountsGrade.Cost != null && mountsGrade.Cost.Count > 0)
            {
                for (int i = 0; i < mountsGrade.Cost.Count; i++)
                {
                    DataCenter.BagData.ReduceItem(mountsGrade.Cost[i].Id, mountsGrade.Cost[i].Count);
                }
            }
            MountEntity.SetStar(rspUpStar.NowStar);
            DataCenter.RoleData.SendSyncCampDigest();
            CheckRed();
        }

        private void HandleWearMount(IMessage message)
        {
            RspWearMount rspWear = message as RspWearMount;
            if (rspWear.Status != 0)
                return;
            if (MountEntity == null)
                MountEntity = new MountEntity(rspWear.Id,1,0);
            else
                MountEntity.SetData(rspWear.Id);
            DataCenter.RoleData.SendSyncCampDigest();
        }*/

        public int GetMountId()
        {
            int mountId = 1;
            if(MountEntity == null)
                return mountId;
            return MountEntity.Cfg.Id;
        }

        public int GetMountLV()
        {
            int lv = 1;
            if (MountEntity == null)
                return lv;
            return MountEntity.Lv;
        }

        public int GetMountId(Qd.Proto.MountSlot mountSlot)
        {
            int mountId = 1;
            if (mountSlot == null)
                return mountId;
            mountId = mountSlot.CfgId;
            return mountId == 0 ? 1 : mountId;
        }
    }
}
