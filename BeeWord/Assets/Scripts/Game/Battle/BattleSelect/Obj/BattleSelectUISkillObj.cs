using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto; 
using System.Collections.Generic;
using Google.Protobuf;
using Slot.Config;
using Slot.Data;
using SP.Base;


namespace Slot.Game
{
	public class BattleSelectUISkillObj : BattleSelectUISkillObjBase
	{
		private BattleSkillInfo curSkillInfo;
		// private List<GameObject> stars = new List<GameObject>();
		private SkillGrowCfg SkillGrowCfg;
		public SkillMainUISkill2Obj Skill2Obj;
		private int SelectIndex;
		private bool IsLockByLongTouch = false;
		public Animator animator;
		public UIClickEvent e_text1Btn;
		private SkillCfg curSkillcfg;
		
		public override void Init()
		{
			base.Init();
			e_selectBtn.AddLongClickListener(() =>
			{
				IsLockByLongTouch = true;
				var skillEntity = DataCenter.SkillData.GetSkillEntity(curSkillInfo.Id);
				BattleUIController.Instance.OpenBattleSkillInfoUI(skillEntity, null, 0, () =>
				{
					IsLockByLongTouch = false;
				});
            });
			e_selectBtn.AddClickListener(() =>
			{
				if (IsLockByLongTouch)
					return;
                OnSelectBtn();
            });

			e_text1Btn.AddClickListener(OnText1Click);
		}
		
		public override void InitEventListener()
		{
			base.InitEventListener();
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSelectSkillTowerFloor, HandleRspSelectSkillTowerFloor);
			// GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSelectSkillMainLevel, HandleRspSelectSkillMainLevel);
		}

		public override void RemoveEventListener()
		{
			base.RemoveEventListener();
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSelectSkillTowerFloor, HandleRspSelectSkillTowerFloor);
			//GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSelectSkillMainLevel, HandleRspSelectSkillMainLevel);
		}

		private void HandleRspSelectSkillTowerFloor(IMessage message)
		{
			var data = message as RspSelectSkillTowerFloor;
			if (data.Status != 0)
				return;
			if (data.SkillId == curSkillInfo.Id)
			{
				GameEvent.BattleContainer.TriggerEvent(BattleEventType.SelectSkill,(Vector2)transform.position,SkillGrowCfg);
			}
		}
		
		// private void HandleRspSelectSkillMainLevel(IMessage message)
		// {
		// 	var data = message as RspSelectSkillMainLevel;
		// 	if (data.Status != 0)
		// 		return;
		// 	if (data.SkillId == curSkillInfo.Id)
		// 	{
		// 		GameEvent.BattleContainer.TriggerEvent(BattleEventType.SelectSkill,(Vector2)transform.position,SkillGrowCfg);
		// 	}
		// }

		public override void Refresh()
		{
			// stars.Clear();
			// stars.Add(e_star1Go);
			// stars.Add(e_star2Go);
			// stars.Add(e_star3Go);
		}
		

		public void RefreshContent(BattleSkillInfo skillInfo, int selectIndex)
		{
			animator.enabled = false;
			SelectIndex = selectIndex;
			BattleSkillInfo haveSkillInfo = null;
			var list = BattleController.Instance.AllBattleSkills;
			for (int i = 1; i < list.Count; i++)
			{
				if (list[i].Id == skillInfo.Id)
				{
					haveSkillInfo = list[i];
				}
			}
			curSkillInfo = skillInfo;

			SkillEntity skillEntity = DataCenter.SkillData.GetSkillEntity(skillInfo.Id);
			int SkillGropId = GameUtils.GetSkillGroupId(skillInfo);
			SkillGrowCfg = ConfigCenter.SkillGrowCfgColl.GetDataById(skillInfo.Id);
			SkillCfg skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(SkillGropId, skillEntity.GetStarLv());
			SkillLanguageCfg cfg = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id);
			baseUI.SetImageSprite(e_bgImg, GameConst.ImageBattlePath, string.Format("battle_skillcard_{0}", skillEntity.skillGrowCfg.Qlt));
			e_skillNameTxt.text = GameUtils.GetQualityColorTxt(skillEntity.SkillName, skillEntity.skillGrowCfg.Qlt);
			if (cfg == null)
			{
				Debug.LogError("BattleSelectUISkillObj RefreshContent SkillGropId = " + SkillGropId + "  starLv = " + skillEntity.GetStarLv() + "  skillid = " + skillCfg.Id);
			}

			e_skillDescTxt.text = cfg.SkillDescription;
			// if (haveSkillInfo != null)
			// {
			// 	e_progressValueImg.transform.parent.gameObject.SetActive(true);
			// 	int need = skillEntity.skillGrowCfg.AttributeStarCost[haveSkillInfo.Star];
			// 	long have = haveSkillInfo.Count;
			// 	e_progressValueTxt.text = string.Format("{0}/{1}", have, need);
			// 	e_progressValueImg.fillAmount = have * 1.0f / need;
			// 	for (int i = 0; i < stars.Count; i++)
			// 	{
			// 		stars[i].GetComponent<Animator>().enabled = false;
			// 		stars[i].SetActive(haveSkillInfo.Star > i);
			// 		var color = stars[i].GetComponent<Image>().color;
			// 		color.a = 1;
			// 		stars[i].GetComponent<Image>().color = color;
			// 	}
			//
			// 	if (have >= need - 1)
			// 	{
			// 		stars[haveSkillInfo.Star].SetActive(true);
			// 		stars[haveSkillInfo.Star].GetComponent<Animator>().enabled = true;
			// 		SkillGrowCfg skillGrowCfg = ConfigCenter.SkillGrowCfgColl.GetDataById(skillInfo.Id);
			// 		int skillgroupId = skillGrowCfg.Skill1;
			// 		if (haveSkillInfo.Star == 1)
			// 			skillgroupId = skillGrowCfg.Skill2;
			// 		else if (haveSkillInfo.Star == 2)
			// 			skillgroupId = skillGrowCfg.Skill3;
			// 		else if (haveSkillInfo.Star == 3)
			// 			skillgroupId = skillGrowCfg.Skill3;
			// 		skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(skillgroupId, skillEntity.GetSkillLv());
			// 		if (skillCfg != null)
			// 		{
			// 			cfg = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id);
			// 			e_skillDescTxt.text = cfg.SkillDescription;
			// 		}
			// 	}
			// 	else
			// 	{
			// 		SkillGrowCfg skillGrowCfg = ConfigCenter.SkillGrowCfgColl.GetDataById(skillInfo.Id);
			// 		int skillgroupId = skillGrowCfg.Skill1;
			// 		if (haveSkillInfo.Star == 1)
			// 			skillgroupId = skillGrowCfg.Skill1;
			// 		else if (haveSkillInfo.Star == 2)
			// 			skillgroupId = skillGrowCfg.Skill2;
			// 		else if (haveSkillInfo.Star == 3)
			// 			skillgroupId = skillGrowCfg.Skill3;
			// 		skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(skillgroupId, skillEntity.GetSkillLv());
			// 		if (skillCfg != null)
			// 		{
			// 			cfg = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id);
			// 			e_skillDescTxt.text = cfg.SkillDescription;
			// 		}
			// 	}
			// }
			// else
			// {
			// 	e_progressValueImg.transform.parent.gameObject.SetActive(false);
			// 	for (int i = 0; i < stars.Count; i++)
			// 	{
			// 		stars[i].SetActive(i == 0);
			// 		stars[i].GetComponent<Animator>().enabled = i == 0;
			// 	}
			// }

			curSkillcfg = skillCfg;
			Skill2Obj.RefreshContent(SkillGrowCfg, false, true, null);
			RefreshClick();
		}
		
		protected override void OnSelectBtn()
		{
			if (AdventureController.Instance.selectLock)
				return;
			animator.enabled = false;
			animator.enabled = true;
			AdventureController.Instance.selectLock = true;
			RETime.Instance.CreateSchedule(() =>
			{
				AdventureController.Instance.selectLock = false;
				_OnSelectBtn();
			}, 1f);
		}
		
		private void RefreshClick()
		{
			SkillLanguageCfg languageCfg;
			e_text1Btn.enabled = false;
			e_skillDescTxt.raycastTarget = false;
			if (curSkillcfg == null)
			{
				SkillEntity curSkillEntity = DataCenter.SkillData.GetSkillEntity(curSkillInfo.Id);
				int lv = curSkillEntity.GetSkillLv();
				int SkillGropId = GameUtils.GetSkillGroupId(curSkillInfo);
				curSkillcfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(SkillGropId, lv);
			}
			languageCfg = ConfigCenter.SkillLanguageCfgColl.GetDataById(curSkillcfg.Id);
			if (languageCfg.SkillDescriptionTips != "" && languageCfg.SkillDescriptionTips != null)
			{
				e_text1Btn.enabled = true;
				e_skillDescTxt.raycastTarget = true;
			}
		}
		
		private void OnText1Click()
		{
			SkillLanguageCfg languageCfg;
			Transform paTransform = e_text1Btn.transform;
			if (curSkillcfg == null)
			{
				SkillEntity curSkillEntity = DataCenter.SkillData.GetSkillEntity(curSkillInfo.Id);
				int lv = curSkillEntity.GetSkillLv();
				int SkillGropId = GameUtils.GetSkillGroupId(curSkillInfo);
				curSkillcfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(SkillGropId, lv);
			}
			languageCfg = ConfigCenter.SkillLanguageCfgColl.GetDataById(curSkillcfg.Id);
			if (languageCfg.SkillDescriptionTips != "" && languageCfg.SkillDescriptionTips != null)
				SkillController.Instance.OpenCommonSkillTipsUI(paTransform.GetComponent<RectTransform>(), languageCfg.SkillName, languageCfg.SkillDescriptionTips);
		}


		protected void _OnSelectBtn()
		{
			if (SkillGrowCfg.HeroId <= 0)
			{
				AdventureController.Instance.SendSelectSkillMainLevel( curSkillInfo.Id, 0, SelectIndex);
				return;
			}
			var list = BattleController.Instance.MainBattleSkills;
			int freeIndex = -1;
			for (int i = 1; i < list.Count; i++)
			{
				if (list[i] == null)
				{
					freeIndex = i;
					break;
				}
			}

			if (freeIndex == -1 && list.Count < 4)
			{
				freeIndex = list.Count;
			}
			if (freeIndex != -1) //有空位
			{
				if (SkillGrowCfg.HeroId <= 0)
					AdventureController.Instance.SendSelectSkillMainLevel(curSkillInfo.Id, 0,SelectIndex);
				else
				{
					AdventureController.Instance.SendSelectSkillMainLevel( curSkillInfo.Id, 0, SelectIndex);
				}
			}
			else
			{
				bool isSame = false;
				for (int i = 1; i < list.Count; i++)
				{
					if (list[i].Id == curSkillInfo.Id)
					{
						isSame = true;
						break;
					}
				}
				if (isSame)
					AdventureController.Instance.SendSelectSkillMainLevel( curSkillInfo.Id, 0, SelectIndex);
				else
					BattleUIController.Instance.OpenSkillRepelaceUI(curSkillInfo, SelectIndex);
			}
		}
	}
}
