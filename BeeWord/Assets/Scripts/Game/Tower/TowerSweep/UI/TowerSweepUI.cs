using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
	public class TowerSweepUI : TowerSweepUIBase
	{
        public override bool FullScreen => false;
        public UIPreRewardsObj RewardsObj;
        public override void Init()
        {
            base.Init();
            RewardsObj.baseUI = this;
            RewardsObj.Init();
        }

        public override void Refresh()
        {
            var cfg = ConfigCenter.TowerFloorCfgColl.GetDataById(DataCenter.TowerData.CurPassedFloorCfgId);
            string strDiffcult = GameUtils.GetTowerDifficultName(cfg.Chapter);
            e_contentTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTowerTips11, strDiffcult, cfg.Floor);
            RewardsObj.RefreshRewards(cfg.RewardSweep);
        }

        public override void LanguageChange()
        {
            base.LanguageChange();
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTowerTips10);
            e_cancelBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCancel);
            e_confirmBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfOk);
        }

        protected override void OnCancelBtn()
        {
            CloseUI();
        }

        protected override void OnConfirmBtn()
        {
            TowerController.Instance.SendQuickFightTowerFloor();
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspQuickFightTowerFloor, HandleRspQuickFightTowerFloor);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspQuickFightTowerFloor, HandleRspQuickFightTowerFloor);
        }

        private void HandleRspQuickFightTowerFloor(IMessage message)
        {
            RspQuickFightTowerFloor data = message as RspQuickFightTowerFloor;
            if (data.Status != 0) return;
            CloseUI();
        }
    }
}
