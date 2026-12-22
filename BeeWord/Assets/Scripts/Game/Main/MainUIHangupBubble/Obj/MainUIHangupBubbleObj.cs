#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using DG.Tweening;
using Google.Protobuf;
using Qd.Proto;
using System.Collections.Generic;
using SP.Base;
using System;

namespace Slot.Game
{
    public class MainUIHangupBubbleObj : MainUIHangupBubbleObjBase
    {
        public List<MainHangUpScoreNumObj> NumObjs;
        public Animator boxAnimator;

        private readonly int ShowMaxScore = 99999; // 显示的最大分数

        private int numIdx;
        private int tempNumber;
        private int totalScore;
        private bool isPlaying;

        private int ConstSettlementIntervalTime = 0;
        private long ConstMaxTime = 0;

        private long canRewardTime; // 当前可以领奖的时间

        private int sId;
        private float changeInterval = 0.5f;


        public override void Init()
        {
            base.Init();
            boxAnimator = e_rewardGo.GetComponent<Animator>();
            for (int i = 0; i < NumObjs.Count; i++)
            { 
                var obj = NumObjs[i];
                obj.SetBaseUI(baseUI);
                obj.Init();
            }

            ConstMaxTime = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.WaveRewardTime).Value;
            ConstSettlementIntervalTime = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.WaveRewardTime4).Value;
        }

        public override void Refresh()
        {
            //totalScore = 0;
            ConstMaxTime = DataCenter.HangUpData.MaxHangUpTime;
            RefreshLanguage();
            // AdventureController.Instance.SendReqPreviewRewardMainLevel(); // 同步一下挂机奖励时间
            UpdateCanRewardTime();
            StartTime(true);
            InitNumbers();
        }

        private void RefreshLanguage()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIdleRewardText1);
        }

        private void InitNumbers()
        {
            for (int i = 0; i < NumObjs.Count; i++)
            {
                var numberObj = NumObjs[i];
                numberObj.SetValueWithoutAnim(0);
            }
        }

        private void StartTime(bool needImmediately)
        {
            StopTime();
            changeInterval = (float)ConstMaxTime / ShowMaxScore; // 后续可能有收益时间加成
            if (needImmediately) HandleTime();
            sId = RETime.Instance.CreateSchedule(HandleTime, changeInterval, true);
        }

        private void StopTime()
        {
            if (sId > 0)
            {
                RETime.Instance.UnSchedule(sId);
                sId = 0;
            }
        }

        private void HandleTime()
        {
            float r = ShowMaxScore / (float)ConstMaxTime;
            totalScore = (int)(canRewardTime * r);

            if (totalScore > ShowMaxScore)
            {
                totalScore = ShowMaxScore;
            }

            PlayAndSetScoreNum(totalScore);
        }

        private void PlayAndSetScoreNum(int score)
        {
            int tempNumber = score;
            for (int i = 0; i < NumObjs.Count; i++)
            {
                int singleNum = tempNumber % 10;
                var numberObj = NumObjs[i];
                numberObj.SetValue(singleNum, false, null);
                tempNumber = tempNumber / 10;
            }

            AllNumberScrollEnd();
        }

        //private void SetNumObjValue(bool simple)
        //{
        //    if (numIdx >= NumObjs.Count)
        //    {
        //        AllNumberScrollEnd();
        //        return;
        //    }
        //    isPlaying = true;
        //    int singleNum = tempNumber % 10;
        //    var numObj = NumObjs[numIdx];
        //    tempNumber = tempNumber / 10;
        //    numIdx++;
        //    numObj.SetValue(singleNum, simple, () => SetNumObjValue(simple));
        //}

        private void AllNumberScrollEnd()
        {
            isPlaying = false;
            bool full = canRewardTime >= ConstMaxTime;
            e_effectGo.SetActive(full);
            if (full && boxAnimator) boxAnimator.Play(0);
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

            e_rewardGo.SetActive(canRewardTime >= ConstSettlementIntervalTime);
        }

        protected override void OnBgBtn()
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
            StopTime();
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
            if (data.Status != 0) return;
            totalScore = 0;*/
        }

    }
}

#endif  // [disabled]
