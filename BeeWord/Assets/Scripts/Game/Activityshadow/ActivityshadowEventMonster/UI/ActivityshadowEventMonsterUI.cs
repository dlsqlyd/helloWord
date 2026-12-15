using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using Spine.Unity;
using UnityEngine;

namespace Slot.Game
{
    public class ActivityshadowEventMonsterUI : ActivityshadowEventMonsterUIBase
    {
        public override bool FullScreen => false;

        public UIPreRewardsObj RewardsObj;

        private MonsterShadowEvent monsterShadowEvent;

        public override void Init()
        {
            base.Init();
            RewardsObj.baseUI = this;
            RewardsObj.Init();
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnChallengeBtn()
        {
            // if (monsterShadowEvent.Cd > 0)
            // {
            //     GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips32, GameUtils.FormatTime(monsterShadowEvent.Cd)));
            //     return;
            // }
            int cost = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.activity_shadow_power_cost).Value;
            // if (DataCenter.BagData.GetItemNum(ItemConst.ShadowStaminaID) < cost)
            // {
            //     GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips70));
            //     return;
            // }

            // if (monsterShadowEvent.IsFlag)
            // {
            //     var entity = new MarkEntity(monsterShadowEvent);
            //     ActivityShadowController.Instance.SendSyncFlagCampShadow(DataCenter.ActivityShadowData.ActId, DataCenter.RoleData.CurRole.Id, entity);
            // }
            // else
            // {    var entity = new MarkEntity(DataCenter.ActivityShadowData.CurShadowEvent as MonsterShadowEvent);
            //     ActivityShadowController.Instance.SendSyncCampDigestBuffShadow(entity);
            // }
        }

        public override void Refresh()
        {
            this.monsterShadowEvent = uiParams[0] as MonsterShadowEvent;
            LoadSpine();
            RefreshInfo();
            RefreshReward();
            e_timeTxt.transform.parent.gameObject.SetActive(false);
            int cost = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.activity_shadow_power_cost).Value;
            e_powerTxt.text = GameUtils.FormatItemConsumeWithoutCur(ItemConst.ShadowStaminaID, cost);
        }

        public void LoadSpine()
        {
            for (int i = 0; i < e_spineGo.transform.childCount; i++)
            {
                var item = e_spineGo.transform.GetChild(i);
                ReleaseGameObject(item.gameObject);
            }

            e_spineGo.gameObject.SetActive(true);
            float scale = monsterShadowEvent.ShadowMonsterCfg.MonsterShow / 1000f;
            InstantiateGameObjectAsync(string.Format(GameConst.MonsterUISpinesPath,
            ConfigCenter.MonsterCfgColl.GetDataById(monsterShadowEvent.MonsterId).Model), go =>
            {
                if (GameUtils.IsNull(go))
                    return;

                go.transform.SetParent(e_spineGo.GetComponent<RectTransform>());
                go.transform.localPosition = Vector3.zero;
                go.transform.localScale = new Vector3(scale, scale, scale);
                GameUtils.SetAnimation(go.GetComponentInChildren<SkeletonGraphic>(), "idle", true);
            });
        }

        public void RefreshInfo()
        {
            SkillCfg skillCfg = ConfigCenter.SkillCfgColl.GetData(a => a.Skill == monsterShadowEvent.MonsterCfg.SkillGroup[0]);
            SkillLanguageCfg lancfg = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg == null ? 0 : skillCfg.Id);
            if (lancfg == null || lancfg.SkillDescription == null || lancfg.SkillDescription.Trim() == string.Empty)
            {
                e_monsterDesTxt.transform.parent.gameObject.SetActive(false);
            }
            else
            {
                e_monsterDesTxt.text = lancfg.SkillDescription;
                e_monsterDesTxt.transform.parent.gameObject.SetActive(true);
            }

            // e_rewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips28);
            // e_challengeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDungeon2);
            SetImageSprite(e_bgImg, GameConst.ShadowLevelPath, monsterShadowEvent.ShadowMonsterCfg.Map1);
        }

        public void RefreshReward()
        {
            List<RewardData> list = new List<RewardData>();
            foreach (var item in monsterShadowEvent.ShadowMonsterCfg.RewardKill)
            {
                list.Add(new RewardData((RewardType)item.Type, item.Id, (int)item.Count));
            }
            if (monsterShadowEvent.ShadowMonsterCfg.RewardKillRandom != null)
            {
                foreach (var item in monsterShadowEvent.ShadowMonsterCfg.RewardKillRandom)
                {
                    var reward = new RewardData((RewardType)item[0], item[1], item[2]);
                    reward.IsShowRate = true;
                    list.Add(reward);
                }
            }

            if (monsterShadowEvent.ShadowMonsterCfg.MonsterRewardPreview != null)
            {
                foreach (var item in monsterShadowEvent.ShadowMonsterCfg.MonsterRewardPreview)
                {
                     list.Add(new RewardData((RewardType)item.Type, item.Id, (int)item.Count));
                }
            }

            RewardsObj.RefreshRewards(list);
        }

        // public void RefreshTime()
        // {
        //     if (monsterShadowEvent.Cd <= 0)
        //     {
        //         e_timeTxt.transform.parent.gameObject.SetActive(false);
        //     }
        //     else
        //     {
        //         e_timeTxt.transform.parent.gameObject.SetActive(true);
        //         e_timeTxt.text = GameUtils.FormatTime(monsterShadowEvent.Cd);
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