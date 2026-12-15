using System.Collections.Generic;
using UnityEngine;
using System;
using BGame.Battle;
using Spine.Unity;
using Slot.Config;

namespace BGame.Battle.Client
{
    public class BattleTrap : BattleViewObject
    {
        private SkeletonAnimation _skeletonAnimation;
        private bool IsFixAngle;

        public override GameObject Init(GameObject gobject, Transform parent, EntityBase entity, string roleName = "")
        {
            IsShowBuff = false;
            base.Init(gobject, parent, entity);
            return gameObject;
        }

        public override int GetLayerID()
        {
            return BattleObjectLayer.LayerTrap;
        }

        public override BattleObjectState SyncMove(MoveComponent moveComp, CampComponent campComp) {
            BattleObjectState state = base.SyncMove(moveComp, campComp);
            return state;
        }
    }
}