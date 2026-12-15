using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;
namespace Slot.Game
{
    public enum InstacneType
    {
        Main,
        Arena, // 竞技场
        WorldBoss, // 世界boss
        Tower, // 爬塔

        PlayerAdvance
    }


    public class InstanceMainObj : InstanceMainObjBase
	{
        public CommonHeadInfoObj HeadInfoObj;
        private InstacneType instanceType;

        public override void Init()
        {
            base.Init();
            HeadInfoObj.SetBaseUI(baseUI);
            HeadInfoObj.Init();
        }

        public override void Refresh()
        {
            var sortObjHelper = GetComponent<UISortObjHelper>();
            sortObjHelper?.SortObjList(baseUI.BaseCanvas.sortingOrder);
        }

        public override void RefreshContent()
        {
            instanceType = (InstacneType)Param1;
            RefreshLanguage();
            HeadInfoObj.Refresh(false, false, false);

            RefreshPlayerAdvanceInfo();
            if (instanceType == InstacneType.PlayerAdvance)
            {
                OnPlayerAdvanceBtn();
            }
        }

        private void RefreshLanguage()
        {
            Canvas.ForceUpdateCanvases();
            e_playerAdvanceTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips7);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_playerAdvanceTitleBgRtf);
        }


        private void RefreshPlayerAdvanceInfo()
        {
            //bool isUnLock = GameUtils.CheckModuleIsOpen((int)FunctionType.Arena, false);
            //e_singleArenaLockGo.SetActive(!isUnLock);
        }

        protected override void OnPlayerAdvanceBtn()
        {
            PlayerAdvanceController.Instance.OpenPlayerAdvanceMainUI();
        }

        protected override void OnFree1Btn()
        {
            GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips8));
        }

        protected override void OnFree2Btn()
        {
            GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips8));
        }

        protected override void OnFree3Btn()
        {
            GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips8));
        }

        public override void InitEventListener()
        {
            HeadInfoObj.InitEventListener();
        }

        public override void RemoveEventListener()
        {
            HeadInfoObj.RemoveEventListener();
        }

    }
}
