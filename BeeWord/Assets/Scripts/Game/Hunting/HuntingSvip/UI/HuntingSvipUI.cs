using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Qd.Proto;
using Slot.Data;
using Google.Protobuf;
namespace Slot.Game
{
	public class HuntingSvipUI : HuntingSvipUIBase
	{
        public RewardCell[] mainRewardCell;
        public RewardCell[] dayRewardCell;
        private RechargeCfg rechargeCfg;
        public override void Refresh()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString("ConfHuntText2");
            e_descTxt.text = ConfigCenter.GetGlobalString("ConfHuntText21");
            e_openAutoTxt.text = ConfigCenter.GetGlobalString("ConfHuntText22");
            e_goTxt.text = ConfigCenter.GetGlobalString("ConfShopTips18");
            e_dayTxt.text = ConfigCenter.GetGlobalString("ConfShopTips19");
            rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataByActType((int)RechargeActType.Hunting)[0];
            bool isPay = DataCenter.HuntingData.PayPriBuy;
            for (int i = 0; i < rechargeCfg.Reward.Count; i++)
            { 
                var reward = rechargeCfg.Reward[i];
                mainRewardCell[i].SetParentUI(this);
                mainRewardCell[i].Refresh(reward,isSelected:(isPay));
                mainRewardCell[i].gameObject.SetActive(true);
            }
            bool isDayGet = DataCenter.HuntingData.IsGetSvipDayReward();
            for (int i = 0; i < rechargeCfg.DailyGems.Count; i++)
            {
                var reward = rechargeCfg.DailyGems[i];
                dayRewardCell[i].SetParentUI(this);
                dayRewardCell[i].Refresh(reward, isSelected: (!isDayGet && isPay));
                dayRewardCell[i].gameObject.SetActive(true);
            }
            e_payTxt.text = PayController.Instance.GetLocalizePrice(rechargeCfg.PayId); 
            e_dayBtn.gameObject.SetActive(isPay);
            e_payBtn.gameObject.SetActive(!isPay);
            GameUtils.SetGrey(e_dayBtn.GetComponent<Image>(), !isDayGet);
            GameUtils.SetGreyText(e_dayGetTxt, !isDayGet);
            if(isDayGet)
                e_dayGetTxt.text = ConfigCenter.GetGlobalString("ConfTask9");
            else
                e_dayGetTxt.text = ConfigCenter.GetGlobalString("ConfShopTips12");
        }

        protected override void OnPayBtn()
        {
            PayController.Instance.Pay(rechargeCfg.Id);
        }


        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            GameEvent.PayContainer.AddListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntOrderDailyReward, HandleHuntOrderDailyReward);   //狩猎特权每日奖励领取
        }

        public override void RemoveEventListener()
        {
            GameEvent.PayContainer.RemoveListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntOrderDailyReward, HandleHuntOrderDailyReward);   //狩猎特权每日奖励领取
        }

        private void HandleHuntOrderDailyReward(IMessage message)
        {
            RspHuntOrderDailyReward data = message as RspHuntOrderDailyReward;
            if (data.Status != 0)
            {
                return;
            }
            CloseUI();
        }

        private void HandlePayReward(int id, Rewards reward)
        {
            RechargeCfg cfg = ConfigCenter.RechargeCfgColl.GetDataById(id);
            if (cfg == null || cfg.ActType != (int)RechargeActType.Hunting)
                return;

            // 购买了礼包，刷新
            GameUtils.ShowServerRewards(reward);
            Refresh();
        }

        protected override void OnDayBtn()
        {
            bool isDayGet = DataCenter.HuntingData.IsGetSvipDayReward();
            if (!isDayGet)
            {
                ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfShopTips12"));
                return;
            }
            HuntingController.Instance.SendReqHuntOrderDailyReward();
        }
    }
}
