using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
    public class TalentPointObjCell : TalentPointObjCellBase
    {
        public UIEffect AddEffect;

        private TalentPointEntity pointEntity;
        private Action<int, int> callback;

        private int initPoint; // 初始点数，未操作过的点数

        private int curPoint;
        private int perConsumePoint;
        private int remainPoint;

        public override void Init()
        {
            base.Init();
            e_delBtn.AddLongClickListener(OnDelBtn, 0.1f, true);
            e_addBtn.AddLongClickListener(OnAddBtn, 0.1f, true);
            initPoint = -1;
        }

        public void SetCallBack(Action<int, int> callback)
        {
            this.callback = callback;
        }

        public void Refresh(TalentPointEntity point, int pointValue, int usedPoint, bool showEffect)
        {
            pointEntity = point;
            curPoint = pointValue;

            AddEffect.gameObject.SetActive(showEffect && pointValue > initPoint);
            if (initPoint < 0 || showEffect) initPoint = pointValue;
            RefreshAttr(true);
            bool isUnLock = DataCenter.TalentData.TreeLevel >= point.UnLockCondition;
            e_operateGo.SetActive(isUnLock);
            e_lockTipsTxt.gameObject.SetActive(!isUnLock);
            if (!isUnLock)
            {
                string strCondition = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, point.UnLockCondition);
                e_lockTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText22, strCondition);
                return;
            }

            perConsumePoint = point.ConsumePoint;
            remainPoint = DataCenter.TalentData.OwnPointNum - usedPoint;

            int cfgCostLimit = pointEntity.TalentCostLimit;
            bool isNoLimit = cfgCostLimit >= 99999; // 加点是否无上限
            e_numTxt.text = isNoLimit ? curPoint.ToString() : $"{curPoint}/{cfgCostLimit}";
            RefreshAttr(false);
            bool delGrey = curPoint <= 0;
            bool addGrey = remainPoint < perConsumePoint || curPoint >= cfgCostLimit;
            GameUtils.SetGrey(e_delBtn.transform, delGrey);
            GameUtils.SetGrey(e_addBtn.transform, addGrey);
        }

        private void RefreshOperate(int value)
        {
            if (value < 0) return;

            int cfgCostLimit = pointEntity.TalentCostLimit;
            if (value > cfgCostLimit) return;

            callback?.Invoke(pointEntity.CfgId, value);
        }

        private void RefreshAttr(bool setAttrIcon)
        {
            int attrId = pointEntity.AttrId;
            int attrValue = curPoint * pointEntity.PerAddValue;
            var attrCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
            var attrLanCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attrId);
            e_attrNameTxt.text = $"{attrLanCfg.AttribName} {GameUtils.FormatAttrValue(attrCfg.AttribType, attrValue, true)}";
            if (setAttrIcon)
            {
                baseUI.SetImageSprite(e_attrIconImg, GameConst.IconAttributePath, attrCfg.Icon);
            }
        }

        protected override void OnDelBtn()
        {
            int value = curPoint - perConsumePoint;
            RefreshOperate(value);
        }

        protected override void OnAddBtn()
        {
            int value = curPoint + perConsumePoint;
            if (remainPoint < perConsumePoint) return;
            RefreshOperate(value);
        }
    }
}
