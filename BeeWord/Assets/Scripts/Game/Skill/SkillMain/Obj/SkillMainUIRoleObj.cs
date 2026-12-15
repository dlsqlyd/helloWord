using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections;
using System.Collections.Generic;
using Slot.Data;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;
using SP.Base;

namespace Slot.Game
{
    public class SkillMainUIRoleObj : SkillMainUIRoleObjBase
    {
        public SkillMainUISkillObj CommonUISkillObj;
        public List<SkillMainUISkillObj> lineSkillObjs;
        public List<GameObject> selectObjs;
        private const int RefreshCellCountPerFrame = 4;
        private bool IsCanOneUpgrade = true;

        public Transform e_contentNormalRtf;
        public Transform e_contentOtherRtf;
        public RectTransform ContentNormalPanelRtf;
        public RectTransform ContentOtherPanelRtf;
        private SkillFactionType curFactionType = SkillFactionType.All;
        private int curHeroId = 1;
        private List<SkillMainUISkillObj> tempSkillObjs = new List<SkillMainUISkillObj>();
        private int refreshContentScheduleId;
        private GameObject roleSpineGo;
        public RectTransform rectScroll;
        public GameObject upGradeEff;
        public override void Init()
        {
            base.Init();
            for (int i = 0; i < lineSkillObjs.Count; i++)
            {
                lineSkillObjs[i].SetBaseUI(baseUI);
                lineSkillObjs[i].Init();
            }
            var pos = e_safeGo.transform.localPosition;
            e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
        }

        public override void Refresh()
        {
            RefreshLan();
            RefreshBtnStatus();
            RefreshCharacterSpine();
        }

        private void RefreshLan()
        {
            e_relationClickBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText2);
            e_normalTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText3);
            e_otherTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText4);
            e_allBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaTips7);
            e_oneUpgradeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfSkillText5);
        }

        public override void RefreshContent()
        {
            RemoveRefreshContentSchedule();
            for (int i = 0; i < selectObjs.Count; i++)
            {
                selectObjs[i].SetActive((int)curFactionType == i);
            }
            GameUtils.RemoveAllChildren(e_contentNormalRtf);
            GameUtils.RemoveAllChildren(e_contentOtherRtf);
            tempSkillObjs.Clear();
            List<SkillEntity> list = DataCenter.SkillData.GetHeroSkillGrow(curHeroId);
            for (int i = 0; i < list.Count; i++)
            {
                if (i >= lineSkillObjs.Count)
                    break;
                lineSkillObjs[i].RefreshContent(list[i]);
                lineSkillObjs[i].SetSkillEntitys(list);
                lineSkillObjs[i].ShowHead(false);
            }
            var normalSkillList = DataCenter.SkillData.GetNormalSkillGrow(curFactionType);
            var otherSkillList = DataCenter.SkillData.GetOtherHeroSkillGrow(curHeroId, curFactionType);
            int normalIndex = 0;
            int otherIndex = 0;
            refreshContentScheduleId = RETime.Instance.CreateSchedule(() =>
            {
                int refreshCount = 0;
                while (normalIndex < normalSkillList.Count && refreshCount < RefreshCellCountPerFrame)
                {
                    CreateSkillCell(normalSkillList[normalIndex], normalSkillList, e_contentNormalRtf);
                    normalIndex++;
                    refreshCount++;
                }

                while (otherIndex < otherSkillList.Count && refreshCount < RefreshCellCountPerFrame)
                {
                    CreateSkillCell(otherSkillList[otherIndex], otherSkillList, e_contentOtherRtf);
                    otherIndex++;
                    refreshCount++;
                }

                RefreshContentLayout();
                if (normalIndex >= normalSkillList.Count && otherIndex >= otherSkillList.Count)
                {
                    RemoveRefreshContentSchedule();
                }
            }, 0f, true);

            RefreshContentLayout();
        }

        private void CreateSkillCell(SkillEntity skillEntity, List<SkillEntity> skillList, Transform parent)
        {
            SkillMainUISkillObj cell = GameObject.Instantiate(CommonUISkillObj, parent, false);
            cell.gameObject.SetActive(true);
            cell.Init();
            cell.SetBaseUI(baseUI);
            cell.RefreshContent(skillEntity);
            tempSkillObjs.Add(cell);
            cell.SetSkillEntitys(skillList);

            var canvasGroup = cell.GetComponent<CanvasGroup>();
            if (canvasGroup != null) canvasGroup.alpha = 1;
        }

        private void RefreshContentLayout()
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_contentNormalRtf.GetComponent<RectTransform>());
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_contentOtherRtf.GetComponent<RectTransform>());
            LayoutRebuilder.ForceRebuildLayoutImmediate(ContentNormalPanelRtf);
            LayoutRebuilder.ForceRebuildLayoutImmediate(ContentOtherPanelRtf);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_ContentRtf);
        }

        private void RemoveRefreshContentSchedule()
        {
            if (refreshContentScheduleId > 0)
            {
                RETime.Instance.UnSchedule(refreshContentScheduleId);
                refreshContentScheduleId = 0;
            }
        }

        private void RefreshBtnStatus()
        {
            bool isCanUpgrade = DataCenter.SkillData.IsCanUpgradeAnyOne();
            GameUtils.SetGrey(e_oneUpgradeBtn.GetComponent<Image>(), !isCanUpgrade);
            e_oneUpgradeBtn.enabled = isCanUpgrade;
            IsCanOneUpgrade = isCanUpgrade;
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSkillLvUp, HandleSkillLvUp);
        }

        public override void RemoveEventListener()
        {
            RemoveRefreshContentSchedule();
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSkillLvUp, HandleSkillLvUp);
        }

        private void OnDisable()
        {
            RemoveRefreshContentSchedule();
        }

        private void HandleSkillLvUp(IMessage message)
        {
            RspSkillLvUp data = message as RspSkillLvUp;
            if (data.Status != 0)
            {
                return;
            }
            for (int i = 0; i < lineSkillObjs.Count; i++)
            {
                lineSkillObjs[i].RefreshContent();
                lineSkillObjs[i].ShowHead(false);
            }
            for (int i = 0; i < tempSkillObjs.Count; i++)
            {
                tempSkillObjs[i].RefreshContent();
            }
            RefreshBtnStatus();
            if (data.Typ == 2)//一键升级
            {
                upGradeEff.SetActive(true);
                RETime.Instance.CreateSchedule(() =>
                {
                    if (!GameUtils.IsNull(upGradeEff))
                        upGradeEff.SetActive(false);
                }, 2f);
            }
        }


        protected override void OnInfoClickBtn()
        {
            InformController.Instance.OpenInformUI(HelpInfoType.SkillUpgrade);
        }

        protected override void OnRelationClickBtn()
        {
            SkillController.Instance.OpenSkillRelationUI();
        }
        protected override void OnAllBtn()
        {
            if (curFactionType == SkillFactionType.All)
                return;
            curFactionType = SkillFactionType.All;
            RefreshContent();
        }
        protected override void OnType1Btn()
        {
            if (curFactionType == SkillFactionType.Greed)
                return;
            curFactionType = SkillFactionType.Greed;
            RefreshContent();
        }
        protected override void OnType2Btn()
        {
            if (curFactionType == SkillFactionType.Rage)
                return;
            curFactionType = SkillFactionType.Rage;
            RefreshContent();
        }
        protected override void OnType3Btn()
        {
            if (curFactionType == SkillFactionType.Arrogance)
                return;
            curFactionType = SkillFactionType.Arrogance;
            RefreshContent();
        }
        protected override void OnType4Btn()
        {
            if (curFactionType == SkillFactionType.Jealousy)
                return;
            curFactionType = SkillFactionType.Jealousy;
            RefreshContent();
        }

        protected override void OnType5Btn()
        {
            if (curFactionType == SkillFactionType.BingeEating)
                return;
            curFactionType = SkillFactionType.BingeEating;
            RefreshContent();
        }

        protected override void OnOneUpgradeBtn()
        {
            if (!IsCanOneUpgrade)
                return;
            SkillController.Instance.SendSkillLvUp(0, true);
        }

        private void RefreshCharacterSpine()
        {
            ClearPetObject();
            GameUtils.LoadHeroSpine(baseUI, DataCenter.RoleData.GetCurHeroId(), e_spineNodeRtf, roleSpineGo);
        }

        private void ClearPetObject()
        {
            for (int i = 0; i < e_spineNodeRtf.childCount; i++)
            {
                Destroy(e_spineNodeRtf.GetChild(i).gameObject);
            }

            if (roleSpineGo != null)
            {
                baseUI.ReleaseGameObject(roleSpineGo);
                roleSpineGo = null;
            }
        }



    }
}
