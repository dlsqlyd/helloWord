using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace BGame.Battle
{
    public class ComponentTypeBase
    {
        public virtual int Count()
        {
            return 43;
        }

        //提升查找效率
        public virtual int GetComponentIndex(string name)
        {
            int index = -1;
            switch (name)
            {
                case "CampComponent":
                    index = 0;
                    break;
                case "AttrComponent":
                    index = 1;
                    break;
                case "MoveComponent":
                    index = 2;
                    break;
                case "CollisionComponent":
                    index = 3;
                    break;
                case "BattleStatComponent":
                    index = 4;
                    break;
                case "StatusComponent":
                    index = 5;
                    break;
                case "PrefabComponent":
                    index = 6;
                    break;
                case "SkillComponent":
                    index = 7;
                    break;
                case "BuffComponent":
                    index = 8;
                    break;
                case "AdjustMVComponent":
                    index = 9;
                    break;
                case "AttackComponent":
                    index = 10;
                    break;
                case "BulldozerComponent":
                    index = 11;
                    break;
                case "DeadComponent":
                    index = 12;
                    break;
                case "DelayComponent":
                    index = 13;
                    break;
                case "CloneComponent":
                    index = 14;
                    break;
                case "HeroComponent":
                    index = 15;
                    break;
                case "LevelComponent":
                    index = 16;
                    break;
                case "LifeComponent":
                    index = 17;
                    break;
                case "ListenerComponent":
                    index = 18;
                    break;
                case "LogicCommandComponent":
                    index = 19;
                    break;
                case "MonsterComponent":
                    index = 20;
                    break;
                case "ParabolaComponent":
                    index = 21;
                    break;
                case "JoyComponent":
                    index = 22;
                    break;
                case "PullComponent":
                    index = 23;
                    break;
                case "RepelComponent":
                    index = 24;
                    break;
                case "RestComponent":
                    index = 25;
                    break;
                case "SprintsComponent":
                    index = 26;
                    break;
                case "TrapComponent":
                    index = 27;
                    break;
                case "MagnetComponent":
                    index = 28;
                    break;
                case "MoveBoundComponent":
                    index = 29;
                    break;
                case "AutoWalkComponent":
                    index = 30;
                    break;
                 case "TrackComponent":
                    index = 31;
                    break;
                case "InvincibleComponent":
                    index = 32;
                    break;
                case "BondComponent":
                    index = 33;
                    break;
                case "VanishComponent":
                    index = 34;
                    break;
                case "HeroDistanceComponent":
                    index = 35;
                    break;
                case "SplitBulletComponent":
                    index = 36;
                    break;
                case "NormalStrikeComponent":
                    index = 37;
                    break;
                case "NormalStrikeBulletComponent":
                    index = 38;
                    break;
                case "JumpCastSkillComponent":
                    index = 39;
                    break;
                case "ThrowBulletComponent":
                    index = 40;
                    break;
                case "PenetrateBulletComponent":
                    index = 41;
                    break;
                case "TargetPointBulletComponent":
                    index = 42;
                    break;
              
                default:
                    BattleLog.LogError("ComponentTypeBase GetComponentIndex error name = " + name);
                    break;
            }
            return index;
        }
    }
}
