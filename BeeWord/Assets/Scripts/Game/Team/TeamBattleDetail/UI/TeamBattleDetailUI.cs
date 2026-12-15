using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TeamBattleDetailUI : TeamBattleDetailUIBase
	{
		public override void Refresh()
		{
			//base.Refresh();
			//e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss32);
			//var cfg = ConfigCenter.RuinBossCfgColl.GetDataById(DataCenter.worldBossData.lastBattleId);
			//var monsterId = ConfigCenter.RuinBossMonsterCfgColl.GetDataById(cfg.Monster[0][0]).MonsterId[0];
			//var monsterLanCfg = ConfigCenter.MonsterLanguageCfgColl.GetDataById(monsterId);
			//e_detailTitleTxt.text = ConfigCenter.GetGlobalString(cfg.NameRuinBossChapter) + "-" + monsterLanCfg.Name;
		}

		protected override void OnCloseBtn()
		{
			base.OnCloseBtn();
			CloseUI();
		}

		protected override void OnTeamScrollRefresh(int idx, BaseCell baseCell)
		{
			base.OnTeamScrollRefresh(idx, baseCell);
			var cell = baseCell as TeamBattleDetailUITeamCell;
			cell.Refresh();
		}
	}
}
