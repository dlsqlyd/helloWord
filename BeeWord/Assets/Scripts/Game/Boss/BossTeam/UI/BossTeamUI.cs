using System.Collections;
using System.Collections.Generic;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class BossTeamUI : BossTeamUIBase
	{
		private bool isAssistMode = false;
		private RuinBossCfg bossCfg;
		// private RepeatedField<WorldBossTeamInfo> teamInfos;
		public Image e_itemImg;
		public Image e_item2Img;

		public override void Refresh()
		{
			//base.Refresh();
			//e_refreshBtn.gameObject.SetActive(true);
			//e_refreshTxt.transform.parent.gameObject.SetActive(false);
			//bossCfg = ConfigCenter.RuinBossCfgColl.GetDataById((int)uiParams[0]);
			//WorldBossController.Instance.SendGetTeamL(bossCfg.Type);
			//isAssistMode = false;
			//SetToggle();
		}

		void RefreshContent()
		{
			SetTxt();
			SetBtn();
			ShowBg();
		}

		protected override void OnItemBtn()
		{
			CommonPopUIController.Instance.OpenIconTips(e_itemImg.transform.position, ItemConst.BossChallengeItem);
		}

		protected override void OnItem2Btn()
		{
			CommonPopUIController.Instance.OpenIconTips(e_item2Img.transform.position, ItemConst.BossChallengeItem);
		}

		protected override void OnRefreshBtn()
		{
		
		}

		IEnumerator CountDown()
		{
			for (int i = 0; i < 3; i++)
			{
				e_refreshTxt.text = (3 - i).ToString();
				yield return new WaitForSeconds(1);
			}
			e_refreshBtn.gameObject.SetActive(true);
			e_refreshTxt.transform.parent.gameObject.SetActive(false);
		}

		void ShowBg()
		{
			string imgPath = string.Format(GameConst.LevelBattleBgSpriteName, bossCfg.Monsterbg);
			LoadAssetAsync<Sprite>(imgPath, (sprite =>
			{
				e_bgImg.sprite = sprite;
			}));
		}
		void SetTxt()
		{
			// e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss6);
			// e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss8);
			// e_toggleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss7);
			// e_btnPrivateChallengeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss11);
			// e_btnPublicTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss12);
			// e_joinPriviteTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss13);
			// e_noTeamTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss45);
			// e_itemTxt.text = GameUtils.FormatItemConsume(ItemConst.BossChallengeItem, bossCfg.Cost);
			e_item2Txt.text = e_itemTxt.text;
		}

		private void SetBtn()
		{
			var itemCfg = ConfigCenter.ItemCfgColl.GetDataById(ItemConst.BossChallengeItem);
			SetImageSprite(e_itemImg, GameConst.IconItemPath, itemCfg.Icon);
			SetImageSprite(e_item2Img, GameConst.IconItemPath, itemCfg.Icon);
			e_helpGo.SetActive(isAssistMode);
			e_challengeGo.SetActive(!isAssistMode);
		}

		void SetToggle()
		{
			e_toggleActiveImg.gameObject.SetActive(isAssistMode);
		}

		public override void InitEventListener()
		{
			base.InitEventListener();
		
		}

		public override void RemoveEventListener()
		{
			base.RemoveEventListener();
	

		}
	

		protected override void OnTeamScrollInit(BaseCell baseCell)
		{
			base.OnTeamScrollInit(baseCell);
			BossTeamUITeamCell cell = baseCell as BossTeamUITeamCell;
			cell.Init();
		}

		protected override void OnTeamScrollRefresh(int idx, BaseCell baseCell)
		{
			
		}


		protected override void OnJoinPrivateChallengeBtn()
		{
			//base.OnJoinPrivateChallengeBtn();
			//if (DataCenter.BagData.GetItemNum(ItemConst.BossChallengeItem) < bossCfg.Cost)
			//{
			//	GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquip29));
			//	return;
			//}
			//WorldBossController.Instance.OpenJoinUI(false);
		}

		protected override void OnCreatePublicBtn()
		{
			//base.OnCreatePublicBtn();
			//if (DataCenter.BagData.GetItemNum(ItemConst.BossChallengeItem) < bossCfg.Cost)
			//{
			//	GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfEquip29));
			//	return;
			//}
			//WorldBossController.Instance.SendCreateTeam(bossCfg.Id);
		}

		protected override void OnJoinPrivateBtn()
		{
			//WorldBossController.Instance.OpenJoinUI(true);
		}

		protected override void OnCloseBtn()
		{
			base.OnCloseBtn();
			CloseUI();
		}

		protected override void OnToggleBtn()
		{
			//base.OnToggleBtn();
			//isAssistMode = !isAssistMode;
			//SetToggle();
			//WorldBossController.Instance.SendGetTeamL(bossCfg.Type);
		}

		protected override void OnShowTipsBtn()
		{
			base.OnShowTipsBtn();
			e_tipsGo.SetActive(true);
			e_closeTipsBtn.gameObject.SetActive(true);
		}

		protected override void OnCloseTipsBtn()
		{
			base.OnCloseTipsBtn();
			e_tipsGo.SetActive(false);
			e_closeTipsBtn.gameObject.SetActive(false);
		}
	}
}
