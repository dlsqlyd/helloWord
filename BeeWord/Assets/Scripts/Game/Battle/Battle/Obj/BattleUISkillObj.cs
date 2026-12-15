using System;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using BGame.Battle;
using Qd.Proto;
using Slot.Config;
using SP.Base;

namespace Slot.Game
{
	public class BattleUISkillObj : BattleUISkillObjBase
	{
		private SkillData curSkillData;
		private EntityWorld curWorld;
		private EntityBase curHeroEntity;
		public UIEffect effect;
		public bool isSkill = false;
		
		public override void Refresh()
		{
		}

		public void Update()
		{
			if (curSkillData == null || curHeroEntity.World == null)
				return;
			long skillCd = curSkillData.SkillUseCD - curWorld.CurTime;
			SkillComponent skillComp = curHeroEntity.SkillComponent;
			if (!BattleUtils.IsLifeBodyEx(curHeroEntity))
				return;
			if (skillComp.World == null)
				return;
			long commonCd = skillComp.PublicCD - skillComp.World.CurTime;
			if (curSkillData.IsNormal)
			{
				e_skillCapImg.fillAmount = 0;
				e_hpProgressNumTxt.text = "";
				return;
			}

			if (skillCd > commonCd)
			{
				float time = ((skillCd + 500) / 100) / 10f;
				e_skillCapImg.fillAmount = skillCd * 1f / curSkillData.SkillCD;
				e_hpProgressNumTxt.text = ((int)Math.Round(skillCd / 1000f)).ToString();
			}
			else
			{
				SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(curSkillData.SkillGroupId);
				e_skillCapImg.fillAmount = commonCd * 1f / skillCfg.CommonCd;
				e_hpProgressNumTxt.text = "";
			}

			if (e_skillCapImg.fillAmount <= 0)
				e_hpProgressNumTxt.text = "";
		}

		public void RefreshContent(SkillData skillData, EntityBase heroEntity)
		{
			curHeroEntity = heroEntity;
			curWorld = heroEntity.World as EntityWorld;
			if (curSkillData == null && skillData != null)
			{
				effect.gameObject.SetActive(true);
				RETime.Instance.CreateSchedule(() =>
				{
					if (effect != null)
					{
                        effect.gameObject.SetActive(false);
                    }
				},5f);
			}
			else if (curSkillData != null && isSkill && curSkillData.SkillId != skillData.SkillId)
			{
				effect.gameObject.SetActive(true);
				RETime.Instance.CreateSchedule(() =>
				{
					if (effect != null)
						effect.gameObject.SetActive(false);
				},5f);
			}
			curSkillData = skillData;
			if (curSkillData == null)
			{
				e_skillIconImg.gameObject.SetActive(false);
				e_skillCapImg.gameObject.SetActive(false);
				e_hpProgressNumTxt.gameObject.SetActive(false);
				baseUI.SetImageSprite(e_skillBgImg, GameConst.ImageBattlePath, "battle_skill_bg1");
			}
			else
			{
				e_skillIconImg.gameObject.SetActive(true);
				e_skillCapImg.gameObject.SetActive(true);
				e_hpProgressNumTxt.gameObject.SetActive(true);
				e_hpProgressNumTxt.text = "";
				SkillCfg cfg = ConfigCenter.SkillCfgColl.GetDataById(skillData.SkillId);
				baseUI.SetImageSprite(e_skillIconImg, GameConst.IconSkillPath, cfg.SkillIcon);
				baseUI.SetImageSprite(e_skillBgImg, GameConst.ImageBattlePath, "battle_skill_bg2");
			}
		}
		
		protected override void OnSkillBtn()
		{
			if (curSkillData == null)
				return;
			if (e_skillCapImg.fillAmount > 0)
			{
				GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText5));
				return;
			}

			SkillComponent skillComp = curHeroEntity.SkillComponent;
			if (!curSkillData.IsNormal && skillComp.PublicCD > skillComp.World.CurTime)
			{
				GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText5));
				return;
			}
			StatusComponent statusComp = curHeroEntity.StatusComponent;
			//眩晕，麻痹，被冲锋
			bool isInterrupt = statusComp.GetStatus(BuffSpecialTag.Dizziness) 
			                   || statusComp.GetStatus(BuffSpecialTag.Paralysis) 
			                   || statusComp.GetHandStatus(HandSpecialTag.BeSprint)
			                   || statusComp.GetHandStatus(HandSpecialTag.BeSnag);
			if (isInterrupt)
			{
				Debug.Log("is in Dizziness status cd");
				return;
			}
			SkillCfg skillCfg = BattleCfgManager.SkillColl.GetDataById(curSkillData.SkillGroupId);

			// if (!curSkillData.IsNormal)
			// {
			// 	if (curHeroEntity.TrackComponent.BeginTime > 0)
			// 	{
			// 		Debug.Log("is in Track animation");
			// 		return;
			// 	}
			// }
			// else//普通攻击不用等完整动画播完
			// {
			// 	int cd = skillCfg.SkillCd[skillComp.RandomIdx % 3];
			// 	if (skillComp.World.CurTime - curHeroEntity.TrackComponent.BeginTime < cd)
			// 	{
			// 		Debug.Log("is in pre shake time");
			// 		return;
			// 	}
			// }
			
			EntityBase heroEntity = BattleDataManager.Instance.GetWorld().HeroEntity;
			Simulation sim = BattleDataManager.Instance.GetWorld().Sim;
			MsgCommandBehaviour behaviour = sim.GetBehaviour<MsgCommandBehaviour>();
			InputData data = new InputData(INPUT_TYPE.SKILL, heroEntity.ID, sim.GetEntityWorld().FrameCount, behaviour.GetAutoIdx());
			data.SkillId = skillCfg.Id;
			behaviour.AddMsgCommand(data);
			GameEvent.BattleContainer.TriggerEvent(BattleEventType.SkillRefreshAll);
		}
	}
}
