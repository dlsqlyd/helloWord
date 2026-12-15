using System.Collections.Generic;
using Google.Protobuf;
using Slot.Config;
using Slot.Data;
using Qd.Proto;
using SP.Framework;
using Spine.Unity;
using UnityEngine;

namespace Slot.Game
{
    public class ActivityshadowMainUIPvpObj : ActivityshadowMainUIPvpObjBase
    {
        public UISpineRoleObject defSpine;
        private ActivityShadowDataHub data => DataCenter.ActivityShadowData;
        private PvpShadowEvent pvpShadowEvent;

        protected override void OnSearchBtn()
        {
            ActivityShadowController.Instance.OpenEventPvpUI(pvpShadowEvent);
        }

        protected override void OnPvpAvoidBtn()
        {
            ActivityShadowController.Instance.SendDoEventShadow(data.ActId);
        }

        protected override void OnPvpChallengeBtn()
        {
            // if (pvpShadowEvent.Cd > 0)
            // {
            //     GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips32, GameUtils.FormatTime(pvpShadowEvent.Cd)));
            //     return;
            // }
            int cost = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.activity_shadow_power_cost).Value;
            if (DataCenter.BagData.GetItemNum(ItemConst.ShadowStaminaID) < cost)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips70));
                return;
            }

            if (pvpShadowEvent.IsFlag)
            {
                var entity = new MarkEntity(pvpShadowEvent);
                ActivityShadowController.Instance.SendSyncFlagCampShadow(DataCenter.ActivityShadowData.ActId, DataCenter.RoleData.CurRole.Id, entity);
            }
            else
            {
                var entity = new MarkEntity(DataCenter.ActivityShadowData.CurShadowEvent as PvpShadowEvent);
                ActivityShadowController.Instance.SendSyncCampDigestBuffShadow(entity);
            }
        }

        protected override void OnPvpMarkBtn()
        {
            ActivityShadowController.Instance.SendLookOneFlagInfoShadow(data.ActId);
        }

        public void RefreshContent(bool playAnim)
        {
            pvpShadowEvent = data.CurShadowEvent as PvpShadowEvent;
            // e_pvpChallengeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDungeon2);
            // e_pvpAvoidTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips27);
            // e_pvpMarkTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips59);
            // e_pvpMarkedTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips61);
            string strLevel = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, pvpShadowEvent.PlayerInfo.RoleDigest.LeaderLv);
            e_defNameTxt.text = $"{strLevel} {pvpShadowEvent.PlayerInfo.RoleDigest.Name}";
            var curHp = pvpShadowEvent.CurHp;
            var totalHp = pvpShadowEvent.TotalHp;
            e_hpSlider.value = (float)((double)curHp / totalHp);
            e_hpTxt.text = string.Format("{0:0.#}%", (double)curHp / totalHp * 100f);

            LoadDefSpine(pvpShadowEvent.PlayerInfo.DefDigest);
            // RefreshTime();
            RefreshMarkBtn();

            if (playAnim)
            {
                var animator = GetComponent<Animator>();
                animator.Play("e_pvp_obj", 0, 0);
            }
            else
            {
                var animator = GetComponent<Animator>();
                animator.Play("e_pvp_obj", 0, 1);
            }
            int cost = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.activity_shadow_power_cost).Value;
            e_powerTxt.text = GameUtils.FormatItemConsumeWithoutCur(ItemConst.ShadowStaminaID, cost);
        }

        private void LoadDefSpine(CampDigestDetail detail)
        {
            defSpine.SetAnimation(0, "idle", true);
            // var dressArr = GameUtils.GetDressSkinArray(detail.Equip, detail.WearDress);
            // defSpine.ChangeSkin(GameUtils.GetSkinsByEquip(dressArr));
            defSpine.SetShadowActive(true);
        }

        // private void RefreshTime()
        // {
        //     // if (gameObject.activeSelf)
        //     // {
        //     //     int cd = 0;
        //     //     int markCd = 0;
        //     //     data.HelpCdDic?.TryGetValue(DataCenter.RoleData.CurRole.Id, out markCd);
        //     //     if (pvpShadowEvent != null)
        //     //         cd = pvpShadowEvent.IsFlag ? markCd : pvpShadowEvent.Cd;
        //     //     e_pvpTimeTxt.text = GameUtils.FormatTime(cd);
        //     //     e_pvpTimeTxt.gameObject.SetActive(cd != 0);
        //     // }
        // }

        private void RefreshMarkBtn()
        {
            if (pvpShadowEvent.IsFlag)
            {
                e_pvpMarkBtn.gameObject.SetActive(false);
                e_pvpMarkedTxt.gameObject.SetActive(true);
            }
            else
            {
                e_pvpMarkBtn.gameObject.SetActive(true);
                e_pvpMarkedTxt.gameObject.SetActive(false);
            }
        }

        public override void InitEventListener()
        {
            // DataEvent.TimeContainer.AddListener(TimeEventType.Tick, RefreshTime);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspLookOneFlagInfoShadow, HandleLookOneFlagInfoShadow);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspFlagShadow, HandleFlagShadow);
        }

        public override void RemoveEventListener()
        {
            // DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, RefreshTime);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspLookOneFlagInfoShadow, HandleLookOneFlagInfoShadow);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspFlagShadow, HandleFlagShadow);
        }

        private void HandleLookOneFlagInfoShadow(IMessage message)
        {
            if (!gameObject.activeSelf)
                return;
            var data = message as RspLookOneFlagInfoShadow;
            if (data.Status == 0)
            {
                if (data.One == null)
                {
                    ActivityShadowController.Instance.SendFlagShadow(DataCenter.ActivityShadowData.ActId);
                }
                else
                {
                    MarkEntity entity = new MarkEntity(pvpShadowEvent);
                    ActivityShadowController.Instance.OpenMarkUI(entity);
                }
            }
        }

        private void HandleFlagShadow(IMessage message)
        {
            if (!gameObject.activeSelf)
                return;
            var data = message as RspFlagShadow;
            if (data.Status == 0)
            {
                pvpShadowEvent = DataCenter.ActivityShadowData.CurShadowEvent as PvpShadowEvent;
                RefreshMarkBtn();
            }
        }
    }
}