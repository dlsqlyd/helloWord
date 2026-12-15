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
    public class ActivityshadowMarkObj : ActivityshadowMarkObjBase
    {
        public UIPreRewardsObj rewardsObj;
        public UISpineRoleObject characterSpine;

        private MarkEntity markEntity;
        private bool marked;

        public override void Init()
        {
            base.Init();
            rewardsObj.Init();
        }

        public void RefreshContent(MarkEntity markEntity, bool marked)
        {
            this.markEntity = markEntity;
            this.marked = marked;
            RefreshHp();
            RefreshName();
            RefreshMark();
            RefreshReward();
            RefreshLanguage();
            RefreshSpine();
        }

        private void RefreshHp()
        {
            var ratio = (float)markEntity.CurHp / markEntity.TotalHp;
            e_hpTxt.text = string.Format("{0:##0.#}%", ratio * 100);
            e_hpSlider.value = ratio;
        }

        private void RefreshName()
        {
            e_nameTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, markEntity.EnemyLv) + " " + markEntity.EnemyName;
        }

        private void RefreshMark()
        {
            e_markGo.SetActive(false);
            e_newGo.SetActive(false);
            if (marked)
            {
                // e_markTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips61);
                e_markGo.SetActive(true);
            }
            else
            {
                e_newGo.SetActive(true);
            }
        }
        private void RefreshReward()
        {
            List<RewardData> list = new List<RewardData>();
            if (markEntity.EventMonsterCfg != null)
            {
                foreach (var item in markEntity.EventMonsterCfg.RewardKill)
                {
                    list.Add(new RewardData((RewardType)item.Type, item.Id, (int)item.Count));
                }
                if (markEntity.EventMonsterCfg.RewardKillRandom != null)
                {
                    foreach (var item in markEntity.EventMonsterCfg.RewardKillRandom)
                    {
                        var reward = new RewardData((RewardType)item[0], item[1], item[2]);
                        reward.IsShowRate = true;
                        list.Add(reward);
                    }
                }
                
                if (markEntity.EventMonsterCfg.MonsterRewardPreview != null)
                {
                    foreach (var item in markEntity.EventMonsterCfg.MonsterRewardPreview)
                    {
                       list.Add(new RewardData((RewardType)item.Type, item.Id, (int)item.Count));
                    }
                }
            }
            if (markEntity.EventPvpCfg != null)
            {
                foreach (var item in markEntity.EventPvpCfg.RewardKill)
                {
                    list.Add(new RewardData((RewardType)item.Type, item.Id, (int)item.Count));
                }

                if (markEntity.EventPvpCfg.RewardKillRandom != null)
                {
                    foreach (var item in markEntity.EventPvpCfg.RewardKillRandom)
                    {
                        var reward = new RewardData((RewardType)item[0], item[1], item[2]);
                        reward.IsShowRate = true;
                        list.Add(reward);
                    }
                }
                if (markEntity.EventPvpCfg.MonsterRewardPreview != null)
                {
                    foreach (var item in markEntity.EventPvpCfg.MonsterRewardPreview)
                    {
                       list.Add(new RewardData((RewardType)item.Type, item.Id, (int)item.Count));
                    }
                }
            }
            
            rewardsObj.baseUI = baseUI;
            rewardsObj.RefreshRewards(list);
        }

        private void RefreshLanguage()
        {
            // e_rewardTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips28);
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
                GameUtils.ClearAllChild(e_monsterGo.transform);
                string path = string.Format(GameConst.MonsterUISpinesPath, markEntity.MonsterCfg.Model);
                float scale = markEntity.EventMonsterCfg.MonsterShow / 1000f;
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