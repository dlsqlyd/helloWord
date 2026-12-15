using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using Google.Protobuf;
namespace Slot.Game
{
	public class ActivityOptionalUI : ActivityOptionalUIBase
	{
        private ActivityOptionalDataHub dataHub => DataCenter.ActivityOptionalData;
        public override void Init()
        {
            base.Init();
            AdaptUI();
        }

        public override void Refresh()
        {
            base.Refresh();
            RefreshRemainTime();
            RefreshTexts();
            e_giftScroll.RefillCells(dataHub.PackageCfgs.Count);
            dataHub.SetSeen(true);
        }

        private void AdaptUI()
        {
            var scrollRect = e_giftScroll.GetComponent<ScrollRect>();
            var rectScroll = e_giftScroll.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
        }

        private void RefreshTexts()
        {
            //string discountValue = dataHub.PackageCfgs.Count > 0 ? dataHub.PackageCfgs[0].Value : "50";
            //e_tagTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfHalloweenPackage3, discountValue);
            // e_descTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivitySelectionPackage5);
            GameUtils.SetLanImage(this, e_lanTitleImg, "activity_optional_title", img => img.SetNativeSize());
            //GameUtils.SetLanImage(this, DescImageImg, "activity_optional6");
        }

        protected override void OnGiftScrollInit(BaseCell baseCell)
        {
            ActivityOptionalGiftCell cell = baseCell as ActivityOptionalGiftCell;
            cell.SetParentUI(this);
            cell.OnInstantiate();
        }

        protected override void OnGiftScrollRefresh(int dataIndex, BaseCell baseCell)
        {
            if (dataIndex == dataHub.PackageCfgs.Count)
            {
                baseCell.gameObject.SetActive(false);
                return;
            }

            baseCell.gameObject.SetActive(true);
            ActivityOptionalGiftCell cell = baseCell as ActivityOptionalGiftCell;
            var packageCfg = dataHub.PackageCfgs[dataIndex];
            cell.Refresh(packageCfg);
        }

        private void RefreshScroll()
        {
            e_giftScroll.RefreshAll();
        }

        private void RefreshRemainTime()
        {
            string formatTime = GameUtils.FormatTime(dataHub.Cd);
            string time = string.Format("<color={0}>{1}</color>", GameConst.Green1Golor, formatTime);
            e_refreshTimeTxt.text = time;
            //if(dataHub.Cd <= 0)
            //    CloseUI();
        }

        public override void InitEventListener()
        {
            DataEvent.AllActivityContainer.AddListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, RefreshRemainTime);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncActivity, HandleRspSyncActivity);
            GameEvent.PayContainer.AddListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawFreePkgAct, HandleRspDrawFreePkgAct);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSelectActChoiceGift, HandleSelectActChoiceGift);
        }

        public override void RemoveEventListener()
        {
            DataEvent.AllActivityContainer.RemoveListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, RefreshRemainTime);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncActivity, HandleRspSyncActivity);
            GameEvent.PayContainer.RemoveListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawFreePkgAct, HandleRspDrawFreePkgAct);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSelectActChoiceGift, HandleSelectActChoiceGift);
        }

        private void HandleActivityEnd(int actId)
        {
            if (actId != dataHub.ActId || ManagerCenter.UiMgr.messageBoxUI.canvas.enabled) 
                return;
            // string strContent = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityEnd);
            // var boxParam = new MessageBoxParam(strContent, MessageBoxType.OkOnly, () =>
            // {
            //     ActivityController.Instance.CloseOptionalChooseUI();
            //     CloseUI();
            // });
            // ManagerCenter.UiMgr.ShowMessageBox(boxParam);
        }

        private void HandlePayReward(int id, Rewards reward)
        {
            var packageCfgList = ConfigCenter.PackageCfgColl.GetDataByRechargeId(id);
            if (DataUtils.IsNull(packageCfgList)) return;
            var packageCfg = packageCfgList[0];
            if (packageCfg.Rule != (int)PackageRuleType.ActOptionalGift) return;

            RefreshScroll();
            GameUtils.ShowServerRewards(reward);
        }

        private void HandleRspSyncActivity(IMessage message)
        {
            var data = message as RspSyncActivity;
            if (data.Status != 0 || !dataHub.Open) return;

            dataHub.SetSeen(true);
            Refresh();
        }

        private void HandleRspDrawFreePkgAct(IMessage message)
        {
            var data = message as RspDrawFreePkgAct;
            if (data.Status != 0 || data.ActType != (int)dataHub.ActType) return;

            RefreshScroll();
        }

        private void HandleSelectActChoiceGift(IMessage message)
        {
            var data = message as RspSelectActChoiceGift;
            if (data.Status == 0)
            {
                RefreshScroll();
            }
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}
