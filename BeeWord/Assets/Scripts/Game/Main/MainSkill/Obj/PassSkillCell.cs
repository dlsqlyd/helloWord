#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using System.Collections;
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using SP.Framework;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace Slot.Game
{
    public class PassSkillCell : BaseCell
    {
        public Image iconImg;
        public GameObject lockGo;
        public TextMeshProUGUI lvTxt;
        public UIClickEvent iconBtn;
        public TextMeshProUGUI nameTxt;
        public TextMeshProUGUI lockDesc;
        public GameObject selectImgGo;
        public GameObject equipGo;
        public TextMeshProUGUI equipTxt;
        public int SkillId {get;private set;}
        public bool IsLock {get;private set;}
        private Action call;
        private Vector2 pos = Vector2.zero;
        private string skillIcon;
        public  void Init()
        {
            iconBtn.AddClickListener(OnAddBtn);
            equipTxt.text = ConfigCenter.GetGlobalString("ConfEquip5");
            SetEquipGo(false);
        }

        public void SetLock(int unlockLv)
        { 
            IsLock = unlockLv > DataCenter.RoleData.RoleLv;
            lockGo.SetActive(IsLock);
            lvTxt.text = $"Lv.{unlockLv}";
            nameTxt.gameObject.SetActive(!IsLock);
            lvTxt.gameObject.SetActive(false);
            if(IsLock)
                lockDesc.text = ConfigCenter.GetGlobalString("ConfDungeon8",unlockLv);
            lockDesc.gameObject.SetActive(IsLock);
        }

        public void SetData(int skillId)
        {
            SkillId = skillId;
            SkillCfg skillCfg = DataCenter.SkillData.GetSkillCfg(skillId,1);
            skillIcon = skillCfg.SkillIcon;
            baseUI.SetImageSprite(iconImg,GameConst.IconSkillPath,skillIcon);
            SkillLanguageCfg languageCfg = ConfigCenter.SkillLanguageCfgColl.GetDataById(skillCfg.Id);
            nameTxt.text = ConfigCenter.GetGlobalString(languageCfg.SkillName);
            nameTxt.gameObject.SetActive(true);
        }

        //异步加载有错误，如果第一次比第二次加载慢就会把第一次覆盖。
        // int frameCount = 0;
        // void Update()
        // {
        //     if(frameCount >= 1)
        //     {
        //         frameCount = 0;
        //         return;
        //     }
        //     frameCount++;
        //     string iconName = iconImg.sprite.name;
        //     if(iconName.IndexOf(skillIcon) == -1)
        //     {
        //         baseUI.SetImageSprite(iconImg,GameConst.IconSkillPath,skillIcon);
        //         frameCount = 1;
        //     }
        // }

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

        public void SetEquipGo(bool val)
        {
            equipGo.SetActive(val);
            if(pos == Vector2.zero)
                pos = equipGo.transform.localPosition;
            if(!val)
                equipGo.transform.localPosition = new Vector2(999999,pos.y);
            else
                equipGo.transform.localPosition = pos;
        }
    }
}
#endif  // [disabled]
