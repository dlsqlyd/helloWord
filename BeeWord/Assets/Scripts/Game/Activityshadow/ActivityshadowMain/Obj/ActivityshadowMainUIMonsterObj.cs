using Google.Protobuf;
using Slot.Config;
using Slot.Data;
using Qd.Proto;
using Spine.Unity;
using UnityEngine;

namespace Slot.Game
{
    public class ActivityshadowMainUIMonsterObj : ActivityshadowMainUIMonsterObjBase
    {
        private ActivityShadowDataHub data => DataCenter.ActivityShadowData;
        private MonsterShadowEvent monsterShadowEvent;
       
        protected override void OnSearchBtn()
        {
            ActivityShadowController.Instance.OpenEventMonsterUI(monsterShadowEvent);
        }

        protected override void OnMonsterChallengeBtn()
        {
            // if (monsterShadowEvent.Cd > 0)
            // {
            //     GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips32, GameUtils.FormatTime(monsterShadowEvent.Cd)));
            //     return;
            // }
            int cost = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.activity_shadow_power_cost).Value;
            if (DataCenter.BagData.GetItemNum(ItemConst.ShadowStaminaID) < cost)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips70));
                return;
            }

            if (monsterShadowEvent.IsFlag)
            {
                // int cd = 0;
                // data.HelpCdDic?.TryGetValue(DataCenter.RoleData.CurRole.Id, out cd);
                // if (cd > 0)
                // {
                //     GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips32, GameUtils.FormatTime(cd)));
                //     return;
                // }

                var entity = new MarkEntity(monsterShadowEvent);
                ActivityShadowController.Instance.SendSyncFlagCampShadow(DataCenter.ActivityShadowData.ActId, DataCenter.RoleData.CurRole.Id, entity);
            }
            else
            {
                var entity = new MarkEntity(DataCenter.ActivityShadowData.CurShadowEvent as MonsterShadowEvent);
                ActivityShadowController.Instance.SendSyncCampDigestBuffShadow(entity);
            }
        }

        protected override void OnMonsterAvoidBtn()
        {
            ActivityShadowController.Instance.SendDoEventShadow(data.ActId);
        }

        protected override void OnMonsterMarkBtn()
        {
            ActivityShadowController.Instance.SendLookOneFlagInfoShadow(data.ActId);
        }

        public void RefreshContent(bool playAnim)
        {
            // e_monsterChallengeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDungeon2);
            // e_monsterAvoidTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips27);
            // e_monsterMarkTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips59);
            // e_monsterMarkedTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips61);
            monsterShadowEvent = data.CurShadowEvent as MonsterShadowEvent;
            var curHp = monsterShadowEvent.CurHp;
            var totalHp = monsterShadowEvent.TotalHp;
            e_hpSlider.value = (float)((double)curHp / totalHp);
            e_hpTxt.text = string.Format("{0:0.#}%", (double)curHp / totalHp * 100f);
            RefreshMonster();
            // RefreshTime();
            RefreshMarkBtn();

            if (playAnim)
            {
                var animator = GetComponent<Animator>();
                animator.Play("e_monster_obj", 0, 0);
            }
            else
            {
                var animator = GetComponent<Animator>();
                animator.Play("e_monster_obj", 0, 1);
            }
            int cost = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.activity_shadow_power_cost).Value;
            e_powerTxt.text = GameUtils.FormatItemConsumeWithoutCur(ItemConst.ShadowStaminaID, cost);
        }

        // private void RefreshTime()
        // {
        //     if (gameObject.activeSelf)
        //     {
        //         int markCd = 0;
        //         data.HelpCdDic?.TryGetValue(DataCenter.RoleData.CurRole.Id, out markCd);
        //         int cd = 0;
        //         if (monsterShadowEvent != null)
        //             cd = monsterShadowEvent.IsFlag ? markCd : monsterShadowEvent.Cd;
        //         e_monsterTimeTxt.text = GameUtils.FormatTime(cd);
        //         e_monsterTimeTxt.gameObject.SetActive(cd != 0);
        //     }
        // }

        private void RefreshMonster()
        {
            for (int i = 0; i < e_spineGo.transform.childCount; i++)
            {
                var item = e_spineGo.transform.GetChild(i);
                baseUI.ReleaseGameObject(item.gameObject);
            }

            string path = string.Format(GameConst.MonsterUISpinesPath, monsterShadowEvent.MonsterCfg.Model);
            float scale = monsterShadowEvent.ShadowMonsterCfg.MonsterShow / 1000f;
            baseUI.InstantiateGameObjectAsync(path, e_spineGo.GetComponent<RectTransform>(), obj =>
            {
                GameUtils.SetSpineAnimation(obj, 0, "idle", true);
                obj.transform.localScale = new Vector3(scale, scale, scale);
            });
        }

        private void RefreshMarkBtn()
        {
            if (monsterShadowEvent.IsFlag)
            {
                e_monsterMarkBtn.gameObject.SetActive(false);
                e_monsterMarkedTxt.gameObject.SetActive(true);
            }
            else
            {
                e_monsterMarkBtn.gameObject.SetActive(true);
                e_monsterMarkedTxt.gameObject.SetActive(false);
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
                    MarkEntity entity = new MarkEntity(monsterShadowEvent);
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
                monsterShadowEvent = DataCenter.ActivityShadowData.CurShadowEvent as MonsterShadowEvent;
                RefreshMarkBtn();
            }
        }
    }
}