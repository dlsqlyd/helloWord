using System;
using System.Collections;
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using UnityEngine;
namespace Slot.Game
{
    public class GiftLimitController : BaseController<GiftLimitController>
    {
        public string uiPath => "prefabs/ui/gift/gift_limit_ui.prefab";
        private Dictionary<int,List<PackageCfg>> limitGifts = new Dictionary<int, List<PackageCfg>>();
        //public override void InitController()
        //{
        //    var packges =   ConfigCenter.PackageCfgColl.DataItems;
        //    for (int i = 0; i < packges.Count; i++)
        //    {
        //        PackageCfg cfg = packges[i];
        //        if(cfg.Rule == (int)PackageRuleType.LimitGift)
        //        {
        //            if(!limitGifts.TryGetValue(cfg.RuleLevel, out List<PackageCfg> giftCfgs))
        //            {
        //                giftCfgs = new List<PackageCfg>();
        //                limitGifts.Add(cfg.RuleLevel, giftCfgs);
        //            }
        //            giftCfgs.Add(cfg);
        //        }
        //    }
        //    //获取现在的礼包然后弹出
        //    List<GiftLimitEntity>  giftLimits = DataCenter.GiftLimitData.GetSort();
        //    if (giftLimits.Count > 0)
        //    {
        //        GiftLimitEntity limitEntity = giftLimits[0];
        //        Open(limitEntity.Cfg.Id, limitEntity.Index);
        //    }
        //}

        //打开
        public void Open(int id,int index)
        {
            //已经打开过了
            if (ManagerCenter.PopUpMgr.IsOpen(uiPath))
                return;
            ManagerCenter.PopUpMgr.OpenUI(uiPath, id, index);
        }

        //public override void InitEventListener()
        //{
        //    DataEvent.GiftLimitContainer.AddListener<GiftDataHub.GiftLimitType,int>(GiftEventType.GiftLimit, HandleGiftLimit); 
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSelectOptionReward, HandleSelectOptionReward);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTriggerEventAlterGift, HandleTriggerEventAlterGift);
        //}

        //public override void RemoveEventListener()
        //{
        //    DataEvent.GiftLimitContainer.RemoveListener<GiftDataHub.GiftLimitType, int>(GiftEventType.GiftLimit, HandleGiftLimit);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSelectOptionReward, HandleSelectOptionReward);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTriggerEventAlterGift, HandleTriggerEventAlterGift);
        //}

        private void HandleTriggerEventAlterGift(IMessage message)
        {
            RspTriggerEventAlterGift data = message as RspTriggerEventAlterGift;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspTriggerEventAlterGift, data.Status);
                return;
            }
            int ruleLevel = data.RuleLevel;
            int triggerValue = data.TriggerValue;
            List<PackageCfg> packageCfgs = limitGifts[ruleLevel];
            bool isTrigger = false;
            foreach (PackageCfg packageCf in packageCfgs)
            {
                for (int i = 0; i < packageCf.TriggerValue.Count; i++)
                {
                    int val = packageCf.TriggerValue[i];
                    if (val == triggerValue)
                    {
                        Open(packageCf.Id,i);
                        isTrigger = true;
                        break;
                    }
                }
                if (isTrigger)
                    break;
            } 
        }

        private void HandleSelectOptionReward(IMessage message)
        {
            RspSelectOptionReward data = message as RspSelectOptionReward;
            if(data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspSelectOptionReward, data.Status);
                return;
            }
        }

        private void HandleGiftLimit(GiftDataHub.GiftLimitType type,int triigerLv)
        {
            int index = (int)type; 
            int triggerId = 0;
            int triggerValue = 0;
            int triggerIndex = 0;
            List<PackageCfg> packageCfgs = limitGifts[index];
            for (int i = 0; i < packageCfgs.Count; i++)
            {
                PackageCfg cfg = packageCfgs[i];
                //触发的等级
                List<int> triggerVal = cfg.TriggerValue;
                int lv = 0;
                switch (type)
                {
                    //case GiftDataHub.GiftLimitType.MountUP:
                    //    lv = DataCenter.MountData.GetMountLV();
                    //    break;
                    case GiftDataHub.GiftLimitType.EquipUP:
                        //lv = DataCenter.EquipData.GetSlotMaxLv();
                        break;
                    case GiftDataHub.GiftLimitType.GemUP:
                        lv = DataCenter.GemData.GetGemMaxLv();
                        break;
                    case GiftDataHub.GiftLimitType.TotemUP:
                        //图腾用触发等级
                        lv = triigerLv;
                        break;
                    case GiftDataHub.GiftLimitType.PetUPStar:
                        lv = DataCenter.PetData.GetPetMaxStarLv();
                        break;
                    case GiftDataHub.GiftLimitType.FossilUpStar:
                        lv = DataCenter.FossilData.GetMaxStar();
                        break;
                }
                bool isTrigger = false;
                for (int j = 0; j < triggerVal.Count; j++)
                {
                    int needLv = triggerVal[j];
                    if (needLv == lv)
                    {
                        triggerId = cfg.Id;
                        triggerValue = lv;
                        isTrigger = true;
                        triggerIndex = j;
                        break;
                    }
                } 
                if (isTrigger)
                    break;
            }
            //没有才会触发
            if (triggerId != 0 && !DataCenter.GiftLimitData.IsHaveGift(triggerId, triggerIndex))
                SendReqTriggerEventAlterGift(index, triggerValue);
        }

        //自选礼包自选奖励选择 grp:38,cmd:2
        public void SendReqSelectOptionReward(int pkId,int optionRewardIndex)
        {
            ReqSelectOptionReward optionReward = new ReqSelectOptionReward();
            optionReward.PkgId = pkId;
            optionReward.OptionRewardIndex = optionRewardIndex;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSelectOptionReward, optionReward);
        }

        //激活礼包事件
        public void SendReqTriggerEventAlterGift(int ruleLevel,int triggerValue)
        {
            ReqTriggerEventAlterGift eventAlterGift = new ReqTriggerEventAlterGift();
            eventAlterGift.RuleLevel = ruleLevel;
            eventAlterGift.TriggerValue = triggerValue;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqTriggerEventAlterGift, eventAlterGift);
        }
    }
}