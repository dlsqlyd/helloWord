using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using System;
using Slot.Config;

namespace Slot.Game
{
	public class WeaponMainObjCell : WeaponMainObjCellBase
	{
        public RewardCell WeaponRewardCell;
        private Action<WeaponEntity> clickCallBack;
        private WeaponEntity weapon;
        public override void Init()
        {
            base.Init();
            WeaponRewardCell.SetParentUI(baseUI);
            WeaponRewardCell.btn.AddClickListener(OnClickCell);
            WeaponRewardCell.InitHoldListener();
        }

        public void InitBtnListener(Action<WeaponEntity> clickCallBack)
        {
            this.clickCallBack = clickCallBack;
        }

        public void Refresh(WeaponEntity weapon, bool select, bool isWeared)
        {
            this.weapon = weapon;
            RewardData reward = new RewardData(RewardType.Weapon, weapon.Id, weapon.Num);
            WeaponRewardCell.Refresh(reward, isWeared, false, false, true);
            bool isUnLock = weapon.IsUnLock;
            e_lockGo.SetActive(!isUnLock);
            e_wearedGo.SetActive(false);
            e_chooseGo.SetActive(select);

            int ownWeaponNum = weapon.Num;
            bool isMax = weapon.WeaponCfg.Compose == 0;
            if (isMax)
            {
                e_sliderValueTxt.text = e_sliderValueTxt.text = ownWeaponNum.ToString();
                e_sliderImg.fillAmount = ownWeaponNum == 0 ? 0 : 1;
            }
            else
            {
                float r = (float)ownWeaponNum / weapon.WeaponCfg.ComposeNum;
                if (r > 1) r = 1;
                e_sliderValueTxt.text = $"{ownWeaponNum}/{weapon.WeaponCfg.ComposeNum}";
                e_sliderImg.fillAmount = r;
            }

            bool isNewWeapon = DataCenter.WeaponData.IsNewWeapon(weapon.Id);
            e_redPointGo.SetActive(isNewWeapon);
        }

        private void OnClickCell()
        {
            DataCenter.WeaponData.RemoveNewWeaponRecord(weapon.Id);
            e_redPointGo.SetActive(false);
            clickCallBack?.Invoke(weapon);
        }

    }
}
