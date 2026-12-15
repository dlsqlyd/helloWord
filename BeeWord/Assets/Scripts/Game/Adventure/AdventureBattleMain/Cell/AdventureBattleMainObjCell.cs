using System;
using System.Collections;
using UnityEngine;
using SP.Framework;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;

namespace Slot.Game
{
    public class AdventureBattleMainObjCell : AdventureBattleMainObjCellBase
    {
        public List<UIEffect> EquipSmallLightEffetcs;
        public List<UIEffect> MatSmallLightEffetcs;
        public CommonRewardItem2Obj RewardObj;

        /* 旧冒险装备格的刷新、长按和拖拽
        public EquipBagItemData Data { get; private set; }

        private const float LongClickTime = 0.5f;
        private Action<AdventureBattleMainObjCell> dragAction;
        private Vector2 pointerDownPosition;
        private bool longClickTriggered;
        private RewardType rewardType;

        public override void Init()
        {
            base.Init();
            RewardObj.SetBaseUI(baseUI);
            RewardObj.Init();
            RewardObj.e_btn.AddLongClickListener(OnLongClickReward, LongClickTime);
            RewardObj.e_btn.AddTouchEventListener(OnTouchReward);
            ResetDragState();
        }

        public void Refresh(EquipBagItemData equipBagItemData)
        {
            Data = equipBagItemData;
            ResetDragState();

            var rewardData = new RewardData
            {
                Type = equipBagItemData.RewardTyp,
                Count = equipBagItemData.Num
            };

            rewardType = equipBagItemData.RewardTyp;
            if (rewardType == RewardType.Item)
            {
                rewardData.Id = equipBagItemData.ItemId;
                RewardObj.Refresh(rewardData, true);
            }
            else
            {
                rewardData.Id = equipBagItemData.Equip.CfgId;
                rewardData.EquipPkId = equipBagItemData.Equip.PkId;
                RewardObj.Refresh(rewardData, false);
            }
        }

        public void SetDragClickAction(Action<AdventureBattleMainObjCell> action)
        {
            dragAction = action;
        }

        public void ShowMask()
        {
            e_maskGo.SetActive(true);
        }

        public void HideMask()
        {
            e_maskGo.SetActive(false);
        }

        public void ShowLight()
        {
            e_equipLightGo.SetActive(rewardType == RewardType.Equip);
            e_itemLightGo.SetActive(rewardType == RewardType.Item);
        }

        public void ShowSmallLight()
        {
            e_equipSmallLightGo.SetActive(rewardType == RewardType.Equip);
            e_itemSmallLightGo.SetActive(rewardType == RewardType.Item);
            int qlt = Data.Quality;
            if (rewardType == RewardType.Item)
            {
                for (int i = 0; i < MatSmallLightEffetcs.Count; i++)
                {
                    var obj = MatSmallLightEffetcs[i];
                    obj.gameObject.SetActive(qlt == i + 3);
                }
            }
            else
            {
                for (int i = 0; i < EquipSmallLightEffetcs.Count; i++)
                {
                    var obj = EquipSmallLightEffetcs[i];
                    obj.gameObject.SetActive(qlt == i + 1);
                }
            }
        }

        public void HideLight()
        {
            e_equipLightGo.SetActive(false);
            e_itemLightGo.SetActive(false);
        }

        public void HideSmallLight()
        {
            e_equipSmallLightGo.SetActive(false);
            e_itemSmallLightGo.SetActive(false);
        }

        public void SetDragSourceHidden(bool hidden)
        {
            gameObject.SetActive(!hidden);
        }

        public void ResetDragState()
        {
            longClickTriggered = false;
            RewardObj.e_btn.ClearLongClickSId();
            RewardObj.e_btn.SetTouchEnable(true);
            HideMask();
            HideLight();
            HideSmallLight();
        }

        public void NotifyDragEnded()
        {
            ResetDragState();
        }

        private void OnLongClickReward()
        {
            TryStartDrag();
        }

        private void TryStartDrag()
        {
            if (longClickTriggered || Data == null)
            {
                return;
            }

            longClickTriggered = true;
            RewardObj.e_btn.ClearLongClickSId();
            dragAction?.Invoke(this);
        }

        private void OnTouchReward(UITouchEventType eventType, float x, float y)
        {
            if (eventType == UITouchEventType.Down)
            {
                pointerDownPosition = new Vector2(x, y);
                longClickTriggered = false;
                return;
            }

            if (eventType != UITouchEventType.Drag || longClickTriggered)
            {
                return;
            }

            Vector2 delta = new Vector2(x, y) - pointerDownPosition;
            float threshold = UnityEngine.EventSystems.EventSystem.current.pixelDragThreshold;
            if (delta.sqrMagnitude > threshold * threshold) TryStartDrag();
        }
        */
    }
}
