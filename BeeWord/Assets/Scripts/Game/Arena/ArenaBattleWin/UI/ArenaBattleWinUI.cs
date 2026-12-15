using System.Collections.Generic;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
	public class ArenaBattleWinUI : ArenaBattleWinUIBase
	{
		// public REScrollRectBase e_scroll; //root/middle/content (1)/e_scroll
		private List<RewardData> rewards;
		public CommonRewardsObj e_preRewardsObj; 
		
		public override void Init()
		{
			base.Init();
			e_preRewardsObj.SetBaseUI(this);
			e_preRewardsObj.Init();
			// e_scroll.SetOnInstantiateCellAction(OnScrollInit);
			// e_scroll.SetRefreshAction(OnScrollRefresh);
		}
		
		public override void Refresh()
		{
			bool isWin = (bool)uiParams[0];
			rewards = (List<RewardData>)uiParams[1];
			int changeScore = (int)uiParams[2];
			e_winBgGo.SetActive(isWin);
			e_failBgGo.SetActive(!isWin);
			// e_scroll.RefillCells(rewards.Count);
			e_preRewardsObj.RefreshRewards(rewards);
			RefreshLan();
			e_scoreAddTxt.text = changeScore > 0 ? string.Format("+{0}", changeScore) : changeScore.ToString();
			long curScore = DataCenter.ArenaData.RankSelfInfo.Score;
			var cfg = DataCenter.ArenaData.GetArenaScoreCfgByScore(curScore);
			e_levelNameTxt.text = ConfigCenter.ArenaScoreLanguageCfgColl.GetDataById(cfg.Id).ArenaLv;
			e_scoreTxt.text = string.Format("{0}/{1}", curScore, cfg.Score[1]);
			e_scoreImg.fillAmount = (curScore - cfg.Score[0]) * 1.0f / (cfg.Score[1] - cfg.Score[0]);
			SetImageSprite(e_levelImg, GameConst.ImageArenaPath, cfg.RankIcon);
			e_scoreAddTxt.color = isWin ? Color.yellow : new Color(0.54f, 0.71f, 0.88f, 1);
			ManagerCenter.SoundMgr.PlayEffect(isWin ? SoundEffectConst.UIBattleSuccess : SoundEffectConst.UIBattleFail);

		}

		private void RefreshLan()
		{
			e_winTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaLineWin);
			e_winTxt1.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaLineLose);
			e_winSubTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText39);
			e_closeTxt.text =  ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText37);
		}

		protected override void OnCloseBtn()
		{
			BattleController.Instance.BackMainScene(()=>
			{
                GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainUITagType.Instance, (int)InstacneType.Arena, 0);
			});
		}
		
		protected  void OnScrollInit(BaseCell baseCell)
		{
			RewardCell cell = baseCell as RewardCell;
			cell.SetParentUI(this);
			cell.InitShowTipsClickListener();
		}
		
		protected  void OnScrollRefresh(int idx, BaseCell baseCell)
		{
			RewardCell cell = baseCell as RewardCell;
			cell.Refresh(rewards[idx]);
		}
		
	}
}
