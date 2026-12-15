using Qd.Proto;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class ShopCardObj : ShopCardObjBase
    {
        // public RewardCell getNowReward;
        // public RewardCell dailyReward1;
        // public RewardCell dailyReward2;
        public UIPreRewardsObj getNowReward;

        public UIPreRewardsObj dailyReward;
        public GameObject sealObj;

        // public GameObject e_uiEffectGo;
        private Image btnImg;
        private MonthCardType monthCardType;
        private Card curCard;
        private RechargeCfg rechargeCfg;
        private UIEffect btnEffect;

        public override void Init()
        {
            base.Init();
            getNowReward.baseUI = baseUI;
            dailyReward.baseUI = baseUI;
            getNowReward.Init();
            dailyReward.Init();
            // dailyReward1.SetParentUI(baseUI);
            // dailyReward2.SetParentUI(baseUI);
            // getNowReward.InitShowTipsClickListener();
            // dailyReward1.InitShowTipsClickListener();
            // dailyReward2.InitShowTipsClickListener();
            btnImg = e_cardBtn.GetComponent<Image>();
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, RefreshTime);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, RefreshTime);
        }

        public void Refresh(MonthCardType cardType)
        {
            monthCardType = cardType;
            curCard = DataCenter.MonthCardData.GetCardData(monthCardType);
            rechargeCfg =
                ConfigCenter.RechargeCfgColl.GetDataByActType(monthCardType == MonthCardType.Normal ? 2 : 1)[0];

            RefreshBtn();
            RefreshText();
            ShowReward();

            sealObj.SetActive(curCard.IsBuy);
        }

        private void RefreshBtn()
        {
            // e_uiEffectGo.SetActive(false);
            // e_cardGreyImgGo.SetActive(false);
            e_cardBuyImg.gameObject.SetActive(false);
            if (curCard.IsBuy)
            {
                string str1 = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPassToken11);
                string str2 = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText87);
                string str = curCard.CanDrawToday ? str1 : str2;
                if (!curCard.CanDrawToday)
                {
                    // e_cardGreyImgGo.SetActive(true);
                    GameUtils.SetGrey(e_cardBtn.GetComponent<Image>(), true);
                    e_cardTxt.text = $"<color={GameConst.Grey8Golor}>{str}</color>";
                }
                else
                {
                    GameUtils.SetGrey(e_cardBtn.GetComponent<Image>(), false);
                    e_cardTxt.text = $"<color=#FFF3E1>{str}</color>";
                }
                // e_uiEffectGo.SetActive(curCard.CanDrawToday);
            }
            else
            {
                e_cardBuyImg.gameObject.SetActive(true);
                e_cardTxt.text =
                    $"<color=#FFF3E1>{PayController.Instance.GetLocalizePrice(rechargeCfg.PayId)}</color>";
            }
        }

        private void RefreshTime()
        {
            if (curCard.Cd == 0 && curCard.IsBuy)
            {
                var formatTime = GameUtils.FormatTime(DataCenter.DayTimeData.crossDayRefreshCd);
                string timeStr = string.Format("<color={0}>{1}</color>", GameConst.Green1Golor, formatTime);
                e_timeTxt.text = timeStr;
            }
        }

        private void RefreshText()
        {
            string titleImgName = monthCardType == MonthCardType.Normal ? "mouthcard_1" : "mouthcard_2";
            GameUtils.SetLanImage(baseUI, e_titleImg, titleImgName, (img) => { img.SetNativeSize(); });

            // e_normalTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips38);

            e_getNowTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallMonthcard8);
            e_getDailyTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallMonthcard9);

            // e_normalGo.SetActive(monthCardType == MonthCardType.Normal);
            if (monthCardType == MonthCardType.Normal)
            {
                int time = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.month_contract_privilege1).Value;
                var param = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.month_contract_privilege2).Value;
                // var attribute = ConfigCenter.AttributesLanguageCfgColl.GetDataById(param).AttribName;
                e_normalEffect1Txt.text =
                    string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallMonthcard4), time / 60 / 60) +
                    "h";
                e_normalEffect2Txt.text =
                    string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallMonthcard11), param / 10f);
                e_timeNodeGo.SetActive(curCard.IsBuy);
                if (curCard.Cd == 0)
                {
                    var formatTime = GameUtils.FormatTime(DataCenter.DayTimeData.crossDayRefreshCd);
                    string timeStr = string.Format("<color={0}>{1}</color>", GameConst.Green1Golor, formatTime);
                    e_timeTxt.text = timeStr;
                }
                else
                {
                    e_timeTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips20),
                        curCard.Cd);
                }
            }
            else
            {
                e_normalEffect1Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallMonthcard6);
                var param = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.eternal_contract_privilege2)
                    .ValueList;
                var attribute = ConfigCenter.AttributesLanguageCfgColl.GetDataById(param[0]).AttribName;
                e_normalEffect2Txt.text =
                    string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallMonthcard5), attribute,
                        param[1] / 10f);
                // e_effect1Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips16);
                // e_effect2Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips17);
                //             e_effect3Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips22);
                // e_effect4Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips25, card4param);
                e_timeNodeGo.SetActive(false);
            }
        }

        private void ShowReward()
        {
            var reward = rechargeCfg.Reward;
            var daily = rechargeCfg.DailyGems;
            if (curCard.IsBuy)
            {
                getNowReward.SetShowCellEffect(false);
                getNowReward.RefreshRewards(reward, center: true, select: true);
            }
            else
            {
                getNowReward.SetShowCellEffect(false);
                getNowReward.RefreshRewards(reward, center: true);
                dailyReward.SetShowCellEffect(false);
                dailyReward.RefreshRewards(daily, center: true);
                return;
            }

            if (curCard.CanDrawToday)
            {
                dailyReward.SetShowCellEffect(true);
                dailyReward.RefreshRewards(daily, center: true);
            }
            else
            {
                dailyReward.SetShowCellEffect(false);
                dailyReward.RefreshRewards(daily, center: true, select: true);
            }
        }

        protected override void OnCardBtn()
        {
            if (!curCard.IsBuy)
            {
                PayController.Instance.Pay(rechargeCfg.Id);
                return;
            }

            if (curCard.CanDrawToday && curCard.IsBuy)
            {
                ShopController.Instance.SendMonthCardDraw((int)monthCardType);
            }

            if (!curCard.CanDrawToday)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMallMonthcard10));
            }
        }
    }
}