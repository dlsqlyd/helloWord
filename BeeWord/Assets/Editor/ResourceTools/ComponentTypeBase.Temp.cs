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
            return 0;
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
                case "SkillComponent":
                    index = 4;
                    break;
                case "BuffComponent":
                    index = 5;
                    break;
                case "StatusComponent":
                    index = 6;
                    break;
                case "PrefabComponent":
                    index = 7;
                    break;
                //casetemp:
                default:
                    // BattleLog 已随 Config/Proto/Data 删除
                    UnityEngine.Debug.LogError("ComponentTypeBase GetComponentIndex error name = " + name);
                    break;
            }
            return index;
        }
    }
}
