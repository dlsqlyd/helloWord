using System.Collections.Generic;
using Qd.Proto;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Slot.Config;
using SP.Base;
using UnityEngine;

namespace Slot.Data
{
    public class PopupGiftDataHub : BaseData
    {
        public bool activityOpen; //主动弹出
        public List<PopupGiftEntity> popupGiftList;
        public PopupGiftEntity newPopupGiftEntity; //新增的礼包
        public PopupGiftEntity mainPopupGiftEntity; //在主界面按钮上的倒计时
        private Dictionary<int, PopupGiftEntity> popupGiftDic;
        public override void HandleSync(RspSync syncData)
        {
            //DisposeCountDownSchedule();
            //RefreshDicDate(syncData.AlterGiftMgr);
            //RefreshListData();
            //CreateCountDownSchedule();
        }

        // void InitStageCfgData()
        // {
        //     stagePackageIdL = new List<int>();
        //     foreach (var packageCfg in ConfigCenter.PackageCfgColl.DataItems)
        //     {
        //         if(packageCfg.Rule == (int)PackageRuleType.StageGift)
        //         {
        //             stagePackageIdL.Add(packageCfg.Id);
        //         }
        //     }
        // }
        
        // public int GetStage()
        // {
        //     for (int i = 0; i < stagePackageIdL.Count; i++)
        //     {
        //         if(!stageGiftDic.ContainsKey(stagePackageIdL[i]) || stageGiftDic[stagePackageIdL[i]] <= 0)
        //         {
        //             return i;
        //         }
        //     }
        //     return stagePackageIdL.Count + 1;
        // }
        

        public bool IsAllGiftBuy()
        {
            if (popupGiftList == null)
                return true;
            if (popupGiftList.Count == 0)
                return true;
            foreach (var gift in popupGiftList)
            {
                foreach (var entity in gift.entities)
                {
                    if (entity.CurBuyNum > 0)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
        
        private void RefreshDicDate(AlterGiftMgr alterGiftMgr)
        {
            if (alterGiftMgr == null || alterGiftMgr.Gift == null)
            {
                return;
            }
            newPopupGiftEntity = null;
            if (popupGiftDic == null)
                popupGiftDic = new Dictionary<int, PopupGiftEntity>();
            else
                popupGiftDic.Clear();
            foreach (var gift in alterGiftMgr.Gift)
            {
                var packageId = gift.Key;
                var value = gift.Value;
                var packageCfg = ConfigCenter.PackageCfgColl.GetDataById(packageId);
                int groupKey = packageCfg.Rule * 1000 + packageCfg.RuleLevel;
                AlterGiftGroup groupValue = alterGiftMgr.GiftGroup[groupKey];
                PopupGiftEntity.StateType type;
                PopupGiftEntity.SelectTypeClass selectType = null;
                PopupGiftEntity.StableTypeClass stableType = null;
                if (packageCfg.OptionalReward == null)
                {
                    type = PopupGiftEntity.StateType.StableType;
                    stableType = new PopupGiftEntity.StableTypeClass();
                    stableType.antiSelfSelectRewards = packageCfg.Reward;
                }
                else
                {
                    type = PopupGiftEntity.StateType.SelectType;
                    selectType = new PopupGiftEntity.SelectTypeClass();
                    selectType.selfSelectRewards = packageCfg.OptionalReward[0];
                    selectType.antiSelfSelectRewards = packageCfg.Reward;
                }

                var entity = new PopupGiftEntity.Entity(packageCfg.Id, packageCfg.BuyLimit - value.BuyTimes, type, selectType, stableType);
                if (popupGiftDic.TryGetValue(packageCfg.RuleLevel, out var popupGiftEntity))
                {
                    popupGiftEntity.entities.Add(entity);
                }
                else
                {
                    var entities = new List<PopupGiftEntity.Entity>() { entity };
                    var seen = alterGiftMgr.BeforeGiftGroup.ContainsKey(groupKey);
                    //如果刷新时间增加了，就是触发了新的礼包，需要弹出
                    if(seen)
                        seen = alterGiftMgr.GiftGroup[groupKey].TriggerAt -
                            alterGiftMgr.BeforeGiftGroup[groupKey].TriggerAt < 10;
                    popupGiftEntity = new PopupGiftEntity(groupKey, packageCfg.RuleLevel, groupValue.TriggerAt, packageCfg.Trigger, groupValue.Index, seen , entities);
                    popupGiftDic.Add(packageCfg.RuleLevel, popupGiftEntity);
                }
            }
        }

        private void RefreshListData()
        {
            if (popupGiftList == null)
                popupGiftList = new List<PopupGiftEntity>();
            else
                popupGiftList.Clear();
            mainPopupGiftEntity = null;
            foreach (var dic in popupGiftDic)
            {
                if (dic.Value.countDown <= 0)
                {
                    continue;
                }

                bool buy = true;
                foreach (var item in dic.Value.entities)
                {
                    if (item.CurBuyNum > 0)
                    {
                        buy = false;
                        break;
                    }
                }
                if (buy)
                {
                    continue;
                }

                dic.Value.entities.Sort((PopupGiftEntity.Entity a, PopupGiftEntity.Entity b) => { return a.Sort - b.Sort; });
                popupGiftList.Add(dic.Value);
                if (mainPopupGiftEntity == null || mainPopupGiftEntity.countDown > dic.Value.countDown)
                {
                    mainPopupGiftEntity = dic.Value;
                }
                if (!dic.Value.seen)
                {
                    newPopupGiftEntity = dic.Value;
                }
            }
            popupGiftList.Sort((PopupGiftEntity a, PopupGiftEntity b) =>
            {
                return (int)(b.countDown - a.countDown);
            });
        }

        private void CreateCountDownSchedule()
        {
            for (int i = 0; i < popupGiftList.Count; i++)
            {
                var item = popupGiftList[i];
                if (item.countDown <= 0)
                {
                    continue;
                }
                if (item.countDownSId > 0)
                {
                    RETime.Instance.UnSchedule(item.countDownSId);
                    item.SetCountDownSId(0);
                }
                var sId = RETime.Instance.CreateSchedule(() =>
                {
                    item.SetCountDown(item.countDown - 1);
                    DataEvent.PopupGiftContainer.TriggerEvent<int>(PopupGiftEventType.RefreshCountDown, item.ruleLevel);
                    if (item.countDown <= 0)
                    {
                        RETime.Instance.UnSchedule(item.countDownSId);
                        DataEvent.PopupGiftContainer.TriggerEvent(PopupGiftEventType.TriggerCondition);
                    }
                }, 1, true);
                item.SetCountDownSId(sId);
            }
        }

        private void DisposeCountDownSchedule()
        {
            if (popupGiftList == null)
            {
                return;
            }
            for (int i = 0; i < popupGiftList.Count; i++)
            {
                var item = popupGiftList[i];
                if (item.countDownSId != 0)
                {
                    RETime.Instance.UnSchedule(item.countDownSId);
                }
            }
        }

        public bool GetRightArrowRedPoint(int index)
        {
            for (int i = index + 1; i < popupGiftList.Count; i++)
            {
                if (!popupGiftList[i].seen)
                    return true;
            }
            return false;
        }

        public bool Contains(int key)
        {
            var list = popupGiftList.FindAll((PopupGiftEntity entity) =>
            {
                return entity.ruleLevel == key;
            });
            return list.Count != 0;
        }

        // protected override void InitEventListener()
        // {
        //     DataEvent.PayContainer.AddListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
        //     DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncAlterGift, RefreshSync);
        // }
        //
        // protected override void RemoveEventListener()
        // {
        //     DataEvent.PayContainer.RemoveListener<int, bool, Rewards>(PayEventType.PayReward, HandlePayReward);
        //     DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncAlterGift, RefreshSync);
        // }

        private void RefreshSync(IMessage iMessage)
        {
            var data = iMessage as RspSyncAlterGift;
            if (data.Status != 0)
            {
                return;
            }
            DisposeCountDownSchedule();
            RefreshDicDate(data.AlterGiftMgr);
            RefreshListData();
            CreateCountDownSchedule();
            activityOpen = true;
        }

        private void HandlePayReward(int id, bool isUseCard, Rewards rewards)
        {
            var packageCfgList = ConfigCenter.PackageCfgColl.GetDataByRechargeId(id);
            if (DataUtils.IsNull(packageCfgList))
            {
                return;
            }
            var packageCfg = packageCfgList[0];
            // if (packageCfg.Rule == (int)PackageType.PopupGift)
            // {
            //     DataUtils.AddReward(rewards);
            // }
             
            foreach (var dic in popupGiftDic)
            {
                foreach (var item in dic.Value.entities)
                {
                    if (item.PackageId == packageCfg.Id)
                    {
                        item.CurBuyNum -= 1;
                        item.CurBuyNum = item.CurBuyNum < 0 ? 0 : item.CurBuyNum;
                        break;
                    }
                }
            } 
            RefreshListData();
        }    
        // void HandleStagePayReward(int id, bool isUseCard, Rewards rewards)
        // {
        //     if(GetStage() > stagePackageIdL.Count)
        //         return;
        //     var packageCfg = ConfigCenter.PackageCfgColl.GetDataById(stagePackageIdL[GetStage()]);
        //     if (packageCfg.RechargeId != id)
        //     {
        //         return;
        //     }
        //     DataUtils.AddReward(rewards);
        //     if (stageGiftDic.ContainsKey(packageCfg.Id))
        //     {
        //         stageGiftDic[packageCfg.Id] += 1;
        //     }
        //     else
        //     {
        //         stageGiftDic.Add(packageCfg.Id, 1);
        //     }
        // }
    }

}