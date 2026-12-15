using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using System.Collections.Generic;
using Slot.Config;
using System;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
	public class SoulGearRefineObj : SoulGearRefineObjBase
	{
        public SoulGearCell soulGearCell;
        public SoulRefineItemObj []soulRefineItem;
        public CommonRes1Obj commonRes1Obj;
        public SoulRefineAttriTipsObj soulRefineAttriTipsObj;
        public SoulRefineTipsObj soulRefineTipsObj;

        private SoulGearDataHub dataHub => DataCenter.SoulGearData;

        private List<SoulGearEntity> refineSoulGears;
        private int selectRefineIndex = -1;
        private SoulGearEntity curSoulEntity;
        public override void Init()
        {
            base.Init();
            e_soulScroll.baseUI = this.baseUI;
            soulGearCell.SetParentUI(this.baseUI);
            soulGearCell.Init();
            InitScrollSize(e_soulScroll);
            commonRes1Obj.SetBaseUI(baseUI);
            commonRes1Obj.Init();
        }
        public override void Refresh()
        {

        }

        public override void RefreshContent()
        {
            ResetPanel();

            var notSaveEntity = dataHub.GetRefineNotUseDealSoul();
            if (notSaveEntity != null)
            {
                selectRefineIndex = notSaveEntity.AttrIndex;
                AddRefineSoul(notSaveEntity, false);
                SoulGearController.Instance.OpenSoulRefineResultUI(notSaveEntity); // 如果有未保存的龙魂，则直接打开龙魂洗练保存界面
            }
            else
            {
                ClearRefineSoul();
            }
        }

        private void InitScrollSize(REScrollRectBase scrollRectBase)
        {
            var scrollRect = scrollRectBase.GetComponent<ScrollRect>();
            var rectScroll = scrollRectBase.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
        }

        private void ResetPanel()
        {
            soulRefineAttriTipsObj.gameObject.SetActive(false);
            soulRefineTipsObj.gameObject.SetActive(false);
        }

        private void RefreshCostObj()
        {
            int cost = curSoulEntity.GetRefineCost();
            commonRes1Obj.SetData(ItemConst.SoulRefine, cost, baseUI);
        }

        // 放置需要洗练的龙魂
        private void AddRefineSoul(SoulGearEntity soulGear, bool showEffect)
        {
            curSoulEntity = soulGear;
            RefreshCostObj();
            RefreshRefineBtn();
            this.soulGearCell.SetData(soulGear,true);
            this.soulGearCell.gameObject.SetActive(true);
            // e_refineBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDinoSoul_Tips42);
            // int washNum = soulGear.GetWashNum();
            // e_refineTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDinoSoul_Tips44, washNum, soulGear.Cfg.RefineLimit);
            //
            for (int i = 0; i < soulRefineItem.Length; i++)
            {
                SoulRefineItemObj refineItemObj = soulRefineItem[i];
                refineItemObj.SetData(soulGear, i, selectRefineIndex, showEffect);
                refineItemObj.SetTipsClickCall((soul,pos, index) => 
                {
                    soulRefineAttriTipsObj.gameObject.SetActive(true);
                    soulRefineAttriTipsObj.Refresh();
                    soulRefineAttriTipsObj.SetData(soul, index);
                    soulRefineAttriTipsObj.e_contentRtf.position = pos;
                    Vector3 localPos = soulRefineAttriTipsObj.transform.localPosition;
                    localPos.z = 0;
                    soulRefineAttriTipsObj.transform.localPosition = localPos; 
                });

                refineItemObj.SetClickCall((index) => 
                {
                    selectRefineIndex = index;
                    soulGear.SetAttrIndex(index);
                    foreach (SoulRefineItemObj item in soulRefineItem)
                    {
                        item.SetSelectStatus(item.Index == index);
                    }
                    RefreshRefineBtn();
                });
            }
            //
            e_tapContentGo.SetActive(false);
            e_refineContentGo.SetActive(true);
            e_changeBtn.SetActive(true);
        }

        // 清除已放置的龙魂材料
        private void ClearRefineSoul()
        {
            selectRefineIndex = -1;
            curSoulEntity = null;
            // e_selectTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDinoSoul_Tips43);
            soulGearCell.gameObject.SetActive(false);
            refineSoulGears = DataCenter.SoulGearData.GetRefineSoul();
            e_tapContentGo.SetActive(true);
            e_refineContentGo.SetActive(false);
            int count = DataCenter.SoulGearData.GetBagCount();
            e_soulScroll.RefillCells(count);
            e_changeBtn.SetActive(false);
        }

        protected override void OnSoulScrollInit(BaseCell baseCell)
        { 
            SoulGearCell cell = baseCell as SoulGearCell;
            cell.SetParentUI(this.baseUI);
            cell.Init();
        }

        protected override void OnSoulScrollRefresh(int index, BaseCell cell)
        { 
            SoulGearCell guideCell = cell as SoulGearCell;
            if (index < refineSoulGears.Count)
            {
                SoulGearEntity soulGear = refineSoulGears[index];
                guideCell.SetData(soulGear,true);
                guideCell.SetClickCall(SoulItemClick);
                guideCell.ShowConetnt(true);
                guideCell.ShowStrengLv(false); 
                guideCell.ShowUP(false); 
            }
            else
            {
                guideCell.ShowConetnt(false);
                guideCell.SetClickCall(null);
            }
        }

        private void SoulItemClick(SoulGearCell cell)
        {
            SoulGearEquipEntity soulGear = DataCenter.SoulGearData.GetSoulPart((SoulGearType)cell.Entity.Cfg.Type);
            if (soulGear == null || soulGear.EquipPId == cell.Entity.PId)
            {
                //未装备
                SoulGearController.Instance.OpenSoulGearEquipUI(0, cell.Entity.PId,1);
            }
            else
            {
                SoulGearController.Instance.OpenSoulGearEquipUI(soulGear.EquipPId, cell.Entity.PId,1);
            }
        }

        private void ShowTips()
        {
            soulRefineTipsObj.gameObject.SetActive(true);
            // soulRefineTipsObj.SetData(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDinoSoul_Tips45));
        }

        private void RefreshRefineBtn()
        {
            bool bGrey = selectRefineIndex < 0;
            GameUtils.SetGrey(e_refineBtn.transform, bGrey);
            GameUtils.SetGreyText(e_refineBtnTxt, bGrey);
        }

        protected override void OnAddBtn()
        {
            // ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDinoSoul_Tips43));
        }

        protected override void OnTipsBtn()
        {
            ShowTips();
        }

        protected override void OnChangeBtn()
        {
            ClearRefineSoul();
        }

        protected override void OnRefineBtn()
        {
            if (selectRefineIndex < 0)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDinoSoul_Tips60));
                return;
            }

            int cost = curSoulEntity.GetRefineCost();
            long ownNum = DataCenter.BagData.GetItemNum(ItemConst.SoulRefine);
            if (ownNum < cost)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon3));
                return;
            }


            // 是否已经洗炼过
            bool isWash = curSoulEntity.IsWash(selectRefineIndex);
            if (isWash)
            {
                SoulGearController.Instance.SendReqRefineDinoSoul(curSoulEntity.PId, selectRefineIndex);
                return;
            }

            int max = curSoulEntity.Cfg.RefineLimit;
            long washNum = curSoulEntity.GetWashNum();
            // string content = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDinoSoul_Tips49, max, washNum, max);
            // string tips1 = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDinoSoul_Tips50);
            // var tipsData = new CommonTipsPopUI.TipsData()
            // {
            //     Title = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips),
            //     Content = content,
            //     Tips1 = tips1,
            //     OkCall = () =>
            //     {
            //         SoulGearController.Instance.SendReqRefineDinoSoul(curSoulEntity.PId, selectRefineIndex);
            //     },
            // };
            // CommonPopUIController.Instance.OpenTips(tipsData);
        }

        public override void InitEventListener()
        {
            //commonRes1Obj.InitEventListener();
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRefineDinoSoul, HandleRefineDinoSoul);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUseRefineAttrDinoSoul, HandleUseRefineAttrDinoSoul);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLockDinoSoul, HandleLockDinoSoul);
            DataEvent.SoulContainer.AddListener<SoulGearEntity>(SoulEventType.PutRefine, HandlePutRefine);
        }

        public override void RemoveEventListener()
        {
            //commonRes1Obj.RemoveEventListener();
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRefineDinoSoul, HandleRefineDinoSoul);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUseRefineAttrDinoSoul, HandleUseRefineAttrDinoSoul);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLockDinoSoul, HandleLockDinoSoul);
            DataEvent.SoulContainer.RemoveListener<SoulGearEntity>(SoulEventType.PutRefine, HandlePutRefine);
        }

        private void HandleRefineDinoSoul(IMessage message)
        {
            RspRefineDinoSoul data = message as RspRefineDinoSoul;
            if (data.Status != 0) return;

            SoulGearController.Instance.OpenSoulRefineResultUI(curSoulEntity); // 打开保存龙魂洗练结果界面
        }

        private void HandleUseRefineAttrDinoSoul(IMessage message)
        {
            RspUseRefineAttrDinoSoul data = message as RspUseRefineAttrDinoSoul;
            if (data.Status != 0) return;

            AddRefineSoul(curSoulEntity, true);

            //ClearRefineSoul(); // 保存成功之后需要清理一下界面
        }

        private void HandleLockDinoSoul(IMessage message)
        {
            var data = message as RspLockDinoSoul;
            if (data.Status != 0)
            {
                return;
            }

            if (curSoulEntity == null)
            {
                e_soulScroll.RefreshAll();
            }
        }

        private void HandlePutRefine(SoulGearEntity entity)
        {
            AddRefineSoul(entity, false);
        }

    }
}
