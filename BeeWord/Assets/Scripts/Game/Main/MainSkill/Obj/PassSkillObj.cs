#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using System.Collections;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.UI;
namespace Slot.Game
{
    public class PassSkillObj : UIObject
    {
        public Image iconImg;
        public Image addImg;
        public GameObject lockGo;
        public TextMeshProUGUI lvTxt;
        public TextMeshProUGUI nameTxt;
        public UIClickEvent addBtn;
        public GameObject selectImgGo;
        public GameObject redGo;
        public int SkillId {get;private set;}
        public bool IsLock {get;private set;}
        private Action call;
        private int unlockLv;
        public override void Init()
        {
            addBtn.AddClickListener(OnAddBtn);
            SkillId = 0;
            SetRedGo(false);
        }

        public void SetLock(int unlockLv)
        {
            this.unlockLv = unlockLv;
            int roleLv = DataCenter.RoleData.RoleLv;
            IsLock = unlockLv > DataCenter.RoleData.RoleLv;
            lockGo.SetActive(IsLock);
            addImg.gameObject.SetActive(!IsLock);
            lvTxt.text = ConfigCenter.GetGlobalString("ConfDungeon8",unlockLv);
            lvTxt.gameObject.SetActive(IsLock);
            nameTxt.gameObject.SetActive(!IsLock);
            nameTxt.text = "";
            iconImg.gameObject.SetActive(false);
            SetRedGo(!IsLock && SkillId == 0); 
        }

        public void SetData(int skillId,BaseUI baseUI)
        {
            SetRedGo(!IsLock && skillId == 0); 
            if(skillId == 0)
            { 
                return;
            } 
            SkillId = skillId;
            SkillCfg skillCfg = DataCenter.SkillData.GetSkillCfg(skillId,1);
            baseUI.SetImageSprite(iconImg,GameConst.IconSkillPath,skillCfg.SkillIcon);
            nameTxt.text = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id).SkillName;
            addImg.gameObject.SetActive(false);
            iconImg.gameObject.SetActive(true);
        }

        public void SetSelect(bool isSelect)
        {
            selectImgGo.SetActive(isSelect);
        }

        public void OnAddBtn()
        {
            call.Invoke(); 
        }

        public void SetBtnClick(Action call)
        {
            this.call = call;
        }

        public override void Clear()
        {
            SkillId = 0;
            SetLock(this.unlockLv);
            SetRedGo(!IsLock && SkillId == 0); 
        }

        public void SetRedGo(bool val)
        {
            redGo.SetActive(val);      
        }
    }
}
#endif  // [disabled]
