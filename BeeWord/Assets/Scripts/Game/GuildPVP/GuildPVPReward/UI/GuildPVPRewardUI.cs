#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System.Collections.Generic;
using Slot.Data;

namespace Slot.Game
{
	public class GuildPVPRewardUI : GuildPVPRewardUIBase
	{
		public override bool FullScreen => false;
		private IReadOnlyList<GuildFightRankRewardCfg> RewardCfgs;
		private List<GuildFightRankRewardCfg> CurRewards;
		public UIPreRewardsObj rewardObj;

		private enum TabType
		{
			Guild,
			Single
		}

		public override void Init()
		{
			base.Init();
			if (RewardCfgs == null)
				RewardCfgs = ConfigCenter.GuildFightRankRewardCfgColl.DataItems;
			if (CurRewards == null)
				CurRewards = new List<GuildFightRankRewardCfg>();
		}
		public override void Refresh()
		{
			e_selectState.SetState("Guild");
			RefershScroll(TabType.Guild);
			RefershAllText();
		}

		private void RefershAllText()
		{
			// e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommonReward);
			// e_tipTxt.text = "";
			// e_noRankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS100);
		}

		protected override void OnCloseBtn()
		{
			CloseUI();
		}

		protected override void OnGuildBtn()
		{
			if (e_selectState.GetState() == "Guild")
				return;
			e_selectState.SetState("Guild");
			RefershScroll(TabType.Guild);
		}

		protected override void OnSingleBtn()
		{
			if (e_selectState.GetState() == "Single")
				return;
			e_selectState.SetState("Single");
			RefershScroll(TabType.Single);
		}

		private void RefershScroll(TabType tabType)
		{
			CurRewards.Clear();
			bool IsRefreshSelf = false;
			if (tabType == TabType.Guild)
			{
				int curRank = DataCenter.GuildPVPData.CurTeamRank;
				foreach(var cfg in RewardCfgs)
				{
					if (cfg.RankType == 1)
					{
						CurRewards.Add(cfg);
						if ((cfg.Num.Count == 1 && cfg.Num[0] == curRank) || (cfg.Num.Count == 2 && curRank >= cfg.Num[0] && curRank <= cfg.Num[1]))
						{
							RefershSelf(tabType, curRank, cfg);
							IsRefreshSelf = true;
						}
					}
				}
				// e_guildLineTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText42);
			}
			else
			{
				int curRank = DataCenter.GuildPVPData.CurSelfRank;
				foreach(var cfg in RewardCfgs)
				{
					if (cfg.RankType == 2)
					{
						CurRewards.Add(cfg);
						if ((cfg.Num.Count == 1 && cfg.Num[0] == curRank) || (cfg.Num.Count == 2 && curRank >= cfg.Num[0] && curRank <= cfg.Num[1]))
						{
							RefershSelf(tabType, curRank, cfg);
							IsRefreshSelf = true;
						}
					}
				}
				// e_guildLineTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMyRank1);
				
			}
			e_guildScroll.RefillCells(CurRewards.Count);
			if (!IsRefreshSelf)
			{
                e_rankNumImg.gameObject.SetActive(false);
                e_rankNumTxt.gameObject.SetActive(true);
                e_rankNumBgImg?.gameObject.SetActive(false);
				rewardObj.gameObject.SetActive(false);
				e_noRankTxt.gameObject.SetActive(true);
			}
		}

		private void RefershSelf(TabType tabType, int curRank, GuildFightRankRewardCfg cfg)
		{
			rewardObj.gameObject.SetActive(true);
			e_noRankTxt.gameObject.SetActive(false);
			if (cfg.Num.Count == 1 && cfg.Num[0] <= 3)
			{
                //var index = cfg.Num[0];
                //e_rankNumImg.gameObject.SetActive(true);
                //e_rankNumTxt.gameObject.SetActive(false);
                //e_rankNumBgImg?.gameObject.SetActive(false);
                //string spriteName = index == 1 ? "common_rank_1st" : index == 2 ? "common_rank_2nd" : "common_rank_3rd";
                //SetImageSprite(e_rankNumImg, GameConst.ImageCommonPath, spriteName);
                e_rankNumBgImg?.gameObject.SetActive(true);
                e_rankNumImg.gameObject.SetActive(false);
                e_rankNumTxt.text = curRank.ToString();
            }
			else
			{
				e_rankNumImg.gameObject.SetActive(false);
				e_rankNumTxt.gameObject.SetActive(true);
				e_rankNumBgImg?.gameObject.SetActive(true);
				e_rankNumTxt.text = curRank.ToString();
			}
			rewardObj.Init();
			rewardObj.baseUI = this;
			rewardObj.RefreshRewards(cfg.Reward);
		}

		protected override void OnGuildScrollInit(BaseCell baseCell)
		{
			var cell = baseCell as RankRewardCell;
            cell.Init();
            cell.SetParentUI(this);
		}

		protected override void OnGuildScrollRefresh(int idx, BaseCell baseCell)
		{
			var cell = baseCell as RankRewardCell;
            cell.Refresh(CurRewards[idx]);
		}
	}
}

#endif  // [disabled]
