using SP.Framework;
using UnityEngine;
using TMPro;
using System;
using Slot.Config;

namespace Slot.Game
{
    public class ActivityOptionalChooseItemObj : UIObject
    {
        public RewardCell ItemCell;
        public TextMeshProUGUI ItemName;
        public GameObject EmptyNode;
        public GameObject SelectMark;
        public UIClickEvent Btn;

        public bool Selected { get; private set; }

        private int index;
        private Action<int> clickCallback;

        public override void Init()
        {
            Btn.AddClickListener(OnClickSelect);
            ItemCell.SetParentUI(baseUI);
        }

        public void InitClickCallBack(int idx, Action<int> callback)
        {
            index = idx;
            clickCallback = callback;
        }

        public void Refresh(bool select)
        {
            Selected = select;
            SelectMark.SetActive(select);
        }

        public void UpdateItem(Reward reward)
        {
            bool bShowReward = reward != null;
            EmptyNode.SetActive(!bShowReward);
            ItemName.gameObject.SetActive(bShowReward);
            ItemCell.gameObject.SetActive(bShowReward);
            if (bShowReward)
            {
                ItemCell.Refresh(reward);
                ItemName.text = GameUtils.GetRewardName(reward.Id, reward.Type);
                ItemCfg itemCfg = ConfigCenter.ItemCfgColl.GetDataById(reward.Id);
                GameUtils.SetTmpTextQltColor(ItemName, itemCfg.Qlt);
            }
        }

        private void OnClickSelect()
        {
            if (Selected) return;
            clickCallback?.Invoke(index);
        }
    }
}