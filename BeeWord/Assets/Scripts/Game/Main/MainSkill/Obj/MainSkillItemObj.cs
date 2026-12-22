#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Slot.Game
{
    public class MainSkillItemObj : UIObject
    {
        public Image skillIconImg;
        public Image skillSelectGo;
        public GameObject skillLockGo;
        public TextMeshProUGUI skillUnlockLvTxt;
        public Image glyphsIconImg;
        public GameObject glyphsIconGo;
        public GameObject equipEff;
        public GameObject redGo;
        public Image newImg;
        private int skillGroupId;
        private int unlockLv;
        private int index;
        private bool isUnlock;
        public void SetData(int id,int index,BaseUI baseUI)
        {
            
        }

        public override void InitEventListener()
        {
            DataEvent.SkillContainer.AddListener<int>(SkillEventType.NewSkill,handleNewSKil);
        }

        public override void RemoveEventListener()
        {
            DataEvent.SkillContainer.RemoveListener<int>(SkillEventType.NewSkill,handleNewSKil);
        }

        private void handleNewSKil(int id)
        {
            if(skillGroupId == id || id == 0)
            {
                CheckRed();
            }
        }

        private void CheckRed()
        {
            redGo.SetActive(false);
            if(!isUnlock)
                return;
        }

        public void SetData(int id,int lv)
        {
            SkillCfg skillCfg = DataCenter.SkillData.GetSkillCfg(id,lv);
            baseUI.SetImageSprite(skillIconImg,GameConst.IconSkillPath,skillCfg.SkillIcon);
        }

        private void OnIconClick()
        {
            int roleLv = DataCenter.RoleData.RoleLv;
            // if(unlockLv > roleLv)
            // {
            //     ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfDungeon8",unlockLv));
            //     return;
            // }
          /*  bool isUnlock = FunctionOpenController.Instance.IsUnlock(FunctionType.Totem,false);
            if(isUnlock)
                TalentController.Instance.OpenTalentSkillUpUI(skillGroupId,index);
            else
                TalentController.Instance.OpenTalentEquipUI(skillGroupId,index);*/
        }
    }
}
#endif  // [disabled]
