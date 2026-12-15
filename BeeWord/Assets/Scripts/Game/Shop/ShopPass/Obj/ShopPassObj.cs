using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Base;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class ShopPassObj : ShopPassObjBase
    {
        public RectTransform content;
        public RectTransform SafePanel;
        public ShopPassTabObj levelTab;
        public ShopPassTabObj chapterTab;
        public ShopPassTabObj machineTab;
        public ShopPassTabObj arenaTab;

        //按钮页签滚动组件
        // public RectTransform BtnContent;
        //       public ScrollRect BtnScrollView;
        private WarriorDataHub dataHub => DataCenter.WarriorData;

        private BattlePassType curBattlePass;
        private List<BattlePassCfg> curList = new();
        private static readonly Color NormalTxtColor = new Color(222 / 255f, 181 / 255f, 159 / 255f);
        private static readonly Color SelectedTxtColor = new Color(1f, 240 / 255f, 205 / 255f);
        private Dictionary<BattlePassType, UIClickEvent> btns;

        private WarriorEntity warriorEntity;
        private List<BattlePassType> passTypeList = new();
        private int cantGetRewardIndex = -1;

        public override void Init()
        {
            base.Init();
            e_rewardScroll.baseUI = baseUI;
            // var scrollRect = e_rewardScroll.GetComponent<ScrollRect>();
            var rectScroll = e_rewardScroll.GetComponent<RectTransform>();
            // var rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta =
                new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            // rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));

            btns = new Dictionary<BattlePassType, UIClickEvent>
            {
                { BattlePassType.Level, levelTab.GetComponent<UIClickEvent>() },
                { BattlePassType.Chapter, chapterTab.GetComponent<UIClickEvent>() },
                { BattlePassType.Machine, machineTab.GetComponent<UIClickEvent>() },
                { BattlePassType.Arena, arenaTab.GetComponent<UIClickEvent>() },
            };
            levelTab.GetComponent<UIClickEvent>().AddClickListener(OnLevelOrderBtn);
            chapterTab.GetComponent<UIClickEvent>().AddClickListener(OnChapterOrderBtn);
            machineTab.GetComponent<UIClickEvent>().AddClickListener(OnMachineOrderBtn);
            arenaTab.GetComponent<UIClickEvent>().AddClickListener(OnArenaOrderBtn);

            var pos = SafePanel.transform.localPosition;
            SafePanel.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
        }

        public override void Refresh()
        {
            base.Refresh();
            passTypeList.Clear();

            //已经完成的通行证不显示入口
            // foreach (var item in dataHub.warriorAllGet)
            // {
            //     btns[(BattlePassType)item.Key].SetActive(!item.Value);
            // }

            if (!dataHub.warriorAllGet[(int)(BattlePassType.Level)])
            {
                passTypeList.Add(BattlePassType.Level);
            }

            if (!dataHub.warriorAllGet[(int)(BattlePassType.Chapter)])
            {
                passTypeList.Add(BattlePassType.Chapter);
            }

            bool isEquipUnlock = GameUtils.CheckModuleIsOpen(FunctionType.Equip, false);
            if (isEquipUnlock && !dataHub.warriorAllGet[(int)(BattlePassType.Machine)])
            {
                passTypeList.Add(BattlePassType.Machine);
            }

            bool isArenaUnlock = GameUtils.CheckModuleIsOpen(FunctionType.Arena, false);
            if (isArenaUnlock && !dataHub.warriorAllGet[(int)(BattlePassType.Arena)])
            {
                passTypeList.Add(BattlePassType.Arena);
            }

            levelTab.Refresh(passTypeList);
            chapterTab.Refresh(passTypeList);
            machineTab.Refresh(passTypeList);
            arenaTab.Refresh(passTypeList);
            RefreshText();
            if (!passTypeList.Contains(curBattlePass))
            {
                curBattlePass = passTypeList[0];
            }
            RefreshContent();
        }

        public override void OnShow()
        {
            base.OnShow();
            Refresh();
        }

        private void RefreshText()
        {
            e_descTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPassToken3);
            e_normalTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPassToken13);
            e_advanceTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPassToken14);
            GameUtils.SetLanImage(baseUI, e_languageImg, "passcard_1");
        }

        public override void OnClose()
        {
            // curBattlePass = BattlePassType.Level;
        }

        public override void RefreshContent()
        {
            base.RefreshContent();
            //gameObject.GetComponent<UISortObjHelper>().SortObjList(baseUI.BaseCanvas.sortingOrder);
            OnChangeWarrior(curBattlePass, true);
        }

        private void OnChangeWarrior(BattlePassType passType, bool isFirstIn = false)
        {
            curBattlePass = passType;
            if (isFirstIn)
            {
                BattlePassType redPointType = dataHub.GetFirstRedPointPassType(); 
                if (redPointType != BattlePassType.None && IsPassUnlocked(redPointType)) 
                { 
                    curBattlePass = redPointType;
                }

                if (curBattlePass == BattlePassType.None)
                {
                    foreach (var item in dataHub.warriorAllGet)
                    {
                        BattlePassType typ = (BattlePassType)item.Key;
                        if (!item.Value && IsPassUnlocked(typ))
                        {
                            curBattlePass = typ;
                            break;
                        }
                    }
                }
            }

            warriorEntity = dataHub.GetWarriorEntity(curBattlePass);
            RefreshTitleAndDesc();

            RefreshTabBtns();
            RefreshBgs();
            RefreshData();
            GetCantGetRewardIndex();
            ShowBuyBtn();
            RefreshSc();

            ShopController.Instance.SendReqBattlePassSync((int)curBattlePass);
        }

        private bool IsPassUnlocked(BattlePassType passType)
        {
            if (passType == BattlePassType.Machine)
                return GameUtils.CheckModuleIsOpen(FunctionType.Equip, false);
            if (passType == BattlePassType.Arena)
                return GameUtils.CheckModuleIsOpen(FunctionType.Arena, false);
            return true;
        }

        private void RefreshTitleAndDesc()
        {
            if (curBattlePass == BattlePassType.Level)
            {
                GameUtils.SetLanImage(baseUI, e_languageImg, "passcard_1");
                baseUI.SetImageSprite(e_dataIconImg, GameConst.ImageShopPath, "shop_passcard_icon_1");
                e_descTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPassToken3);
                //玩家等级
                e_dataTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13),
                    DataCenter.RoleData.RoleLv);
            }
            else if (curBattlePass == BattlePassType.Chapter)
            {
                GameUtils.SetLanImage(baseUI, e_languageImg, "passcard_2");
                baseUI.SetImageSprite(e_dataIconImg, GameConst.ImageShopPath, "shop_passcard_icon_2");
                e_descTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPassToken5);
                //通关的章节
                int passLevel = DataCenter.AdventureData.PassLevel;
                e_dataTxt.text = $"{passLevel / 100}-{passLevel % 100}";
            }
            else if (curBattlePass == BattlePassType.Machine)
            {
                GameUtils.SetLanImage(baseUI, e_languageImg, "passcard_3");
                baseUI.SetImageSprite(e_dataIconImg, GameConst.ImageShopPath, "shop_passcard_icon_3");
                e_descTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPassToken7);
                //扭蛋机等级
                e_dataTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13),
                    DataCenter.RoleData.SlotLv);
            }
            else if (curBattlePass == BattlePassType.Arena)
            {
                GameUtils.SetLanImage(baseUI, e_languageImg, "passcard_4");
                baseUI.SetImageSprite(e_dataIconImg, GameConst.ImageShopPath, "shop_passcard_icon_4");
                e_descTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPassToken9);
                //玩家累计战斗场次
                e_dataTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPassToken15),
                    DataCenter.ArenaData.TotalChallenges);
            }
        }

        private void RefreshTabBtns()
        {
            levelTab.BtnStatus(curBattlePass);
            chapterTab.BtnStatus(curBattlePass);
            machineTab.BtnStatus(curBattlePass);
            arenaTab.BtnStatus(curBattlePass);

            foreach (var item in btns)
            {
                if (item.Key == curBattlePass)
                {
                    BtnSelect(item.Value);
                }
                else
                    BtnUnSelect(item.Value);
            }
        }

        private void BtnSelect(UIClickEvent btn)
        {
            btn.transform.GetChild(0).gameObject.SetActive(false);
            btn.transform.GetChild(1).gameObject.SetActive(true);
        }

        private void BtnUnSelect(UIClickEvent btn)
        {
            btn.transform.GetChild(0).gameObject.SetActive(true);
            btn.transform.GetChild(1).gameObject.SetActive(false);
        }

        private void RefreshBgs()
        {
            e_levelBgGo.SetActive(curBattlePass == BattlePassType.Level);
            e_chapterBgGo.SetActive(curBattlePass == BattlePassType.Chapter);
            e_machineBgGo.SetActive(curBattlePass == BattlePassType.Machine);
            e_arenaBgGo.SetActive(curBattlePass == BattlePassType.Arena);
        }

        private void RefreshData()
        {
            curList.Clear();
            var cfgs = warriorEntity.WarriorCfgDic;
            foreach (var item in cfgs)
            {
                curList.Add(item.Value);
            }
        }

        private void ShowBuyBtn()
        {
            if (dataHub.GetWarriorEntity(curBattlePass).IsBuy)
            {
                e_priceTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPassToken12);
                GameUtils.SetGrey(e_buyBtn.GetComponent<Image>(), true);
            }
            else
            {
                e_priceTxt.text = PayController.Instance.GetLocalizePrice(warriorEntity.PayStr);
                GameUtils.SetGrey(e_buyBtn.GetComponent<Image>(), false);
            }
        }

        private void RefreshSc()
        {
            e_rewardScroll.RefillCells(curList.Count);
            RETime.Instance.CreateSchedule(() =>
            {
                if (!GameUtils.IsNull(content))
                    content.anchoredPosition = new Vector2(0, GetContenPos() * 200);
            }, 0.1f);
        }

        // private void RefreshBtnSc()
        // {
        //     float posX = 0;
        //     float viewWidth = BtnScrollView.GetComponent<RectTransform>().sizeDelta.x;
        //     if (btns[curBattlePass].GetComponent<RectTransform>().anchoredPosition.x > viewWidth)
        //     {
        //         posX = 1;
        //     }
        //     BtnScrollView.normalizedPosition = new Vector2(posX, 0);
        //     
        // }

        // private void RefreshView()
        // {
        // 	var canvas = ManagerCenter.UiMgr.GetMainCanvas().GetComponent<Canvas>();
        //
        // 	float y = GameUtils.GetAdaptHeight(1125f);
        // 	scrollBg.sizeDelta = new Vector2(scrollBg.sizeDelta.x, y);
        // 	float y1 = GameUtils.GetAdaptHeight(770f);
        // 	scrollView.sizeDelta = new Vector2(scrollView.sizeDelta.x, y1);
        // }

        private int GetContenPos()
        {
            /*1.当存在可领取普通奖励时，定位到当前可领取的奖励栏。
              2.当前没有可领取的普通奖励时，则定位至最近一个可继续领取的豪华奖励栏。
              3.若普通和豪华奖励均领取，则定位至下一档奖励栏。*/
            int index_1 = -1;
            int index_2 = -1;
            for (int i = 0; i < curList.Count; i++)
            {
                WarriorState state = warriorEntity.GetState(curList[i].Id);
                if (state == WarriorState.State2 || state == WarriorState.State4 || state == WarriorState.State5)
                {
                    return i;
                }

                if (index_1 == -1)
                {
                    if (state == WarriorState.State3)
                    {
                        index_1 = i;
                    }
                }

                if (index_2 == -1)
                {
                    if (state == WarriorState.State1)
                    {
                        index_2 = i;
                    }
                }
            }

            if (index_1 != -1)
            {
                return index_1;
            }

            if (index_2 != -1)
            {
                return index_2;
            }

            return 0;
        }

        public void SetTabType(int typ)
        {
            curBattlePass = (BattlePassType)typ;
        }

        /// <summary>
        /// 获取未达成条件的最近的索引
        /// </summary>
        private void GetCantGetRewardIndex()
        {
            for (var i = 0; i < curList.Count; i++)
            {
                var state = warriorEntity.GetState(curList[i].Id);
                if (state == WarriorState.State1)
                {
                    cantGetRewardIndex = i;
                    return;
                }
            }
        }

        protected override void OnRewardScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as ShopPassObjRewardCell;
            cell.SetParentUI(baseUI);
            cell.Init();
        }

        protected override void OnRewardScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as ShopPassObjRewardCell;
            cell.Refresh(warriorEntity, curList[idx], cantGetRewardIndex-1 == idx, idx,curList.Count);
        }

        private void OnLevelOrderBtn()
        {
            OnChangeWarrior(BattlePassType.Level);
        }

        private void OnChapterOrderBtn()
        {
            OnChangeWarrior(BattlePassType.Chapter);
        }

        private void OnMachineOrderBtn()
        {
            OnChangeWarrior(BattlePassType.Machine);
        }

        private void OnArenaOrderBtn()
        {
            OnChangeWarrior(BattlePassType.Arena);
        }

        public override void InitEventListener()
        {
            GameEvent.PayContainer.AddListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBattlePassSync, HandleBattlePassSync);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawBattlePassReward,
                HandleDrawBattlePassReward);
            DataEvent.MainContainer.AddListener<int>(MainDataType.PlayerUP, HandlePlayerUp);
        }

        public override void RemoveEventListener()
        {
            GameEvent.PayContainer.RemoveListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBattlePassSync, HandleBattlePassSync);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawBattlePassReward,
                HandleDrawBattlePassReward);
            DataEvent.MainContainer.RemoveListener<int>(MainDataType.PlayerUP, HandlePlayerUp);
        }

        private void HandlePayReward(int id, Rewards rewards)
        {
            var rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(id);
            var actType = (RechargeActType)rechargeCfg.ActType;
            if (actType == RechargeActType.LevelPass || actType == RechargeActType.MachinePass
                                                     || actType == RechargeActType.ChapterPass ||
                                                     actType == RechargeActType.ArenaPass
                                                     || actType == RechargeActType.AltarPass ||
                                                     actType == RechargeActType.ShadowPass)
            {
                RefreshContent();
            }
        }

        private void HandleBattlePassSync(IMessage message)
        {
            var data = message as RspBattlePassSync;
            if (data?.Status != 0)
            {
                return;
            }

            e_rewardScroll.RefreshAll();
        }

        private void HandleDrawBattlePassReward(IMessage message)
        {
            var data = message as RspDrawBattlePassReward;
            if (data?.Status != 0)
            {
                return;
            }

            e_rewardScroll.RefreshAll();
        }

        private void HandlePlayerUp(int oldLv)
        {
            e_rewardScroll.RefreshAll();
        }

        protected override void OnBuyBtn()
        {
            if (warriorEntity.IsBuy)
            {
                return;
            }

            PayController.Instance.Pay(warriorEntity.PayId);
        }
    }
}