#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using BGame.Battle;
using DG.Tweening;
using Qd.Proto;
using Slot.Data;

namespace Slot.Game
{
	public class CommonArenaPlayerInfoObj : CommonArenaPlayerInfoObjBase
	{
        public AvatarObj Avatar;

        private EntityBase entity;
        private LifeComponent lifeComp;
        private float delayTime = 0.5f;
        private float tweenDuration = 0.3f;
        [HideInInspector]
        public CAMP_TYPE CampType;

        public override void Init()
        {
            base.Init();
            Avatar.SetBaseUI(baseUI);
            Avatar.Init();
        }

        public void Refresh(CampDigestDetail detail, PlayerInfoEntity infoEntity, CAMP_TYPE campType)
        {
            CampType = campType;
            Avatar.Refresh(detail);
            e_nameTxt.text = infoEntity.roleInfo.Name;

            if (detail.RoleId == DataCenter.RoleData.CurRole.Id)
            {
                e_powerTxt.text = GameUtils.Num2Str(DataCenter.RoleData.Power);
            }
            else
            {
                e_powerTxt.text = GameUtils.Num2Str(infoEntity.Power);
            }

            e_hpImg.fillAmount = 1;
            e_hpBottomImg.fillAmount = 1;
        }

        public void UpdateHp(EntityWorld world)
        {
            if (entity == null)
            {
                GetEntity();
                return;
            }

            if (lifeComp == null)
            {
                lifeComp = entity.LifeComponent;
#if UNITY_EDITOR
            e_HpNumTxt.gameObject.SetActive(true);
#else
            e_HpNumTxt.gameObject.SetActive(false);
#endif
            }

            bool isDead = !BattleUtils.IsLifeBody(entity);
            if (isDead) return;

                lifeComp = entity.LifeComponent;
#if UNITY_EDITOR
               
                long atk = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.AdDmg);
                long hp = BattleCalcUtils.GetAllAttrVal(entity, AttributeType.Hp);
                e_HpNumTxt.text = string.Format("atk:{0}/hp:{1}", atk, hp);
                if (CampType == CAMP_TYPE.CampDef)
                    e_HpNumTxt.transform.localScale = new Vector3(-1, 1, 1);
#endif

            RefreshHp();
        }

        private void GetEntity()
        {
            if (CampType == CAMP_TYPE.CampAttack)
                entity = BattleDataManager.Instance.GetWorld().HeroEntity;
            else
                entity = BattleDataManager.Instance.GetWorld().DefHeroEntity;
        }

        private void RefreshHp()
        {
            long curHp = lifeComp.LifeHP;
            long totalHp = BattleCalcUtils.GetAllAttrVal(lifeComp.Entity, AttributeType.Hp);//lifeComp.LifeMaxHP;
            var r = (double)curHp / totalHp;
            e_hpImg.fillAmount = (float)r;

            // 第二段血条变化
            DOVirtual.DelayedCall(delayTime, () =>
            {
                e_hpBottomImg.DOFillAmount((float)r, tweenDuration);
            });
        }

    }
}

#endif  // [disabled]
