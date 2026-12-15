using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;
using Slot.Data;
using Slot.Config;

namespace Slot.Game
{
	public class SkillMainUIIllustratedObj : SkillMainUIIllustratedObjBase
	{
		public List<SkillMainUIIllObj> IllCellObjs = new List<SkillMainUIIllObj>();
		protected override void OnInfoClickBtn()
		{
			InformController.Instance.OpenInformUI(HelpInfoType.SkillIll);
		}
		public override void Refresh()
		{
			e_title.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText20);
			List<SkillBookEntity> list = DataCenter.SkillData.GetAllSkillBooks();
			for (int i = 0; i < list.Count; i++)
			{
				IllCellObjs[i].RefreshContent(list[i]);
			}
		}
	}
}
