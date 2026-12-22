#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Slot.Config;
using SP.Framework;
using TMPro;
using UnityEngine;
namespace Slot.Game
{
    public class MainSkillGroupObj : UIObject
    {
        public TextMeshProUGUI skillDescTxt;
        public MainSkillItemObj[] mainSkillItems;
        public override void Init()
        {
            base.Init();
        }

        public void SetData(List<int> skills, int index, BaseUI baseUI)
        {
            this.baseUI = baseUI;
            for (int i = 0; i < mainSkillItems.Length; i++)
            {
                MainSkillItemObj mainSkill = mainSkillItems[i];
                int skillId = skills[i];
                mainSkill.SetData(skillId, index, this.baseUI);
            }
            switch (index)
            {
                case 0:
                    skillDescTxt.text = ConfigCenter.GetGlobalString("ConfSkillNew1");
                    break;
                case 1:
                    skillDescTxt.text = ConfigCenter.GetGlobalString("ConfSkillNew2");
                    break;
                case 2:
                    skillDescTxt.text = ConfigCenter.GetGlobalString("ConfSkillNew3");
                    break;
                case 3:
                    skillDescTxt.text = ConfigCenter.GetGlobalString("ConfSkillNew4");
                    break;
                case 4:
                    skillDescTxt.text = ConfigCenter.GetGlobalString("ConfSkillNew5");
                    break;
            }
        }
    }
}

#endif  // [disabled]
