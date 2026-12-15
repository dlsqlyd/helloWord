using Slot.Config;
namespace Slot.Game
{
	public class TalentMainUI : TalentMainUIBase
	{
        public TalentTreeObj TreeObj;
        public TalentPointObj PointObj;
        public CommonBottomPagesObj BottomPageObj;

        public override void Init()
        {
            base.Init();
            BottomPageObj.SetBaseUI(this);
            BottomPageObj.Init();
            TreeObj.SetBaseUI(this);
            PointObj.SetBaseUI(this);
            TreeObj.Init();
            PointObj.Init();
            //ColorUtility.TryParseHtmlString("#fff6d6", out selectColor);
            //ColorUtility.TryParseHtmlString("#b5968b", out unSelectColor);
            BottomPageObj.SetBackCallback(() => { CloseUI(); });
        }

        public override void Refresh()
        {
            RefreshLanguage();
            TreeObj.Refresh();
            PointObj.Refresh();
            var defautTag = (BottomPageTag)uiParams[0];
            BottomPageObj.SetAllTag(new BottomPageTag[] { BottomPageTag.TalentTree, BottomPageTag.TalentPoint}, BottomPageTag.TalentDefault, OnTabClick, defautTag);
        }

        private void RefreshLanguage()
        {
        }

        private void OnTabClick(BottomPageTag pageTab)
        {
            if (pageTab == BottomPageTag.TalentTree)
            {
                e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText2);
                TreeObj.gameObject.SetActive(true);
                PointObj.gameObject.SetActive(false);
                TreeObj.RefreshContent();
            }
            else if (pageTab == BottomPageTag.TalentPoint)
            {
                e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText3);
                TreeObj.gameObject.SetActive(false);
                PointObj.gameObject.SetActive(true);
                PointObj.RefreshContent();
            }
        }

        protected override void OnInfoBtn()
        {
            InformController.Instance.OpenInformUI(HelpInfoType.Talent);
        }

        public override void InitEventListener()
        {
            TreeObj.InitEventListener();
            PointObj.InitEventListener();
        }

        public override void RemoveEventListener()
        {
            TreeObj.RemoveEventListener();
            PointObj.RemoveEventListener();
        }
    }
}
