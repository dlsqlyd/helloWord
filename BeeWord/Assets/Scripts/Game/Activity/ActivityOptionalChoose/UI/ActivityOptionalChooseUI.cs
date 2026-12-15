using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;
using Qd.Proto;
using Google.Protobuf;
namespace Slot.Game
{
	public class ActivityOptionalChooseUI : ActivityOptionalChooseUIBase
	{
        public override bool FullScreen => false;
        public ActivityOptionalChooseItemObj ItemObjOne;
        public ActivityOptionalChooseItemObj ItemObjTwo;
        public ActivityOptionalChooseItemObj ItemObjThree;
        public REScrollRectGrid ScrollGrid;
        //
        private List<ActivityOptionalChooseItemObj> itemObjs;
        private int pkgId;

        private int curSelectItemIdx;
        private List<ActOptionalRewardEntity> rewardEntities;
        private ActOptionalRewardEntity curRewardEntity;

        private RewardCell lastSelectRewardCell;
        private Dictionary<int, int> dicChooseIndex;
        private ActivityType activityType;
        public override void Init()
        {
            base.Init();
            ScrollGrid.SetOnInstantiateCellAction(OnInstantiateGrid);
            ScrollGrid.SetRefreshAction(OnRefreshGrid);
            itemObjs = new List<ActivityOptionalChooseItemObj>
            {
                ItemObjOne,
                ItemObjTwo,
                ItemObjThree
            };

            for (int i = 0; i < itemObjs.Count; i++)
            {
                itemObjs[i].InitClickCallBack(i, OnTopItemClickCallBack);
            }

            dicChooseIndex = new Dictionary<int, int>();
        }

        public override void Refresh()
        {
            activityType = (ActivityType)uiParams[0];
            pkgId = (int)uiParams[1];
            rewardEntities = (List<ActOptionalRewardEntity>)uiParams[2];
            int selectIdx = (int)uiParams[3];
            dicChooseIndex.Clear();
            RefreshTexts();
            for (int i = 0; i < rewardEntities.Count; i++)
            {
                var entity = rewardEntities[i];
                if (entity.ChoosedIndex >= 0) 
                    SelectReward(entity.GroupIndex, entity.ChoosedIndex);
            }
            SetSelectIndex(selectIdx);
            RefreshBtns();
        }

        private void OnInstantiateGrid(BaseCell baseCell)
        {
            RewardCell cell = baseCell as RewardCell;
            cell.SetParentUI(this);
            cell.InitShowTipsClickListener();

            cell.btn.AddClickListener(() =>
            {
                if (lastSelectRewardCell == cell) 
                    return;
                cell.ShowInselectObj(true);
                lastSelectRewardCell?.ShowInselectObj(false);
                lastSelectRewardCell = cell;

                if (curRewardEntity?.Rewards == null || curRewardEntity.Rewards.Count == 0) 
                    return;

                int rewardCount = curRewardEntity.Rewards.Count;
                int idx = cell.dataIndex >= rewardCount ? rewardCount - 1 : cell.dataIndex;
                SelectReward(curSelectItemIdx, idx);
                RefreshBtns();
                var reward = curRewardEntity.Rewards[idx];
                RefreshCurItemInfo(reward);
            });
        }

        private void OnRefreshGrid(int dataIndex, BaseCell baseCell)
        {
            RewardCell cell = baseCell as RewardCell;
            int index = dataIndex >= curRewardEntity.Rewards.Count ? curRewardEntity.Rewards.Count - 1 : dataIndex;
            var reward = curRewardEntity.Rewards[index];
            cell.Refresh(reward, curRewardEntity.ChoosedIndex == index);
        }

        private void RefreshTexts()
        {
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips32);
            // e_cancelBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCancel);
            // e_confirmBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfOk);
            // e_nextBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivitySelectionPackage4);
        }

        private void RefreshBtns()
        {
            int chooseCount = dicChooseIndex.Count;
            int rewardCount = rewardEntities.Count;

            e_nextBtn.gameObject.SetActive(rewardCount > 1 && chooseCount < rewardCount);
            e_confirmBtn.gameObject.SetActive(rewardCount == 1 || chooseCount >= rewardCount);
        }

        private void SelectReward(int groupIdx, int selectIdx)
        {
            if (dicChooseIndex.ContainsKey(groupIdx)) 
                dicChooseIndex[groupIdx] = selectIdx;
            else 
                dicChooseIndex.Add(groupIdx, selectIdx);
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSelectActChoiceGift, HandleSelectActChoiceGift);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspActRelayPkgSelect, HandleRspActRelayPkgSelect);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSelectActChoiceGift, HandleSelectActChoiceGift);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspActRelayPkgSelect, HandleRspActRelayPkgSelect);
        }

        private void HandleSelectActChoiceGift(IMessage message)
        {
            var data = message as RspSelectActChoiceGift;
            if (data.Status == 0)
            {
                OnClickClose();
            }
        }

        private void HandleRspActRelayPkgSelect(IMessage message)
        {
            var data = message as RspActRelayPkgSelect;
            if (data.Status == 0)
            {
                OnClickClose();
            }
        }

        private void OnClickClose()
        {
            dicChooseIndex.Clear();
            CloseUI();
        }

        private void OnTopItemClickCallBack(int idx)
        {
            SetSelectIndex(idx);
        }

        private void SetSelectIndex(int idx)
        {
            int totalCount = rewardEntities.Count;
            if (idx >= totalCount) idx = 0;
            if (idx < 0) idx = totalCount - 1;

            curSelectItemIdx = idx;
            curRewardEntity = rewardEntities[curSelectItemIdx];
            RefreshItemObjs();
            ScrollGrid.RefillCells(curRewardEntity.Rewards.Count);
        }

        private void RefreshItemObjs()
        {
            if (lastSelectRewardCell)
            {
                lastSelectRewardCell.ShowInselectObj(false);
                lastSelectRewardCell = null;
            }

            int count = rewardEntities.Count;
            for (int i = 0; i < itemObjs.Count; i++)
            {
                var obj = itemObjs[i];
                bool bShow = i < count;
                obj.gameObject.SetActive(bShow);
                if (!bShow) continue;

                bool bCurItem = curSelectItemIdx == i;

                bool haveReward = dicChooseIndex.TryGetValue(i, out int idx);
                Reward reward = haveReward ? rewardEntities[i].Rewards[idx] : null;
                obj.Refresh(bCurItem);

                if (bCurItem)
                {
                    RefreshCurItemInfo(reward);
                }
                else
                {
                    obj.UpdateItem(reward);
                }
            }
        }

        private void RefreshCurItemInfo(Reward reward)
        {
            var curItemObj = itemObjs[curSelectItemIdx];
            if (!curItemObj) return;
            curItemObj.UpdateItem(reward);

            // if (reward != null) 
            //     e_descTxt.text = GameUtils.GetRewardDesc(reward);
            // else 
            //     e_descTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivitySelectionPackage2);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnCancelBtn()
        {
            OnClickClose();
        }

        protected override void OnConfirmBtn()
        {
            if (dicChooseIndex.Count != rewardEntities.Count)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivitySelectionPackage2));
                return;
            }

            //if (activityType == ActivityType.Relay)
            //{
            //    ActivityController.Instance.SendActRelayPkgSelect(DataCenter.ActivityRelayData.ActId, pkgId, dicChooseIndex);
            //}
            //else 
            if (activityType == ActivityType.Optional)
            {
                ActivityController.Instance.SendOptionalSelectActChoiceGift(DataCenter.ActivityOptionalData.ActId, pkgId, dicChooseIndex);
            }
        }

        protected override void OnNextBtn()
        {
            int idx = curSelectItemIdx + 1;
            SetSelectIndex(idx);
        }
    }
}
