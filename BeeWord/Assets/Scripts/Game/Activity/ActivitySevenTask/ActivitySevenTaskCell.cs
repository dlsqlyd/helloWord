using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using SP.Base;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game.Activity.ActivitySevenTask
{
    public class ActivitySevenTaskCell : BaseCell
    {
        public GameObject e_normalBgGo;
        public GameObject e_gotBgGo;
        public TextMeshProUGUI e_taskDesTxt;
        public TextMeshProUGUI e_progressTxt;
        public UIPreRewardsObj UIPreRewardsObj;
        public GameObject e_completeGo;
        public TextMeshProUGUI e_soldOutTxt;
        public UIClickEvent e_goBtn;
        public TextMeshProUGUI e_goTxt;

        private SevenTaskTab sevenTaskTab;
        private TaskState taskState;
        private ActivitySevenTaskEntity task;
        private PackageCfg packageCfg;
        private List<Reward> rewardCache;

        public void Init()
        {
            UIPreRewardsObj.baseUI = baseUI;
            UIPreRewardsObj.Init();
            e_goBtn.AddClickListener(OnBuyBtn);
            rewardCache = new List<Reward>();
        }

        public void RefreshTask(ActivitySevenTaskEntity task)
        {
            sevenTaskTab = SevenTaskTab.Normal;
            this.task = task;
            e_soldOutTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon28);
            e_taskDesTxt.text = task.GetDes(GameConst.Red1Color);
            e_progressTxt.gameObject.SetActive(false);
            // e_progressTxt.text = task.GetProgressDes(GameConst.Red1Color);

            taskState = task.State;
            rewardCache.Clear();
            rewardCache.AddRange(task.Cfg.Reward);
            rewardCache.Add(new Reward((int)RewardType.Item,ItemConst.SevenTaskActivePoint,task.Cfg.RewardPoint));
            switch (task.State)
            {
                case TaskState.Undone:
                    e_completeGo.SetActive(false);
                    e_goBtn.gameObject.SetActive(true);
                    e_normalBgGo.SetActive(true);
                    e_gotBgGo.SetActive(false);
                    e_goTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventurePowerText8);
                    UIPreRewardsObj.SetShowCellEffect(false);
                    UIPreRewardsObj.RefreshRewards(rewardCache, center: false);
                    baseUI.SetImageSprite(e_goBtn.GetComponent<Image>(), GameConst.ImageCommonPath, "common_btn_3");
                    break;
                case TaskState.NoGet:
                    e_completeGo.SetActive(false);
                    e_goBtn.gameObject.SetActive(true);
                    e_normalBgGo.SetActive(true);
                    e_gotBgGo.SetActive(false);
                    e_goTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPassToken10);
                    UIPreRewardsObj.SetShowCellEffect(true);
                    UIPreRewardsObj.RefreshRewards(rewardCache, center: false);
                    baseUI.SetImageSprite(e_goBtn.GetComponent<Image>(), GameConst.ImageCommonPath, "common_btn_1");
                    break;
                case TaskState.Got:
                    e_completeGo.SetActive(true);
                    e_goBtn.gameObject.SetActive(false);
                    e_normalBgGo.SetActive(false);
                    e_gotBgGo.SetActive(true);
                    UIPreRewardsObj.SetShowCellEffect(false);
                    UIPreRewardsObj.RefreshRewards(rewardCache, select: true, center: false);
                    break;
            }

            // RefreshLimitNum();
            // RefreshBtn();
        }

        public void RefreshGift(PackageCfg packCfg)
        {
            sevenTaskTab = SevenTaskTab.Brave;
            packageCfg = packCfg;
            e_soldOutTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallCommon4);
            e_taskDesTxt.text = ConfigCenter.PackageLanguageCfgColl.GetDataById(packCfg.Id).PayName;
            var buyTimes = DataCenter.ActivitySevenData.GetPackageBuyTimes(packCfg.Id);
            var buyLimit = packCfg.BuyLimit;
            // e_progressTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallCommon1), buyTimes,
            //     buyLimit);
            e_progressTxt.gameObject.SetActive(true);
            RefreshLimitNum(buyTimes, buyLimit);
            baseUI.SetImageSprite(e_goBtn.GetComponent<Image>(), GameConst.ImageCommonPath, "common_btn_1");

            if (buyTimes < buyLimit)
            {
                e_completeGo.SetActive(false);
                e_goBtn.gameObject.SetActive(true);
                e_normalBgGo.SetActive(true);
                e_gotBgGo.SetActive(false);
                //可领取状态
                if (packCfg.RechargeId == 0)
                {
                    e_goTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFree);
                    UIPreRewardsObj.SetShowCellEffect(true);
                }
                else //未领取状态
                {
                    RechargeCfg rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(packCfg.RechargeId);
                    e_goTxt.text = PayController.Instance.GetLocalizePrice(rechargeCfg.PayId);
                    UIPreRewardsObj.SetShowCellEffect(false);
                }

                UIPreRewardsObj.RefreshRewards(packCfg.Reward, center: false);
            }
            else //已领取状态
            {
                e_completeGo.SetActive(true);
                e_goBtn.gameObject.SetActive(false);
                e_normalBgGo.SetActive(false);
                e_gotBgGo.SetActive(true);
                UIPreRewardsObj.SetShowCellEffect(false);
                UIPreRewardsObj.RefreshRewards(packCfg.Reward, select: true, center: false);
            }

            // RefreshLimitNum();
            // RefreshBtn();
        }

        private void RefreshLimitNum(int buyTimes,int buyLimit)
        {
            string str = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallCommon1);
            if (packageCfg.BuyLimit - buyTimes < 0)
            {
                // 如果配置表有改动且当天已经购买完的情况下，会出现负数
                e_progressTxt.text = string.Format(str, $"<color={GameConst.Red1Color}>{0}</color>", packageCfg.BuyLimit);
            }
            else
            {
                if (packageCfg.BuyLimit - buyTimes == 0)
                    e_progressTxt.text = string.Format(str, $"<color={GameConst.Red1Color}>{0}</color>",
                        packageCfg.BuyLimit);
                else
                    e_progressTxt.text = string.Format(str,
                        $"<color={GameConst.Green3Golor}>{packageCfg.BuyLimit - buyTimes}</color>",
                        packageCfg.BuyLimit);
            }
        }

        private void RefreshBtn()
        {
            // e_buyBtn.gameObject.SetActive(buyTimes < packageCfg.BuyLimit);
            // e_soldOutTxt.text = string.Empty;
            // e_receiveTxt.text = string.Empty;
            // e_priceTxt.text = string.Empty;
            // e_adsIconGo.SetActive(false);
            // NormalBgGo.SetActive(false);
            // GotBgGo.SetActive(false);


            //          if (buyTimes >= packageCfg.BuyLimit)
            // {
            // 	e_soldOutTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallCommon4);
            // 	e_soldOutGo.SetActive(true);
            //              GotBgGo.SetActive(true);
            //              return;
            // }

            // NormalBgGo.SetActive(true);
            // e_soldOutGo.SetActive(false);
            // if (!GameUtils.IsNull(rechargeCfg))
            // {
            // 	e_priceTxt.text = PayController.Instance.GetLocalizePrice(rechargeCfg.PayId);
            // 	return;
            // }
            //
            // if (packageCfg.RechargeId == (int)ShopGoodsGetType.Free)
            // {
            // 	e_priceTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFree);
            // }
            // else if (packageCfg.RechargeId == (int)ShopGoodsGetType.WatchAds)
            // {
            // 	e_adsIconGo.SetActive(true);
            // 	e_receiveTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallCommon3);
            // }
        }

        private void OnBuyBtn()
        {
            if (sevenTaskTab == SevenTaskTab.Normal)
            {
                switch (taskState)
                {
                    case TaskState.Undone:
                        //TODO 跳转到对应界面
                        SkipController.Instance.SkipByGetWayCfgId(task.Cfg.TaskGo);
                        break;
                    case TaskState.NoGet:
                        //领取奖励
                        ActivityController.Instance.SendActActiveTaskReward(task.Id);
                        break;
                }

                return;
            }
            else if (sevenTaskTab == SevenTaskTab.Brave)
            {
                if (packageCfg == null) return;
                if (packageCfg.RechargeId == (int)ShopGoodsGetType.Free)
                {
                    ActivityController.Instance.SendDrawActivFreePkgAct(packageCfg.Id);
                }
                else
                {
                    PayController.Instance.Pay(packageCfg.RechargeId);
                }
            }
        }
    }
}