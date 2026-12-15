using Slot.Data; 
using Slot.Config;
using System;
using UnityEngine;
using SP.Framework;

namespace Slot.Game
{
	public class SoulRefineItemObj : SoulRefineItemObjBase
	{
        public UIEffect RefineEffect;

        private bool isLock;
        private Action<int> clickCall;
        private Action<SoulGearEntity,Vector3, int> tipsClickCall;
        private SoulGearEntity gearEntity;
        private int index;

        public int Index => index;


        public void SetClickCall(Action<int> call)
        {
            this.clickCall = call;
        }

        public void SetTipsClickCall(Action<SoulGearEntity, Vector3, int> call)
        {
            this.tipsClickCall = call;
        }

        protected override void OnTipsBtn()
        {
            tipsClickCall?.Invoke(gearEntity,e_tipsBtn.transform.position, index);
            //soulRefineAttriTips.SetData(gearEntity);
            //soulRefineAttriTips.gameObject.SetActive(true);
        }

        protected override void OnClickBtn()
        {
            if (isLock)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDinoSoul_Tips46));
                return;
            }
            clickCall?.Invoke(this.index);
        }

        public void SetSelectStatus(bool select)
        {
            e_unSelectBgGo.SetActive(!select);
            e_selectBgGo.SetActive(select);
        }

        public void SetData(SoulGearEntity gearEntity,int index, int curSelectIndex, bool showEffect)
        {
            this.index = index;
            this.gearEntity = gearEntity;
            Qd.Proto.AttrKV attrKV = gearEntity.ExtraAttr[index];
            AttributesCfg attributesCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrKV.Key);
            AttributesLanguageCfg attributesLanguageCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrKV.Key);
            e_refineNameTxt.text = attributesLanguageCfg.AttribName;
            e_refineValTxt.text = (attributesCfg.AttribType == 1 ? GameUtils.Num2Str(attrKV.Value) : $"{attrKV.Value / 10f}%");
            //读取属性区间
            int randomAttrId;
            if (gearEntity.IsWash(index))
                randomAttrId = gearEntity.Cfg.RefineAtt[gearEntity.Lv - 1];
            else
                randomAttrId = gearEntity.Cfg.AdjAtt[gearEntity.Lv - 1];
            DinoSoulRandomAttrCfg randomAttrCfg = ConfigCenter.DinoSoulRandomAttrCfgColl.GetDataById(randomAttrId);
            int[] randoms = SoulGearController.Instance.GetDinoSoulRandom(randomAttrId, attrKV.Key);
            int min = randoms[0];
            int max = randoms[1];
            float showVal = max - min;
            float val = (attrKV.Value - min) / showVal;
            e_sliderImg.fillAmount = val; 
            GameUtils.SetLanImage(this.baseUI, e_flagImg, "soul_gear_wash");

            bool isWash = gearEntity.IsWash(index);
            int washNum = gearEntity.GetWashNum();
            isLock = washNum >= gearEntity.Cfg.RefineLimit && !isWash;

            e_flagImg.gameObject.SetActive(isWash);
            e_lockBgGo.SetActive(isLock);
            e_lockGo.SetActive(isLock);

            bool select = index == curSelectIndex;
            SetSelectStatus(select);

            RefineEffect.gameObject.SetActive(false);
            if (showEffect && select)
            {
                RefineEffect.gameObject.SetActive(true);
                RefineEffect.Play();
            }
            else
            {
                RefineEffect.Stop();
            }
        }
    }
}
