using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class DungeonSelectUIDungeonCell : DungeonSelectUIDungeonCellBase
	{
		private DungeonDataHub dataHub => DataCenter.DungeonData;
		private DungeonCfg cfg;

		public void Refresh(DungeonCfg cfg)
		{
			this.cfg = cfg;
			SetBtn();
			e_nameTxt.text = ConfigCenter.GetGlobalString(cfg.NameDungeonStage) + " " +
							 string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, cfg.Playerlevel));
			baseUI.SetImageSprite(e_iconImg, GameConst.IconDungeonPath, this.cfg.PicDungeonStage);
		}

		protected override void OnChallengeBtn()
		{
			base.OnChallengeBtn();
			DungeonController.Instance.OpenInfoUI(cfg.Id);
		}

		protected override void OnFreeBtn()
		{
			base.OnFreeBtn();
			DungeonController.Instance.OpenInfoUI(cfg.Id);
		}

		protected override void OnBgBtn()
		{
			base.OnBgBtn();
			DungeonController.Instance.OpenInfoUI(cfg.Id);
		}

		void SetBtn()
		{
			var isLock = DataCenter.RoleData.RoleLv < cfg.Playerlevel;
			e_challengeBtn.gameObject.SetActive(!isLock);
			e_lockTxt.gameObject.SetActive(isLock);
			e_freeGo.CheckSetActive(false);
			if (cfg.MainTask != 0)
			{
				// var chapterCfg = ConfigCenter.ChapterCfgColl.GetDataById(cfg.MainTask);
				// e_lockTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquip23)
				// 	, ConfigCenter.GetGlobalString(chapterCfg.NameChapter) + "-" +
					// ConfigCenter.GetGlobalString(chapterCfg.NameLevel));
			}
			else
			{
				// e_lockTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDungeon8)
				// 	, cfg.Playerlevel);
			}
			if (isLock)
				return;
			/*dataHub.data.FreeClgTime.TryGetValue(cfg.Id, out int useTimes);
			int freeTimes = cfg.FreeTimes - useTimes;
			bool isFree = freeTimes > 0;
			e_itemImg.gameObject.SetActive(!isFree);
			e_freeGo.CheckSetActive(isFree);
			e_challengeGo.CheckSetActive(!isFree);
			if (isFree)
			{
				e_freeBtnTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDungeon1),
					freeTimes, cfg.FreeTimes);
			}
			else
			{
				var itemCfg = ConfigCenter.ItemCfgColl.GetDataById(ItemConst.DungeonItem);
				baseUI.SetImageSprite(e_itemImg, GameConst.IconItemPath, itemCfg.Icon);
				e_btnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDungeon2);
				e_itemTxt.text = GameUtils.FormatItemConsumeWithoutCur2(ItemConst.DungeonItem, cfg.Cost);
			}*/

		}

	}
}
