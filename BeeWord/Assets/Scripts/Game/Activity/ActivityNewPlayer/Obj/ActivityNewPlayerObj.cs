using Slot.Config;
using Slot.Data;
using Slot.Game.Activity.ActivityNewPlayer;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class ActivityNewPlayerObj : ActivityNewPlayerObjBase
    {
        public override void Refresh()
        {
            base.Refresh();
            e_giftScroll.ClearCells();
            e_giftScroll.RefillCells(DataCenter.GiftData.GetNewPlayerGiftCfgs().Count);
            RefreshTimeText();
            DataCenter.ActivitySevenData.isShowGiftRedPoint = false;
            DataCenter.ActivitySevenData.CheckNewPlayerGiftRedPoint();
        }

        public override void InitEventListener()
        {
            base.InitEventListener();
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, RefreshTimeText);
            DataEvent.AllActivityContainer.AddListener(AllActivityEventType.Refresh, HandleAllActivityRefresh);
            DataEvent.ShopContainer.AddListener(ShopEventType.CloseGiftPackage, HandleCloseGiftPackage);
        }

        public override void RemoveEventListener()
        {
            base.RemoveEventListener();
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, RefreshTimeText);
            DataEvent.AllActivityContainer.RemoveListener(AllActivityEventType.Refresh, HandleAllActivityRefresh);
            DataEvent.ShopContainer.RemoveListener(ShopEventType.CloseGiftPackage, HandleCloseGiftPackage);
        }
        
        private void HandleAllActivityRefresh()
        {
            Refresh();
        }

        private void HandleCloseGiftPackage()
        {
            var tipsData = new CommonTipsPopUI.TipsData()
            {
                ShowBtnState = 1,
                Title = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips),
                Content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityEnd),
                OkCall = () =>
                { 
                    ActivityController.Instance.CloseActivityMainUI();
                }
            };
            CommonPopUIController.Instance.OpenTips(tipsData);
        }

        public override void LanguageChange()
        {
            base.LanguageChange();
            e_msgTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActNovicePackage2);
        }
        private void RefreshTimeText()
        {
            string formatTime = GameUtils.FormatTime(DataCenter.GiftData.NewPlayerGiftCd);
            string time = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEventEndTime), formatTime);
            e_timeTxt.text = time;
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_timeNodeRtf);
        }

        protected override void OnGiftScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ActivityNewPlayerCell;
            cell.SetParentUI(baseUI);
            cell.Init();
        }

        protected override void OnGiftScrollRefresh(int idx, BaseCell baseCell)
        {
            base.OnGiftScrollRefresh(idx, baseCell);
            var cell = baseCell as ActivityNewPlayerCell;
            var dayGiftPackages = DataCenter.GiftData.GetNewPlayerGiftCfgs();
            cell.Refresh(dayGiftPackages[idx]);
        }
    }
}