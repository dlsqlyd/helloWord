using System.Collections.Generic;
using UnityEngine;
using System;
using Slot.Config;
using Slot.Game;
using SP.Framework;

namespace BGame.Battle.Client
{
    public class BattleBullet : BattleViewObject
    {
        private SkillAnimationCfg skillAnimationCfg = null;
        private MoveComponent moveComponent;
        private Vector3 defaultLocalScale;
        private bool hasDefaultLocalScale;

        public override GameObject Init(GameObject gobject, Transform parent, EntityBase entity, string roleName = "")
        {
            IsShowBuff = false;
            base.Init(gobject, parent, entity);
            moveComponent = entity.MoveComponent;
            if (!hasDefaultLocalScale)
            {
                defaultLocalScale = gameObject.transform.localScale;
                hasDefaultLocalScale = true;
            }
            CollisionComponent collisionComponent = entity.CollisionComponent;
            int scalePerMille = collisionComponent?.BulletScalePerMille ?? 1000;
            //对象池中的同一子弹 Prefab 可能先被分裂子弹使用，必须从 Prefab 原始尺寸
            //按绝对比例设置，不能在上一次的 localScale 上继续累乘。
            gameObject.transform.localScale = defaultLocalScale * (scalePerMille / 1000f);
            CheckDir(true);
            gameObject.SetActive(true);
            return gameObject;
        }

        public override void Destory()
        {
            //回池前恢复原始尺寸，保证后续母弹或普通子弹不会继承分裂子弹的缩放。
            if (hasDefaultLocalScale)
                gameObject.transform.localScale = defaultLocalScale;
            moveComponent = null;
            base.Destory();
        }

        public override int GetLayerID()
        {
            return BattleObjectLayer.LayerBullet;
        }

        public override void UpdateTrackEvent()
        {
            // TrackComponent trackComponent = Entity.TrackComponent;
            // if (trackComponent == null || animator == null)
            //     return;
            // if (trackComponent.BeginTime <= 0)
            // {
            //     inRunTrackIdx = -1;
            //     skillAnimationCfg = null;
            //     if (curState == BattleObjectState.InSkill)
            //     {
            //         curState = BattleObjectState.Default;
            //     // int relativeFrame2 = (Entity.World.CurTime - trackComponent.BeginTime) / BattleConst.OneAnimateFrameTime;
            //     // Debug.LogError( " / curtime = " + Entity.World.CurTime + " / curframe = " + relativeFrame2 +
            //     //          " / client time = " + DateTime.Now.Millisecond);
            //     }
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
            //         inRunTrackIdx = fame;
            //         if (skillAnimationCfg.ActionTrigger[i] != "0")
            //         {
            //             curState = BattleObjectState.InSkill;
            //             // float realtime = animator.GetAnimatorLength(skillAnimationCfg.ActionTrigger[i]);
            //             //  Debug.LogError("==animation name = " + skillAnimationCfg.ActionTrigger[i] +  " / curtime = " + Entity.World.CurTime + " / curframe = " + relativeFrame
            //             //  + " / realtime = " + realtime + " / client time = " + DateTime.Now.Millisecond);
            //             SetAimaBoolean(skillAnimationCfg.ActionTrigger[i], 0);
            //           
            //         }
            //         break;
            //     }
            // }
        }

        public override BattleObjectState SyncMove(MoveComponent moveComp, CampComponent campComp)
        {
            BattleObjectState state = base.SyncMove(moveComp, campComp);
            CheckDir();
            return state;
        }

        private void CheckDir(bool forceRefresh = false)
        {
            if (forceRefresh || lastDirX != moveComponent.DirX || lastDirY != moveComponent.DirY)
            {
                lastDirX = moveComponent.DirX;
                lastDirY = moveComponent.DirY;
                var localEulerAngles = gameObject.transform.localEulerAngles;
                localEulerAngles.z = (float)(Math.Atan2(moveComponent.DirY.AsFloat(), moveComponent.DirX.AsFloat()) / Math.PI * 180.0f) - 90f;
                gameObject.transform.localEulerAngles = localEulerAngles;
            }
        }


        protected override void RecoverFrame()
        {
            base.RecoverFrame();
            if (IsPauseGame)
                return;
            float speed = BattleController.Instance.GetBattleSpeed();
            Animator animator = GetComponentInChildren<Animator>();
            if (animator != null)
            {
                animator.speed = speed;
            }
        }

        protected override void PauseFrame()
        {
            base.PauseFrame();
            Animator animator = GetComponentInChildren<Animator>();
            if (animator != null)
                animator.speed = 0;
        }



    }
}
