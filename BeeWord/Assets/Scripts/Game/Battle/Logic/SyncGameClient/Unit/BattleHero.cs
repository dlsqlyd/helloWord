using UnityEngine; 
using SP.Base;
using Slot.Game;
using Slot.Config;
using Slot.Data;
using Spine;
using SP.Framework;
using System;
using Qd.Proto;
using Google.Protobuf;
#if BEEWORD_DH_ONLINE
using DH.Asset;
#endif
using DG.Tweening;
using Spine.Unity;
using Sequence = DG.Tweening.Sequence;
using Animation = Spine.Animation;


#if UNITY_EDITOR
using UnityEditor;
#endif

namespace BGame.Battle.Client
{
    public class BattleHero : BattleViewObject
    {
        private CAMP_TYPE campType = CAMP_TYPE.CampAttack;

        [Header("Debug")]
        [SerializeField] private bool showAttackRange;

        private Material RedMaterial;

        public override GameObject Init(GameObject gobject, Transform parent, EntityBase entity, string roleName = "")
        {
            base.Init(gobject, parent, entity, roleName);
            campType = entity.CampComponent.CampType;
            gameObject.transform.localScale = Vector3.one;
            Vector3 pos = gameObject.transform.localPosition;
            float zDep = ((float)entity.ID % 200)/1000f;
            pos.z = pos.z + zDep;
            gameObject.transform.localPosition = pos;
            MoveComponent move = entity.MoveComponent;
            CheckDir(move.LookDir);
            lastLookDir = LOOK_DIR.Default;
            Idle();
            InitDefaultSkins();
            return gameObject;
        }
        
        public override GameObject ReInit(GameObject gobject, EntityBase entity)
        {
            base.ReInit(gobject, entity);
            InitDefaultSkins();
            return gameObject;
        }

        protected override void RecoverFrame()
        {
            base.RecoverFrame();
            if (IsPauseGame)
                return;
            float speed = BattleController.Instance.GetBattleSpeed();
            // if (animator.name == AttackAnim)
            // {
            //     speed *= GetSpdTimeScale(Entity);
            // }
        }

        protected override void PauseFrame()
        {
            base.PauseFrame();
        }
        
        public override void InitEventListener()
        {
            base.InitEventListener();
            DataEvent.MainContainer.AddListener<int>(MainDataType.PlayerUP,OnPlayerUP); 
            GameEvent.BattleContainer.AddListener<bool>(BattleEventType.HideEffects,HideEffect);
            GameEvent.BattleContainer.AddListener<BattleObjectState, int>(BattleEventType.HeroPlayAnima,OnHeroPlayAnima);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWearMount, HandleWearMount);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWeaponSelect, HandleRspWeaponSelect);
        }

        public override void RemoveEventListener()
        {
            base.RemoveEventListener();
            DataEvent.MainContainer.RemoveListener<int>(MainDataType.PlayerUP,OnPlayerUP); 
            GameEvent.BattleContainer.RemoveListener<bool>(BattleEventType.HideEffects,HideEffect);
            GameEvent.BattleContainer.RemoveListener<BattleObjectState, int>(BattleEventType.HeroPlayAnima,OnHeroPlayAnima);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWearMount, HandleWearMount);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWeaponSelect, HandleRspWeaponSelect);
        }


        private void HandleRspWeaponSelect(IMessage message)
        {
            var data = message as RspWeaponSelect;
            if (data.Status != 0) return;
            if (DataCenter.RoleData.CurRole.Id != Entity.HeroComponent.RoleId)
                return; 
            RecoverFrame();
        }


        private void HandleWearMount(IMessage message)
        {
            RspWearMount rspWear = message as RspWearMount;
            if (rspWear.Status != 0)
                return;
        }

        private void OnHeroPlayAnima(BattleObjectState state, int entityId)
        {
            if (Entity.ID != entityId)
                return;
            switch(state)
            {
                case BattleObjectState.Die:
                    this.Dead(true);
                    break;
            }
        }

        //英雄升级
        private void OnPlayerUP(int oldLv)
        { 
            PlaySimpleEffect("hero_lv_up_eff",3,bindPos:"down");
            if(BattleUtils.IsLifeBody(Entity))
            {
            
            }
        }

        //执行攻击
        public override bool Attack(string name)
        {
            // name = AttackAnim;
            // int bingo = Entity.SkillComponent.RandomIdx % 3;
            // string segra = "a";
            // if (bingo == 0)
            //     segra = "a";
            // else if (bingo == 1)
            //     segra = "b";
            // else if (bingo == 2)
            //     segra = "c";
            // name = name + "_" + segra;
            bool isChange = base.Attack(name);
            if (isChange)
            {
                if (name != null)
                {
                    SetAimaBoolean(name, 0);
                }
            }
            return isChange;
        }

        public override bool AttackFire()
        {
            bool isChange = base.AttackFire();

            if (isChange)
            {
                // SetAimaBoolean(FireAnim,true);  
            }
            HideEffect(true);
            return isChange;
        }

        //受到攻击
        public override bool Hurt(string hurtEf,float time = 0.66f,string bindPos = "mid") 
        {
            // if (!BattleDataManager.Instance.IsInSampleBattle)
            PlaySimpleEffect(hurtEf,time,bindPos);
            if(!BattleUtils.IsLifeBody(Entity))
                return false;
            if(this.curState == BattleObjectState.Attack)
                return false;
            // if(this.curState == BattleObjectState.Hit)
            //     return false;
            bool isChange = base.Hurt(hurtEf,time,bindPos);
            // Debug.LogError("=====Hurt isChange = " + isChange + "  /  state = " + curState);

            if (isChange)
            {
                SetAimaBoolean(HitAnim, -1, true);
            }
            ShowRedShader();
            return false;
        }

        public override void Born()
        {
            if (BattleDataManager.Instance.BattleMode == BattleMode.PVELineMain)
                return;
            // 部分通用英雄模型没有appear动画，直接进入待机。
            if (GetAnimationTime(BornAnim) <= 0)
            {
                curState = BattleObjectState.Default;
                Idle();
                return;
            }

            curState = BattleObjectState.InBorn;
            SetAimaBoolean(BornAnim, 0);
            Simulation simulation = Entity == null || Entity.World == null ? null : Entity.World.Sim;
            if (simulation == null)
                return;
            simulation.battleTime.CreateSchedule(()=>
            {
                curState = BattleObjectState.Default;
                Idle();
            },1.5f);
        }

        //在其他行为之后，执行待机
        public override bool Idle() 
        {
            bool isChange = base.Idle();
            if (isChange)
            {
                SetAimaBoolean(IdleAnim, 0, true);
            }
            return isChange;
        }

        public override bool IdleSleep()
        {
            bool isChange = base.IdleSleep();
            if (isChange)
            {
                // SetAimaBoolean(this.IdleSleepAnim);
            }
            return isChange;
        }

        public override bool SleepIdle()
        {
            bool isChange = base.SleepIdle();
            if (isChange)
            {
                // SetAimaBoolean(this.SleepIdleAnim);
            }
            return isChange;
        }

        public override bool Walk() 
        { 
            bool isChange = base.Walk();
            // Debug.LogError("=====Walk isChange = " + isChange + "  /  state = " + curState);
            if (isChange)
            {
                SetAimaBoolean(WalkAnim, 0, true);
            }
            return isChange;
        }
        
        private int deadTimeId;
        public override bool Dead(bool isEffect) 
        {
            RemoveDeadTime();
            // if(isEffect)
            // {
            //     PlaySimpleEffect("hero_revive_eff",4.5f);
            // }
            // PlaySimpleEffect("commoneffect_baseball_die");
            bool isChange = base.Dead(isEffect);
            if (isChange)
            {
                // SetAimaBoolean(DieAnim);
            }
            if (shadow != null)
                shadow.SetActive(true);
            GameEvent.BattleContainer.TriggerEvent(BattleEventType.EntityRemoveObj,Entity.ID);
            return isChange;
        }

        private void RemoveDeadTime()
        {
            if(deadTimeId != 0)
            {
                BattleDataManager.Instance.GetWorld().Sim.battleTime.UnSchedule(deadTimeId);
                deadTimeId = 0;
            }
        }

        public override bool SimpleMove(MoveComponent moveComp)
        {
            bool isMove = base.SimpleMove(moveComp);
            Vector2 position = gameObject.transform.localPosition;
            // if(isSyncCameraMove && isMove)
            //     GameEvent.BattleContainer.TriggerEvent(BattleEventType.CameraMove,position);
            return isMove;
        }

        public override BattleObjectState SyncMove(MoveComponent moveComp, CampComponent campComp)
        {
            BattleObjectState state = base.SyncMove(moveComp, campComp);

            // Debug.LogError("=====SyncMove state = " + state);
            CheckDir(moveComp.LookDir);
            CheckInvincibleComponent();
            switch(state)
            {
                case BattleObjectState.Walk:
                    if (!moveComp.IsInSliding)
                        Walk();
                    moveComp.IsInSliding = false;
                    Vector2 position = gameObject.transform.localPosition;
                    //判断是否同步相机
                    // if (isSyncCameraMove)
                    //     GameEvent.BattleContainer.TriggerEvent(BattleEventType.CameraMove, position);
                    break;
                case BattleObjectState.Idle:
                    Idle();
                    break;
            }

            

            return state;
        }
        
        private void CheckInvincibleComponent()
        {
        }

        private void StartFlicker()
        {
            // 停止之前的动画
        
        }
        
        private void StopFlicker()
        {
        }
    

        private void CheckDir(LOOK_DIR dir)
        {
            if (lastLookDir != dir)
            {
                lastLookDir = dir;
                Vector3 localScale = transform.localScale;
                float scaleX = Mathf.Abs(localScale.x);
                localScale.x = lastLookDir == LOOK_DIR.LookLeft ? -scaleX : scaleX;
                transform.localScale = localScale;
            }
        }

        //隐藏特效
        public override void HideEffect(bool isRightNow) 
        {
            if (isRightNow)
            {
                 foreach(var obj in cacheEffects.Values)
                {
                    if(obj != null)
                        obj.SetActive(false);
                }
            }
            else
            {
                BattleDataManager.Instance.GetWorld().Sim.battleTime.CreateSchedule(()=>
                {
                    foreach(var obj in cacheEffects.Values)
                    {
                        if(obj != null)
                            obj.SetActive(false);
                    }
                },0.15f);
            }
        }  

        public override int GetLayerID()
        {
            return BattleObjectLayer.LayerHero;
        }

        private void ShowRedShader()
        {
            if (isSuckShield)
                return;
        }

        /// <summary>
        /// 恢复战斗角色的默认皮肤
        /// </summary>
        public void InitDefaultSkins()
        {
            InitSkins(GameUtils.GetSkinsByEquip(Array.Empty<int>()));
        }

        public void InitSkins(string[] skinNames)
        {
            var skeleton = skeletonAnimation.Skeleton;
            var oldSkin = skeleton.Skin;
            var skeletonData = skeleton.Data;
            var mixAndMatchSkin = new Skin("custom");
            foreach (var name in skinNames){
                var skin = skeletonData.FindSkin(name);
                if (skin != null)
                {
                    mixAndMatchSkin.AddSkin(skin);
                }
                else
                    RELog.LogWarning("dont have this skin name = " + name);
            }
            skeleton.SetSkin(mixAndMatchSkin);
            skeleton.SetSlotsToSetupPose();
            skeletonAnimation.AnimationState.Apply(skeleton);
        }

        
        public void SetAimaBoolean(string name, int layer = -1, bool isLoop = false)
        {
            if (string.IsNullOrEmpty(name) || skeletonAnimation == null || skeletonAnimation.state == null)
                return;

            Animation animation = skeletonAnimation.state.Data.SkeletonData.FindAnimation(name);
            if (animation == null)
            {
                RELog.LogWarning("dont have this animation name = " + name);
                return;
            }

            skeletonAnimation.state.SetAnimation(0, animation, isLoop);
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
            Animation animation = skeletonAnimation.skeletonDataAsset.GetAnimationStateData().SkeletonData
                .FindAnimation(name);
            if (animation == null)
                return length;
            length = animation.Duration;
            AnimaTimes.Add(name, length);
            return length;
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (!showAttackRange || Entity == null)
                return;

            AttackComponent attackComp = Entity.AttackComponent;
            MoveComponent moveComp = Entity.MoveComponent;
            if (attackComp == null || moveComp == null)
                return;

            // 碰撞检测使用逻辑坐标 PosX/PosY，不包含表现层的 OffSet 和插值位置。
            // 英雄的表现 Y 通常会减去碰撞半径落到脚底，直接使用 transform.position 会让范围圆心偏低。
            Vector3 center = new Vector3(moveComp.PosX.AsFloat(), moveComp.PosY.AsFloat(), transform.localPosition.z);
            CollisionComponent collisionComp = Entity.CollisionComponent;
            if (collisionComp != null)
            {
                center.x += collisionComp.OffsetX.AsFloat();
                center.y += collisionComp.OffsetY.AsFloat();
            }

            SkillCfg skillCfg = GetAttackRangeSkillCfg(Entity.SkillComponent);
            string skillLabel = GetAttackRangeSkillLabel(Entity.SkillComponent, skillCfg);
            float offAttackDistance = BattleUtils.GridToWorld(attackComp.OffAtkDis).AsFloat();

            Matrix4x4 oldMatrix = Handles.matrix;
            Color oldColor = Handles.color;
            Handles.matrix = transform.parent == null ? Matrix4x4.identity : transform.parent.localToWorldMatrix;
            try
            {
                // 与 BattleUtils.IsCanFireOther 的实际警戒距离保持一致。
                float alertRadius = attackComp.AttackDis.AsFloat() + offAttackDistance;
                DrawAttackRange(center, alertRadius, new Color(1f, 0.8f, 0.1f, 0.12f), skillLabel, "逻辑警戒范围");

                // 技能命中筛选读取 SkillCfg.AtkRange + OffAtkDis，而不是带移动扰动的 AttackComponent.AttackRange。
                if (skillCfg != null)
                {
                    float skillHitRadius = BattleUtils.GridToWorld(skillCfg.AtkRange + attackComp.OffAtkDis).AsFloat();
                    DrawAttackRange(center, skillHitRadius, new Color(1f, 0.25f, 0.1f, 0.12f), skillLabel, "技能命中范围");
                }
            }
            finally
            {
                Handles.matrix = oldMatrix;
                Handles.color = oldColor;
            }
        }

        private static SkillCfg GetAttackRangeSkillCfg(SkillComponent skillComp)
        {
            if (skillComp == null)
                return null;

            int skillCfgId = skillComp.SingSkillId != 0 ? skillComp.SingSkillId : skillComp.NextUseSKill;
            if (skillCfgId == 0)
                return null;

            return BattleCfgManager.SkillColl.GetDataById(skillCfgId);
        }

        private static string GetAttackRangeSkillLabel(SkillComponent skillComp, SkillCfg skillCfg)
        {
            if (skillComp == null)
                return "未找到 SkillComponent";

            int skillCfgId = skillComp.SingSkillId != 0 ? skillComp.SingSkillId : skillComp.NextUseSKill;
            if (skillCfgId == 0)
                return "未选择当前技能";

            if (skillCfg == null)
                return $"未找到技能配置 Cfg:{skillCfgId}";

            SkillLanguageCfg languageCfg = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id);
            string localizedName = languageCfg == null ? string.Empty : ConfigCenter.GetGlobalString(languageCfg.SkillName);
            string displayName = string.IsNullOrEmpty(localizedName) ? $"技能 {skillCfg.Skill}" : localizedName;
            return $"{displayName} (Cfg:{skillCfg.Id})";
        }

        private static void DrawAttackRange(Vector3 center, float radius, Color color, string skillLabel, string rangeLabel)
        {
            if (radius <= 0f)
                return;

            Handles.color = color;
            Handles.DrawSolidDisc(center, Vector3.forward, radius);

            Handles.color = new Color(color.r, color.g, color.b, 0.9f);
            Handles.DrawWireDisc(center, Vector3.forward, radius);
            Handles.Label(center + Vector3.right * radius, $"{skillLabel}\n{rangeLabel}: {radius:0.##}");
        }
#endif
    }
}
