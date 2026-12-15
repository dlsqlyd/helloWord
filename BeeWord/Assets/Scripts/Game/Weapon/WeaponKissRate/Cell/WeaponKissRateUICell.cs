using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using System;
using Slot.Config;

namespace Slot.Game
{
	public class WeaponKissRateUICell : WeaponKissRateUICellBase
	{
        private int weaponId;
        public override void Init()
        {
            base.Init();
        }

        public void Refresh(SummonRewardCfg rewardCfg, int curLevel, int totalWeight)
        {

            e_lineGo.SetActive(dataIndex > 0);
            weaponId = rewardCfg.Reward[0].Id;
            float weight = rewardCfg.Weight[curLevel - 1];
            var weaponCfg = ConfigCenter.WeaponCfgColl.GetDataById(weaponId);
            var weaponLanguage = ConfigCenter.WeaponLanguageCfgColl.GetDataById(weaponId);
            e_nameTxt.text = $"{ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWeaponText5, weaponCfg.Tire)} {weaponLanguage.Name}";
            float v = weight / totalWeight;
            v = v * 100.0f;
            e_rateTxt.text = $"{v:F2}%";
            baseUI.SetImageSprite(e_weaponImg, GameConst.IconWeaponPath, weaponCfg.WeaponPic);
            GameUtils.SetIconQuality(baseUI, e_qualityImg, weaponCfg.Quality);
        }

        protected override void OnIconBtn()
        {
            var weapon = DataCenter.WeaponData.GetWeapon(weaponId);
            WeaponController.Instance.OpenWeaponDetailUI(weapon, isShowFirstAttr: true, isShowLevel: false);
        }
    }
}
