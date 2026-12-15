using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;

namespace Slot.Game
{
	public class RoleTalentMainObj : RoleTalentMainObjBase
	{
        public enum TabType { Tree, Point }

        public TalentTreeObj TreeObj;
        public TalentPointObj PointObj;

        private TabType curTabType;

        private Color selectColor, unSelectColor;

        public override void Init()
        {
            base.Init();
            TreeObj.SetBaseUI(baseUI);
            PointObj.SetBaseUI(baseUI);
            TreeObj.Init();
            PointObj.Init();
            ColorUtility.TryParseHtmlString("#fff6d6", out selectColor);
            ColorUtility.TryParseHtmlString("#b5968b", out unSelectColor);
        }

        public override void Refresh()
        {
            base.Refresh();
            TreeObj.Refresh();
            PointObj.Refresh();
            RefreshLanguage();
        }

        private void RefreshLanguage()
        {
            e_treeTabBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText2);
            e_pointTabBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText3);
        }

        public override void RefreshContent()
        {
            curTabType = TabType.Tree;
            OnChangeTab(curTabType);
        }

        private void ChangeTab(TabType typ)
        {
            if (curTabType == typ) return;
            OnChangeTab(typ);
        }

        private void OnChangeTab(TabType typ)
        {
            curTabType = typ;
            if (typ == TabType.Tree)
            {
                e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText2);
                e_treeTabBtnTxt.color = selectColor;
                e_pointTabBtnTxt.color = unSelectColor;
                e_treeTabLightGo.SetActive(true);
                e_pointTabLightGo.SetActive(false);
                TreeObj.gameObject.SetActive(true);
                PointObj.gameObject.SetActive(false);
                TreeObj.RefreshContent();
            }
            else if (typ == TabType.Point)
            {
                e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText3);
                e_treeTabBtnTxt.color = unSelectColor;
                e_pointTabBtnTxt.color = selectColor;
                e_treeTabLightGo.SetActive(false);
                e_pointTabLightGo.SetActive(true);
                TreeObj.gameObject.SetActive(false);
                PointObj.gameObject.SetActive(true);
                PointObj.RefreshContent();
            }
        }

        protected override void OnInfoBtn()
        {
            InformController.Instance.OpenInformUI(HelpInfoType.Talent);
        }

        protected override void OnTreeTabBtn()
        {
            ChangeTab(TabType.Tree);
        }

        protected override void OnPointTabBtn()
        {
            ChangeTab(TabType.Point);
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
