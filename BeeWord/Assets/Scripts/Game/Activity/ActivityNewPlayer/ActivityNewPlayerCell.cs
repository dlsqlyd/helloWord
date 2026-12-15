using Slot.Config;
using Slot.Data;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game.Activity.ActivityNewPlayer
{
    public class ActivityNewPlayerCell : BaseCell
    {
        public GameObject e_normalBgGo;
        public GameObject e_gotBgGo;
        public TextMeshProUGUI e_desTxt;
        public TextMeshProUGUI e_progressTxt;
        public Image e_iconImg;
        public UIPreRewardsObj UIPreRewardsObj;
        public GameObject e_completeGo;
        public TextMeshProUGUI e_soldOutTxt;
        public UIClickEvent e_buyBtn;
        public TextMeshProUGUI e_buyTxt;
        public GameObject e_maskGo;

        private PackageCfg packageCfg;

        public void Init()
        {
            UIPreRewardsObj.baseUI = baseUI;
            UIPreRewardsObj.Init();
            e_buyBtn.AddClickListener(OnBuyBtn);
        }

        public void Refresh(PackageCfg packCfg)
        {
            packageCfg = packCfg;
            e_soldOutTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallCommon4);
            e_desTxt.text = ConfigCenter.PackageLanguageCfgColl.GetDataById(packCfg.Id).PayName;
            var buyTimes = DataCenter.GiftData.GetBuyTimes(PackageType.NewPlayer, packCfg.Id);
            var buyLimit = packCfg.BuyLimit;
            RefreshLimitNum();
            // e_progressTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallCommon1), buyTimes,
            //     buyLimit);
            var rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(packCfg.RechargeId);
            baseUI.SetImageSprite(e_iconImg.GetComponent<Image>(), GameConst.ImageActivityNewPlayerPath,
                rechargeCfg.Icon);

            if (buyTimes < buyLimit)
            {
                e_completeGo.SetActive(false);
                e_buyBtn.gameObject.SetActive(true);
                e_normalBgGo.SetActive(true);
                e_gotBgGo.SetActive(false);
                e_maskGo.SetActive(false);
                e_buyTxt.text = PayController.Instance.GetLocalizePrice(rechargeCfg.PayId);
                UIPreRewardsObj.SetShowCellEffect(false);
                UIPreRewardsObj.RefreshRewards(packCfg.Reward);
            }
            else //已领取状态
            {
                e_completeGo.SetActive(true);
                e_buyBtn.gameObject.SetActive(false);
                e_normalBgGo.SetActive(false);
                e_gotBgGo.SetActive(true);
                e_maskGo.SetActive(true);
                UIPreRewardsObj.SetShowCellEffect(false);
                UIPreRewardsObj.RefreshRewards(packCfg.Reward, select: true);
            }

            // RefreshLimitNum();
            // RefreshBtn();
        }
        
		private void RefreshLimitNum()
		{
			var buyTimes = DataCenter.GiftData.GetBuyTimes(PackageType.NewPlayer, packageCfg.Id);
			string str = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallCommon1);
			if (packageCfg.BuyLimit - buyTimes < 0)
			{
				// 如果配置表有改动且当天已经购买完的情况下，会出现负数
				e_progressTxt.text = string.Format(str, $"<color={GameConst.Red1Color}>{0}</color>", packageCfg.BuyLimit);
			}
			else
			{
				if(packageCfg.BuyLimit - buyTimes == 0)
					e_progressTxt.text = string.Format(str, $"<color={GameConst.Red1Color}>{0}</color>", packageCfg.BuyLimit);
				else
					e_progressTxt.text = string.Format(str, $"<color={GameConst.Green3Golor}>{packageCfg.BuyLimit - buyTimes}</color>", packageCfg.BuyLimit);
			}
		}

        private void OnBuyBtn()
        {
            PayController.Instance.Pay(packageCfg.RechargeId);
        }
    }
}