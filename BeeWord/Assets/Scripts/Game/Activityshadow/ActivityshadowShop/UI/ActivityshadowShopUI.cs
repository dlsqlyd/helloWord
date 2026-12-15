using Slot.Data;
using Qd.Proto;
using Google.Protobuf;

namespace Slot.Game
{
	public class ActivityshadowShopUI : ActivityshadowShopUIBase
	{
        public override bool FullScreen => false;

        public ActivityshadowShopObj shopObj;

        private ActivityShadowDataHub dataHub => DataCenter.ActivityShadowData;

        protected override void OnBgBtn()
        {
            CloseUI();
        }

        private void TryCloseUI()
        {
            if (dataHub.EventGiftCd <= 0) CloseUI();
        }

        public override void InitEventListener()
        {
            GameEvent.PayContainer.AddListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawFreePkgAct, HandleRspDrawFreePkgAct);
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleRefreshTime);
        }

        public override void RemoveEventListener()
        {
            GameEvent.PayContainer.RemoveListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawFreePkgAct, HandleRspDrawFreePkgAct);
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleRefreshTime);
        }

        private void HandlePayReward(int id, Rewards reward)
        {
            GameUtils.ShowServerRewards(reward);
            TryCloseUI();
        }

        private void HandleRspDrawFreePkgAct(IMessage message)
        {
            var data = message as RspDrawFreePkgAct;
            if (data.Status != 0 || data.ActType != (int)dataHub.ActType) return;

            GameUtils.ShowServerRewards(data.Rewards);
            TryCloseUI();
        }

        private void HandleRefreshTime()
        {
            TryCloseUI();
        }
    }
}
