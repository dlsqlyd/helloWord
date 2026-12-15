using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using Qd.Proto;
using SP.Framework;
using Spine.Unity;
using UnityEngine;

namespace Slot.Game
{
    public class ActivityshadowEventPvpUI : ActivityshadowEventPvpUIBase
    {
        public override bool FullScreen => false;

        public UIPreRewardsObj RewardsObj;
        public UISpineRoleObject characterSpine;

        private PvpShadowEvent pvpShadowEvent;

        public override void Init()
        {
            base.Init();
            RewardsObj.baseUI = this;
            RewardsObj.Init();
        }

        protected override void OnChallengeBtn()
        {
            // if (pvpShadowEvent.Cd > 0)
            // {
            //     GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips32, GameUtils.FormatTime(pvpShadowEvent.Cd)));
            //     return;
            // }
            // int cost = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.activity_shadow_power_cost).Value;
            // if (DataCenter.BagData.GetItemNum(ItemConst.ShadowStaminaID) < cost)
            // {
            //     GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips70));
            //     return;
            // }

            // if (pvpShadowEvent.IsFlag)
            // {
            //     var entity = new MarkEntity(pvpShadowEvent);
            //     ActivityShadowController.Instance.SendSyncFlagCampShadow(DataCenter.ActivityShadowData.ActId, DataCenter.RoleData.CurRole.Id, entity);
            // }
            // else
            // {
            //     var entity = new MarkEntity(DataCenter.ActivityShadowData.CurShadowEvent as PvpShadowEvent);
            //     ActivityShadowController.Instance.SendSyncCampDigestBuffShadow(entity);
            // }
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        // protected override void OnCheckBtn()
        // {
        //     GameUtils.OpenPlayerInfo(pvpShadowEvent.PlayerInfo.RoleDigest.RoleId);
        // }

        public override void Refresh()
        {
            this.pvpShadowEvent = uiParams[0] as PvpShadowEvent;
            LoadSpine(pvpShadowEvent.PlayerInfo.DefDigest);
            RefreshInfo();
            RefreshReward();
            // RefreshTime();
            e_timeTxt.transform.parent.gameObject.SetActive(false);
            int cost = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.activity_shadow_power_cost).Value;
            e_powerTxt.text = GameUtils.FormatItemConsumeWithoutCur(ItemConst.ShadowStaminaID, cost);
        }

        private void LoadSpine(CampDigestDetail detail)
        {
            LoadDefSpine(detail);
        }

        private void LoadDefSpine(CampDigestDetail detail)
        {
            characterSpine.SetAnimation(0, "idle", true);
            // var dressArr = GameUtils.GetDressSkinArray(detail.Equip, detail.WearDress);
            // characterSpine.ChangeSkin(GameUtils.GetSkinsByEquip(dressArr));
            characterSpine.SetShadowActive(true);
        }


        public void RefreshInfo()
        {
            // string strLevel = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, pvpShadowEvent.PlayerInfo.RoleDigest.LeaderLv);
            // e_titleTxt.text = $"{strLevel} {pvpShadowEvent.PlayerInfo.RoleDigest.Name}";
            // e_rewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips28);
            // e_challengeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDungeon2);
            // SetImageSprite(e_bgImg, GameConst.ShadowLevelPath, pvpShadowEvent.pvpCfg.Map1);
        }

        public void RefreshReward()
        {
            List<RewardData> list = new List<RewardData>();
            foreach (var item in pvpShadowEvent.pvpCfg.RewardKill)
            {
                list.Add(new RewardData((RewardType)item.Type, item.Id, (int)item.Count));
            }
            if (pvpShadowEvent.pvpCfg.RewardKillRandom != null)
            {
                foreach (var item in pvpShadowEvent.pvpCfg.RewardKillRandom)
                {
                    var reward = new RewardData((RewardType)item[0], item[1], item[2]);
                    reward.IsShowRate = true;
                    list.Add(reward);
                }
            }
            if (pvpShadowEvent.pvpCfg.MonsterRewardPreview != null)
            {
                foreach (var item in pvpShadowEvent.pvpCfg.MonsterRewardPreview)
                {
                     list.Add(new RewardData((RewardType)item.Type, item.Id, (int)item.Count));
                }
            }
            RewardsObj.RefreshRewards(list);
        }

        // public void RefreshTime()
        // {
        //     if (pvpShadowEvent.Cd <= 0)
        //     {
        //         e_timeTxt.transform.parent.gameObject.SetActive(false);
        //     }
        //     else
        //     {
        //         e_timeTxt.transform.parent.gameObject.SetActive(true);
        //         e_timeTxt.text = GameUtils.FormatTime(pvpShadowEvent.Cd);
        //     }
        // }

        public override void InitEventListener()
        {
            // DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTick);
        }

        public override void RemoveEventListener()
        {
            // DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTick);
        }

        // private void HandleTick()
        // {
        //     RefreshTime();
        // }
    }
}