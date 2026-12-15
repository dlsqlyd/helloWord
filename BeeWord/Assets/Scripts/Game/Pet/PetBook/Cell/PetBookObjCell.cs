using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using System.Collections.Generic;

namespace Slot.Game
{
	public class PetBookObjCell : PetBookObjCellBase
	{
        public List<PetBookObjPetObj> PetObjs;
        public UIPreRewardsObj RewardsObj;
        private PetBookEntity entity;
        private bool canReward;
        public override void Init()
        {
            base.Init();
            RewardsObj.baseUI = baseUI;
            RewardsObj.Init();

            for (int i = 0; i < PetObjs.Count; i++)
            {
                var obj = PetObjs[i];
                obj.SetBaseUI(baseUI);
                obj.Init();
            }
        }

        public void Refresh(PetBookEntity data)
        {
            entity = data;
            canReward = false;
            RefreshTitle();
            RefreshBtn();
            RefreshRewards();
            RefreshPets();
        }

        private void RefreshTitle()
        {
            string title1 = ConfigCenter.GetGlobalString(entity.Cfg.BookName);
            int unLockNum = entity.GetUnLockPetNum();
            int maxNum = entity.GetAllPetNum();
            string color = unLockNum >= maxNum ? GameConst.Green1Golor : GameConst.Red1Color;
            e_titleTxt.text = $"{title1}(<color={color}>{unLockNum}</color>/{maxNum})";
        }

        private void RefreshBtn()
        {
            bool isDraw = entity.IsDraw;
            e_rewardBtn.gameObject.SetActive(!isDraw);
            e_gotBgMaskGo.gameObject.SetActive(isDraw);
            e_gotGo.SetActive(isDraw);
            if (isDraw)
            {
                e_gotRewardTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfShopTips12);
                return;
            }
            // e_rewardBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTask9);
            canReward = entity.IsCanReward();
            e_redPointGo.SetActive(canReward);
            GameUtils.SetGrey(e_rewardBtn.transform, !canReward);
            GameUtils.SetGreyText(e_rewardBtnTxt, !canReward);
        }

        private void RefreshRewards()
        {
            RewardsObj.RefreshRewards(entity.Cfg.BookReward, entity.IsDraw, false);
        }

        private void RefreshPets()
        {
            int childCount = e_petNodeRtf.childCount;
            int dataCount = entity.Cfg.BookInclude.Count;
            for (int i = 0; i < PetObjs.Count; i++)
            {
                var obj = PetObjs[i];
                obj.gameObject.SetActive(i < dataCount);
                if (i >= dataCount) continue;
                int data = entity.Cfg.BookInclude[i];
                obj.Refresh(data);
            }
        }

        protected override void OnRewardBtn()
        {
            if (!canReward)
            {
                return;
            }

            PetController.Instance.SendReqDrawBookPet(entity.CfgId);
        }

    }
}
