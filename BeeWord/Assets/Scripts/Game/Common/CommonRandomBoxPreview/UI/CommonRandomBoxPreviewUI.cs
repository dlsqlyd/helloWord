#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System.Collections.Generic;

namespace Slot.Game
{
	public class CommonRandomBoxPreviewUI : CommonRandomBoxPreviewUIBase
	{
        public override bool FullScreen => false;
        private int boxItemId;
        private List<RandomReward> rewards;
        private int curSelectIdx;
        public override void Init()
        {
            base.Init();
        }

        public override void Refresh()
        {
            RefreshTexts();
            boxItemId = (int)uiParams[0];
            curSelectIdx = 0;
            var boxItemCfg = ConfigCenter.ItemCfgColl.GetDataById(boxItemId);
            var boxItemLanguageCfg = ConfigCenter.ItemLanguageCfgColl.GetDataById(boxItemId);
            string boxName = GameUtils.GetQualityColorTxt(boxItemLanguageCfg.Name, boxItemCfg.Qlt);
            e_titleTxt.text = boxName;

            var randomChestCfg = ConfigCenter.RandomChestCfgColl.GetDataById(boxItemCfg.RandomChest);
            rewards = randomChestCfg.RandomReward;
            e_scroll.RefillCells(rewards.Count);

            SelectReward(0);
        }

        private void RefreshTexts()
        {
            e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRandomChest1);
        }

        private void SelectReward(int idx)
        {
            curSelectIdx = idx;
            var randomReward = rewards[idx];
            RefreshSelectReward(randomReward);
        }

        private void RefreshSelectReward(RandomReward randomReward)
        {
            int rewardId = randomReward.Id;
            int rewardType = randomReward.Type;
            e_skillQualityImg.gameObject.SetActive(false);
            e_itemQualityImg.gameObject.SetActive(false);
            if (rewardType == (int)RewardType.Skill)
            {
                e_skillQualityImg.gameObject.SetActive(true);
                var skillGrowCfg = ConfigCenter.SkillGrowCfgColl.GetDataById(rewardId);
                var skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(skillGrowCfg.Skill1, 1);
                var skillLanguage = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id);
                GameUtils.SetSkillQuality(this, e_skillQualityImg, skillGrowCfg.Qlt);
                SetImageSprite(e_skillIconImg, GameConst.IconSkillPath, skillCfg.SkillIcon);
                e_itemNameTxt.text = skillLanguage.SkillName;
                e_itemDescTxt.text = skillLanguage.SkillDescription;
            }
            else
            {
                e_itemQualityImg.gameObject.SetActive(true);
                var itemCfg = ConfigCenter.ItemCfgColl.GetDataById(randomReward.Id);
                GameUtils.SetIconQuality(this, e_itemQualityImg, itemCfg.Qlt);
                SetImageSprite(e_itemIconImg, GameConst.IconItemPath, itemCfg.Icon);
                var itemLanguageCfg = ConfigCenter.ItemLanguageCfgColl.GetDataById(randomReward.Id);
                string itemName = GameUtils.GetQualityColorTxt(itemLanguageCfg.Name, itemCfg.Qlt);
                e_itemNameTxt.text = itemName;
                e_itemDescTxt.text = itemLanguageCfg.Explain;
            }
        }

        protected override void OnScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as RewardCell;
            cell.SetParentUI(this);
            cell.btn.AddClickListener(() =>
            {
                int idx = baseCell.dataIndex;
                SelectReward(idx);
                e_scroll.RefreshAll();
            });
        }

        protected override void OnScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as RewardCell;
            var randomReward = rewards[idx];
            cell.Refresh(randomReward);
            cell.ShowInselectObj(curSelectIdx == idx);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

    }
}

#endif  // [disabled]
