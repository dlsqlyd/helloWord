using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;
using System.Linq;
using Qd.Proto;
using Google.Protobuf;
namespace Slot.Game
{
	public class SoulGearObj : SoulGearObjBase
	{
        public SoulGearSuitPopObj gearSuitPopObj;
        public SoulGearSuitObj[] SoulGearSuits;
        public List<SoulGearCell> SoulGearCells;
        private List<SoulGearEntity> soulGears;
        public override void Init()
        {
            base.Init();
            e_soulScroll.SetOnInstantiateCellAction(OnInitAction);
            e_soulScroll.SetRefreshAction(OnRefreshAction);
            InitScrollSize(e_soulScroll);
            gearSuitPopObj.SetBaseUI(baseUI);
            gearSuitPopObj.Init();
        }

        public override void Refresh()
        {
            base.Refresh();
            int count = DataCenter.SoulGearData.GetBagCount();
            soulGears = DataCenter.SoulGearData.GetSortNoEquip();
            e_attrTxt.text = ConfigCenter.GetGlobalString("ConfDinoSoul_Tips2");
            e_oneStrengTxt.text = ConfigCenter.GetGlobalString("ConfDinoSoul_Tips3");
            e_bagNumTxt.text = ConfigCenter.GetGlobalString("ConfDinoSoul_Tips4") + $": {soulGears.Count}/{count}";
            e_guideTxt.text = ConfigCenter.GetGlobalString("ConfDinoSoul_Tips5");
            e_resolveTxt.text = ConfigCenter.GetGlobalString("ConfDinoSoul_Tips6");
            //立即同步
            SoulGearController.Instance.SyncAllPower(0);
            e_soulScroll.RefillCells(count);
            RefreshEquips();
            var buyNum = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.DinoSoulBagBuyNum).ValueList;
            bool isMaxBag = DataCenter.SoulGearData.AddCapTimes >= buyNum.Count;
            e_bagNumBtn.gameObject.SetActive(!isMaxBag);
            foreach (SoulGearSuitObj gearSuitObj in SoulGearSuits)
            {
                gearSuitObj.SetBaseUI(this.baseUI);
                gearSuitObj.Init();
                gearSuitObj.Refresh();
                gearSuitObj.transform.SetParent(e_hideRtf, false);
                gearSuitObj.gameObject.SetActive(true);
            }
            //套装ui处理
            int index = 0;
            var soulSuitGears = SoulGearSuits.ToList();
            Dictionary<int, bool> temp = new Dictionary<int, bool>();
            foreach (SoulGearEquipEntity equipEntity in DataCenter.SoulGearData.ComSoulGears.Values)
            {
                if (equipEntity.EquipPId == 0)
                    continue;
                SoulGearEntity gearEntity = DataCenter.SoulGearData.GetSoulGearEntity(equipEntity.EquipPId);
                int suit = gearEntity.Cfg.Suit;
                if (suit != 0 && !temp.ContainsKey(suit))
                {
                    temp.Add(suit, true);
                    SoulGearSuitObj gearSuitObj = soulSuitGears.Find(p => p.SuitId == suit);
                    if (index >= 3)
                        gearSuitObj.transform.SetParent(e_suitsTopRtf, false);
                    else
                        gearSuitObj.transform.SetParent(e_suitsButtomRtf, false);
                    index++;
                    gearSuitObj.Refresh();
                }
            }
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWearDinoSoul, HandleWearDinoSoul);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLockDinoSoul, HandleLockDinoSoul);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpLvDinoSoul, HandleUpLvDinoSoul);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspAddCapDinoSoul, HandleAddCapDinoSoul);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDismissDinoSoul, HandleDismissDinoSoul);     //分解
            DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMoniWearDinoSoul, HandleMoniWearDinoSoul);   //战力请求
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWearDinoSoul, HandleWearDinoSoul);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLockDinoSoul, HandleLockDinoSoul);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpLvDinoSoul, HandleUpLvDinoSoul);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspAddCapDinoSoul, HandleAddCapDinoSoul);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDismissDinoSoul, HandleDismissDinoSoul);     //分解
            DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMoniWearDinoSoul, HandleMoniWearDinoSoul);
        }

        private void HandleMoniWearDinoSoul(IMessage message)
        {
            var data = message as RspMoniWearDinoSoul;
            if (data.Status != 0)
            {
                return;
            }
            SoulGearController.Instance.SyncAllPower();
            e_soulScroll.RefreshAll();
        }

        private void HandleDismissDinoSoul(IMessage message)
        {
            RspDismissDinoSoul data = message as RspDismissDinoSoul;
            if (data.Status != 0)
            {
                return;
            }
            GameUtils.ShowServerRewards(data.RewardRes);
            Refresh();
        }

        private void HandleItemNumChange(int itemId)
        {
            if (itemId == ItemConst.SoulGearUP)
                Refresh();
        }

        private void HandleAddCapDinoSoul(IMessage message)
        {
            var data = message as RspAddCapDinoSoul;
            if (data.Status != 0)
            {
                return;
            }
            Refresh();
        }

        private void HandleUpLvDinoSoul(IMessage message)
        {
            var data = message as RspUpLvDinoSoul;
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

        //刷新穿戴
        private void RefreshEquips()
        {
            foreach (SoulGearCell cell in SoulGearCells)
            {
                cell.SetParentUI(this.baseUI);
                cell.Init();
                if (DataCenter.SoulGearData.ComSoulGears.TryGetValue(cell.Type, out SoulGearEquipEntity equipEntity) && equipEntity.EquipPId != 0)
                {
                    long pId = equipEntity.EquipPId;
                    SoulGearEntity gearEntity = DataCenter.SoulGearData.GetSoulGearEntity(pId);
                    cell.SetData(gearEntity);
                    cell.ShowLock(false);
                    cell.ShowRedGo(cell.Entity.IsPartUPLv());
                    cell.ShowUP(false);
                }
                else
                {
                    cell.ShowConetnt(false);
                }
                cell.SetClickCall(OnSouCellBtn);
            }
        }

        private void OnSouCellBtn(SoulGearCell cell)
        {
            SoulGearController.Instance.OpenSoulGearEquipUI(cell.Entity.PId, 0);
        }

        private void OnInitAction(BaseCell cell)
        {
            SoulGearCell guideCell = cell as SoulGearCell;
            guideCell.SetParentUI(this.baseUI);
            guideCell.Init();
        }

        private void OnRefreshAction(int index, BaseCell cell)
        {
            SoulGearCell guideCell = cell as SoulGearCell;
            if (index < soulGears.Count)
            {
                SoulGearEntity soulGear = soulGears[index];
                guideCell.SetData(soulGear);
                guideCell.SetClickCall(OnCellClick);
                guideCell.ShowConetnt(true);
                guideCell.ShowStrengLv(false);
                bool isUP = DataCenter.SoulGearData.SoulGearIsUPCom(soulGear);
                guideCell.ShowUP(isUP);
                //guideCell.ShowRedGo(isUP);
            }
            else
            {
                guideCell.ShowConetnt(false);
                guideCell.SetClickCall(null);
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

        private void OnCellClick(SoulGearCell cell)
        {
            SoulGearEquipEntity soulGear = DataCenter.SoulGearData.GetSoulPart((SoulGearType)cell.Entity.Cfg.Type);
            if (soulGear == null || soulGear.EquipPId == 0)
            {
                //未装备
                SoulGearController.Instance.OpenSoulGearEquipUI(0, cell.Entity.PId);
            }
            else
            {
                SoulGearController.Instance.OpenSoulGearEquipUI(soulGear.EquipPId, cell.Entity.PId);
            }
        }

        protected override void OnGuideBtn()
        {
            SoulGearController.Instance.OpenSoulGearGuideUI();
        }

        protected override void OnResolveBtn()
        {
            SoulGearController.Instance.OpenSoulGearResolveUI();
        }

        protected override void OnBagNumBtn()
        {
            //背包扩展
            // 活动结束二次弹窗
            var buyNum = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.DinoSoulBagBuyNum).ValueList;
            var buyCost = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.DinoSoulBagBuyCost).ValueList;
            int addCapNum = DataCenter.SoulGearData.AddCapTimes;
            if (addCapNum >= buyNum.Count)
            {
                return;
            }

            string conettn = "";// ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDinoSoul_Tips7, buyNum[addCapNum]);
            var tipsData = new CommonTipsPopUI.TipsData()
            {
                ShowBtnState = 1,
                Title = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips),
                Content = conettn,
                ItemId = ItemConst.DiamondId,
                LimitNum = buyCost[addCapNum],
                OkCall = () =>
                {
                    long count = DataCenter.BagData.GetItemNum(ItemConst.DiamondId);
                    if (count < buyCost[addCapNum])
                    {
                        ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfEquip29"));
                        return;
                    }
                    SoulGearController.Instance.SendReqAddCapDinoSoul();
                },
                CancelCall = () =>
                {
                }
            };
            CommonPopUIController.Instance.OpenTips(tipsData);
        }

        protected override void OnAttrBtn()
        {
            var attr = SoulGearController.Instance.GetAttr();
            SoulGearController.Instance.OpenSoulGearAttributeUI(attr);
        }

        protected override void OnOneStrengBtn()
        {
            List<SoulGearEquipEntity> tempData = DataCenter.SoulGearData.ComSoulGears.Values.ToList();
            var checkTempData = tempData.FindAll(p => p.EquipPId != 0);
            long num = DataCenter.BagData.GetItemNum(ItemConst.SoulGearUP);
            if (num == 0 || checkTempData.Count == 0)
            {
                ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfDinoSoul_Tips35"));
                return;
            }
            Dictionary<int, int> upLv = DataCenter.SoulGearData.CheckOneStreng();
            if (upLv.Count == 0)
            {
                ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfDinoSoul_Tips35"));
                return;
            }
            SoulGearController.Instance.SendReqUpLvDinoSoul(upLv);
        }
    }
}
