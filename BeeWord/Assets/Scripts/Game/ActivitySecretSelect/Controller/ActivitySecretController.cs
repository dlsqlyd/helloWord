using Google.Protobuf;
using Slot.Config;
using Slot.Data;
using Qd.Proto;
using SP.Framework;
using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Slot.Game
{
    // 秘石活动
    public partial class ActivityController : BaseController<ActivityController>
    {
        public const string ActivitySecretUI = "prefabs/ui/activity/activity_secret/activity_secret_ui.prefab";
        public const string ActSecretChooseRewardUI = "prefabs/ui/activity/activity_secret/activity_secret_select_ui.prefab";

        public void OpenActivitySecretUI()
        {
            ManagerCenter.UiMgr.OpenUI<ActivitySecretUI>(ActivitySecretUI);
        }

        public void OpenActChooseRewardUI(IActOptionalEntity entity, Action<int, int> confirm)
        {
            if (entity == null) return;
            ManagerCenter.UiMgr.OpenUI<ActivitySecretSelectUI>(ActSecretChooseRewardUI, entity, confirm);
        }


        public void CloseSecretChooseRewardUI()
        {
            ManagerCenter.UiMgr.CloseUI(ActSecretChooseRewardUI);
        }

    
        /// <summary>抽奖</summary>
        /// <param name="typ">0:单抽   1：十连抽</param>
        public void SendStoneGaCha(int typ)
        {
            var data = new ReqStoneGaCha();
            data.ActId = DataCenter.ActivitySecretData.ActId;
            data.Typ = typ;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqStoneGaCha, data);
        }

        /// <summary>自选内容</summary>
        /// <param name="optionIndexDic">所有自选奖励索引下标</param>
        public void SendStoneGaChaChoiceGift(int idx)
        {
            var data = new ReqStoneGaChaChoiceGift();
            data.ActId = DataCenter.ActivitySecretData.ActId;
            data.OptionIndex.Add( DataCenter.ActivitySecretData.DefaultSlotKey, idx);
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqStoneGaChaChoiceGift, data);
        }

        private void HandleRspStoneGaCha(IMessage message)
        {
            var data = message as RspStoneGaCha;
            if (data.Status != 0)
                GameUtils.ShowServerCode(RspGameMsg.RspStoneGaCha, data.Status);
            else
            {
                UnityEngine.Debug.Log("==== data.GachaIds=" + data.GachaIds);
                List<RewardData> rewards = new List<RewardData>();
                ActivitySecretStoneSummonCfg cfg = ConfigCenter.ActivitySecretStoneSummonCfgColl.DataItems[0];
                for (int i = 0; i < data.GachaIds.Count; i++)
                {
                    int index = data.GachaIds[i];
                    List<Reward> templist = null;
                    if (index >= 100 && index < 200)
                    {
                        templist = cfg.FdRewards[index % 100];
                    }
                    else if (index >= 200 && index < 300)
                    {
                        templist = cfg.OlRewards[index % 200];

                    }
                    if (templist != null)
                    {
                        for (int j = 0; j < templist.Count; j++)
                        {
                            rewards.Add(DataUtils.ConvertRewardData(templist[j]));
                        }
                    }
                }
                GameUtils.ShowRewards(rewards);
            }
        }

        private void HandleRspStoneGaChaChoiceGift(IMessage message)
        {
            var data = message as RspStoneGaChaChoiceGift;
            if (data.Status != 0) GameUtils.ShowServerCode(RspGameMsg.RspStoneGaChaChoiceGift, data.Status);
        }
    }
}