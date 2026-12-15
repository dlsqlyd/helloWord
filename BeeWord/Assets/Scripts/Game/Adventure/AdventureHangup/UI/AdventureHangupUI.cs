using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Slot.Data;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
    public class AdventureHangupUI : AdventureHangupUIBase
    {
        public override bool FullScreen => false;

        public List<CommonConsumeObj> DropItems;
        private List<RewardData> previewRewardsList = new List<RewardData>();
        private long ConstMaxTime = 0;
        private int ConstSettlementIntervalTime = 0;

        private bool inSettlement;

        public override void Init()
        {
            base.Init();
            for (int i = 0; i < DropItems.Count; i++)
            {
                var obj = DropItems[i];
                obj.SetBaseUI(this);
                obj.Init();
            }

            // ConstMaxTime = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.WaveRewardTime).Value;
            ConstSettlementIntervalTime = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.WaveRewardTime4).Value;
        }

        public override void Refresh()
        {
            inSettlement = false;
            previewRewardsList.Clear();
            AdventureController.Instance.SendReqPreviewRewardMainLevel();
            ConstMaxTime = DataCenter.HangUpData.MaxHangUpTime;
            RefreshLan();
            RefreshProductRewards();
            RefreshDropPreviewRewards();
            RefreshTime();
        }

        private void RefreshLan()
        {
            e_remainTimeTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapterTips5);
            e_timeTipsTxt.text =
                ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapterTips6, ConstMaxTime / 3600f);
            e_hangupTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapterTips4);
            e_noDropTxt.text = string.Empty; //ConfigCenter.GetGlobalString("TOOD:暂无已掉落的奖励");
            e_getBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapterTips8);
            e_hangupProductionTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapterTips2);
            e_hangupRewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapterTips7);
        }

        // 刷新产出奖励
        private void RefreshProductRewards()
        {
            int passLevel = DataCenter.AdventureData.PassLevel;
            MainChapterCfg cfg = ConfigCenter.MainChapterCfgColl.GetDataById(passLevel);
            if (cfg == null) cfg = ConfigCenter.MainChapterCfgColl.DataItems[0];
            List<Reward> drops = cfg.DropShow;
            if (drops == null)
                drops = new List<Reward>();
            for (int i = 0; i < DropItems.Count; i++)
            {
                DropItems[i].gameObject.SetActive(false);
            }

            float adRate = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.month_contract_privilege2).Value;
            for (int i = 0; i < drops.Count; i++)
            {
                int itemId = drops[i].Id;
                long count = drops[i].Count;
                var dropObj = DropItems[i];
                dropObj.gameObject.SetActive(true);
                dropObj.Refresh(itemId, count, false, false);

                string time = GameUtils.FormatSimpleTime(ConstSettlementIntervalTime);
                if (itemId == ItemConst.PlayerAdvanceExp && DataCenter.MonthCardData.AdNormalCardIsBuy)
                {
                    var value = count * (1 + adRate / 1000.0f);
                    count = (long)value;
                }

                dropObj.RefreshShowNum($"{count}/{time}");
            }

            LayoutRebuilder.ForceRebuildLayoutImmediate(e_productDropLayoutRtf);
        }

        private void RefreshDropPreviewRewards(bool refresh = false)
        {
            int rewardsCount = previewRewardsList.Count;
            e_noDropTxt.gameObject.SetActive(rewardsCount <= 0);
            e_dropScroll.gameObject.SetActive(rewardsCount > 0);
            if (rewardsCount > 0)
            {
                if (refresh) e_dropScroll.RefreshAll();
                else e_dropScroll.RefillCells(rewardsCount);
            }

            RefreshBtn();
        }

        private void RefreshBtn()
        {
            int oldCount = previewRewardsList.Count;
            bool showGrey = oldCount == 0;
            GameUtils.SetGrey(e_getBtn.transform, showGrey);
            GameUtils.SetGreyText(e_getBtnTxt, showGrey);
        }

        private void RefreshTime()
        {
            if (inSettlement) return;

            long curRewardTime = DataCenter.HangUpData.GetHangupTime();

            string strMaxTime = GameUtils.FormatTime(ConstMaxTime);
            if (curRewardTime > ConstMaxTime)
            {
                // curRewardTime = ConstMaxTime;
                e_timeTxt.text = $"<color=#ef5916>{strMaxTime}</color>/{strMaxTime}";
                e_progressImg.fillAmount = 1f;
            }
            else
            {
                e_timeTxt.text = $"<color=#46b353>{GameUtils.FormatTime(curRewardTime)}</color>/{strMaxTime}";
                e_progressImg.fillAmount = (float)curRewardTime / ConstMaxTime;
            }

            // LayoutRebuilder.ForceRebuildLayoutImmediate(e_timeLayoutRtf);

            if (curRewardTime % ConstSettlementIntervalTime == 0)
            {
                //Debug.Log($"-->>>>======  clientTime:{clientTime}");
                // 说明可以刷新奖励预览列表了
                AdventureController.Instance.SendReqPreviewRewardMainLevel();
            }
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnGetBtn()
        {
            int preViewRewardsCount = previewRewardsList.Count;
            //long time = GameUtils.GetClientUTCTime() - DataCenter.AdventureData.LastSettleAt / 1000;
            if (preViewRewardsCount == 0)
            {
                return;
            }

            inSettlement = true;
            AdventureController.Instance.SendRReqDrawRewardMainLevel();
        }

        protected override void OnDropScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as RewardCell;
            cell.SetParentUI(this);
            cell.InitShowTipsClickListener();
        }

        protected override void OnDropScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as RewardCell;
            cell.Refresh(previewRewardsList[idx]);
        }


        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
            // GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPreviewRewardMainLevel,
            //     HandleRspPreviewRewardMainLevel);
            // GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawRewardMainLevel,
            //     HandleRspDrawRewardMainLevel);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
            // GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPreviewRewardMainLevel,
            //     HandleRspPreviewRewardMainLevel);
            // GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawRewardMainLevel,
            //     HandleRspDrawRewardMainLevel);
        }

        private void HandleTimeTick()
        {
            RefreshTime();
        }

        private void HandleRspDrawRewardMainLevel(IMessage message)
        {
            /*inSettlement = false;
            var data = message as RspDrawRewardMainLevel;
            if (data.Status != 0) return;

            //long lastSettleAt = DataCenter.AdventureData.LastSettleAt;
            //long clientTime = GameUtils.GetClientUTCTime();
            //Debug.LogError($"结算消息--->>>>> lastSettleAt:{lastSettleAt}   clientTime:{clientTime}");

            previewRewardsList.Clear();
            RefreshDropPreviewRewards();
            CloseUI();*/
        }

        private void HandleRspPreviewRewardMainLevel(IMessage message)
        {
            /*var data = message as RspPreviewRewardMainLevel;
            if (data.Status != 0) return;

            int oldCount = previewRewardsList.Count;
            previewRewardsList.Clear();
            for (int i = 0; i < data.PreReward.Count; i++)
            {
                RewardsDb db = data.PreReward[i];
                RewardData reward = new RewardData(db.Typ, db.Id, db.Count);
                previewRewardsList.Add(reward);
            }

            previewRewardsList.Sort((a, b) => a.Id.CompareTo(b.Id));
            int nowCount = previewRewardsList.Count;
            RefreshDropPreviewRewards(oldCount == nowCount);*/
        }
    }
}