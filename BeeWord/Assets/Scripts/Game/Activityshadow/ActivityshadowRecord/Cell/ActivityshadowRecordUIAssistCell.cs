using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using SP.Base;
using SP.Framework;
using Spine.Unity;
using UnityEngine;
using Qd.Proto;

namespace Slot.Game
{
    public class ActivityshadowRecordUIAssistCell : ActivityshadowRecordUIAssistCellBase
    {
        public UISpineRoleObject characterSpine;

        private MarkEntity markEntity;

        protected override void OnDetailBtn()
        {
            ActivityShadowController.Instance.SendLookFlagLogShadow(DataCenter.ActivityShadowData.ActId, markEntity.FinderRoleId);
        }

        protected override void OnAssistBtn()
        {
            // if (markEntity.Cd > 0)
            // {
            //     GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips32, GameUtils.FormatTime(markEntity.Cd)));
            //     return;
            // }
            if (markEntity.IsSelf)
            {
                int cost = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.activity_shadow_power_cost).Value;
                if (DataCenter.BagData.GetItemNum(ItemConst.ShadowStaminaID) < cost)
                {
                    // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips70));
                    return;
                }
            }
            else
            {
                if (DataCenter.ActivityShadowData.AssistNum <= 0)
                {
                    // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips66));
                    return;
                }
            }

            ActivityShadowController.Instance.IsOpenAssist = true;
            ActivityShadowController.Instance.SendSyncFlagCampShadow(DataCenter.ActivityShadowData.ActId, markEntity.FinderRoleId, markEntity);
        }

        public void Refresh(MarkEntity markEntity)
        {
            this.markEntity = markEntity;
            RefreshInfo();
            RefreshTime();
            RefreshHp();
            RefreshBtn();
            RefreshSpine();
        }

        private void RefreshInfo()
        {
            e_nameTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, markEntity.EnemyLv) + " " + markEntity.EnemyName;
            // e_playerTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips52), markEntity.FinderName);
            // e_areaTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips51), ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips6, markEntity.Layer));
            int cost = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.activity_shadow_power_cost).Value;
            e_powerTxt.text = GameUtils.FormatItemConsumeWithoutCur(ItemConst.ShadowStaminaID, cost);
        }

        public void RefreshTime()
        {
             e_timeTxt.transform.parent.gameObject.SetActive(false);
            // if (markEntity.Cd > 0)
            // {
            //     e_timeTxt.transform.parent.gameObject.SetActive(true);
            //     e_timeTxt.text = GameUtils.FormatTime(markEntity.Cd);
            // }
            // else
            // {
            //     e_timeTxt.transform.parent.gameObject.SetActive(false);
            // }
        }

        private void RefreshHp()
        {
            var ratio = (float)markEntity.CurHp / markEntity.TotalHp;
            e_hpTxt.text = string.Format("{0:##0.#}%", ratio * 100);
            e_hpSlider.value = ratio;
        }

        private void RefreshBtn()
        {
            if (markEntity.IsSelf)
            {
                e_markGo.SetActive(true);
                // e_markTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips61);
                // e_assistTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDungeon2);
                powerImg.gameObject.SetActive(true);
            }
            else
            {
                e_markGo.SetActive(false);
                // e_assistTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss10);
                powerImg.gameObject.SetActive(false);
            }
        }

        private void RefreshSpine()
        {
            e_monsterGo.SetActive(false);
            e_characterGo.SetActive(false);
            if (markEntity.MarkType == MarkEnum.Pve)
            {
                e_monsterGo.SetActive(true);
                for (int i = 0; i < e_monsterGo.transform.childCount; i++)
                {
                    var item = e_monsterGo.transform.GetChild(i);
                    baseUI.ReleaseGameObject(item.gameObject);
                }

                string path = string.Format(GameConst.MonsterUISpinesPath, markEntity.MonsterCfg.Model);
                float scale = markEntity.EventMonsterCfg.MonsterShow / 1000f * 0.65f;
                baseUI.InstantiateGameObjectAsync(path, e_monsterGo.GetComponent<RectTransform>(), obj =>
                {
                    GameUtils.SetSpineAnimation(obj, 0, "idle", true);
                    obj.transform.localScale = new Vector3(scale, scale, scale);
                });
            }
            else
            {
                e_characterGo.SetActive(true);
                LoadDefSpine(markEntity.CharacterDetail);
            }
        }


        private void LoadDefSpine(CampDigestDetail detail)
        {
            characterSpine.SetAnimation(0, "idle", true);
            // var dressArr = GameUtils.GetDressSkinArray(detail.Equip, detail.WearDress);
            // characterSpine.ChangeSkin(GameUtils.GetSkinsByEquip(dressArr));
            characterSpine.SetShadowActive(true);
        }
    }
}