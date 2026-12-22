#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;

namespace Slot.Game
{
	public class CommonSummonBtnsObj : CommonSummonBtnsObjBase
	{
        public CommonConsume2Obj SummonOneConsumeObj;
        public CommonConsume2Obj SummonTenConsumeObj;

        private WeaponDataHub weaponDataHub => DataCenter.WeaponData;
        private SummonType curSummonType;
        private SummonGachaCfg gachaCfg;
        private bool isInSummon; // 是否在召唤中
        public override void Init()
        {
            base.Init();
            SummonOneConsumeObj.SetBaseUI(baseUI);
            SummonTenConsumeObj.SetBaseUI(baseUI);
            SummonOneConsumeObj.Init();
            SummonTenConsumeObj.Init();
        }

        public override void LanguageChange()
        {
            e_summonOneFreeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFree);
            e_summonOneBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText21);
            e_fiftyTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText23);
        }

        public void Refresh(SummonType summonType, bool showAdBtn = true)
        {
            curSummonType = summonType;
            gachaCfg = ConfigCenter.SummonGachaCfgColl.GetDataById((int)summonType);
            e_adsBtn.gameObject.SetActive(showAdBtn);
            if (showAdBtn)
            {
                RefreshAdBtn();
            }

            RefreshOneSummonBtn();
            RefreshTenSummonBtn();
            RefreshRedPoint();
            RefreshFiftyMark();
        }

        private void RefreshFiftyMark()
        {
            bool isUseMoreTime = WeaponController.Instance.IsOpenMoreWeaponGaChaTime;
            e_fifitySelectMarkGo.SetActive(isUseMoreTime);
        }

        private void RefreshAdBtn()
        {
            int totalAdTimes = 0;
            int remainAdTimes = 0;
            if (curSummonType == SummonType.Weapon)
            {
                totalAdTimes = weaponDataHub.WeaponSummonDailyAd;
                remainAdTimes = weaponDataHub.GetAdSummonRemainTimes();
            }
            e_adsCountTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText26, remainAdTimes, totalAdTimes);
        }

        private void RefreshOneSummonBtn()
        {
            RefreshOneBtn();
            RefreshNormalFreeTimes();
        }

        private void RefreshOneBtn()
        {
            int freeRemainTime = 0;
            long remainCd = 0;
            if (curSummonType == SummonType.Weapon)
            {
                remainCd = weaponDataHub.GetFreeSummonRemainCd();
                freeRemainTime = weaponDataHub.GetFreeSummonRemainTimes();
            }

            bool canUseFree = freeRemainTime > 0 && remainCd <= 0;
            e_summonOneFreeTxt.gameObject.SetActive(canUseFree);
            e_summonOneBtnTxt.gameObject.SetActive(!canUseFree);
            SummonOneConsumeObj.gameObject.SetActive(!canUseFree);
            if (!canUseFree)
            {
                long ownItem = DataCenter.BagData.GetItemNum(gachaCfg.ItemCost);
                if (ownItem >= 1)
                {
                    SummonOneConsumeObj.Refresh(gachaCfg.ItemCost, 1, true, false, false, false);
                }
                else
                {
                    SummonOneConsumeObj.Refresh(ItemConst.DiamondId, gachaCfg.ItemCost1, true, false, false, false);
                }
            }
        }

        private void RefreshTenSummonBtn()
        {
            bool isUseMoreTime = WeaponController.Instance.IsOpenMoreWeaponGaChaTime;
            int summonCount = isUseMoreTime ? 50 : 10;

            long ownItem = DataCenter.BagData.GetItemNum(gachaCfg.ItemCost);
            if (ownItem >= summonCount) // 十连抽
            {
                SummonTenConsumeObj.Refresh(gachaCfg.ItemCost, summonCount, true, false, false, false);
            }
            else
            {
                SummonTenConsumeObj.Refresh(ItemConst.DiamondId, gachaCfg.ItemCost1 * summonCount, true, false, false, false);
            }
            e_summonTenBtnTxt.text = ConfigCenter.GetGlobalString(isUseMoreTime ? GlobalLanguageId.ConfWeaponText23 : GlobalLanguageId.ConfWeaponText22);
        }

        private void RefreshNormalFreeTimes()
        {
            int freeRemainTime = 0;
            long remainCd = 0;
            if (curSummonType == SummonType.Weapon)
            {
                remainCd = weaponDataHub.GetFreeSummonRemainCd();
                freeRemainTime = weaponDataHub.GetFreeSummonRemainTimes();
            }

            if (remainCd > 0)
            {
                e_freeRemainTimeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText28, GameUtils.FormatTime(remainCd));
                return;
            }

            if (freeRemainTime > 0)
            {
                e_freeRemainTimeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText27, freeRemainTime);
                RefreshOneBtn();
                RefreshRedPoint();
                return;
            }

            e_freeRemainTimeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText28, GameUtils.FormatTime(DataCenter.DayTimeData.crossDayRefreshCd));
        }

        // 召唤
        private void Summon(SummonUseType useType, int summonTimes)
        {
            if (curSummonType == SummonType.Weapon)
            {
                ManagerCenter.UiMgr.SetClick(false, "weapon_summon_block");
                WeaponController.Instance.SendWeaponGaCha(useType, summonTimes);
            }
        }

        private void RefreshRedPoint()
        {
            long remainFreeCd = 0;
            int remainFreeCount = 0;
            int remainAdCount = 0;
            if (curSummonType == SummonType.Weapon)
            {
                remainFreeCd = DataCenter.WeaponData.GetFreeSummonRemainCd();
                remainFreeCount = DataCenter.WeaponData.GetFreeSummonRemainTimes();
                remainAdCount = DataCenter.WeaponData.GetAdSummonRemainTimes();
            }

            long ownNum = DataCenter.BagData.GetItemNum(gachaCfg.ItemCost); // 召唤道具拥有数量
            bool showBtnOneRedPoint = remainFreeCount > 0 && remainFreeCd == 0;
            bool showAdsRedPoint = remainAdCount > 0;
            bool showBtnTenRedPoint = ownNum >= 10 && !DataCenter.WeaponData.IsSeenSummonTen;
            e_oneBtnRedPointGo.SetActive(showBtnOneRedPoint);
            e_tenBtnRedPointGo.SetActive(showBtnTenRedPoint);
            e_adsBtnRedPointGo.SetActive(showAdsRedPoint);
        }


        protected override void OnAdsBtn()
        {
            int remainTimes = 0;
            if (curSummonType == SummonType.Weapon)
            {
                remainTimes = weaponDataHub.GetAdSummonRemainTimes();
            }

            if (remainTimes <= 0)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText42));
                return;
            }

            AdsController.Instance.ShowRewardAds($"WeaponSummon{curSummonType}", () =>
            {
                Summon(SummonUseType.Ad, 1);
            });
        }

        protected override void OnSummonOneBtn()
        {
            long remainCd = weaponDataHub.GetFreeSummonRemainCd();
            int remainFreeTime = weaponDataHub.GetFreeSummonRemainTimes();
            if (remainFreeTime > 0 && remainCd <= 0)
            {
                Summon(SummonUseType.Free, 1);
                return;
            }

            if (!SummonOneConsumeObj.Enough)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText40));
                return;
            }

            if (SummonOneConsumeObj.Id == ItemConst.DiamondId)
            {
                Summon(SummonUseType.Diamond, 1);
            }
            else
            {
                Summon(SummonUseType.Item, 1);
            }
        }

        protected override void OnSummonTenBtn()
        {
            if (!SummonTenConsumeObj.Enough)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText40));
                return;
            }

            bool isUseMoreTime = WeaponController.Instance.IsOpenMoreWeaponGaChaTime;
            int summonCount = isUseMoreTime ? 50 : 10;

            if (SummonTenConsumeObj.Id == ItemConst.DiamondId)
            {
                Summon(SummonUseType.Diamond, summonCount);
            }
            else
            {
                Summon(SummonUseType.Item, summonCount);
            }
        }

        protected override void OnFifitySelectBtn()
        {
            bool isUseMoreTime = WeaponController.Instance.IsOpenMoreWeaponGaChaTime;
            if (isUseMoreTime)
                DataUtils.SetLocalPrivateIntData(WeaponController.IS_OPEN_MORE_WEAPON_GACHA_TIME, 0);
            else
                DataUtils.SetLocalPrivateIntData(WeaponController.IS_OPEN_MORE_WEAPON_GACHA_TIME, 1);

            RefreshTenSummonBtn();
            RefreshRedPoint();
            RefreshFiftyMark();
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
        }

        private void HandleTimeTick()
        {
            RefreshNormalFreeTimes();
        }
    }
}

#endif  // [disabled]
