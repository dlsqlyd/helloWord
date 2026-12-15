using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;
using SP.Base;
using Slot.Config;
using System.Collections.Generic;
namespace Slot.Game
{
	public class AdventureHangupRewardObj : AdventureHangupRewardObjBase
	{
        public List<UIEffect> BoxEffects;

        private int ConstSettlementIntervalTime = 0;
        private long ConstMaxTime = 0;
        private List<int> ConstIdleRewardShowTime;
        private long canRewardTime; // 当前可以领奖的时间


        public override void Init()
        {
            base.Init();
            ConstMaxTime = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.WaveRewardTime).Value;
            ConstSettlementIntervalTime = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.WaveRewardTime4).Value;
            ConstIdleRewardShowTime = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.IdleRewardShowTime).ValueList;
        }

        public override void Refresh()
        {
            for (int i = 0; i < BoxEffects.Count; i++)
            {
                var effect = BoxEffects[i];
                effect.StopCustom();
            }

            ConstMaxTime = DataCenter.HangUpData.MaxHangUpTime;
            // AdventureController.Instance.SendReqPreviewRewardMainLevel(); // 同步一下挂机奖励时间
            UpdateCanRewardTime();
        }

        private void UpdateCanRewardTime()
        {
            long lastSettleAt = DataCenter.AdventureData.LastSettleAt;
            long clientTime = GameUtils.GetClientUTCTime();
            long lastRewardTime = canRewardTime;

            if (lastSettleAt <= 0)
            {
                canRewardTime = 0;
            }
            else
            {
                canRewardTime = clientTime - lastSettleAt / 1000;
            }

            if (canRewardTime < 0) canRewardTime = 0;
            if (canRewardTime > ConstMaxTime)
            {
                canRewardTime = ConstMaxTime;
            }

            int idx = -1;
            for (int i = 0; i < ConstIdleRewardShowTime.Count; i++)
            {
                int second = ConstIdleRewardShowTime[i];
                if (canRewardTime >= second) idx = i;
            }

            e_effectGo.SetActive(idx >= 0);
            e_rewardImg.gameObject.SetActive(idx >= 0);
            if (idx >= 0)
            {
                for (int i = 0; i < BoxEffects.Count; i++)
                {
                    var effect = BoxEffects[i];
                    if (i != idx)
                    {
                        effect.StopCustom();
                        continue;
                    }

                    if (!effect.IsPlaying())
                    {
                        effect.PlayCustom();
                    }
                }

                // 根据可领奖时间，显示奖励图标
                baseUI.SetImageSprite(e_rewardImg, GameConst.ImageAdventurePath, $"adventure_gold{idx + 1}", (img) =>
                {
                    img.SetNativeSize();
                });
            }
            bool canReward = canRewardTime >= ConstSettlementIntervalTime;
            e_rewardGo.SetActive(canReward);
        }

        protected override void OnRewardBtn()
        {
            AdventureController.Instance.OpenAdventureHangUpUI();
        }


        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleOnTick);
            // GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPreviewRewardMainLevel, HandleRspPreviewRewardMainLevel);
            // GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawRewardMainLevel, HandleRspDrawRewardMainLevel);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleOnTick);
            // GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPreviewRewardMainLevel, HandleRspPreviewRewardMainLevel);
            // GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawRewardMainLevel, HandleRspDrawRewardMainLevel);
        }

        private void HandleOnTick()
        {
            UpdateCanRewardTime();
        }

        private void HandleRspPreviewRewardMainLevel(IMessage message)
        {
            /*var data = message as RspPreviewRewardMainLevel;
            if (data.Status != 0) return;*/

        }

        private void HandleRspDrawRewardMainLevel(IMessage message)
        {
            /*var data = message as RspDrawRewardMainLevel;
            if (data.Status != 0) return;*/
        }

    }
}
