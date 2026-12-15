using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using SP.Base;

namespace Slot.Game
{
	public class SkillMainUI : SkillMainUIBase
	{
		public CommonBottomPagesObj CommonBottomPagesObj;
		private BottomPageTag bottomPageTag;
		public SkillMainUIRoleObj SkillMainUIRoleObj;
		public SkillMainUIIllustratedObj SkillMainUIIllustratedObj;
		public SkillMainUISummonObj SkillMainUISummonObj;

		public override void Init()
		{
			base.Init();
			CommonBottomPagesObj.SetBaseUI(this);
            CommonBottomPagesObj.Init();
			CommonBottomPagesObj.SetBackCallback(() =>
			{
				CloseUI();
			});
            SkillMainUIRoleObj.SetBaseUI(this);
            SkillMainUIRoleObj.Init();
        }

		private void OnTabClick(BottomPageTag pageTab)
        {
            bottomPageTag = pageTab;
            SkillMainUIRoleObj.gameObject.SetActive(pageTab == BottomPageTag.SkillMain);
			SkillMainUIIllustratedObj.gameObject.SetActive(pageTab == BottomPageTag.SkillBook);
			SkillMainUISummonObj.gameObject.SetActive(pageTab == BottomPageTag.SkillSummon);
            if (pageTab == BottomPageTag.SkillMain)
            {
                SkillMainUIRoleObj.Refresh();
                SkillMainUIRoleObj.RefreshContent();
            }
			else if (pageTab == BottomPageTag.SkillBook)
            {
                SkillMainUIIllustratedObj.Refresh();
            }
			else if (pageTab == BottomPageTag.SkillSummon)
            {
                SkillMainUISummonObj.Refresh();
            }
        }


		public override void Refresh()
		{
			bottomPageTag = (BottomPageTag)uiParams[0];
			CommonBottomPagesObj.SetAllTag(new BottomPageTag[] { BottomPageTag.SkillMain, BottomPageTag.SkillBook, BottomPageTag.SkillSummon}, BottomPageTag.SkillDefault, OnTabClick, bottomPageTag);
		}

        public override void InitEventListener()
        {
            SkillMainUIRoleObj.InitEventListener();
        }

        public override void RemoveEventListener()
        {
            SkillMainUIRoleObj.RemoveEventListener();
        }

    }
}
