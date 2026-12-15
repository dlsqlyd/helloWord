using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BGame.Battle.Client;

namespace BGame.Battle
{
    public partial class EntityBase
    {
   
        public AdjustMVComponent AdjustMVComponent;
        public AttackComponent AttackComponent;
        public AttrComponent AttrComponent;
        public BuffComponent BuffComponent;
        public BulldozerComponent BulldozerComponent;
        public CampComponent CampComponent;
        public CollisionComponent CollisionComponent;
        public DeadComponent DeadComponent;
        public DelayComponent DelayComponent;
        public CloneComponent CloneComponent;
        public HeroComponent HeroComponent;
        public LevelComponent LevelComponent;
        public LifeComponent LifeComponent;
        public ListenerComponent ListenerComponent;
        public LogicCommandComponent LogicCommandComponent;
        public MonsterComponent MonsterComponent;
        public MoveComponent MoveComponent;
        public ParabolaComponent ParabolaComponent;
        public JoyComponent JoyComponent;
        public PullComponent PullComponent;
        public RepelComponent RepelComponent;
        public RestComponent RestComponent;
        public SkillComponent SkillComponent;
        public JumpCastSkillComponent JumpCastSkillComponent;
        public SprintsComponent SprintsComponent;
        public MagnetComponent MagnetComponent;
        public MoveBoundComponent MoveBoundComponent;
        public AutoWalkComponent AutoWalkComponent;
        public StatusComponent StatusComponent;
        public TrapComponent TrapComponent;
        public PrefabComponent PrefabComponent;
        // public TrackComponent TrackComponent;
        public InvincibleComponent InvincibleComponent;
        public VanishComponent VanishComponent;
        public BondComponent BondComponent;
        public BattleStatComponent BattleStatComponent;
        public HeroDistanceComponent HeroDistanceComponent;
        public SplitBulletComponent SplitBulletComponent;
        public NormalStrikeComponent NormalStrikeComponent;
        public NormalStrikeBulletComponent NormalStrikeBulletComponent;
        public ThrowBulletComponent ThrowBulletComponent;
        public PenetrateBulletComponent PenetrateBulletComponent;
        public TargetPointBulletComponent TargetPointBulletComponent;

        // public void RefreshComp(ComponentBase[] compList)
        // {
        //     for (int i = 0; i < compList.Length; i++)
        //     {
        //         ComponentBase baseComp = compList[i];
        //         if (baseComp == null)
        //             continue;
        //         if (false)
        //         {}
        //         else if (baseComp is AdjustMVComponent)
        //             AdjustMVComponent = baseComp as AdjustMVComponent;
        //         else if (baseComp is AttackComponent)
        //             AttackComponent = baseComp as AttackComponent;
        //         else if (baseComp is AttrComponent)
        //             AttrComponent = baseComp as AttrComponent;
        //         else if (baseComp is BuffComponent)
        //             BuffComponent = baseComp as BuffComponent;
        //         else if (baseComp is BulldozerComponent)
        //             BulldozerComponent = baseComp as BulldozerComponent;
        //         else if (baseComp is CampComponent)
        //             CampComponent = baseComp as CampComponent;
        //         else if (baseComp is CollisionComponent)
        //             CollisionComponent = baseComp as CollisionComponent;
        //         else if (baseComp is DeadComponent)
        //             DeadComponent = baseComp as DeadComponent;
        //         else if (baseComp is DelayComponent)
        //             DelayComponent = baseComp as DelayComponent;
        //         else if (baseComp is HeroComponent)
        //             HeroComponent = baseComp as HeroComponent;
        //         else if (baseComp is LevelComponent)
        //             LevelComponent = baseComp as LevelComponent;
        //         else if (baseComp is LifeComponent)
        //             LifeComponent = baseComp as LifeComponent;
        //         else if (baseComp is ListenerComponent)
        //             ListenerComponent = baseComp as ListenerComponent;
        //         else if (baseComp is LogicCommandComponent)
        //             LogicCommandComponent = baseComp as LogicCommandComponent;
        //         else if (baseComp is MonsterComponent)
        //             MonsterComponent = baseComp as MonsterComponent;
        //         else if (baseComp is MoveComponent)
        //             MoveComponent = baseComp as MoveComponent;
        //         else if (baseComp is ParabolaComponent)
        //             ParabolaComponent = baseComp as ParabolaComponent;
        //         else if (baseComp is JoyComponent)
        //             JoyComponent = baseComp as JoyComponent;
        //         else if (baseComp is PullComponent)
        //             PullComponent = baseComp as PullComponent;
        //         else if (baseComp is RepelComponent)
        //             RepelComponent = baseComp as RepelComponent;
        //         else if (baseComp is RestComponent)
        //             RestComponent = baseComp as RestComponent;
        //         else if (baseComp is SkillComponent)
        //             SkillComponent = baseComp as SkillComponent;
        //         else if (baseComp is SprintsComponent)
        //             SprintsComponent = baseComp as SprintsComponent;
        //         else if (baseComp is StatusComponent)
        //             StatusComponent = baseComp as StatusComponent;
        //         else if (baseComp is TrapComponent)
        //             TrapComponent = baseComp as TrapComponent;
        //         else if (baseComp is PrefabComponent)
        //             PrefabComponent = baseComp as PrefabComponent;
        //     }
        // }


        public void AddComp(ComponentBase baseComp)
        {
            if (baseComp == null)
                return;
            if (false)
            {}
            else if (baseComp is AdjustMVComponent)
                AdjustMVComponent = baseComp as AdjustMVComponent;
            else if (baseComp is AttackComponent)
                AttackComponent = baseComp as AttackComponent;
            else if (baseComp is AttrComponent)
                AttrComponent = baseComp as AttrComponent;
            else if (baseComp is BuffComponent)
                BuffComponent = baseComp as BuffComponent;
            else if (baseComp is BulldozerComponent)
                BulldozerComponent = baseComp as BulldozerComponent;
            else if (baseComp is CampComponent)
                CampComponent = baseComp as CampComponent;
            else if (baseComp is CollisionComponent)
                CollisionComponent = baseComp as CollisionComponent;
            else if (baseComp is DeadComponent)
                DeadComponent = baseComp as DeadComponent;
            else if (baseComp is DelayComponent)
                DelayComponent = baseComp as DelayComponent;
            else if (baseComp is CloneComponent)
                CloneComponent = baseComp as CloneComponent;
            else if (baseComp is HeroComponent)
                HeroComponent = baseComp as HeroComponent;
            else if (baseComp is LevelComponent)
                LevelComponent = baseComp as LevelComponent;
            else if (baseComp is LifeComponent)
                LifeComponent = baseComp as LifeComponent;
            else if (baseComp is ListenerComponent)
                ListenerComponent = baseComp as ListenerComponent;
            else if (baseComp is LogicCommandComponent)
                LogicCommandComponent = baseComp as LogicCommandComponent;
            else if (baseComp is MonsterComponent)
                MonsterComponent = baseComp as MonsterComponent;
            else if (baseComp is MoveComponent)
                MoveComponent = baseComp as MoveComponent;
            else if (baseComp is ParabolaComponent)
                ParabolaComponent = baseComp as ParabolaComponent;
            else if (baseComp is JoyComponent)
                JoyComponent = baseComp as JoyComponent;
            else if (baseComp is PullComponent)
                PullComponent = baseComp as PullComponent;
            else if (baseComp is RepelComponent)
                RepelComponent = baseComp as RepelComponent;
            else if (baseComp is RestComponent)
                RestComponent = baseComp as RestComponent;
            else if (baseComp is SkillComponent)
                SkillComponent = baseComp as SkillComponent;
            else if (baseComp is JumpCastSkillComponent)
                JumpCastSkillComponent = baseComp as JumpCastSkillComponent;
            else if (baseComp is SprintsComponent)
                SprintsComponent = baseComp as SprintsComponent;
            else if (baseComp is MagnetComponent)
                MagnetComponent = baseComp as MagnetComponent;
            else if (baseComp is MoveBoundComponent)
                MoveBoundComponent = baseComp as MoveBoundComponent;
            else if (baseComp is AutoWalkComponent)
                AutoWalkComponent = baseComp as AutoWalkComponent;
            else if (baseComp is StatusComponent)
                StatusComponent = baseComp as StatusComponent;
            else if (baseComp is TrapComponent)
                TrapComponent = baseComp as TrapComponent;
            else if (baseComp is PrefabComponent)
                PrefabComponent = baseComp as PrefabComponent;
            // else if (baseComp is TrackComponent)
            //     TrackComponent = baseComp as TrackComponent;
            else if (baseComp is InvincibleComponent)
                InvincibleComponent = baseComp as InvincibleComponent;
            else if (baseComp is VanishComponent)
                VanishComponent = baseComp as VanishComponent;
            else if (baseComp is BondComponent)
                BondComponent = baseComp as BondComponent;
            else if (baseComp is BattleStatComponent)
                BattleStatComponent = baseComp as BattleStatComponent;
            else if (baseComp is HeroDistanceComponent)
                HeroDistanceComponent = baseComp as HeroDistanceComponent;
            else if (baseComp is SplitBulletComponent)
                SplitBulletComponent = baseComp as SplitBulletComponent;
            else if (baseComp is NormalStrikeComponent)
                NormalStrikeComponent = baseComp as NormalStrikeComponent;
            else if (baseComp is NormalStrikeBulletComponent)
                NormalStrikeBulletComponent = baseComp as NormalStrikeBulletComponent;
            else if (baseComp is ThrowBulletComponent)
                ThrowBulletComponent = baseComp as ThrowBulletComponent;
            else if (baseComp is PenetrateBulletComponent)
                PenetrateBulletComponent = baseComp as PenetrateBulletComponent;
            else if (baseComp is TargetPointBulletComponent)
                TargetPointBulletComponent = baseComp as TargetPointBulletComponent;
        }


        public void RemoveComp(ComponentBase baseComp)
        {
            if (baseComp == null)
                return;
            if (false)
            {}
            else if (baseComp is AdjustMVComponent)
                AdjustMVComponent = null;
            else if (baseComp is AttackComponent)
                AttackComponent = null;
            else if (baseComp is AttrComponent)
                AttrComponent = null;
            else if (baseComp is BuffComponent)
                BuffComponent = null;
            else if (baseComp is BulldozerComponent)
                BulldozerComponent = null;
            else if (baseComp is CampComponent)
                CampComponent = null;
            else if (baseComp is CollisionComponent)
                CollisionComponent = null;
            else if (baseComp is DeadComponent)
                DeadComponent = null;
            else if (baseComp is DelayComponent)
                DelayComponent = null;
            else if (baseComp is CloneComponent)
                CloneComponent = null;
            else if (baseComp is HeroComponent)
                HeroComponent = null;
            else if (baseComp is LevelComponent)
                LevelComponent = null;
            else if (baseComp is LifeComponent)
                LifeComponent = null;
            else if (baseComp is ListenerComponent)
                ListenerComponent = null;
            else if (baseComp is LogicCommandComponent)
                LogicCommandComponent = null;
            else if (baseComp is MonsterComponent)
                MonsterComponent = null;
            else if (baseComp is MoveComponent)
                MoveComponent = null;
            else if (baseComp is ParabolaComponent)
                ParabolaComponent = null;
            else if (baseComp is JoyComponent)
                JoyComponent = null;
            else if (baseComp is PullComponent)
                PullComponent = null;
            else if (baseComp is RepelComponent)
                RepelComponent = null;
            else if (baseComp is RestComponent)
                RestComponent = null;
            else if (baseComp is SkillComponent)
                SkillComponent = null;
            else if (baseComp is JumpCastSkillComponent)
                JumpCastSkillComponent = null;
            else if (baseComp is SprintsComponent)
                SprintsComponent = null;
            else if(baseComp is MagnetComponent)
                MagnetComponent = null;
            else if(baseComp is MoveBoundComponent)
                MoveBoundComponent = null;
            else if(baseComp is AutoWalkComponent)
                AutoWalkComponent = null;
            else if (baseComp is StatusComponent)
                StatusComponent = null;
            else if (baseComp is TrapComponent)
                TrapComponent = null;
            else if (baseComp is PrefabComponent)
                PrefabComponent = null;
            // else if (baseComp is TrackComponent)
            //     TrackComponent = null;
            else if (baseComp is InvincibleComponent)
                InvincibleComponent = null;
            else if (baseComp is VanishComponent)
                VanishComponent = null;
            else if (baseComp is BondComponent)
                BondComponent = null;
            else if (baseComp is BattleStatComponent)
                BattleStatComponent = null;
            else if (baseComp is HeroDistanceComponent)
                HeroDistanceComponent = null;
            else if (baseComp is SplitBulletComponent)
                SplitBulletComponent = null;
            else if (baseComp is NormalStrikeComponent)
                NormalStrikeComponent = null;
            else if (baseComp is NormalStrikeBulletComponent)
                NormalStrikeBulletComponent = null;
            else if (baseComp is ThrowBulletComponent)
                ThrowBulletComponent = null;
            else if (baseComp is PenetrateBulletComponent)
                PenetrateBulletComponent = null;
            else if (baseComp is TargetPointBulletComponent)
                TargetPointBulletComponent = null;
        }
    }
}
