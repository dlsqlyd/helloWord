using System;
using UnityEngine; 
using Spine.Unity;
using SP.Framework;
using Slot.Config;
using Slot.Game;
using SP.Base;
#if BEEWORD_DH_ONLINE
#if BEEWORD_DH_ONLINE
using DH.Asset;
#endif
#endif

namespace BGame.Battle.Client
{
    public class BattleSpineMonster : BattleViewObject
    {   
        private int timeId; 
        private string outlineMaterialPath = "Assets/GameRes/materials/InnerOutline222.mat";
        private Material WhiteMaterial;
        private Material OutlineMaterial;
        private bool isInRedOutLine;
        public GameObject OutlineEff;
        public GameObject InlineEff;

        public override GameObject Init(GameObject gobject, Transform parent,  EntityBase entity, string roleName = "")
        {
            //IsShowBuff = false;
            skeletonAnimation.gameObject.SetActive(true);
            base.Init(gobject, parent, entity, roleName);
            CampComponent campComponent = entity.CampComponent;
            int monsterId = campComponent.CfgId;
            MonsterCfg monster = ConfigCenter.MonsterCfgColl.GetDataById(monsterId);
            // Spine 怪物使用相同的 Adventure 展示倍率。
            float tempscale = monster.ModelScale / 1000f * ViewBornManager.GetAdventureMonsterDisplayScale(entity);
            if (entity.CloneComponent != null)
            {
                tempscale = tempscale * entity.CloneComponent.modeScale;
            }
            skeletonAnimation.transform.localScale = new Vector3(tempscale, tempscale, tempscale);
            OutlineEff.transform.localScale = OutlineEff.transform.localScale * tempscale;
            InlineEff.transform.localScale = InlineEff.transform.localScale * tempscale;
            shadow.transform.localScale = shadow.transform.localScale * tempscale;
            //
            Vector3 pos = gameObject.transform.localPosition;
            float zDep = pos.y/1000f;
            pos.z = zDep;
            gameObject.transform.localPosition = pos;
            // DefaultMaterial = spriteRenderer.material;
            isInRedOutLine = false;
            if (skeletonAnimation != null)
            {
                skeletonAnimation.state.TimeScale = BattleController.Instance.GetBattleSpeed();
            }
            if(monster != null)
                PlaySimpleEffect(monster.FxBorn);
            CheckDir(entity.MoveComponent.LookDir);
            lastLookDir = LOOK_DIR.Default;
            curState = BattleObjectState.Default;
            if (entity.MonsterComponent.SkinId > 0)
            {
                string skin = string.Format("{0}", (int)entity.MonsterComponent.SkinId);
                var skeleton = skeletonAnimation.Skeleton;
                skeleton.SetSkin(skin);
                skeleton.SetSlotsToSetupPose();
            }
            else if (entity.CloneComponent != null && entity.CloneComponent.skinId >= 0)
            {
                string skin = string.Format("{0}", (int)entity.CloneComponent.skinId);
                var skeleton = skeletonAnimation.Skeleton;
                skeleton.SetSkin(skin);
                skeleton.SetSlotsToSetupPose();
            }
            Idle();
            return gameObject;
        }

        public override BattleObjectState SyncMove(MoveComponent moveComp, CampComponent campComp) 
        { 
            BattleObjectState state = base.SyncMove(moveComp, campComp);
            CheckDir(moveComp.LookDir);
            switch (state)
            {
                case BattleObjectState.Walk:
                   if (!moveComp.IsInSliding)
                        Walk();
                    moveComp.IsInSliding = false;
                    break;
                case BattleObjectState.Idle:
                    Idle();
                    break;
            }

            CheckRedOutLine();
            return state;
        }

        private void CheckDir(LOOK_DIR dir)
        {
            if (lastLookDir != dir)
            {
                lastLookDir = dir;
                if (lastLookDir == LOOK_DIR.LookLeft)
                {
                    transform.localScale = new Vector3(-1, 1, 1);
                }
                else
                {
                    transform.localScale = new Vector3(1, 1, 1);
                }
            }
        }


        public override bool Hurt(string hurtEf,float time = 0.3f,string bindPos = "mid") 
        {
            // if (!BattleDataManager.Instance.IsInSampleBattle)
            PlaySimpleEffect(hurtEf,time,bindPos);
            //在攻击的时候不会播放受击动作
            if (isInRedOutLine)
            {
                GameEvent.BattleContainer.TriggerEvent(BattleEventType.PauseFrame);
                return false;
            }
            // 状态闪色使用本体材质 避免白色受击层盖住状态色
            if (IsStatusFlashing)
                InlineEff.SetActive(false);
            else
                ShowWhiteShader();
            if (BattleDataManager.Instance.BattleMode != BattleMode.PilingBattle)
            {
                if (curState == BattleObjectState.Attack || curState == BattleObjectState.SkillSing)
                    return false;
                if (this.curState == BattleObjectState.Hit)
                    return false;
            }
            //是否在范围
            AttackComponent attackComp = this.Entity.AttackComponent;
            if (attackComp == null || !attackComp.IsCanfire)
                return false;
            bool isChange = base.Hurt(hurtEf,time);
            // if(isChange)
            {
                SetAimaBoolean(HitAnim, 0, true);
                // SetDeadlockTime(0.1f, 0.3f);
                GameEvent.BattleContainer.TriggerEvent(BattleEventType.PauseFrame);
            }
            return isChange;
        }

        public override void HurtByAttacked() 
        {
            Hurt(null);
        }

        protected void RemoveTimeSchedule()
        {
            if (timeId > 0)
            {
                BattleDataManager.Instance.GetWorld().Sim.battleTime.UnSchedule(timeId);
                timeId = 0;
            }
        }

        public override bool Attack(string name) 
        { 
            bool isChange = base.Attack(name);
            if (isChange)
            { 
                if(name != null)
                {
                    SetAimaBoolean(name , 0, true);
                }  
            }
            return isChange;
        } 

        public override bool Dead(bool isAnima) 
        {
            bool isChange = base.Dead(isAnima);
            if (!GameUtils.IsNull(shadow))
                shadow.SetActive(false);
            if (isChange)
            {  
                SetAimaBoolean(DieAnim, 0, false);
            }
            GameEvent.BattleContainer.TriggerEvent(BattleEventType.EntityRemoveObj,Entity.ID);
            return isChange;
        }

        public override bool Idle() 
        {
            bool isChange = base.Idle();
            if (isChange)
            { 
                SetAimaBoolean(IdleAnim, 0, true);
            }
            return isChange;
        }

        public override bool Stun() 
        {
            bool isChange = base.Stun();
            if (isChange)
            { 
                // SetAimaBoolean(StunAnim,true);
            }
            return isChange;
        }

        public override bool Walk() 
        {
            bool isChange = base.Walk();
            if (isChange)
            { 
                if (BattleDataManager.Instance.BattleMode != BattleMode.PilingBattle)
                    SetAimaBoolean(WalkAnim, 0, true);
            }
            return isChange;
        }

        //吟唱技能
        public override bool SkillSing()
        {
            bool isChange = base.SkillSing();
            if (isChange)
            { 
                // SetAimaBoolean(SingAnim,true);
                PlaySimpleEffect("common_skill_sing");
            }
            return isChange;
        }

        //吟唱技能被打断
        public override bool SkillBreak()
        {
            bool isChange = base.SkillBreak();
            if (isChange)
            {
                SetAimaBoolean(HitAnim, 0, true);
                RemoveSimpleEffect("common_skill_sing");
            }
            return isChange;
        }

        public override int GetLayerID()
        {
            return BattleObjectLayer.LayerMonster;
        }

        private void ShowWhiteShader()
        {
            if (isInRedOutLine)
                return;
            InlineEff?.SetActive(true);
            BattleDataManager.Instance.GetWorld().Sim.battleTime.CreateSchedule(() =>
            {
                InlineEff?.SetActive(false);
            }, 0.25f, false);
        }
        
        private void CheckRedOutLine()
        {
            AttackComponent attackComp = Entity.AttackComponent;
            float time = attackComp.LastAttackTime - Entity.World.CurTime;

            if (time > 0 && !isInRedOutLine)
            {
                StartRedOutLine();
            }
            else if (time <= 0 && isInRedOutLine)
                StopRedOutLine();
        }

        private void StartRedOutLine()
        {
            if (OutlineMaterial == null)
                OutlineMaterial = Resources.Load<Material>(outlineMaterialPath);
            OutlineEff?.SetActive(true);
            isInRedOutLine = true;
        }
        
        private void StopRedOutLine()
        {
            OutlineEff?.SetActive(false);
            isInRedOutLine = false;
        }
        
        public override void Born()
        {
            if (GameUtils.GetAnimationClipLength(animator, BornAnim) > 0)
            {
                curState = BattleObjectState.InBorn;
                SetAimaBoolean(BornAnim, 0);
                BattleDataManager.Instance.GetWorld().Sim.battleTime.CreateSchedule(()=>
                {
                    curState = BattleObjectState.Default;
                    Idle();
                }, 0.4f);
            }
        }
        
        public void SetAimaBoolean(string name, int layer = -1, bool isLoop = false)
        {
            skeletonAnimation.state.SetAnimation(0, name, isLoop);
            float speed = BattleController.Instance.GetBattleSpeed();
            if (name == AttackAnim)
            {
                speed *= GetSpdTimeScale(Entity);
            }
            skeletonAnimation.state.TimeScale = speed;
        }
        
        public override void PauseGame()
        {
            base.PauseFrame();
            skeletonAnimation.state.TimeScale = 0;
        }

        public override void RecoverGame()
        {
            base.RecoverFrame();
            float speed = BattleController.Instance.GetBattleSpeed();
            if (name == AttackAnim)
            {
                speed *= GetSpdTimeScale(Entity);
            }
            skeletonAnimation.state.TimeScale = speed;
        }
        
        protected override float GetAnimationTime(string name)
        {
            if (AnimaTimes.TryGetValue(name, out var time))
            {
                return time;
            }
            //动画片段时间长度
            float length = 0f;
            if (skeletonAnimation == null || skeletonAnimation.skeletonDataAsset == null)
                return length;
            Spine.Animation animation = skeletonAnimation.skeletonDataAsset.GetAnimationStateData().SkeletonData.FindAnimation(name);
            if (animation == null)
                return length;
            length = animation.Duration;
            AnimaTimes.Add(name, length);
            return length;
        }

         public override void UpdateTrackEvent()
        {
            // TrackComponent trackComponent = Entity.TrackComponent;
            // if (trackComponent == null)
            //     return;
            // if (trackComponent.BeginTime <= 0 || lastAnimaCfgId != trackComponent.AnimaCfgId)
            // {
            //     inRunTrackIdx = -1;
            //     skillAnimationCfg = null;
            //     lastAnimaCfgId = trackComponent.AnimaCfgId;
            //     if (curState == BattleObjectState.InSkill)
            //     {
            //         curState = BattleObjectState.Default;
            //         // int relativeFrame2 = (Entity.World.CurTime - trackComponent.BeginTime) / BattleConst.OneAnimateFrameTime;
            //         // Debug.LogError( " / curtime = " + Entity.World.CurTime + " / curframe = " + relativeFrame2 +
            //         //         " / client time = " + DateTime.Now.Millisecond);
            //     }
            //     shadow.SetActive(true);
            //     return;
            // }
            //
            // if (skillAnimationCfg == null)
            //     skillAnimationCfg = ConfigCenter.SkillAnimationCfgColl.GetDataById(trackComponent.AnimaCfgId);
            // int relativeFrame = (Entity.World.CurTime - trackComponent.BeginTime) / BattleConst.OneAnimateFrameTime;
            // int lastIndex = trackComponent.TrackPoints.Count - 1;
            //
            // // 已到达或超过最后一个关键帧
            // if (relativeFrame >= trackComponent.TrackPoints[lastIndex].Frame)
            //     return;
            // for (int i = 0; i < skillAnimationCfg.KeyFrame.Count; i++)
            // {
            //     int fame = skillAnimationCfg.KeyFrame[i];
            //     if (inRunTrackIdx < fame && trackComponent.CurrentIndex >= i)
            //     {
            //         if (skillAnimationCfg.Shadow == 1)
            //             shadow.SetActive(false);
            //         inRunTrackIdx = fame;
            //         if (skillAnimationCfg.Shock[i] > 0)
            //         {
            //             GameEvent.BattleContainer.TriggerEvent<int>(BattleEventType.ShakeScreen, skillAnimationCfg.Shock[i]);
            //         }
            //         if (skillAnimationCfg.ActionTrigger[i] != "0")
            //         {
            //             ClearAttackId();
            //             curState = BattleObjectState.InSkill;
            //             float realtime = animator.GetAnimatorLength(skillAnimationCfg.ActionTrigger[i]);
            //             //  Debug.LogError("==animation name = " + skillAnimationCfg.ActionTrigger[i] +  " / curtime = " + Entity.World.CurTime + " / curframe = " + relativeFrame
            //             //  + " / realtime = " + realtime + " / client time = " + DateTime.Now.Millisecond);
            //             SetAimaBoolean(skillAnimationCfg.ActionTrigger[i], 0);
            //         }
            //         if (skillAnimationCfg.CombatEffects[i] != "0")
            //         {
            //             PlayHeroEffect(skillAnimationCfg.CombatEffects[i], transform.parent, Entity.MoveComponent.LookDir);
            //         }
            //         if (skillAnimationCfg.HitFrame[i] == 1)
            //         {
            //             GameEvent.BattleContainer.TriggerEvent(BattleEventType.PauseFrame);
            //         }
            //         break;
            //     }
            // }
        }



    }
}
