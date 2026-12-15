using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using System;
using Slot.Config;
using System.Collections.Generic;

namespace Slot.Game
{
    public class FashionUICell : FashionUICellBase
    {
        private FashionDataHub dataHub => DataCenter.FashionData;
        private int fashionCfgId;

        public override void Init()
        {
            base.Init();
        }

        public void Refresh(EquipResourceCfg cfg, bool select)
        {
            bool isEmptyCell = cfg == null;
            fashionCfgId = cfg?.Id ?? 0;
            e_noneGo.SetActive(isEmptyCell);
            e_selectMarkGo.SetActive(select);

            if (isEmptyCell)
            {
                e_iconImg.gameObject.SetActive(false);
                e_lockGo.SetActive(false);
                e_canRewardGo.SetActive(false);
                e_choosedGo.SetActive(false);
            }
            else
            {
                int part = cfg.EquipPart;
                e_iconImg.transform.localScale = part == (int)EquipParts.Weapon ? new Vector3(0.8f, 0.8f, 0.8f) : Vector3.one;

                bool isUnLock = dataHub.IsFashionUnLock(fashionCfgId);
                bool isWear = dataHub.IsFashionWear(part, fashionCfgId);
                bool isRewarded = dataHub.IsFashionRewarded(fashionCfgId);
                e_iconImg.gameObject.SetActive(true);
                e_lockGo.SetActive(!isUnLock);
                e_choosedGo.SetActive(isWear);
                baseUI.SetImageSprite(e_iconImg, GameConst.IconEquipPath, cfg.EquipIcon);
                e_canRewardGo.SetActive(isUnLock && !isRewarded);
            }
        }

        public void OnClickCallback()
        {
            var entity = dataHub.GetUnLockFashionEntity(fashionCfgId);
            if (entity == null) return;

            bool isNew = entity.IsNewFashion();
            if (isNew)
            {
                //int triggerID = (int)RPTrigerId.FashionNewBegin + entity.Part;
                //DataCenter.RedPointData.RemoveTriggerId((RPTrigerId)triggerID);
                entity.SetNewFashion(false);
            }

            List<int> canRewardFashionIds = dataHub.GetAllCanRewardFashions(entity.Part);
            if (canRewardFashionIds.Count > 0)
            {
                FashionController.Instance.SendReqDressFirstReward(canRewardFashionIds);
            }
        }

    }
}
