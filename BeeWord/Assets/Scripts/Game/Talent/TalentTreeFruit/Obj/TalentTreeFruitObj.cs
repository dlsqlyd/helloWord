using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using SP.Base;

namespace Slot.Game
{
	public class TalentTreeFruitObj : TalentTreeFruitObjBase
	{
        public CommonConsumeObj ConsumeObj;
        private TalentDataHub dataHub => DataCenter.TalentData;
        private int index;
        private bool isTreeMax;
        private bool isFull;
        private TalentTreeObj treeObj;

        public override void Init()
        {
            base.Init();
            ConsumeObj.SetBaseUI(baseUI);
            ConsumeObj.Init();
        }

        public override void Refresh()
        {
            base.Refresh();
        }

        public void Refresh(int idx, TalentTreeObj treeObj)
        {
            index = idx;
            this.treeObj = treeObj;

            int attrId = dataHub.TreeCfg.TreeAttribute[idx];
            int maxNum = dataHub.TreeCfg.TreeGrowth[idx];
            int curNum = dataHub.GetTreeAttrCurGrowthNum(idx);

            if (idx == 0)
            {
                e_nameTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText9);
            }
            else if (idx == 1) 
            {
                e_nameTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText10);
            }
            else if (idx == 2)
            {
                e_nameTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText11);
            }

            float r = (float)curNum / maxNum;
            e_sliderImg.fillAmount = r;
            e_sliderValueTxt.text = $"{curNum}/{maxNum}";

            var attrCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
            var attrLanCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId);
            baseUI.SetImageSprite(e_attrIconImg, GameConst.IconAttributePath, attrCfg.Icon);
            e_attrNameTxt.text = attrLanCfg.AttribName;
            e_attrValueTxt.text = dataHub.TreeCfg.TreeGrowthAttri[idx].ToString();

            isTreeMax = dataHub.TreeIsMaxLevel;
            isFull = curNum >= maxNum;
            e_upgradeBtnTxt.text = null;
            ConsumeObj.gameObject.SetActive(false);
            if (isTreeMax)
            {
                GameUtils.SetGrey(e_upgradeBtn.transform, true);
                e_upgradeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText24);
                return;
            }

            if (isFull)
            {
                GameUtils.SetGrey(e_upgradeBtn.transform, true);
                e_upgradeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText12);
                return;
            }

            int cost = dataHub.GetTreeAttrUpCost(idx);
            GameUtils.SetGrey(e_upgradeBtn.transform, false);
            ConsumeObj.gameObject.SetActive(true);
            ConsumeObj.Refresh(ItemConst.TalentTreeAttrItemId, cost, true, false, false, false);
        }

        protected override void OnUpgradeBtn()
        {
            var isPlayingAnim = treeObj.IsPlayingAnim();
            if (isPlayingAnim) 
            {
                return;
            }

            if (isTreeMax)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeCode1));
                return;
            }

            if (isFull) 
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText13));
                return;
            }

            if (!ConsumeObj.Enough)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon3));
                return;
            }

            TalentController.Instance.SendUpTalentTree(index);
        }
    }
}
