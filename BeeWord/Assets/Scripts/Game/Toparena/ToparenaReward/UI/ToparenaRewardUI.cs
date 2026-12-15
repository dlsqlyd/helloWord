using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using Qd.Proto;

namespace Slot.Game
{
	public class ToparenaRewardUI : ToparenaRewardUIBase
	{
		public GameObject selfObj;
		public UIPreRewardsObj rewardObj;
		private ToparenaRewadType curUIType;

		public override void Init()
		{
			base.Init();
			rewardObj.baseUI = this;
            rewardObj.Init();
		}

		public override void Refresh()
		{
			curUIType = (ToparenaRewadType)uiParams[0];
			RefreshLan();
			if (curUIType == ToparenaRewadType.Daily)
				refreshDailyReward();
			else
				refreshSeasonReward();
			RefreshSelf();
		}

		private void RefreshSelf()
		{
			selfObj.SetActive(true);
			Vector2 tempSize = e_rewardScroll.GetComponent<RectTransform>().sizeDelta;
            e_rewardScroll.GetComponent<RectTransform>().sizeDelta = new Vector2(tempSize.x, 900);
			if (curUIType == ToparenaRewadType.Daily)
			{
				e_rankIconImg.gameObject.SetActive(false);
				e_rankNumBgImg.gameObject.SetActive(true);
				int curIndex = DataCenter.ToparenaData.GetTrialRankSelfIndex();
				curIndex = curIndex <= 0 ? 9999 : curIndex;
				// e_rankNumTxt.text = curIndex == 9999 ? ConfigCenter.GetGlobalString(GlobalLanguageId.TopArena_Tips_4) : curIndex.ToString();
				TopArenaRewardDailyCfg cfg = null;
				var list = ConfigCenter.TopArenaRewardDailyCfgColl.DataItems;
				for (int i = 0; i < list.Count; i++)
				{
					if (list[i].Rank.Count == 1 && list[i].Rank[0] == curIndex)
					{
						cfg = list[i];
						break;
					}
					else if (list[i].Rank.Count == 2 && list[i].Rank[0] <= curIndex && list[i].Rank[1] >= curIndex)
					{
						cfg = list[i];
						break;
					}
				}

				// Debug.LogError("curIndex = " + curIndex);	
				rewardObj.RefreshRewards(cfg.Rewards);
			}
			else
			{
				if (DataCenter.ToparenaData.CurState == TopArenaState.Tasgroup)
				{
					selfObj.SetActive(false);
					e_rewardScroll.GetComponent<RectTransform>().sizeDelta = new Vector2(tempSize.x, 1200);
					return;
				}
				e_rankIconImg.gameObject.SetActive(true);
				e_rankNumBgImg.gameObject.SetActive(false);
				int rank = DataCenter.ToparenaData.GetSelfBestRank();
				e_rankIconTxt.text = ToparenaController.Instance.GetRankName(rank);
				var list = ConfigCenter.TopArenaRewardSeasonCfgColl.DataItems;
				if (DataCenter.ToparenaData.GetTrialRankSelfIndex() <= 0)
				{				
					SetImageSprite(e_rankIconImg, GameConst.ImageTopArena, "arena_rank_join");	
					rewardObj.RefreshRewards(list[list.Count - 1].Rewards);
				}
				else
				{
					SetImageSprite(e_rankIconImg, GameConst.ImageTopArena, ToparenaController.Instance.GetRankIcon(rank));
					TopArenaRewardSeasonCfg cfg = list[list.Count - 1];
					for (int i = 0; i < list.Count; i++)
					{
						if (list[i].Rank.Count == 1 && list[i].Rank[0] == rank)
						{
							cfg = list[i];
							break;
						}
						else if (list[i].Rank.Count == 2 && list[i].Rank[0] <= rank && list[i].Rank[1] >= rank)
						{
							cfg = list[i];
							break;
						}
					}
					rewardObj.RefreshRewards(cfg.Rewards);
				}
			}
		}

		private void RefreshLan()
		{
			// e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommonReward);
			// e_lineTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMyRank1);
			// e_noRankTxt.text = "";
			// e_tipTxt.text = "";
			// if (curUIType == ToparenaRewadType.Daily)
			// 	e_tipTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.TopArena_Tips_13);
			// else if (curUIType == ToparenaRewadType.Season)
            //     e_tipTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.TopArena_Tips_25);

        }

		private void refreshDailyReward()
		{
			var list = ConfigCenter.TopArenaRewardDailyCfgColl.DataItems;
			e_rewardScroll.RefillCells(list.Count);
		}

		private void refreshSeasonReward()
		{
			var list = ConfigCenter.TopArenaRewardSeasonCfgColl.DataItems;
			e_rewardScroll.RefillCells(list.Count);
		}

		protected override void OnCloseBtn()
		{
			CloseUI();
		}

        protected override void OnRewardScrollInit(BaseCell baseCell)
		{
			var cell = baseCell as RankRewardCell;
			cell.Init();
			cell.SetParentUI(this);
		}

		protected override void OnRewardScrollRefresh(int idx, BaseCell baseCell)
		{
			var cell = baseCell as RankRewardCell;
			if (curUIType == ToparenaRewadType.Daily)
			{
				var list = ConfigCenter.TopArenaRewardDailyCfgColl.DataItems;
				cell.Refresh(list[idx]);
			}
			else
			{ 
				var list = ConfigCenter.TopArenaRewardSeasonCfgColl.DataItems;
				cell.Refresh(list[idx]);
			}
		}

	}
}
