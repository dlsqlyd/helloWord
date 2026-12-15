using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;

namespace Slot.Game
{
	public class FossialItemObj : FossialItemObjBase
	{
        public CommonStarHObj CommonStarObj;
        private FossilEntity entity;
        private bool canClick;
        private FossilMainUIMuseumObj.TabType fromTab;
        public override void Init()
        {
            base.Init();
            CommonStarObj.SetBaseUI(baseUI);
            CommonStarObj.Init();
        }

        public void Refresh(FossilEntity entity, bool showEmptyStar = false, bool canClick = true, bool showBg = true)
        {
            fromTab = FossilMainUIMuseumObj.TabType.UpStar;
            this.entity = entity;
            bool isUnlock = entity.IsUnLock;
            e_haveGo.SetActive(showBg && isUnlock);
            e_noneGo.SetActive(showBg && !isUnlock);
            CommonStarObj.gameObject.SetActive(isUnlock);
            e_shadowGo.SetActive(!isUnlock);
            this.canClick = canClick;
            e_greyIconGo.SetActive(!isUnlock);

            long ownShadowNum = DataCenter.BagData.GetItemNum(entity.FossilCfg.ItemId);
            int needShadow = entity.FossilCfg.ItemIdCost[0]; // 第一个是合成所需
            bool isCanCombine = ownShadowNum >= needShadow;
            // e_combineTxt.text = !isUnlock && isCanCombine ? ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFossil3) : null;

            if (isUnlock)
            {
                CommonStarObj.SetStarNum(entity.Star, baseUI, showEmptyStar);
            }
            else
            {
                float r = ownShadowNum / (float)needShadow;
                r = Mathf.Clamp(r, 0, 1);
                e_sliderImg.fillAmount = r;
                e_sliderTxt.text = $"{GameUtils.Num2Str(ownShadowNum)}/{needShadow}";
            }

            if (isUnlock)
            {
                e_levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, entity.Level);
            }
            else
            {
                e_levelTxt.text = null;
            }


            int qlt = entity.FossilCfg.Qlt;
            string icon = entity.FossilCfg.Png;
            GameUtils.SetIconQuality(baseUI, e_qualityImg, qlt);
            baseUI.SetImageSprite(e_iconImg, GameConst.IconItemPath, icon);

            if (showBg)
            {
                RefreshRedPoint();
            }
            else
            {
                e_redPointGo.SetActive(false);
            }
        }

        public void SetFrom(FossilMainUIMuseumObj.TabType curTab)
        {
            fromTab = curTab;
        }

        private void RefreshRedPoint()
        {
            long ownShadowNum = DataCenter.BagData.GetItemNum(entity.FossilCfg.ItemId);
            long ownupLevelCost = DataCenter.BagData.GetItemNum(ItemConst.FossilLevelUpID);

            bool isMaxLevel = entity.IsMaxLevel;
            bool isMaxStar = entity.IsMaxStar;

            bool isCanCombine = false;
            bool isCanUpLevel = false;
            bool isCanUpStar = false;
            if (entity.IsUnLock)
            {
                if (!isMaxLevel)
                {
                    int levelUpCost = entity.GetUpLevelCost(entity.Level);
                    isCanUpLevel = ownupLevelCost >= levelUpCost;
                }

                if (!isMaxStar)
                {
                    int upStarCost = entity.GetUpStarCostShadow(entity.Star);
                    isCanUpStar = ownShadowNum >= upStarCost;
                }
            }
            else
            {
                int combineCost = entity.GetCombineCostShadow();
                isCanCombine = ownShadowNum >= combineCost;
            }

            e_redPointGo.SetActive(isCanCombine || isCanUpLevel || isCanUpStar);
        }


        protected override void OnClickBtn()
        {
            if (!canClick) return;
            FossilCultivateUI.TabType subTab = FossilCultivateUI.TabType.UpStar;
            if (fromTab == FossilMainUIMuseumObj.TabType.UpLevel)
            {
                subTab = FossilCultivateUI.TabType.UpLevel;
            }
            FossilController.Instance.OpenCultivateUI(entity, subTab);
        }

    }
}
