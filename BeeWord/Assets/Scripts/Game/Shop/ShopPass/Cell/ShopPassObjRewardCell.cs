using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class ShopPassObjRewardCell : ShopPassObjRewardCellBase
    {
        public UIPreRewardsObj normalRewardObj;
        public UIPreRewardsObj braveRewardObj;
        public Slider progressSlider;
        private BattlePassCfg cfg;
        private WarriorState state;
        private WarriorEntity warriorEntity;
        private Vector2 sliderOffsetMax;
        private Vector2 sliderOffsetMin;


        public override void Init()
        {
            base.Init();
            normalRewardObj.baseUI = baseUI;
            braveRewardObj.baseUI = baseUI;
            normalRewardObj.Init();
            braveRewardObj.Init();
            sliderOffsetMax = progressSlider.GetComponent<RectTransform>().offsetMax;
            sliderOffsetMin = progressSlider.GetComponent<RectTransform>().offsetMin;
        }

        public void Refresh(WarriorEntity entity, BattlePassCfg cfg, bool isCanGetLast, int idx, int total)
        {
            gameObject.GetComponent<UISortObjHelper>()?.SortObjList(baseUI.BaseCanvas.sortingOrder);
            warriorEntity = entity;
            this.cfg = cfg;
            e_receivedTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips12);

            state = entity.GetState(cfg.Id);

            if (warriorEntity.PassType == BattlePassType.Level)
            {
                e_lvTxt.text = cfg.Level.ToString();
            }
            else if (warriorEntity.PassType == BattlePassType.Chapter)
            {
                e_lvTxt.text = GameUtils.GetChapter(cfg.Level);
            }
            else if (warriorEntity.PassType == BattlePassType.Machine)
            {
                e_lvTxt.text = cfg.Level.ToString();
            }
            else if (warriorEntity.PassType == BattlePassType.Arena)
            {
                e_lvTxt.text = cfg.Level.ToString();
            }

            e_receivedGo.gameObject.SetActive(false);
            e_receiveBtn.gameObject.SetActive(true);
            switch (state)
            {
                case WarriorState.State1:
                    normalRewardObj.SetShowCellEffect(false);
                    braveRewardObj.SetShowCellEffect(false);
                    normalRewardObj.RefreshRewards(cfg.NormalReward, center: true);
                    braveRewardObj.RefreshRewards(cfg.BraveReward, center: true);
                    e_receiveBlueImg.gameObject.SetActive(true);
                    e_receiveTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPassToken10);
                    progressSlider.value = 0;
                    break;
                case WarriorState.State2:
                    normalRewardObj.SetShowCellEffect(false);
                    braveRewardObj.SetShowCellEffect(true);
                    normalRewardObj.RefreshRewards(cfg.NormalReward, center: true, select: true);
                    braveRewardObj.RefreshRewards(cfg.BraveReward, center: true);
                    e_receiveBlueImg.gameObject.SetActive(false);
                    e_receiveTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPassToken10);
                    progressSlider.value = GetProgressValue(idx, isCanGetLast);
                    break;
                case WarriorState.State3:
                    normalRewardObj.SetShowCellEffect(false);
                    braveRewardObj.SetShowCellEffect(false);
                    normalRewardObj.RefreshRewards(cfg.NormalReward, center: true, select: true);
                    braveRewardObj.RefreshRewards(cfg.BraveReward, center: true);
                    e_receiveBlueImg.gameObject.SetActive(false);
                    e_receiveTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPassToken11);
                    progressSlider.value = GetProgressValue(idx, isCanGetLast);
                    break;
                case WarriorState.State4:
                    normalRewardObj.SetShowCellEffect(true);
                    braveRewardObj.SetShowCellEffect(false);
                    normalRewardObj.RefreshRewards(cfg.NormalReward, center: true);
                    braveRewardObj.RefreshRewards(cfg.BraveReward, center: true);
                    e_receiveBlueImg.gameObject.SetActive(false);
                    e_receiveTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPassToken10);
                    progressSlider.value = GetProgressValue(idx, isCanGetLast);
                    break;
                case WarriorState.State5:
                    normalRewardObj.SetShowCellEffect(true);
                    braveRewardObj.SetShowCellEffect(true);
                    normalRewardObj.RefreshRewards(cfg.NormalReward, center: true);
                    braveRewardObj.RefreshRewards(cfg.BraveReward, center: true);
                    e_receiveBlueImg.gameObject.SetActive(false);
                    e_receiveTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPassToken10);
                    progressSlider.value = GetProgressValue(idx, isCanGetLast);
                    break;
                case WarriorState.State6:
                    normalRewardObj.SetShowCellEffect(false);
                    braveRewardObj.SetShowCellEffect(false);
                    e_receivedGo.gameObject.SetActive(true);
                    e_receiveBtn.gameObject.SetActive(false);
                    normalRewardObj.RefreshRewards(cfg.NormalReward, center: true, select: true);
                    braveRewardObj.RefreshRewards(cfg.BraveReward, center: true, select: true);
                    progressSlider.value = GetProgressValue(idx, isCanGetLast);
                    break;
            }

            var rect = progressSlider.transform as RectTransform;
            var offsetMax = sliderOffsetMax;
            var offsetMin = sliderOffsetMin;
            if (idx == 0)
            {
                offsetMax += new Vector2(0, 800);
            }
            else if(idx == total - 1)
            {
                offsetMin += new Vector2(0, 100);
            }
            rect.offsetMax = offsetMax;
            rect.offsetMin = offsetMin;
        }
        
        private float GetProgressValue(int idx, bool isCanGetLast)
        {
            if (isCanGetLast)
            {
                if (idx == 0)
                {
                    return 0.9f;
                }
                return 0.5f;
            }

            return 1f;
        }

        protected override void OnReceiveBtn()
        {
            switch (state)
            {
                case WarriorState.State1:
                    GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon6));
                    break;
                case WarriorState.State2:
                    if (!GameUtils.CanGetReward(DataUtils.ConvertRewardData(cfg.BraveReward)))
                    {
                        return;
                    }

                    ShopController.Instance.SendDrawBattlePassReward((int)warriorEntity.PassType,
                        new List<int> { cfg.Id });
                    break;
                case WarriorState.State3:
                    // 未购买就先购买战令
                    if (!warriorEntity.IsBuy)
                    {
                        PayController.Instance.Pay(warriorEntity.PayId);
                        return;
                    }

                    break;
                case WarriorState.State4:
                    if (!GameUtils.CanGetReward(DataUtils.ConvertRewardData(cfg.NormalReward)))
                    {
                        return;
                    }

                    ShopController.Instance.SendDrawBattlePassReward((int)warriorEntity.PassType,
                        new List<int> { cfg.Id });
                    break;
                case WarriorState.State5:
                    if (!GameUtils.CanGetReward(DataUtils.ConvertRewardData(cfg.NormalReward)) ||
                        !GameUtils.CanGetReward(DataUtils.ConvertRewardData(cfg.BraveReward)))
                    {
                        return;
                    }

                    ShopController.Instance.SendDrawBattlePassReward((int)warriorEntity.PassType,
                        new List<int> { cfg.Id });
                    break;
            }
        }
    }
}