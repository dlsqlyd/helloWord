using UnityEngine;
using UnityEngine.UI;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;
using SP.Framework;

namespace Slot.Game
{
    public class AdventureDragEquipObj : AdventureDragEquipObjBase
    {
        // public RectTransform RectTransform => transform as RectTransform;

        public List<UIEffect> EquipSmallLightEffetcs;
        public List<UIEffect> MatSmallLightEffetcs;
        public  CommonRewardItem2Obj RewardObj;

        /* 旧冒险装备拖拽显示和反馈
        private RewardType rewardType;
        private EquipBagItemData dragData;

        public override void Init()
        {
            base.Init();
            RewardObj.SetBaseUI(baseUI);
            RewardObj.Init();
            RewardObj.SetBaseUI(baseUI);
            RewardObj.SetEnableBtn(false);

            var graphics = GetComponentsInChildren<Graphic>(true);
            for (int i = 0; i < graphics.Length; i++)
            {
                graphics[i].raycastTarget = false;
            }

            Hide();

            var sortHelper = GetComponent<UISortObjHelper>();
            sortHelper?.SortObjList(baseUI.BaseCanvas.sortingOrder);

            var canvas = GetComponent<Canvas>();
            if (canvas != null)
            {
                canvas.sortingLayerName = "SortingLayer1.5";
            }
        }

        public void Show(EquipBagItemData itemData)
        {
            dragData = itemData;

            var rewardData = new RewardData
            {
                Type = itemData.RewardTyp,
                Count = itemData.Num
            };

            rewardType = itemData.RewardTyp;

            if (rewardType == RewardType.Item)
            {
                rewardData.Id = itemData.ItemId;
                RewardObj.Refresh(rewardData, true);
            }
            else
            {
                rewardData.Id = itemData.Equip.CfgId;
                rewardData.EquipPkId = itemData.Equip.PkId;
                RewardObj.Refresh(rewardData, false);
            }
            ShowSmallLight(true);
            SetLightActive(false);
            gameObject.SetActive(true);
            transform.SetAsLastSibling();
        }

        public void Hide()
        {
            ShowSmallLight(false);
            SetLightActive(false);
            gameObject.SetActive(false);
        }

        public void ShowSmallLight(bool active)
        {
            e_itemSmallLightGo.SetActive(active && rewardType == RewardType.Item);
            e_equipSmallLightGo.SetActive(active && rewardType == RewardType.Equip);

            int qlt = dragData?.Quality ?? 0;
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

        public void SetLightActive(bool active)
        {
            e_itemLightGo.SetActive(active && rewardType == RewardType.Item);
            e_equipLightGo.SetActive(active && rewardType == RewardType.Equip);
        }
        */
    }
}