#if false  // [disabled] Config/Proto/Data 已删除，老工具脚本注解
using UnityEngine;
using UnityEditor;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System;
using System.Reflection;
using Slot.Config;


namespace Slot.Editor
{
    public static class ExcelCheckTools
    {
       
        public static void CheckSpriteTool()
        {
            // var sprites = ConfigCenter.SpriteCharacterCfgColl.DataItems;
            // foreach (var sprite in sprites)
            // {
            //     for(int index = 0; index < sprite.SkillGroup.Count; index++)
            //     {
            //         var skillId = sprite.SkillGroup[index];
            //         int maxLv = FindSkillMaxLvInSkillCfg(skillId);
            //         int skillMax =  sprite.SpriteSkillLv[index].Count;
            //         Debug.Log($"spriteId:{sprite.Id} / skillId:{skillId} / index:{index} / maxLv:{maxLv} / skillMax:{skillMax}");
            //         if (skillMax != maxLv)
            //         {
            //             Debug.LogError($"spriteId:{sprite.Id} / skillId:{skillId} / index:{index} / maxLv:{maxLv} / skillMax:{skillMax}");
            //         }
            //     }
            // }
        }

        private static int FindSkillMaxLvInSkillCfg(int skillId)
        {
            int maxLv = 0;
            var skills = ConfigCenter.SkillCfgColl.DataItems;
            foreach (var skill in skills)
            {
                if (skill.Skill == skillId && skill.SkillLevel > maxLv)
                {
                    maxLv = skill.SkillLevel;
                }
            }
            return maxLv;
        }

    }
}
#endif  // [disabled]
