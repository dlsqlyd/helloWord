#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;
namespace Slot.Game
{
	public class CommonHeadInfoObj : CommonHeadInfoObjBase
	{
        PlayerAdvanceDataHub dataHub => DataCenter.PlayerAdvanceData;
        public override void Init()
        {
            base.Init();
        }

        public override void RefreshContent()
        {
            base.RefreshContent();
        }

        public void Refresh(bool showPower, bool clickHead = true, bool clickPlayerAdvance = true)
        {
            e_headBtn.enabled = clickHead;
            e_playerAdvanceBtn.enabled = clickPlayerAdvance;
            RefreshHeadInfo();
            RefreshPlayerAdvance();
            if (showPower)
            {
                RefreshPower();
            }
        }


        private void RefreshHeadInfo()
        {

        }

        private void RefreshPower()
        {
            e_powerTxt.text = GameUtils.Num2Str(DataCenter.RoleData.Power);
        }

        private void RefreshPlayerAdvance()
        {
            int advanceId = dataHub.AdvancedId;
            var lanCfg = ConfigCenter.PlayerAdvanceLanguageCfgColl.GetDataById(advanceId);
            e_playerAdvanceTxt.text = lanCfg.ArenaLv;

            bool canStage = dataHub.CheckCanStage(out var progress);
            e_playerAdvanceRateTxt.text = (progress * 100f).ToString("F2") + "%";
        }

        private void RefreshRedPoint()
        {
            //当前经验加经验球可升阶进阶
            bool canStageIncludeExpBall = dataHub.CheckCanStageIncludeExpBall();
            // e_playerAdvanceEffectGo.SetActive(canStageIncludeExpBall);
            // e_playerAdvanceRedPointGo.SetActive(canStageIncludeExpBall);
            if (canStageIncludeExpBall) return;
            
            //有可使用的魔核或恶魔残魂达到上限
            int itemId = dataHub.CurAdvanceCfg.ItemId;
            long ownNum = DataCenter.BagData.GetItemNum(itemId);
            if (dataHub.DailyCoreTimes < dataHub.DailyCoreMaxTimes && ownNum > 0)
            {
                // e_playerAdvanceRedPointGo.SetActive(true);
                return;
            }
            else
            {
                // e_playerAdvanceRedPointGo.SetActive(false);
            }

            if (dataHub.BlackSoul >= dataHub.CurAdvanceCfg.OutputLimit)
            {
                // e_playerAdvanceRedPointGo.SetActive(true);
            }
            else
            {
                // e_playerAdvanceRedPointGo.SetActive(false);
            }
        }

        protected override void OnHeadBtn()
        {
            // 设置界面
            SettingController.Instance.OpenSettingUI();
        }

        protected override void OnPlayerAdvanceBtn()
        {
            PlayerAdvanceController.Instance.OpenPlayerAdvanceMainUI();
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncCampDigest, HandleSyncCampDigest);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPlayerAdvanceSync, HandleRspPlayerAdvanceSync);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPlayerAdvanceUse, HandleRspPlayerAdvanceUse);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPlayerAdvanceCore, HandleRspPlayerAdvanceCore);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPlayerAdvanceLvUp, HandleRspPlayerAdvanceLvUp);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspPlayerAdvanceConvert, HandleRspPlayerAdvanceConvert);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncCampDigest, HandleSyncCampDigest);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPlayerAdvanceSync, HandleRspPlayerAdvanceSync);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPlayerAdvanceUse, HandleRspPlayerAdvanceUse);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPlayerAdvanceCore, HandleRspPlayerAdvanceCore);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPlayerAdvanceLvUp, HandleRspPlayerAdvanceLvUp);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspPlayerAdvanceConvert, HandleRspPlayerAdvanceConvert);
        }
        
        private void HandleTimeTick()
        {
            RefreshRedPoint();
        }

        private void HandleSyncCampDigest(IMessage message)
        {
            var data = message as RspSyncCampDigest;
            if (data.Status != 0) return;
            RefreshPower();
        }

        private void HandleRspPlayerAdvanceSync(IMessage message)
        {
            RefreshPlayerAdvance();
        }

        private void HandleRspPlayerAdvanceUse(IMessage message)
        {
            var data = message as RspPlayerAdvanceUse;
            if (data.Status != 0) return;
            RefreshPlayerAdvance();
        }

        private void HandleRspPlayerAdvanceCore(IMessage message)
        {
            var data = message as RspPlayerAdvanceCore;
            if (data.Status != 0) return;
            RefreshPlayerAdvance();
        }

        private void HandleRspPlayerAdvanceLvUp(IMessage message)
        {
            var data = message as RspPlayerAdvanceLvUp;
            if (data.Status != 0) return;
            RefreshPlayerAdvance();
        }

        private void HandleRspPlayerAdvanceConvert(IMessage message)
        {
            var data = message as RspPlayerAdvanceConvert;
            if (data.Status != 0) return;
            RefreshPlayerAdvance();
        }
    }
}

#endif  // [disabled]
