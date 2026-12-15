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
    public class SacrificeStatueCell : BaseCell
    {
        public TextMeshProUGUI nameTxt;
        public TextMeshProUGUI lvTxt;
        public TextMeshProUGUI attrTxt;
        public TextMeshProUGUI descTxt;
        public GameObject lockMask;
        public Image icon;
        public Image qlt;
        public UIClickEvent clickBtn;
        public GameObject redGo;
        private int id;
        public void Init()
        {
            clickBtn.AddClickListener(OnClickBtn);
        }

        public void SetData(StatueEntity data)
        {
            id = data.Cfg.Id;
            baseUI.SetImageSprite(icon, GameConst.IconItemPath, data.Cfg.Icon);
            GameUtils.SetIconQuality(baseUI, qlt, data.Cfg.Qlt);
            bool isUnlock = data.IsUnlock();
            lockMask.CheckSetActive(!isUnlock);
            lvTxt.text = ConfigCenter.GetGlobalString("ConfMain13", data.Lv);
            if(data.Cfg.UnlockCondi != null && !data.IsUnlock())
            {
                HuntStatueUnlockType caseIndex = (HuntStatueUnlockType)data.Cfg.UnlockCondi[0];
                int caseVal = data.Cfg.UnlockCondi[1];//
                switch (caseIndex)
                {
                    case HuntStatueUnlockType.Lv:
                        lvTxt.text = ConfigCenter.GetGlobalString("ConfHuntText43", caseVal);
                        break;
                    case HuntStatueUnlockType.MainLevel:
                        lvTxt.text = ConfigCenter.GetGlobalString("ConfHuntText44", GameUtils.GetChapter(caseVal));
                        break;
                    case HuntStatueUnlockType.ArenaFight:
                        lvTxt.text = ConfigCenter.GetGlobalString("ConfHuntText46", caseVal);
                        break;
                    case HuntStatueUnlockType.TowerFight:
                        lvTxt.text = ConfigCenter.GetGlobalString("ConfHuntText45", caseVal);
                        break;
                    case HuntStatueUnlockType.Hunting:
                        lvTxt.text = ConfigCenter.GetGlobalString("ConfHuntText47", caseVal);
                        break;
                    case HuntStatueUnlockType.StatueLv:
                        lvTxt.text = ConfigCenter.GetGlobalString("ConfHuntText48", caseVal);
                        break;
                    case HuntStatueUnlockType.StatueItem:
                        int itemId = data.Cfg.UnlockCondi[2];
                        ItemLanguageCfg languageCfg = ConfigCenter.ItemLanguageCfgColl.GetDataById(itemId);
                        lvTxt.text = ConfigCenter.GetGlobalString("ConfHuntText49", caseVal, languageCfg.Name);
                        break;
                } 
            } 
            //附加数据
            int showLv = data.Lv <= 0 ? 1 : data.Lv;
            int effect = HuntingController.Instance.GetStatueEffect(data.Cfg.StatueAttachmentLv,data.Cfg.StatueAddEffect,showLv);
            switch (data.Cfg.StatueAddEffectId)
            {
                case 1:
                    descTxt.text = ConfigCenter.GetGlobalString("ConfHuntText50", effect / 10f);
                    break;
                case 2:
                    descTxt.text = ConfigCenter.GetGlobalString("ConfHuntText51", effect / 10f);
                    break;
                case 3:
                    descTxt.text = ConfigCenter.GetGlobalString("ConfHuntText52", effect);
                    break;
                case 4:
                    descTxt.text = ConfigCenter.GetGlobalString("ConfHuntText53", effect);
                    break;
                case 5:
                    int addNum = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.hunt_effectId_5_num).Value;
                    descTxt.text = ConfigCenter.GetGlobalString("ConfHuntText54", effect / 10f, addNum);
                    break;
                case 6:
                    descTxt.text = ConfigCenter.GetGlobalString("ConfHuntText55", effect / 10f);
                    break;
            } 
            //附加属性
            int attriVal = HuntingController.Instance.GetStatueEffect(data.Cfg.StatueAttachmentLv, data.Cfg.StatueAddAttri, showLv);
            AttributesCfg attributesCfg = ConfigCenter.AttributesCfgColl.GetDataById(data.Cfg.StatueAddAttriId);
            var lang = ConfigCenter.AttributesLanguageCfgColl.GetDataById(data.Cfg.StatueAddAttriId);
            attrTxt.text = lang.AttribName +"+"+ (attributesCfg.AttribType == 1 ? GameUtils.Num2Str(attriVal) : $"{attriVal / 10f}%") ;
            redGo.SetActive(false);
            if (!data.IsUnlock() && data.IsCanUnlock())
                redGo.SetActive(true);
            else if(data.IsCanLvReward())
                redGo.SetActive(true);
        }

        

        private void OnClickBtn()
        {
            HuntingController.Instance.OpenHuntingStatueUI(id);
        }
    }
}
