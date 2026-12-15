using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System.Collections.Generic;
using Slot.Data;
using Qd.Proto;
using Google.Protobuf;
using System.Linq;
namespace Slot.Game
{
	public class SoulGearResolveUI : SoulGearResolveUIBase
	{
        public SoulGearSelectObj[] soulGearSelects;
        private List<SoulGearEntity> soulGears;
        private Dictionary<long,bool> selectDatas = new Dictionary<long, bool>();
        public override void Init()
        {
            base.Init(); 
            e_soulScroll.SetOnInstantiateCellAction(OnInitAction);
            e_soulScroll.SetRefreshAction(OnRefreshAction);
            //InitScrollSize(e_soulScroll);
        }
        public override void Refresh()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString("ConfDinoSoul_Tips14");
            e_resolveTxt.text = ConfigCenter.GetGlobalString("ConfDinoSoul_Tips6");
            e_selectTxt.text = ConfigCenter.GetGlobalString("ConfDinoSoul_Tips17");
            soulGears = DataCenter.SoulGearData.GetSortNoEquip(); 
            int count = soulGears.Count;
            foreach (SoulGearSelectObj gearSelectObj in soulGearSelects)
                gearSelectObj.SeSelect(false);
            selectDatas.Clear();
            e_soulScroll.RefillCells(count);   
            foreach(SoulGearSelectObj gearSelectObj in soulGearSelects)
            {
                gearSelectObj.SetClickCall((p) =>
                {
                    selectDatas.Clear();
                    foreach (SoulGearSelectObj selectObj in soulGearSelects)
                    {
                        foreach (SoulGearEntity gearEntity in soulGears)
                        {
                            int qlt = selectObj.IsSelect ? selectObj.Qlt : 0;
                            if (gearEntity.Cfg.Qlt == qlt && !gearEntity.IsLock)
                                selectDatas.Add(gearEntity.PId, true);
                        }
                    }
                    e_soulScroll.RefreshAll();
                });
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

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDismissDinoSoul, HandleDismissDinoSoul);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLockDinoSoul, HandleLockDinoSoul);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWearDinoSoul, HandleWearDinoSoul);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDismissDinoSoul, HandleDismissDinoSoul);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLockDinoSoul, HandleLockDinoSoul);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWearDinoSoul, HandleWearDinoSoul);
        }

        private void HandleWearDinoSoul(IMessage message)
        {
            var data = message as RspWearDinoSoul;
            if (data.Status != 0)
            {
                return;
            }
            soulGears = DataCenter.SoulGearData.GetSortNoEquip();
            Refresh();
        }

        private void HandleLockDinoSoul(IMessage message)
        {
            var data = message as RspLockDinoSoul;
            if (data.Status != 0)
            {
                return;
            }
            Refresh();
        }

        private void HandleDismissDinoSoul(IMessage message)
        {
            RspDismissDinoSoul data = message as RspDismissDinoSoul;
            if (data.Status != 0)
                return; 
            Refresh();
        }

        private void OnInitAction(BaseCell cell)
        {
            SoulGearCell guideCell = cell as SoulGearCell;
            guideCell.SetParentUI(this);
            guideCell.Init();
        }

        private void OnRefreshAction(int index, BaseCell cell)
        {
            SoulGearCell guideCell = cell as SoulGearCell;
            SoulGearEntity gearEntity = soulGears[index];
            bool isSelect = selectDatas.ContainsKey(gearEntity.PId);
            guideCell.ShowSelect(isSelect);
            guideCell.SetData(gearEntity);
            guideCell.SetClickCall(SetItemCliak);
            guideCell.SetLongClockCall(SetLongItemCliak);
        }

        private void SetLongItemCliak(SoulGearCell cell)
        {
            if(DataCenter.SoulGearData.ComSoulGears.TryGetValue((SoulGearType)cell.Entity.Cfg.Type, out SoulGearEquipEntity soulGearEquip) && soulGearEquip.EquipPId != 0)
            { 
                SoulGearController.Instance.OpenSoulGearEquipUI(soulGearEquip.EquipPId, cell.Entity.PId);
                return;
            }
            SoulGearController.Instance.OpenSoulGearEquipUI(0, cell.Entity.PId);
        }

        private void SetItemCliak(SoulGearCell cell)
        {
            if(cell.Entity.IsLock)
            {
                ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfDinoSoul_Tips13"));
                return;
            }
            if(selectDatas.ContainsKey(cell.Entity.PId))
                selectDatas.Remove(cell.Entity.PId);
            else
                selectDatas.Add(cell.Entity.PId, true);
            e_soulScroll.RefreshAll();
        }

        protected override void OnResolveBtn()
        {
            List<long> select = selectDatas.Keys.ToList();
            if(select.Count == 0)
            {
                ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfDinoSoul_Tips36"));
                return;
            }
            SoulGearController.Instance.OpenSoulResolvePopUI(select);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}
