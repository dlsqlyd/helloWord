using System.Collections.Generic;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Google.Protobuf;

namespace Slot.Game
{
    public class FirstTopUpUI : FirstTopUpUIBase
    {
        public override bool FullScreen => false;

        // public FirstTopUpObj[] RewardObjs;

        private FirstTopUpDataHub dataHub => DataCenter.FirstTopUpData;

        private int curSelectIdx; // 当前选择的档位
        // private GameObject petSpineGo;

        private List<ActivityFirstChargeCfg> cfgs;
        private ActivityFirstChargeCfg curCfg;

        public UIPreRewardsObj firstPreRewardObj;
        public UIPreRewardsObj secondPreRewardObj;
        public UIPreRewardsObj thirdPreRewardObj;

        //只有两个分页时，这两个分页的anchorPosition
        private List<Vector2> twoTooglePoss = new() { new Vector2(-106f, -215f), new Vector2(106f, -215f) };

        //三个分页时，三个分页的anchorPosition
        private List<Vector2> threeTogglePos = new()
            { new Vector2(-216f, -199f), new Vector2(0, -226f), new Vector2(216f, -199f) };


        public override void Init()
        {
            base.Init();
            cfgs = new List<ActivityFirstChargeCfg>();
            firstPreRewardObj.Init();
            firstPreRewardObj.baseUI = this;
            secondPreRewardObj.Init();
            secondPreRewardObj.baseUI = this;
            thirdPreRewardObj.Init();
            thirdPreRewardObj.baseUI = this;
        }

        /// <summary>
        /// 刷新
        /// </summary>
        public override void Refresh()
        {
            cfgs.Clear();
            var configs = ConfigCenter.ActivityFirstChargeCfgColl.DataItems;
            for (int i = 0; i < configs.Count; i++)
            {
                cfgs.Add(configs[i]);
            }

            RefreshTexts();
            //int order = BaseCanvas.sortingOrder;
            //uiResContainer.uiEffectList.ForEach(effect => { effect.SetEffectSortingOrder(order); });

            int locateIdx = GetLocateIndex();
            OnTabChange(locateIdx);
            SetWeaponSkillIcon();
        }

        public override void OnClose()
        {
            base.OnClose();
            // ClearPetObject();
        }

        private void RefreshTexts()
        {
            GameUtils.SetLanImage(this, e_titleImg, "first_recharge_slogan");
            e_weaponTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFirstChargeTips5);
            e_skillTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFirstChargeTips6);
            e_gashaponMachineTxt.text = ConfigCenter.GetGlobalString(dataHub.GetNextLockedIdx() == 0
                ? GlobalLanguageId.ConfFirstChargeTips3
                : GlobalLanguageId.ConfFirstChargeTips4);
            e_firstDayTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips30), 1);
            e_secondDayTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips30), 2);
            e_thirdDayTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips30), 3);
            ;
            e_getAwardTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIdleRewardText4);
        }

        private void SetWeaponSkillIcon()
        {
            var skillCfg = ConfigCenter.SkillCfgColl.GetDataById(curCfg.ShowSkill);
            // var data = ConfigCenter.SkillGrowCfgColl.DataItems;
            // SetImageSprite(e_skillImg, GameConst.IconSkillPath, skillCfg.SkillIcon);

            WeaponEntity weapon = DataCenter.WeaponData.GetWeapon(curCfg.ShowSpine);
            // SetImageSprite(e_weaponBtn.GetComponent<Image>(), GameConst.IconWeaponPath, weapon.WeaponCfg.WeaponPic);
        }

        private void ChangeTab(int idx)
        {
            if (idx == curSelectIdx) return;
            OnTabChange(idx);
        }

        private void OnTabChange(int idx)
        {
            curSelectIdx = idx;
            curCfg = cfgs[idx];
            e_tipsTxt.text = ConfigCenter.GetGlobalString(curCfg.ShowWord1);
            // RefreshPartner(curCfg.ShowSpine);
            // RefreshPartnerInfo(curCfg.ShowWord);
            RefreshTabBtns();
            RefreshBottomPanel();
        }

        private void RefreshBottomPanel()
        {
            RefreshRewards(curCfg.Reward);
            RefreshBtns();
            RefreshCanRewardTime();
        }

        /// <summary>
        /// 设置奖励
        /// </summary>
        private void RefreshRewards(List<List<Reward>> rewards)
        {
            var firstGet = dataHub.IsRewarded(curCfg.Id, 1);
            var secondGet = dataHub.IsRewarded(curCfg.Id, 2);
            var thirdGet = dataHub.IsRewarded(curCfg.Id, 3);

            int rechargeId = curCfg.Id;
            var state1 = dataHub.GetDayState(rechargeId, 1);
            var state2 = dataHub.GetDayState(rechargeId, 2);
            var state3 = dataHub.GetDayState(rechargeId, 3);

            firstPreRewardObj.SetShowCellEffect(state1 == FirstTopUpState.CanGet);
            secondPreRewardObj.SetShowCellEffect(state2 == FirstTopUpState.CanGet);
            thirdPreRewardObj.SetShowCellEffect(state3 == FirstTopUpState.CanGet);

            firstPreRewardObj.RefreshRewards(rewards[0], select: firstGet, center: true, isTipUIWeaponShowLevel: false,
                isTipUIWeaponShowFirstAttr: true);
            secondPreRewardObj.RefreshRewards(rewards[1], select: secondGet, center: true,isTipUIWeaponShowLevel: false,
                isTipUIWeaponShowFirstAttr: true);
            thirdPreRewardObj.RefreshRewards(rewards[2], select: thirdGet, center: true,isTipUIWeaponShowLevel: false,
                isTipUIWeaponShowFirstAttr: true);
        }

        private void RefreshBtns()
        {
            int rechargeId = curCfg.Id;
            bool isGotAll = dataHub.IsPackageGotAll(rechargeId);
            int unLockDay = dataHub.GetUnLockDay(rechargeId);
            bool isBuy = unLockDay > 0;
            bool pkgCanReward = dataHub.GetPackageCanReward(rechargeId);

            e_unlockBtn.gameObject.SetActive(!isBuy);
            e_getAwardBtn.gameObject.SetActive(isBuy && pkgCanReward);
            e_timeTxt.gameObject.SetActive(isBuy && !isGotAll && !pkgCanReward); // 已经购买 当前没有领取完  当前没有奖励可领取

            RechargeCfg rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(rechargeId);
            e_unlockTxt.text = PayController.Instance.GetLocalizePrice(rechargeCfg.PayId);
        }


        // private void RefreshPartner(int partnerCfgId)
        // {
        //     var partnerCfg = ConfigCenter.PartnerCfgColl.GetDataById(partnerCfgId);
        //     if (partnerCfg == null) return;
        //     
        //     LoadPetSpine(partnerCfg, e_partnerSpineRtf);
        // }

        // private void RefreshPartnerInfo(string strId)
        // {
        //     e_partnerTipRedTxt.text = null;
        //     e_partnerTipOrangeTxt.text = ConfigCenter.GetGlobalString($"{strId}1");
        //     e_subPartnerTipTxt.text = ConfigCenter.GetGlobalString($"{strId}2");
        // }

        private void RefreshTabBtns()
        {
            int nextLockedIdx = dataHub.GetNextLockedIdx();
            // 0-未解锁 1-解锁了第一档位 2-解锁了第二档位，根据解锁挡位三个分页按钮的位置也会变
            switch (nextLockedIdx)
            {
                case 0:
                case 1:
                    ((RectTransform)e_firstRechargeBtn.transform).anchoredPosition = twoTooglePoss[0];
                    ((RectTransform)e_second1RechargeBtn.transform).anchoredPosition = twoTooglePoss[1];
                    break;
                case 2:
                case 3:
                    ((RectTransform)e_firstRechargeBtn.transform).anchoredPosition = threeTogglePos[0];
                    ((RectTransform)e_secondRechargeBtn.transform).anchoredPosition = threeTogglePos[1];
                    ((RectTransform)e_thirdRechargeBtn.transform).anchoredPosition = threeTogglePos[2];
                    break;
            }

            for (int i = 0; i < cfgs.Count; i++)
            {
                var cfg = cfgs[i];
                int rechargeId = cfg.Id;
                bool select = curSelectIdx == i;
                bool showTab = nextLockedIdx > 0 && i <= nextLockedIdx;
                bool showRedPoint = dataHub.GetPackageCanReward(rechargeId);
                if (i == 0)
                {
                    e_firstRechargeBtn.gameObject.SetActive(showTab);
                    if (showTab)
                    {
                        RefreshTabBtn(rechargeId, e_firstRechargeBtnTxt, e_firstRechargeBtn.GetComponent<Toggle>(),
                            e_firstRedPointGo, select, showRedPoint);
                    }
                }
                else if (i == 1)
                {
                    e_secondRechargeBtn.gameObject.SetActive(false);
                    e_second1RechargeBtn.gameObject.SetActive(false);
                    if (showTab)
                    {
                        if (nextLockedIdx == 1)
                        {
                            e_second1RechargeBtn.gameObject.SetActive(true);
                            RefreshTabBtn(rechargeId, e_second1RechargeBtnTxt,
                                e_second1RechargeBtn.GetComponent<Toggle>(),
                                e_second1RedPointGo, select, showRedPoint);
                        }
                        else if (nextLockedIdx is 2 or 3)
                        {
                            e_secondRechargeBtn.gameObject.SetActive(true);
                            RefreshTabBtn(rechargeId, e_secondRechargeBtnTxt,
                                e_secondRechargeBtn.GetComponent<Toggle>(),
                                e_secondRedPointGo, select, showRedPoint);
                        }
                    }
                }
                else if (i == 2)
                {
                    e_thirdRechargeBtn.gameObject.SetActive(showTab);
                    if (showTab)
                    {
                        RefreshTabBtn(rechargeId, e_thirdRechargeBtnTxt, e_thirdRechargeBtn.GetComponent<Toggle>(),
                            e_thirdRedPointGo, select, showRedPoint);
                    }
                }
            }
        }

        private void RefreshTabBtn(int rechargeId, TextMeshProUGUI btnTxt, Toggle toggle, GameObject redPointGo,
            bool select, bool showRedPoint)
        {
            RechargeCfg rechargeCfg = ConfigCenter.RechargeCfgColl.GetDataById(rechargeId);
            btnTxt.text = PayController.Instance.GetLocalizePrice(rechargeCfg.PayId);
            toggle.isOn = select;
            redPointGo.SetActive(showRedPoint);
            if (select)
            {
                ColorUtility.TryParseHtmlString("#FFF1DD", out Color color);
                btnTxt.color = color;
            }
            else
            {
                ColorUtility.TryParseHtmlString("#B59F7F", out Color color);
                btnTxt.color = color;
            }
        }

        // private void LoadPetSpine(PartnerCfg cfg, RectTransform parentTf)
        // {
        //     ClearPetObject();
        //
        //     string uipath = string.Format(GameConst.PartnerUISpinesPath, cfg.Model);
        //     InstantiateGameObjectAsync(string.Format(GameConst.PartnerUISpinesPath, cfg.Model), parentTf, (go) =>
        //     {
        //         if (go == null)
        //         {
        //             return;
        //         }
        //
        //         if (petSpineGo != null)
        //         {
        //             ReleaseGameObject(petSpineGo);
        //             petSpineGo = null;
        //         }
        //
        //         petSpineGo = go;
        //         petSpineGo.name = cfg.Model;
        //     });
        // }

        // private void ClearPetObject()
        // {
        //     for (int i = 0; i < e_spineRtf.childCount; i++)
        //     {
        //         Destroy(e_spineRtf.GetChild(i).gameObject);
        //     }
        //
        //     if (petSpineGo != null)
        //     {
        //         ReleaseGameObject(petSpineGo);
        //         petSpineGo = null;
        //     }
        // }

        private void RefreshCanRewardTime()
        {
            int rechargeId = curCfg.Id;
            int unlockDay = dataHub.GetUnLockDay(rechargeId);
            if (unlockDay == 0)
                return;

            bool isGetAll = dataHub.IsPackageGotAll(rechargeId);
            if (isGetAll)
                return;

            string strTime = GameUtils.FormatTime(DataCenter.DayTimeData.crossDayRefreshCd);
            e_timeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityTopUPText1, strTime);
        }

        private int GetLocateIndex()
        {
            int lockedIdx = -1;
            int rewardIdx = -1;
            int lastIdx = -1;
            int nextLockedIdx = dataHub.GetNextLockedIdx();
            for (int i = 0; i < cfgs.Count; i++)
            {
                int rechargeId = cfgs[i].Id;
                if (lockedIdx < 0 && i == nextLockedIdx)
                {
                    lockedIdx = i;
                }

                bool canReward = dataHub.GetPackageCanReward(rechargeId);
                if (rewardIdx < 0 && canReward)
                {
                    rewardIdx = i;
                }

                lastIdx = i;
            }

            int idx = 0;
            if (lockedIdx >= 0) idx = lockedIdx;
            else if (rewardIdx >= 0) idx = rewardIdx;
            else idx = lastIdx;
            // if (rewardIdx >= 0) idx = rewardIdx;
            // else if (lockedIdx >= 0) idx = lockedIdx;
            // else idx = lastIdx;

            return idx;
        }

        protected override void OnFirstRechargeBtn()
        {
            ChangeTab(0);
        }

        protected override void OnSecondRechargeBtn()
        {
            ChangeTab(1);
        }

        protected override void OnSecond1RechargeBtn()
        {
            ChangeTab(1);
        }

        protected override void OnThirdRechargeBtn()
        {
            ChangeTab(2);
        }

        protected override void OnWeaponDetailBtn()
        {
            var weapon = DataCenter.WeaponData.GetWeapon(curCfg.ShowSpine);
            WeaponController.Instance.OpenWeaponDetailUI(weapon, isShowFirstAttr: true, isShowLevel: false);
        }

        protected override void OnWeaponBtn()
        {
            OnWeaponDetailBtn();
        }

        protected override void OnSkillDetailBtn()
        {
            var cfg = ConfigCenter.SkillCfgColl.GetDataById(curCfg.ShowSkill);
            var data = ConfigCenter.SkillGrowCfgColl.DataItems;
            SkillEntity skill = null;
            foreach (var skillGrowCfg in data)
            {
                if (cfg.Skill == skillGrowCfg.Skill1 || cfg.Skill == skillGrowCfg.Skill2 ||
                    cfg.Skill == skillGrowCfg.Skill3)
                {
                    skill = DataCenter.SkillData.GetSkillEntity(skillGrowCfg.Id);
                }
            }

            SkillController.Instance.OpenSkillInfoUI(skill, null, null, true, isNotShowUpgrade: true);
        }

        protected override void OnSkillBtn()
        {
            OnSkillDetailBtn();
        }

        /// <summary>
        /// 解锁
        /// </summary>
        protected override void OnUnlockBtn()
        {
            PayController.Instance.Pay(curCfg.Id);
        }

        /// <summary>
        /// 获取奖励
        /// </summary>
        protected override void OnGetAwardBtn()
        {
            int rechargeId = curCfg.Id;
            int day = dataHub.GetCanRewardDay(rechargeId);
            FirstTopUpController.Instance.SendInitialChargeDraw(day, rechargeId);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        // protected override void OnPartnerDetailBtn()
        // {
        //     RoleInfoController.Instance.OpenActPetDetailUI(curCfg.ShowSpine);
        // }


        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
            GameEvent.PayContainer.AddListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspInitialChargeDraw, HandleInitialChargeDraw);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
            GameEvent.PayContainer.RemoveListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspInitialChargeDraw,
                HandleInitialChargeDraw);
        }

        private void HandleCrossDay()
        {
            if (!gameObject.activeSelf) return;

            OnTabChange(curSelectIdx);
        }

        /// <summary>
        /// 处理cd刷新
        /// </summary>
        private void HandleTimeTick()
        {
            RefreshCanRewardTime();
        }

        private void HandlePayReward(int id, Rewards reward)
        {
            RechargeCfg cfg = ConfigCenter.RechargeCfgColl.GetDataById(id);
            if (cfg == null || cfg.ActType != (int)RechargeActType.FirstRecharge)
                return;

            // 购买了礼包，刷新
            GameUtils.ShowServerRewards(reward);
            e_gashaponMachineTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfFirstChargeTips4);
            OnTabChange(curSelectIdx);
        }

        private void HandleInitialChargeDraw(IMessage message)
        {
            RspInitialChargeDraw data = message as RspInitialChargeDraw;
            if (data.Status != 0)
            {
                return;
            }

            RefreshBottomPanel();
            RefreshTabBtns();

            bool isGotAll = dataHub.IsGotAll();
            if (isGotAll)
            {
                CloseUI();
            }
        }
    }
}