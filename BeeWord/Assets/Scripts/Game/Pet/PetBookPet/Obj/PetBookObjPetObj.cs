using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Spine.Unity;
using System.Collections.Generic;

namespace Slot.Game
{
	public class PetBookObjPetObj : PetBookObjPetObjBase
	{
        private PetEntity petEntity;
        private Vector3 spineOriginPos;
        private Dictionary<int, GameObject> cacheGoDic;

        public override void Init()
        {
            base.Init();
            cacheGoDic = new Dictionary<int, GameObject>();
            spineOriginPos = e_spineRtf.localPosition;
        }

        public void Refresh(int petCfgId)
        {
            petEntity = DataCenter.PetData.GetPet(petCfgId);
            RefreshName();
            RefreshSpine();
        }

        private void RefreshName()
        {
            GameUtils.SetTmpTextQltColor(e_petNameTxt, petEntity.PartnerCfg.Qlt);
        }

        private void RefreshSpine()
        {
            //if (petEntity.PartnerCfg.ModelCoordinate == null)
            //    e_spineRtf.localPosition = spineOriginPos;
            //else
            //    e_spineRtf.localPosition = new Vector2(petEntity.PartnerCfg.ModelCoordinate[0], spineOriginPos.y + petEntity.PartnerCfg.ModelCoordinate[1]);
            string model = petEntity.PartnerCfg.Model;
            LoadPetSpine(model);
        }

        private void LoadPetSpine(string model)
        {
            HideCachePetObject(model);

            if (cacheGoDic.TryGetValue(petEntity.CfgId, out var cachePet) && cachePet != null)
            {
                cachePet.SetActive(true);
                SetSpineColor(cachePet);
                return;
            }

            int petId = petEntity.CfgId;
            string uipath = string.Format(GameConst.PartnerUISpinesPath, model);
            baseUI.LoadAssetAsync<GameObject>(uipath, (obj) =>
            {
                HideCachePetObject(model);
                var petSpineGo = Instantiate(obj, e_spineRtf, false);
                petSpineGo.name = model;
                petSpineGo.SetActive(true);
                cacheGoDic[petId] = petSpineGo;
                SetSpineColor(petSpineGo);
            });
        }

        private void SetSpineColor(GameObject petGameObject)
        {
            bool isUnLock = petEntity.IsUnlock();
            SkeletonGraphic skeletonGraphic = petGameObject.GetComponentInChildren<SkeletonGraphic>();
            skeletonGraphic.color = isUnLock ? Color.white : Color.grey;
        }

        private void HideCachePetObject(string model)
        {
            for (int i = 0; i < e_spineRtf.childCount; i++)
            {
                var child = e_spineRtf.GetChild(i);
                child.gameObject.SetActive(false);
            }
        }

        protected override void OnPetBtn()
        {
            if (!petEntity.IsUnlock())
            {
                RoleInfoController.Instance.OpenActPetDetailUI(petEntity.CfgId);
                return;
            }

            int slotIndex = -1;
            for (int i = 0; i < 2; i++)
            {
                var pet = DataCenter.PetData.GetCarryPetBySlot(i);
                if (pet == null) continue;
                if (pet == petEntity)
                {
                    slotIndex = i;
                    break;
                }
            }

            RoleInfoController.Instance.OpenPlayerPetDetailUI(petEntity, slotIndex);
        }
    }
}
