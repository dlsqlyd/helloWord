using SP.Framework;
using Slot.Config;
using Slot.Data;
using SP.Base;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

namespace Slot.Game
{
    public class ActivityshadowEventBoxObj : ActivityshadowEventBoxObjBase
    {
        public Transform minRewardsNode;
        private Image itemIcon;
        private ActivityShadowDataHub dataHub => DataCenter.ActivityShadowData;
        private readonly int cost_item_num = 1; // 每次消耗道具数量
        private ActivityShadowEventBoxCfg boxCfg;
        private int cfgIndex;
        private List<Reward> Rewards;

        private List<ActivityshadowEventBoxObjRewardCell> minCellList;

        public override void Init()
        {
            base.Init();
            itemIcon = e_itemIconBtn.GetComponent<Image>();

            minCellList = new List<ActivityshadowEventBoxObjRewardCell>();
            for (int i = 0; i < minRewardsNode.childCount; i++)
            {
                var cell = minRewardsNode.GetChild(i).GetComponentStrict<ActivityshadowEventBoxObjRewardCell>();
                cell.Init();
                cell.SetParentUI(baseUI);
                minCellList.Add(cell);
            }
        }

        public void InitData(ActivityShadowEventBoxCfg cfg, int idx)
        {
            boxCfg = cfg;
            cfgIndex = idx;
        }

        public override void Refresh()
        {
            // string titleLanguageId = cfgIndex == 0 ? GlobalLanguageId.ConfActivityShadow_Tips37 : GlobalLanguageId.ConfActivityShadow_Tips38;
            // e_boxTitleTxt.text = ConfigCenter.GetGlobalString(titleLanguageId);
            RefreshContent();
            Rewards = new List<Reward>();
            var cfg = ConfigCenter.ActivityShadowMapCfgColl.GetDataById(DataCenter.ActivityShadowData.Floor);
            if (cfg != null)
            {
                if (cfgIndex == 0)
                {
                    for (int i = 0; i <  cfg.Box1Reward.Count; i++)
                    { 
                        Rewards.Add(cfg.Box1Reward[i]);
                    }
                }
                else
                {
                    for (int i = 0; i <  cfg.Box2Reward.Count; i++)
                    { 
                        Rewards.Add(cfg.Box2Reward[i]);
                    }
                }
            }
            for (int i = 0; i < boxCfg.Reward.Count; i++)
            { 
                Rewards.Add(boxCfg.Reward[i]);
            }


            int dataCount = Rewards.Count;
            minRewardsNode.gameObject.SetActive(dataCount <= 4);
            e_rewardScroll.gameObject.SetActive(dataCount > 4);
            if (dataCount > 4)
            {
                e_rewardScroll.RefillCells(dataCount);
            }
            else
            {
                RefreshMinRewardsNode(dataCount);
            }
        }

        public override void RefreshContent()
        {
            int remainNum = GetRemainNum();
            // e_curBoxNumTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips18, remainNum);
            // e_openTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips19);

            long curNum = DataCenter.BagData.GetItemNum(boxCfg.Item);
            e_itemNumTxt.text = $"{GameUtils.Num2Str(curNum)}/{cost_item_num}";

            var itemCfg = ConfigCenter.ItemCfgColl.GetDataById(boxCfg.Item);
            baseUI.SetImageSprite(itemIcon, GameConst.IconItemPath, itemCfg.Icon);

            bool bItemEnough = curNum >= cost_item_num;
            // GameUtils.SetGrey(e_openImg.transform, remainNum <= 0 || !bItemEnough);
            GameUtils.SetGreyText(e_openTxt, remainNum <= 0 || !bItemEnough);

            e_rpGo.SetActive(bItemEnough && remainNum > 0);
        }

        protected override void OnRewardScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ActivityshadowEventBoxObjRewardCell;
            cell.Init();
            cell.SetParentUI(baseUI);
        }

        protected override void OnRewardScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as ActivityshadowEventBoxObjRewardCell;
            var rewards = Rewards;
            if (idx >= rewards.Count)
            {
                cell.gameObject.SetActive(false);
                return;
            }

            cell.gameObject.SetActive(true);
            cell.Refresh(rewards[idx]);
        }

        private void RefreshMinRewardsNode(int count)
        {
            for (int i = 0; i < minCellList.Count; i++)
            {
                var cell = minCellList[i];
                OnRewardScrollRefresh(i, cell);
            }
        }

        private int GetRemainNum()
        {
            var boxes = dataHub.BoxIdList.FindAll(b => b == boxCfg.Id);
            return boxes.Count;
        }

        protected override void OnItemIconBtn()
        {
            CommonPopUIController.Instance.OpenIconTips(e_itemIconBtn.GetComponent<Transform>().position, boxCfg.Item);
        }

        protected override void OnOpenBtn()
        {
            int remainNum = GetRemainNum();
            if (remainNum <= 0)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips46));
                return;
            }

            long curNum = DataCenter.BagData.GetItemNum(boxCfg.Item);
            if (curNum < cost_item_num)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon3));
                return;
            }

            int boxIndex = dataHub.BoxIdList.FindIndex(b => b == boxCfg.Id);
            if (boxIndex < 0)
            {
                RELog.LogError($"get box index was rong, please check <color=red>ActivityShadowDataHub.BoxIdList</color>, and boxCfgId = {boxCfg.Id}");
                return;
            }

            ActivityShadowController.Instance.SendOpenFolderBox(dataHub.ActId, boxIndex);
        }

        public override void InitEventListener()
        {
            DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemChanged);
        }

        public override void RemoveEventListener()
        {
            DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemChanged);
        }

        private void HandleItemChanged(int id)
        {
            if (id == ItemConst.ShadowChestID || id == ItemConst.ShadowBoxID)
            {
                int remainNum = GetRemainNum();
                long curNum = DataCenter.BagData.GetItemNum(boxCfg.Item);
                bool bItemEnough = curNum >= cost_item_num;
                e_rpGo.SetActive(bItemEnough && remainNum > 0);
            }
        }
    }
}