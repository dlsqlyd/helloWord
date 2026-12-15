using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;
using UnityEngine;
using SP.Base;
using SP.Framework;

namespace Slot.Game
{
    public class ActivitySecretObj : ActivitySecretObjBase
    {
        public List<ActivitySecretRewardCell> rewardNodes;
        public ActivitySecretRewardCell rewardSelect;

        public Animator animator;

        private readonly string summon_anim_name = "activity_secret_obj_summon";

        private ActivitySecretDataHub dataHub => DataCenter.ActivitySecretData;

        private int summonTyp;
        private Rewards summonRewards;
        private bool lockTouch = false;

        public override void Init()
        {
            base.Init();
            for (int i = 0; i < rewardNodes.Count; i++)
            {
                var nodeObj = rewardNodes[i];
                nodeObj.SetParentUI(baseUI);
                nodeObj.Init();
            }
        }

        public override void Refresh()
        {
            lockTouch = false;
            animator.Rebind();
            animator.enabled = false;
            rewardSelect.SetParentUI(baseUI);
            RefrehPanel();
        }

        public override void OnHide()
        {
            for (int i = 0; i < rewardNodes.Count; i++)
            {
                var nodeObj = rewardNodes[i];
                if (nodeObj.rewardEntity != null) nodeObj.rewardEntity.tmpSelectIdx = -1;
            }
        }

        private void RefrehPanel()
        {
            RefreshTexts();
            RefreshTime();
            RefreshSummonRewards();
            RefreshBtns(dataHub.GetOptionalEntitiy().bSelected);
        }

        private void RefreshTexts()
        {
            // e_chooseBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_Tips119);
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConActivitySecretStoneSummonName1);
            // int remainCount = dataHub.secretCfg.GuaranteedNum - dataHub.summonTimes;
            // if (remainCount <= 0)
            //     e_SummonTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConActivitySecretStoneSummonText8);
            // else
            // {
            //     e_SummonTipsTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConActivitySecretStoneSummonText7), remainCount);
            // }
            // e_oneGachaTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConActivitySecretStoneSummonText10);
            // e_tenGachaTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConActivitySecretStoneSummonText11);
        }

        private void RefreshSummonRewards()
        {
            var dataList = dataHub.secretCfg.FdRewards;
            for (int i = 0; i < rewardNodes.Count; i++)
            {
                var nodeObj = rewardNodes[i];
                nodeObj.Refresh(dataList[i][0], i);
            }
            rewardSelect.Refresh(dataHub.GetOptionalEntitiy(), OnChooseReward);
        }

        private void RefreshBtns(bool bAllChoosed)
        {
            e_chooseBtn.gameObject.SetActive(!bAllChoosed);
            e_chooseBtn1.gameObject.SetActive(!bAllChoosed);
            e_chooseBtn2.gameObject.SetActive(bAllChoosed);
            e_summonOneGo.SetActive(bAllChoosed);
            e_summonTenGo.SetActive(bAllChoosed);
            if (bAllChoosed)
            {
                RefreshSummonBtnCost();
            }
        }

        private void RefreshSummonBtnCost()
        {
            long ticketNum = DataCenter.BagData.GetItemNum(ItemConst.ActSecretSummonTicket);
            if (ticketNum >= dataHub.summonTenCostTicket)
            {
                e_oneConsumeTxt.text = $"<color={GameConst.Green1Golor}>{ticketNum}</color>/{dataHub.summonOneCostTicket}";
                e_tenConsumeTxt.text = $"<color={GameConst.Green1Golor}>{ticketNum}</color>/{dataHub.summonTenCostTicket}";
                return;
            }

            if (ticketNum >= dataHub.summonOneCostTicket)
            {
                e_oneConsumeTxt.text = $"<color={GameConst.Green1Golor}>{ticketNum}</color>/{dataHub.summonOneCostTicket}";
                e_tenConsumeTxt.text = $"<color={GameConst.Red1Color}>{ticketNum}</color>/{dataHub.summonTenCostTicket}";
                return;
            }

            e_oneConsumeTxt.text = $"<color={GameConst.Red1Color}>{ticketNum}</color>/{dataHub.summonOneCostTicket}";
            e_tenConsumeTxt.text = $"<color={GameConst.Red1Color}>{ticketNum}</color>/{dataHub.summonTenCostTicket}";
        }

      

        private bool CheckTicketEnough(int time)
        {
            long ticketNum = DataCenter.BagData.GetItemNum(ItemConst.ActSecretSummonTicket);
            int needCost = time * dataHub.summonOneCostTicket;
            return ticketNum >= needCost;
        }

        private void SummonAndPlayAnim(int typ)
        {
            bool bEnough = CheckTicketEnough(typ == 0 ? 1 : 10);
            if (!bEnough)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon3));
                return;
            }

            if (!animator)
            {
                SendSummon(typ);
                return;
            }

            animator.enabled = true;
            lockTouch = true;
            RETime.Instance.CreateSchedule(() =>
            {
                if (!GameUtils.IsNull(animator))
                {
                    animator.Rebind();
                    animator.enabled = false;
                }
                SendSummon(typ);
                lockTouch = false;
            }, 1.1f);
        }

        private void SendSummon(int typ)
        {
            ActivityController.Instance.SendStoneGaCha(typ);
        }

        private void OnChooseReward(int pos, int idx)
        {
            rewardSelect.Refresh(idx);
            RefreshBtns(true);
            ActivityController.Instance.SendStoneGaChaChoiceGift(idx);
        }

        protected override void OnOneGachaBtn()
        {
            if (lockTouch)
                return;
            SummonAndPlayAnim(0);
        }

        protected override void OnTenGachaBtn()
        {
            if (lockTouch)
                return;
            SummonAndPlayAnim(1);
        }

        protected override void OnChooseBtn()
        {
            if (lockTouch)
                return;
            ActivityController.Instance.OpenActChooseRewardUI(dataHub.GetOptionalEntitiy(), OnChooseReward);
        }

        protected override void OnHelpBtn()
        {
           
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, RefreshTime);
            DataEvent.ItemContainer.AddListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
            DataEvent.AllActivityContainer.AddListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspStoneGaCha, HandleRspStoneGaCha);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspStoneGaChaChoiceGift, HandleRspStoneGaChaChoiceGift);

            GameEvent.PayContainer.AddListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDrawFreePkgAct, HandleRspDrawFreePkgAct);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, RefreshTime);
            DataEvent.ItemContainer.RemoveListener<int>(ItemEventType.ItemNumChange, HandleItemNumChange);
            DataEvent.AllActivityContainer.RemoveListener<int>(AllActivityEventType.ActivityEnd, HandleActivityEnd);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspStoneGaCha, HandleRspStoneGaCha);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspStoneGaChaChoiceGift, HandleRspStoneGaChaChoiceGift);

            GameEvent.PayContainer.RemoveListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDrawFreePkgAct, HandleRspDrawFreePkgAct);
        }

        private void RefreshTime()
        {
            string formatTime = GameUtils.FormatTime(dataHub.Cd);
            string time = string.Format("<color={0}>{1}</color>", GameConst.Green1Golor, formatTime);
            e_timeTxt.text = time;
        }

        private void HandleItemNumChange(int itemId)
        {
            if (itemId == ItemConst.ActSecretSummonTicket)
            {
                bool bAllChoosed = dataHub.GetOptionalEntitiy().bSelected;
                if (bAllChoosed)
                    RefreshSummonBtnCost();
            }
        }

        private void HandleActivityEnd(int actId)
        {
            if (actId != dataHub.ActId) return;

            if (!ManagerCenter.UiMgr.messageBoxUI.canvas.enabled)
            {
                string strContent = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityEnd);
                var boxParam = new MessageBoxParam(strContent, MessageBoxType.OkOnly, () =>
                {
                    ActivityController.Instance.CloseSecretChooseRewardUI();
                    baseUI.CloseUI();
                });
                ManagerCenter.UiMgr.ShowMessageBox(boxParam);
            }
        }

        private void HandleRspStoneGaCha(IMessage message)
        {
            var data = message as RspStoneGaCha;
            if (data.Status != 0)
            {
                return;
            }
            summonTyp = data.Typ;
            RefreshTexts();
        }

        private void HandleRspStoneGaChaChoiceGift(IMessage message)
        {
            var data = message as RspStoneGaChaChoiceGift;
            if (data.Status != 0)
            {
                return;
            }
            RefreshSummonRewards();
            RefreshBtns( dataHub.GetOptionalEntitiy().bSelected);
        }



        private void HandlePayReward(int id, Rewards reward)
        {
            var packageCfgList = ConfigCenter.PackageCfgColl.GetDataByRechargeId(id);
            if (DataUtils.IsNull(packageCfgList))
            {
                return;
            }

            var packageCfg = packageCfgList[0];
            if (packageCfg.Rule == (int)PackageRuleType.ActSecretGift)
            {
                RefreshBtns( dataHub.GetOptionalEntitiy().bSelected);
            }
        }

        private void HandleRspDrawFreePkgAct(IMessage message)
        {
            var data = message as RspDrawFreePkgAct;
            if (data.Status != 0 || data.ActType != (int)dataHub.ActType) return;

            RefreshBtns( dataHub.GetOptionalEntitiy().bSelected);
        }
    }
}
