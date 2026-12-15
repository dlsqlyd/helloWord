using SP.Framework;
using Slot.Data;
using System.Collections.Generic;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class ActivitySecretGiftObj : ActivitySecretGiftObjBase
	{

        private List<PackageCfg> pkgCfgs;

        private ActivityType actType;

        public override void Init()
        {
            base.Init();
            actType = DataCenter.ActivitySecretData.ActType;
        }

        public override void Refresh()
        {
            if (!gameObject.activeSelf)
                return;
            pkgCfgs = GetPkgs();
            e_giftScroll.RefillCells(pkgCfgs.Count);
            SetTitle();
        }

        protected override void OnGiftScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ActivitySecretGiftUIGiftCell;
            cell.SetParentUI(baseUI);
            cell.Init();
        }

        protected override void OnGiftScrollRefresh(int idx, BaseCell baseCell)
        {
            if (idx >= pkgCfgs.Count)
            {
                baseCell.gameObject.SetActive(false);
                return;
            }
            var packageCfg = pkgCfgs[idx];
            baseCell.gameObject.SetActive(true);
            var rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(packageCfg.RechargeId);
            var cell = baseCell as ActivitySecretGiftUIGiftCell;
            int buyTimes = GetBuyTimes(packageCfg.Id);
            cell.Refresh(rechargeCfg, packageCfg, actType, buyTimes);
        }

        private void SetTitle()
        {
            GameUtils.SetLanImage(baseUI, e_titleImg, "choice_summon_gift");
        }

        private List<PackageCfg> GetPkgs()
        {
        
            var pkgCfgs = DataCenter.ActivitySecretData.PackageCfgs;
            return pkgCfgs;
        }

        private int GetBuyTimes(int pkgId)
        {
            return DataCenter.ActivitySecretData.GetShopBuyTimes(pkgId);        
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.PayContainer.AddListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawFreePkgAct, HandleRspDrawFreePkgAct);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
            GameEvent.PayContainer.RemoveListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawFreePkgAct, HandleRspDrawFreePkgAct);
        }

        private void HandleCrossDay()
        {
            e_giftScroll.RefreshAll();
        }

        private void HandlePayReward(int id, Rewards reward)
        {
            var packageCfgList = ConfigCenter.PackageCfgColl.GetDataByRechargeId(id);
            if (DataUtils.IsNull(packageCfgList))
            {
                return;
            }

            var packageCfg = packageCfgList[0];
            int rule = packageCfg.Rule;
            e_giftScroll.RefreshAll();
            GameUtils.ShowServerRewards(reward);
        }

        private void HandleRspDrawFreePkgAct(IMessage message)
        {
            var data = message as RspDrawFreePkgAct;
            if (data.Status != 0 || data.ActType != (int)actType) return;

            e_giftScroll.RefreshAll();
        }
    }
}
