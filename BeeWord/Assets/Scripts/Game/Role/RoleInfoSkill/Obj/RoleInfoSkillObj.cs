using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Qd.Proto;
using Slot.Data;
using System;
namespace Slot.Game
{
	public class RoleInfoSkillObj : RoleInfoSkillObjBase
	{
		public UIClickEvent e_iocnClick;
		public GameObject skillQualityEffectGo;
		public Action<int> ClickSkill;
		public Action<int, RoleInfoSkillObj> ClickObjSkill;
		private int _skillGroupId;
		// private SkillInfo _skillInfo;
		private int _upLv;
		private SkillCfg _skillCfg;
		public override void InitEventListener()
		{
			base.InitEventListener();
			e_iocnClick.AddClickListener(OnIconClick);
		}

		public void SetLock()
		{
			// bool isLock = _skillInfo != null && !_skillInfo.IsBan;
			// e_lockGo.SetActive(!isLock);
		}

		public void SetSelect(bool isSelect)
		{
			e_selectGo.SetActive(isSelect);
		}


		private void OnIconClick()
		{
			// bool isUnlock = _skillInfo != null && !_skillInfo.IsBan;
			// if (!isUnlock)
			// {
			// 	ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfTips37"));
			// 	return;
			// }
			ClickSkill?.Invoke(_skillGroupId);
			ClickObjSkill?.Invoke(_skillGroupId, this);
		}

		public void SetGlyphsBgShow(bool isShow)
		{
			e_glyphsBgGo.SetActive(isShow);
		}

		public void SetShowName(bool isShow)
		{
			e_skillNameTxt.gameObject.SetActive(isShow);
		}

		public void SetShowLevel(bool isShow)
		{
			e_skillLvTxt.gameObject.SetActive(isShow);
		}

		public void SetShowBreedLevel(bool isShow)
		{
			e_upLvTxt.gameObject.SetActive(isShow);
		}
	}
}
