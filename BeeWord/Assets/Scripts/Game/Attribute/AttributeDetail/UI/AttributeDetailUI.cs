#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using Slot.Config;
using System.Collections.Generic;
using BGame.Battle;
using Qd.Proto;
using Slot.Data;

namespace Slot.Game
{
    public class AttributeDetailUI : AttributeDetailUIBase
    {
        public override bool FullScreen => false;
        public CommonNormalAttrItemObj PowerObj;
        public CommonMultiAttrItemObj MultiAttrTemplate;
        public CommonNormalAttrItemObj CommonAttrTemplate;

        private long power;
        private IDictionary<int, long> attrs;
        private List<int> part1Attrs;
        private List<int> part2Attrs;
        private List<int> part3Attrs;
        private bool isSync = false;
        private const int frameNum = 50;
        private int frameIndex = 0;
        private Dictionary<int, long> serverAttrs = null;
        public override void Init()
        {
            base.Init();

            PowerObj.Init();
            CommonAttrTemplate.Init();
            MultiAttrTemplate.Init();

            part1Attrs = new List<int>();
            part2Attrs = new List<int>();
            part3Attrs = new List<int>();
        }

        public override void Refresh()
        {
            RefreshTexts();
            attrs = (IDictionary<int, long>)uiParams[0];
            long paramPower = (long)uiParams[1];
            isSync = (bool)uiParams[2];
            power = paramPower >= 0 ? paramPower : BattleCalcUtils.GetPower(attrs);

            part1Attrs.Clear();
            part2Attrs.Clear();
            part3Attrs.Clear();

            var cfgs = ConfigCenter.AttributesCfgColl.DataItems;
            for (int i = 0; i < cfgs.Count; i++)
            {
                var cfg = cfgs[i];
                int display = cfg.PanelDisplay;
                if (display == 0) continue;

                int attrId = cfg.Id;

                if (display == 1)
                {
                    part1Attrs.Add(attrId);
                }
                else if (display == 2)
                {
                    part2Attrs.Add(attrId);
                }
                else if (display == 3)
                {
                    part3Attrs.Add(attrId);
                }
            }

            e_attrUscroll.verticalNormalizedPosition = 1;
            RefreshAttri();
        }

        private void Update()
        {
            //动态刷新
            if(frameIndex >= frameNum)
            {
                if (isSync)
                {
                    EntityBase entity = BattleDataManager.Instance.GetWorld().HeroEntity;
                    if (BattleUtils.IsLifeBodyEx(entity))
                        attrs = BattleCalcUtils.GetAllAttrDic(entity);
                    else
                        attrs = DataCenter.RoleData.GetRoleAttrs();
                    RefreshAttri();
                }
                frameIndex = 0;
            }
            frameIndex++;
        }

        private void RefreshAttri()
        {
            RefreshPower();
            RefreshPart1Attr(part1Attrs, e_part1AttrRtf);
            RefreshPart1Attr(part2Attrs, e_part2AttrRtf);
            RefreshPart1Attr(part3Attrs, e_part3AttrRtf);
            //RefreshExtraAttrsInfo(part2Attrs, e_part2AttrRtf);
            //RefreshExtraAttrsInfo(part3Attrs, e_part3AttrRtf);
            e_line1Go.SetActive(part2Attrs.Count > 0);
            e_line2Go.SetActive(part3Attrs.Count > 0);

            LayoutRebuilder.ForceRebuildLayoutImmediate(e_part1AttrRtf);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_part2AttrRtf);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_part3AttrRtf);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_contentRtf);
        }

        private void RefreshTexts()
        {
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfPartner17);
        }

        private void RefreshPower()
        {
            // string title = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon8);
            // PowerObj.Refresh(title, power, false);

#if UNITY_EDITOR
            EntityBase entity = BattleDataManager.Instance.GetWorld().HeroEntity;
            if (entity != null)
            {
                long clientPower = BattleCalcUtils.GetPower(entity);
                PowerObj.AppendText(GameUtils.Num2Str(clientPower));
            }
#endif
        }

        private void RefreshPart1Attr(List<int> attrIds, RectTransform node)
        {
            int attrCount = attrIds.Count;
            int childCount = node.childCount;

            for (int i = 1; i < childCount; i++) // 先隐藏所有子节点
            {
                var child = node.GetChild(i);
                child.gameObject.SetActive(false);
            }

            int cloneAttrCount = attrCount - childCount + 1; // 战力固定放到第一栏
            for (int i = 0; i < cloneAttrCount; i++)
            {
                var multiAttrObj = Instantiate(CommonAttrTemplate);
                multiAttrObj.transform.SetParent(node);
                multiAttrObj.transform.localPosition = Vector3.zero;
                multiAttrObj.transform.localScale = Vector3.one;
            }

            for (int i = 0; i < attrCount; i++)
            {
                var attrId = attrIds[i];
                var child = node.GetChild(i + 1);
                var obj = child.GetComponent<CommonNormalAttrItemObj>();
                attrs.TryGetValue(attrId, out var attrValue);
                obj.Refresh(attrId, attrValue, true);
                obj.gameObject.SetActive(true);



#if UNITY_EDITOR
                //EntityBase entity = BattleDataManager.Instance.GetWorld().HeroEntity;
                //if (entity != null)
                //{
                //    int attrType = attrId / 10;
                //    long clientAttrValue = BattleCalcUtils.GetAllAttrVal(entity, (AttributeType)attrType, false);
                //    var attrCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
                //    string strAttr = GameUtils.FormatAttrValue(attrCfg.AttribType, clientAttrValue, false);
                //    obj.AppendText(strAttr);
                //}
                serverAttrs = DataCenter.RoleData.GetRoleAttrs();
                if (serverAttrs.TryGetValue(attrId, out long val))
                {
                    var attrCfg = ConfigCenter.AttributesCfgColl.GetDataById(attrId);
                    string strAttr = GameUtils.FormatAttrValue(attrCfg.AttribType, val, false);
                    obj.AppendText(strAttr);
                }
#endif
            }
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

    }
}

#endif  // [disabled]
