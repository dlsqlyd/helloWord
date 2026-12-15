using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System;

namespace Slot.Game
{
	public class ActivitySecretSelectUI : ActivitySecretSelectUIBase
	{
		#region Field

		public override bool FullScreen => false;
		
		private ActivitySecretSelectUISelectedCell _selectedCell;

		private Image _confirmBtnImg;

		private List<List<Reward>> rewardsPool;
        private List<Reward> normalRewardsPool;
        private int curChooseIdx;
		private Action<int, int> confirmCallBack;
		private IActOptionalEntity entity;

        #endregion

        public override void Init()
		{
			base.Init();

			_confirmBtnImg = e_confirmBtn.gameObject.GetComponent<Image>();
		}

		public override void Refresh()
		{
			base.Refresh();
			e_selectedCell.SetParentUI(this);
            RefreshLanguage();

            confirmCallBack = (Action<int, int>)uiParams[1];
			entity = DataCenter.ActivitySecretData.GetOptionalEntitiy();
            curChooseIdx = entity.selectedIndex >= 0 ? entity.selectedIndex : entity.tmpSelectIdx;
            if (curChooseIdx >= entity.rewardsPoolCount) curChooseIdx = entity.rewardsPoolCount - 1;
			var e = entity as ActSecretOptionalRewardEntity;
			rewardsPool = e.rewardsPool;
			Reward reward = curChooseIdx < 0 ? null : rewardsPool[curChooseIdx][0];
            e_stoneBagScroll.RefillCells(entity.rewardsPoolCount);
            RefreshSelectedCell(null);
			RefreshConfirmBtn();
		}

		#region Method

		private void RefreshSelectedCell(Reward reward)
		{
			e_stoneDescTxt.text = "";
			e_ItemNameTxt.text = "";
			if (reward == null)
			{
				ActSecretOptionalRewardEntity entity = DataCenter.ActivitySecretData.GetOptionalEntitiy();
				reward = entity.reward;
				if (entity.bSelected)
				{
					e_selectedCell.gameObject.SetActive(true);
					e_selectedCell.Refresh(reward);
					e_NoSelected.SetActive(false);
				}
				else
				{
					e_selectedCell.gameObject.SetActive(false);
					e_NoSelected.SetActive(true);
				}
			}
			else
			{
				e_selectedCell.gameObject.SetActive(true);
				e_selectedCell.Refresh(reward);
				e_NoSelected.SetActive(false);
			}
			if (reward != null)
			{
				var itemLanCfg = ConfigCenter.ItemLanguageCfgColl.GetDataById(reward.Id);
				e_stoneDescTxt.text = itemLanCfg.Explain;
				e_ItemNameTxt.text = itemLanCfg.Name;
			}
			else
			{ 
				// e_stoneDescTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivitySelectionPackage2);
			}
        }
		
		/// <summary>
		/// 刷新多语言文本
		/// </summary>
		private void RefreshLanguage()
		{
			e_cancelBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCancel);
			e_confirmBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfOk);
		}

		private void RefreshConfirmBtn()
		{
			GameUtils.SetGrey(_confirmBtnImg, curChooseIdx < 0);
		}
		
		/// <summary>
		/// 选中奖励
		/// </summary>
		/// <param name="rewardIndex"></param>
		private void OnSelectReward(Reward reward)
		{
            RefreshSelectedCell(reward);
			RefreshConfirmBtn();
			e_stoneBagScroll.RefreshAll();
        }

		#endregion

		#region Handle

		protected override void OnStoneBagScrollInit(BaseCell baseCell)
		{
			if (!(baseCell is RewardCell rewardCell))
			{
				return;
			}
			
			rewardCell.SetParentUI(this);
			rewardCell.btn.AddClickListener(() =>
			{
				int cellIdx = rewardCell.dataIndex;
                if (cellIdx < 0 || curChooseIdx == cellIdx) return;

				Reward reward;
				if (entity is ActSecretOptionalRewardEntity)
				{
					if (cellIdx >= rewardsPool.Count || rewardsPool[cellIdx].Count == 0) return;
					reward = rewardsPool[cellIdx][0];

				}
				else
				{
					if (cellIdx >= normalRewardsPool.Count) return;
					reward = normalRewardsPool[cellIdx];
                }

                curChooseIdx = cellIdx;
                OnSelectReward(reward);
            });
		}

		protected override void OnStoneBagScrollRefresh(int idx, BaseCell baseCell)
		{
			if (!(baseCell is RewardCell rewardCell))
			{
				return;
			}

			if (idx < 0)
			{
				return;
			}

			Reward reward;
			if (entity is ActSecretOptionalRewardEntity)
			{
				if (idx >= rewardsPool.Count) return;
				var rewards = rewardsPool[idx];
				if (rewards.Count == 0) return;
				reward = rewards[0];
			}
			else
			{
                if (idx >= normalRewardsPool.Count) return;
                reward = normalRewardsPool[idx];
            }

			var isSelect = idx == curChooseIdx;
            rewardCell.Refresh(reward, isSelect);
		}

		protected override void OnCancelBtn()
		{
			CloseUI();
		}

		protected override void OnConfirmBtn()
		{
			if (curChooseIdx < 0) return;

			confirmCallBack?.Invoke(entity.pos, curChooseIdx);
			CloseUI();
		}

		protected override void OnCloseBtn()
		{
			CloseUI();
		}

		#endregion

	}
}
