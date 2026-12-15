using Qd.Proto;
using Slot.Config;
using Google.Protobuf;
using System.Collections.Generic;
using System.Linq;
using SP.Base;
using Google.Protobuf.Collections;

namespace Slot.Data
{
    public class FashionDataHub : BaseData
    {
        private Dictionary<int, int> wearFashion; // 穿戴的时装 k:部位 v: 装备CfgId, 禁用 = -1
        private Dictionary<long, FashionEntity> unlockFashion; // 解锁的时装  k:id v:数据
        private List<int> rewardedFashions; // 已经领奖的时装

        //protected override void InitData()
        //{
        //    wearFashion = new Dictionary<int, int>();
        //    unlockFashion = new Dictionary<long, FashionEntity>();
        //    rewardedFashions = new List<int>();
        //}

        //protected override void ClearData()
        //{
        //    if (wearFashion != null)
        //        wearFashion.Clear();
        //    if (unlockFashion != null)
        //        unlockFashion.Clear();
        //    if (rewardedFashions != null)
        //        rewardedFashions.Clear();
        //}

        public override void HandleSync(RspSync syncData)
        {
            // 时装的具体信息
            var data = syncData.DressMgr;
            foreach (var item in data.OwnDress)
            {
                AddFashion(item.Value, false);
            }

            foreach (var item in data.WearDress)
            {
                int fashionId = item.Value;
                if (fashionId != 0)
                {
                    wearFashion.Add(item.Key, fashionId);
                }
            }

            rewardedFashions.AddRange(data.RewardDress);

            CheckHaveRewardRedPoint();
        }

        public void AddFashion(DressPer info, bool isNew = true)
        {
            // FashionEntity fashionData = new FashionEntity(info, isNew);
            // int key = fashionData.CfgId;
            // if (unlockFashion.ContainsKey(key)) return;

            // unlockFashion.Add(key, fashionData);
            CheckHaveRewardRedPoint();
        }

        private void CheckHaveRewardRedPoint()
        {
           
        }

        /// <summary>
        /// 目前使用cfgid作为uid 如果后续不用cfgid作为uid这里需要改动
        /// </summary>
        /// <param name="cfgId"></param>
        public FashionEntity GetUnLockFashionEntity(int fashionId)
        {
            if (IsFashionUnLock(fashionId))
                return unlockFashion[fashionId];
            return null;
        }

        // 时装是否解锁
        public bool IsFashionUnLock(int fashionId)
        {
            return unlockFashion.ContainsKey(fashionId);
        }

        // 时装是否领奖
        public bool IsFashionRewarded(int fashionId)
        {
            return rewardedFashions.Contains(fashionId);
        }

        public List<int> GetAllCanRewardFashions(int part)
        {
            List<int> ids = new List<int>();
            foreach (var item in unlockFashion)
            {
                int fashionId = item.Value.CfgId;
                int fashionPart = item.Value.Part;
                bool isRewarded = IsFashionRewarded(fashionId);
                if (fashionPart == part && !isRewarded) ids.Add(fashionId);
            }
            return ids;
        }


        // 是否穿戴此时装
        public bool IsFashionWear(int part, int fashionId)
        {
            wearFashion.TryGetValue(part, out int fashion);
            return fashion == fashionId;
        }

        public Dictionary<int, int> GetAllPartWear()
        {
            Dictionary<int, int> dic = new Dictionary<int, int>();
            foreach (var item in wearFashion)
            {
                int part = item.Key;
                int equipCfgId = item.Value;
                dic.Add(part, equipCfgId);
            }

            return dic;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="part"></param>
        /// <returns></returns>
        public int GetWearFashionId(int part)
        {
            wearFashion.TryGetValue(part, out int fashionId);
            return fashionId;
        }

        //protected override void InitEventListener()
        //{
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWearDress, HandleWearDress);
        //    DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDressFirstReward, HandleRspDressFirstReward);
        //}

        //protected override void RemoveEventListener()
        //{
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWearDress, HandleWearDress);
        //    DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDressFirstReward, HandleRspDressFirstReward);
        //}

        private void HandleRspDressFirstReward(IMessage message)
        {
            var data = message as RspDressFirstReward;
            if (data.Status != 0) return;
            DataUtils.AddReward(data.Rewards);
            rewardedFashions.AddRange(data.DressId);
            CheckHaveRewardRedPoint();
        }

        private void HandleWearDress(IMessage message)
        {
            var data = message as RspWearDress;
            if (data.Status != 0) return;

            DataCenter.RoleData.SendSyncCampDigest();
            foreach (var dress in data.DressIds)
            {
                int part = dress.Key;
                int fashionId = dress.Value;
                if (data.Typ == (int)WearFashionActionType.PutOn)
                {
                    if (fashionId <= 0)
                    {
                        if (wearFashion.ContainsKey(part))
                            wearFashion[part] = fashionId;
                        else
                            wearFashion.Add(part, fashionId);
                    }
                    else
                    {
                        if (unlockFashion.ContainsKey(fashionId))
                        {
                            if (wearFashion.ContainsKey(part))
                                wearFashion[part] = fashionId;
                            else
                                wearFashion.Add(part, fashionId);
                        }
                    }

 
                }
                else if (data.Typ == (int)WearFashionActionType.TakeOff)
                {
                    if (wearFashion.ContainsKey(part))
                    {
                        wearFashion.Remove(part);
                    }
                }
                else
                    RELog.LogError("==HandleWearDress error type = " + data.Typ);
            }
        }
    }


}