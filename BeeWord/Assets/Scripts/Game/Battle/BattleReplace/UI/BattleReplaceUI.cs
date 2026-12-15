using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto; 
using System.Collections.Generic;
using Google.Protobuf;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
	public class BattleReplaceUI : BattleReplaceUIBase
	{
		public SkillMainUISkill2Obj mainSkill;
		public List<SkillMainUISkill2Obj> replaceSkills;
		public List<GameObject> lines;
		public List<GameObject> selectFlags;
		private int selectIdex = -1;
		private int FatherIndex = -1;
		private BattleSkillInfo curSelectSkill;
		public override void Refresh()
		{
			BattleSkillInfo selectSkill = (BattleSkillInfo)uiParams[0];
			FatherIndex = (int)uiParams[1];
			curSelectSkill = selectSkill;
			SkillGrowCfg skillGrowCfg = ConfigCenter.SkillGrowCfgColl.GetDataById(selectSkill.Id);
			mainSkill.RefreshContent(skillGrowCfg, true, false, (int growId) =>
			{
                var skillEntity = DataCenter.SkillData.GetSkillEntity(selectSkill.Id);
                BattleUIController.Instance.OpenBattleSkillInfoUI(skillEntity, null, 0);

			});

			var list = BattleController.Instance.MainBattleSkills;
			for (int i = 1; i < list.Count; i++)
			{
				SkillGrowCfg tempSkillGrowCfg = ConfigCenter.SkillGrowCfgColl.GetDataById(list[i].Id);
				replaceSkills[i-1].OpenLongTouch();
				replaceSkills[i-1].RefreshContent(tempSkillGrowCfg, true, false, (int growId) =>
				{
					OnSkillClickBtn(growId);
				});
			}

			for (int i = 0; i < lines.Count; i++)
			{
				lines[i].SetActive(false);
			}
			for (int i = 0; i < selectFlags.Count; i++)
			{
				selectFlags[i].SetActive(false);
			}

			RefreshLan();
		}

		private void RefreshLan()
		{
			e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText14);
			e_tipTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText15);
			e_tip2Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText19);
			e_cancleBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText17);
			e_confitmBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText18);
		}

		protected void OnSkillClickBtn(int growId)
		{
			var list = BattleController.Instance.MainBattleSkills;
			for (int i = 1; i < list.Count; i++)
			{
				if (growId == list[i].Id)
				{
					selectIdex = i;
					break;
				}
			}
			for (int i = 0; i < lines.Count; i++)
			{
				lines[i].SetActive(i == selectIdex-1);
			}
			for (int i = 0; i < selectFlags.Count; i++)
			{
				selectFlags[i].SetActive(i == selectIdex-1);
			}
		}
		
		protected override void OnCloseBtn()
		{
			CloseUI();
		}
		
		protected override void OnCancleBtn()
		{
			CloseUI();
		}
		
		protected override void OnConfirmBtn()
		{
			if (selectIdex < 0)
			{
				GameUtils.ShowToast("请先选择替换的技能");
				return;
			}

			BattleSkillInfo skillInfo = BattleController.Instance.MainBattleSkills[selectIdex];
			AdventureController.Instance.SendSelectSkillMainLevel(curSelectSkill.Id, skillInfo.Id, FatherIndex);
			CloseUI();
		}
		
	}
}
