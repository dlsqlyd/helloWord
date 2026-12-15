using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Battle;
using SP.Base;
using DG.Tweening;
using BGame.Battle;

namespace Slot.Game
{
	public class BattleUINormalHpObj : BattleUINormalHpObjBase
	{
        [Header("延时多久扣黄色血条:")]
        public float delayTime = 0.5f;
        [Header("扣黄色血条时间:")]
        public float tweenDuration = 0.3f;

        public TextMeshProUGUI hpNum;
        private EntityWorld world;
        private CAMP_TYPE campType;
        public int EntityId {get;private set;}
        public EntityBase Entity {get;private set;}
        private bool isInSkill = false;
        private bool IsBoss;
        private bool _isHpBarVisible = true;

        public override void Init()
        {
            base.Init();
            e_elitHpMask.fillAmount = 1;
            e_heroHpMask.fillAmount = 1;
            e_monsterHpMask.fillAmount = 1;
        }
        
        public void SetPosition(ref Vector2 pos)
        {
            if (Entity == null || Entity.CampComponent == null || Entity.MoveComponent == null)
            {
                gameObject.SetActive(false);
                return;
            }

            float offsetx = 0;
            if (BattleUtils.IsHero(Entity.CampComponent) && _isHpBarVisible)
            {
                offsetx = Entity.MoveComponent.LookDir == LOOK_DIR.LookLeft ? 25f : -25f;
            }
            else
            {
                offsetx = Entity.MoveComponent.LookDir == LOOK_DIR.LookLeft ? 15f : -15f;
            }

            pos.x += offsetx;
            transform.localPosition = pos;
            // if (Entity != null && Entity.TrackComponent != null && Entity.TrackComponent.BeginTime > 0)
            // {
            //     isInSkill = true;
            //     gameObject.SetActive(false);
            // }
            // else
            {
                isInSkill = false;
            } 
            gameObject.SetActive(true);
        }

        public void SetHPData(long hpVal,long all)
        {
            if (Entity == null || Entity.CampComponent == null || all <= 0)
            {
                gameObject.SetActive(false);
                return;
            }

            e_heroHpGo.SetActive(false);
            e_elitMonsterHpGo.SetActive(false);
            e_monsterHpGo.SetActive(false);
            hpNum.gameObject.SetActive(false);
            if (!_isHpBarVisible)
                return;

            hpNum.text = string.Format("{0}", hpVal < 0 ? 0 : hpVal);
            if (BattleUtils.IsHero(Entity.CampComponent))
            {
                e_heroHpGo.SetActive(true);
                e_heroHpProgressValueImg.fillAmount = ((float)hpVal) / all;
                float r = e_heroHpProgressValueImg.fillAmount;
                DOVirtual.DelayedCall(delayTime, () => { e_heroHpMask.DOFillAmount((float)r, tweenDuration); });
                gameObject.SetActive(true);
            }
            else if (BattleUtils.IsMonster(Entity.CampComponent))
            {
                if (BattleUtils.IsElite(Entity) || IsBoss)
                {
                    e_elitMonsterHpGo.SetActive(true);
                    e_elitHpProgressValueImg.fillAmount = ((float)hpVal) / all;
                    float r = e_elitHpProgressValueImg.fillAmount;
                    DOVirtual.DelayedCall(delayTime, () => { e_elitHpMask.DOFillAmount((float)r, tweenDuration); });
                    baseUI.SetImageSprite(e_eliteFlagGo.GetComponent<Image>(), GameConst.ImageAdventurePath, IsBoss ? "adventure_boss" : "adventure_elite");

                }
                else
                {
                    e_monsterHpGo.SetActive(true);
                    e_monsterHpProgressValueImg.fillAmount = ((float)hpVal) / all;
                    float r = e_monsterHpProgressValueImg.fillAmount;
                    DOVirtual.DelayedCall(delayTime, () => { e_monsterHpMask.DOFillAmount((float)r, tweenDuration); });
                }
            }
        }

        public void SetEntity(EntityBase entity, CampComponent camp, bool isBoss)
        {
            if (entity == null || camp == null)
            {
                Debug.LogError("BattleUINormalHpObj绑定的战斗实体无效", this);
                return;
            }

            EntityId = entity.ID;
            Entity = entity;
            IsBoss = isBoss;
            this.campType = camp.CampType;
            if (BattleDataManager.Instance.BattleMode == BattleMode.ArenaSingle)
            {
                if (campType == CAMP_TYPE.CampAttack)
                    baseUI.SetImageSprite(e_heroHpProgressValueImg, GameConst.ImageBattlePath, "battle_blood_hero_2");
                else
                    baseUI.SetImageSprite(e_heroHpProgressValueImg, GameConst.ImageBattlePath, "battle_blood_monster_2");

            }
        }

        public void SetHpBarVisible(bool isVisible)
        {
            _isHpBarVisible = isVisible;
            if (isVisible)
                return;

            e_heroHpGo.SetActive(false);
            e_elitMonsterHpGo.SetActive(false);
            e_monsterHpGo.SetActive(false);
            hpNum.gameObject.SetActive(false);
        }

        private int hpTimeId = 0;
        public void SetShow(float time)
        {
            // if (Entity != null || Entity.TrackComponent != null || Entity.TrackComponent.BeginTime <= 0 || Entity.VanishComponent != null )
            // {
            //     isInSkill = false;
            // }
            if (isInSkill)
                return;
            if (Entity == null || Entity.CampComponent == null)
                return;
            gameObject.SetActive(true);
            if (BattleUtils.IsHero(Entity.CampComponent))
                return;
            if(hpTimeId != 0)
            {
                RETime.Instance.UnSchedule(hpTimeId);
                hpTimeId = 0;
            }
            hpTimeId = RETime.Instance.CreateSchedule(() =>
            {
                if (!GameUtils.IsNull(gameObject))
                {
                    gameObject.SetActive(false);
                    if (Entity != null && Entity.CampComponent != null &&
                        BattleUtils.IsHero(Entity.CampComponent) && !BattleUtils.IsLifeBody(Entity))
                        gameObject.SetActive(true);
                }
            },time);
        }

        public override void Clear()
        {
            e_heroHpProgressValueImg.fillAmount = 1;
            e_elitHpProgressValueImg.fillAmount = 1;
            e_monsterHpProgressValueImg.fillAmount = 1;
            SetHpBarVisible(true);
            EntityId = 0;
            Entity = null;
            IsBoss = false;
            gameObject.SetActive(false);
            RemoveEventListener();
            if(hpTimeId != 0)
            {
                RETime.Instance.UnSchedule(hpTimeId);
                hpTimeId = 0;
            }
        }
	}
}
