using System;
using System.Collections.Generic;
#if BEEWORD_DH_ONLINE
using DH.NativeCore.Platform;
#endif
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Base;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using Spine.Unity;
using TMPro;
namespace Slot.Game
{
	public class BossTeamInfoUI : BossTeamInfoUIBase
	{
		public TagGroup modeTag;
		public GameObject[] contents;
		public UIClickEvent[] getOutBtnL;
		public TextMeshProUGUI[] nameTxtL;
		public TextMeshProUGUI[] lvTxtL;
		public TextMeshProUGUI[] kickTxtL;
		public GameObject[] prepareMarkL;
		public GameObject[] leaderMarkL;
		public UISpineRoleObject[] roleSpineL;
		public RectTransform[] roleRoots;
		private GameObject[] partnerGos;
		public UIClickEvent[] roleBtnL;
		private int timeId = 0;

		public override void Init()
		{
		}

		public override void Refresh()
		{
			
		}

		void SetTeamRoles()
		{
			
		
		}

		void SetBtn()
		{
			
		}

		void SetCode()
		{
			// e_passwordTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss19);
			
		}

		void ShowBg()
		{
			
		}

		void SetMonster()
		{
			
		}

		void SetMonsterSpine(int monsterId)
		{
			var cfg = ConfigCenter.MonsterCfgColl.GetDataById(monsterId);
			try
			{
				LoadAssetAsync<GameObject>(string.Format(GameConst.MonsterUISpinesPath, cfg.Model), (obj) =>
				{
					GameUtils.ClearAllChild(e_monsterGo.transform);
					obj = Instantiate(obj, e_monsterGo.transform, false);
					obj.name = cfg.Model;
				});
			}
			catch (Exception e)
			{
				RELog.LogError(e.Message);
			}
		}

		protected override void OnShareBtn()
		{
			//base.OnShareBtn();
			//if (WorldBossController.Instance.shareCd > 0)
			//{
			//	GameUtils.ShowToast(string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfChat23), WorldBossController.Instance.shareCd));
			//	return;
			//}
			//WorldBossController.Instance.shareCd = 60;
			//timeId = RETime.Instance.CreateSchedule(() =>
			//{
			//	if (WorldBossController.Instance.shareCd < 0 && timeId > 0)
			//	{
			//		RETime.Instance.UnSchedule(timeId);
			//	}
			//	WorldBossController.Instance.shareCd--;
			//}, 1, true);
			
		}

		protected override void OnMonsterBtn()
		{
			base.OnMonsterBtn();
		
		}

		protected override void OnMonsterInfoBtn()
		{
			base.OnMonsterInfoBtn();
			OnMonsterBtn();
		}

		protected override void OnCloseBtn()
		{
			base.OnCloseBtn();
			CloseUI();
		}

		protected override void OnCopyBtn()
		{
			base.OnCopyBtn();
			GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfChat10));
		}

		protected override void OnLeaveBtn()
		{
			base.OnLeaveBtn();
		}

		protected override void OnChallengeBtn()
		{
			base.OnChallengeBtn();
		


		}

		public override void InitEventListener()
		{
			base.InitEventListener();
			
			DataEvent.WorldBossContainer.AddListener(WorldBossEventType.TeamInfoChange, CheckClose);

		}



		public override void RemoveEventListener()
		{
			base.RemoveEventListener();
			
			DataEvent.WorldBossContainer.RemoveListener(WorldBossEventType.TeamInfoChange, CheckClose);
		}

		void CheckClose()
		{
			//if (!DataCenter.worldBossData.CheckIsInTeam())
			//{
			//	CloseUI();
			//}
			//else
			//{
			//	Refresh();
			//}
		}


	}
}
