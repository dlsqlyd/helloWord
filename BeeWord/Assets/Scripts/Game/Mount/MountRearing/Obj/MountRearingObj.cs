using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using BGame.Battle;
using System.Collections.Generic;
using Qd.Proto;
using Google.Protobuf;
namespace Slot.Game
{
	public class MountRearingObj : MountRearingObjBase
	{
        public CommonRes2Obj commonRes2Obj;
        public GameObject[] upLvEffect;
        public GameObject[] upStarEffect;
        public override void Refresh()
        {
            foreach (var obj in upLvEffect)
                obj.SetActive(false);
            foreach (var obj in upStarEffect)
                obj.SetActive(false);
            e_maxLvDescTxt.text = ConfigCenter.GetGlobalString("ConfMountsText11");
            MountEntity mountEntity = DataCenter.MountData.MountEntity;
            if (mountEntity.IsMaxLv() && mountEntity.IsMaxStar())
                SetMaxLv(mountEntity);
            else
                SetLvData(mountEntity);
        }

        private void SetMaxLv(MountEntity mountEntity)
        { 
            e_mountUpGo.SetActive(false);
            e_mountMaxGo.SetActive(true);
            List<Config.Attribute> extendAttrs = mountEntity.GetStarAttr();
            e_maxNameTxt.text = ConfigCenter.GetGlobalString("ConfMountsText5");
            int attrsId = extendAttrs[0].Id;
            AttributesLanguageCfg languageCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrsId);
            AttributesCfg attributesCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrsId);
            e_maxDescTxt.text = ConfigCenter.GetGlobalString("ConfMountsText7", languageCfg.AttribName + "+" + (attributesCfg.AttribType == 1 ? extendAttrs[0].Count.ToString(): $"{extendAttrs[0].Count / 10f}%"));
            e_maxLvTxt.text = ConfigCenter.GetGlobalString("ConfMountsText6");//mountEntity.GetLVName(isMaxLv:true);
            Dictionary<int, int> normalDic = mountEntity.GetAddAttr();
            MountsLevelCfg levelCfg = ConfigCenter.MountsLevelCfgColl.GetDataById(mountEntity.Lv);
            for (int i = 0; i < levelCfg.StrengthAttri.Count; i++)
            {
                var attr = levelCfg.StrengthAttri[i];
                languageCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attr.Id);
                attributesCfg = ConfigCenter.AttributesCfgColl.GetDataById(attr.Id);
                if (normalDic.TryGetValue(attr.Id, out int val))
                {
                    int fVal = val;
                    switch (i)
                    {
                        case 0:
                            e_maxHpVal1Txt.text = languageCfg.AttribName;
                            e_maxHpVal2Txt.text = (attributesCfg.AttribType == 1 ? GameUtils.Num2Str(fVal) : $"{fVal / 10f}%");
                            break;
                        case 1:
                            e_maxAtkVal1Txt.text = languageCfg.AttribName;
                            e_maxAtkVal2Txt.text = (attributesCfg.AttribType == 1 ? GameUtils.Num2Str(fVal) : $"{fVal / 10f}%");
                            break;
                        case 2:
                            e_maxDefVal1Txt.text = languageCfg.AttribName;
                            e_maxDefVal2Txt.text = (attributesCfg.AttribType == 1 ? GameUtils.Num2Str(fVal) : $"{fVal / 10f}%");
                            break;
                    }
                }
            }
        }

        private void SetLvData(MountEntity mountEntity)
        {
            e_mountUpGo.SetActive(true);
            e_mountMaxGo.SetActive(false);
            bool isUPStar = mountEntity.IsUPStar(out int nextStar);
            int needLv = mountEntity.NextUPStarNeedLv();
            e_tipsTxt.text = ConfigCenter.GetGlobalString("ConfMountsText10", needLv);
            e_tipsTxt.gameObject.CheckSetActive(!isUPStar);
            e_lvBgGo.CheckSetActive(!isUPStar);
            e_starBgGo.CheckSetActive(isUPStar);
             
            var attrs = mountEntity.GetStarAttr();
            int attrId = attrs[0].Id;
            AttributesLanguageCfg languageCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId);
            AttributesCfg attributesCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
            if (isUPStar)
            {
                MountsGradeCfg gradeCfg = ConfigCenter.MountsGradeCfgColl.GetDataById(mountEntity.GetNextStar());
                commonRes2Obj.SetData(gradeCfg.Cost[0].Id, gradeCfg.Cost[0].Count);
                e_starName1Txt.text = mountEntity.GetLVName(isMaxLv:true);
                e_starName2Txt.text = mountEntity.GetLVName(1,0);
                e_starDesc1Txt.text = ConfigCenter.GetGlobalString("ConfMountsText7",  languageCfg.AttribName + "+" + (attributesCfg.AttribType == 1 ? attrs[0].Count.ToString() : $"{attrs[0].Count / 10f}%"));
                attrs = mountEntity.GetStarAttr(1);
                e_starDesc2Txt.text = ConfigCenter.GetGlobalString("ConfMountsText7", languageCfg.AttribName + "+" + (attributesCfg.AttribType == 1 ? attrs[0].Count.ToString() : $"{attrs[0].Count / 10f}%"));
                //
                e_starVal1Txt.text = mountEntity.GetLVName(isMaxLv: true);
                e_starVal2Txt.text = mountEntity.GetLVName(1, 0);
                e_upTxt.text = ConfigCenter.GetGlobalString("ConfMountsText9");
            }
            else
            {
                MountsLevelCfg levelCfg = ConfigCenter.MountsLevelCfgColl.GetDataById(mountEntity.GetNextLv());
                commonRes2Obj.SetData(levelCfg.StrengthCost[0].Id, levelCfg.StrengthCost[0].Count);
                e_starNameTxt.text = ConfigCenter.GetGlobalString("ConfMountsText5");
                e_starDescTxt.text = ConfigCenter.GetGlobalString("ConfMountsText7", languageCfg.AttribName + "+" + (attributesCfg.AttribType == 1 ? attrs[0].Count.ToString() : $"{attrs[0].Count / 10f}%"));
                //
                e_starVal1Txt.text = mountEntity.GetLVName(isMaxLv: true);
                e_starVal2Txt.text = mountEntity.GetLVName(0, 1);
                e_upTxt.text = ConfigCenter.GetGlobalString("ConfMountsText8");
            }
            RefreshAttr();
        }

        private void RefreshAttr()
        {
            MountEntity mountEntity = DataCenter.MountData.MountEntity;
            //ÏÔÊ¾¹¥·ÀÑª»ù´¡ÊôÐÔ
            Dictionary<int, int> normalDic = mountEntity.GetAddAttr();
            MountsLevelCfg levelCfg = ConfigCenter.MountsLevelCfgColl.GetDataById(mountEntity.Lv);
            for (int i = 0; i < levelCfg.StrengthAttri.Count; i++)
            {
                var attr = levelCfg.StrengthAttri[i];
                AttributesCfg attributesCfg = ConfigCenter.AttributesCfgColl.GetDataById(attr.Id);
                if (normalDic.TryGetValue(attr.Id, out int val))
                {
                    float fVal = val;
                    switch (i)
                    {
                        case 0:
                            e_hpVal1Txt.text = attributesCfg.AttribType == 1 ? GameUtils.Num2Str((int)fVal) : $"{fVal / 10f}%";
                            break;
                        case 1:
                            e_atkVal1Txt.text = attributesCfg.AttribType == 1 ? GameUtils.Num2Str((int)fVal) : $"{fVal / 10f}%";
                            break;
                        case 2:
                            e_defVal1Txt.text = attributesCfg.AttribType == 1 ? GameUtils.Num2Str((int)fVal) : $"{fVal / 10f}%";
                            break;
                    }
                }
            }
            bool isUPStar = mountEntity.IsUPStar(out int nextStar);
            int addStar = isUPStar ? 1 : 0;
            int addLv = isUPStar ? 0 : 1;
            normalDic = mountEntity.GetAddAttr(addStar, addLv);
            for (int i = 0; i < levelCfg.StrengthAttri.Count; i++)
            {
                var attr = levelCfg.StrengthAttri[i];
                AttributesCfg attributesCfg = ConfigCenter.AttributesCfgColl.GetDataById(attr.Id);
                if (normalDic.TryGetValue(attr.Id, out int val))
                {
                    float fVal = val;
                    switch (i)
                    {
                        case 0:
                            e_hpVal2Txt.text = attributesCfg.AttribType == 1 ? GameUtils.Num2Str((int)fVal) : $"{fVal / 10f}%";
                            break;
                        case 1:
                            e_atkVal2Txt.text = attributesCfg.AttribType == 1 ? GameUtils.Num2Str((int)fVal) : $"{fVal / 10f}%";
                            break;
                        case 2:
                            e_defVal2Txt.text = attributesCfg.AttribType == 1 ? GameUtils.Num2Str((int)fVal) : $"{fVal / 10f}%";
                            break;
                    }
                }
            }
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUnlockMount, HandleUnlockMount);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpLvMount, HandleUpLvMount);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUpStageMount, HandleUpStarMount);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUnlockMount, HandleUnlockMount);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpLvMount, HandleUpLvMount);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUpStageMount, HandleUpStarMount);
        }

        private void HandleUpStarMount(IMessage message)
        {
            RspUpStageMount data = message as RspUpStageMount;
            if (data.Status != 0)
            { 
                return;
            }
            Refresh();
            foreach (GameObject go in upStarEffect)
            {
                go.SetActive(false);
                go.SetActive(true);
            }
        }

        protected override void OnUpBtn()
        {
            MountEntity mountEntity = DataCenter.MountData.MountEntity;
            if(mountEntity.IsUPStar(out int nextStar))
            {
                if (!mountEntity.IsCanStarLv())
                {
                    ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfCommon3"));
                    return;
                }
                MountController.Instance.SendUpStageMount();
            }
            else
            {
                if (!mountEntity.IsCanLv())
                {
                    ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfCommon3"));
                    return;
                }
                MountController.Instance.SendUpLvMount();
            }
        }

        private void HandleUnlockMount(IMessage message)
        {
            RspUnlockMount data = message as RspUnlockMount;
            if (data.Status != 0) 
                return;
            Refresh();
        }

        private void HandleUpLvMount(IMessage message)
        {
            RspUpLvMount data = message as RspUpLvMount;
            if (data.Status != 0)
                return;
            Refresh();
            foreach(GameObject go in upLvEffect)
            {
                go.SetActive(false);
                go.SetActive(true);
            }
        }
    }
}
