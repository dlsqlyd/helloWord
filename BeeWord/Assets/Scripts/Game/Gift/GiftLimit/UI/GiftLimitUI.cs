using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using Slot.Data; 
using System.Collections.Generic;
namespace Slot.Game
{
	public class GiftLimitUI : GiftLimitUIBase
	{
        private List<GiftLimitEntity> giftLimits;
        private int index;
        public override void Init()
        {
            base.Init();
        }

        public override void Refresh()
        {
            giftLimits = DataCenter.GiftLimitData.GetSort();
            int pkgId = (int)uiParams[0];
            int triggerIndex = (int)uiParams[1];
            SetGiftLimitUINormalGift(pkgId, triggerIndex); 
            //定位
            for (int i = 0; i < giftLimits.Count; i++)
            {
                GiftLimitEntity giftLimit = giftLimits[i];
                if(giftLimit.Cfg.Id == pkgId)
                {
                    index = i;
                    break;
                }
            }
            RefreshBtn();
        }

        private void SetGiftLimitUINormalGift(int pkgId,int triggerIndex)
        {
            var obj = e_normalGiftObj as GiftLimitUINormalGiftObj;
            obj.RefreshContent(pkgId, triggerIndex);
            bool isRed = DataCenter.GiftLimitData.IsRed();
            e_redGo.SetActive(isRed);
        }

        private void SetGiftLimitUINormalGift(GiftLimitEntity limitEntity)
        {
            SetGiftLimitUINormalGift(limitEntity.Cfg.Id, limitEntity.Index);
        }

        public override void InitEventListener()
        {
            GameEvent.PayContainer.AddListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
        }

        public override void RemoveEventListener()
        {
            GameEvent.PayContainer.RemoveListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
        }

        private void HandleTimeTick()
        {
            //需要刷新
            bool isFinish = DataCenter.GiftLimitData.CheckTimeFinish(giftLimits);
            if(isFinish)
            {
                //时间到了并且没有礼包了
                giftLimits = DataCenter.GiftLimitData.GetSort();
                if (giftLimits.Count == 0)
                {
                    CloseUI();
                    return;
                }
                GiftLimitEntity limitEntity = giftLimits[0];
                SetGiftLimitUINormalGift(limitEntity);
            }
        }

        private void HandlePayReward(int id, Rewards rewards)
        {
            GameUtils.ShowServerRewards(rewards);
            giftLimits = DataCenter.GiftLimitData.GetSort();
            if (giftLimits.Count == 0)
            {
                CloseUI();
                return;
            } 
            index = 0;
            RefreshBtn();
            GiftLimitEntity limitEntity = giftLimits[0];
            SetGiftLimitUINormalGift(limitEntity); 
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnLeftBtn()
        {
            index--;
            if(index < 0)
                index = 0; 
            GiftLimitEntity limitEntity = giftLimits[index];
            SetGiftLimitUINormalGift(limitEntity);
            RefreshBtn();
        }

        protected override void OnRightBtn()
        {
            index++;
            if(index >= giftLimits.Count)
                index = giftLimits.Count - 1;
            GiftLimitEntity limitEntity = giftLimits[index];
            SetGiftLimitUINormalGift(limitEntity);
            RefreshBtn();
        }

        private void RefreshBtn()
        {
            if(giftLimits.Count == 1)
            {
                e_leftBtn.gameObject.SetActive(false);
                e_rightBtn.gameObject.SetActive(false);
            }
            else
            {
                if(index == 0)
                {
                    e_leftBtn.gameObject.SetActive(false);
                    e_rightBtn.gameObject.SetActive(true);
                }
                else if(index == giftLimits.Count - 1)
                {
                    e_leftBtn.gameObject.SetActive(true);
                    e_rightBtn.gameObject.SetActive(false);
                }
                else
                {
                    e_leftBtn.gameObject.SetActive(true);
                    e_rightBtn.gameObject.SetActive(true);
                }
            }
        }

    }
}
