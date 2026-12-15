using System.Collections.Generic;
using Slot.Config;
using System;
using Google.Protobuf.Collections;

namespace BGame.Battle
{
    public class AttrManager
    {
        static AttrManager ins;
        public static AttrManager Instance
        {
            get
            {
                if (ins == null)
                    ins = new AttrManager();
                return ins;
            }
        }
        public List<string> AttrPropertyNames;
        public static IReadOnlyList<AttributesCfg> AttrConfigs = new List<AttributesCfg>();
        private AttrManager()
        {
            if (AttrPropertyNames == null)
            {
                AttrPropertyNames = new List<string>();
                TryInitConfigs();
            }
        }

        private void TryInitConfigs()
        {
            AttrConfigs = BattleCfgManager.AttributeColl.DataItems;
            JInt count = AttrConfigs.Count;
            for (int i = 0; i < count; i++)
            {
                AttributesCfg cfg = AttrConfigs[i];
                AttrPropertyNames.Add(FirstLetterToUpper(cfg.Attrib));
            }
        }

        private string FirstLetterToUpper(string str)
        {
            if (string.IsNullOrEmpty(str))
            {
                return string.Empty;
            }

            if (str.Length > 1)
            {
                return char.ToUpper(str[0]) + str.Substring(1);
            }

            return str.ToUpper();
        }

        public JLong GetConfigAttrValue<T>(T config, string propertyName)
        {
            var type = config.GetType();

            var property = type.GetProperty(propertyName);
            if (ReferenceEquals(null, property))
            {
                return 0;
            }

            var fieldValue = property.GetValue(config, null);
            if (ReferenceEquals(null, fieldValue))
            {
                return 0;
            }

            return long.Parse(fieldValue.ToString());
        }

        /// <summary>
        /// 基础属性
        /// </summary> 
        public void AddBaseAttr<T>(T config, AttrComponent attrComp) where T : class
        {
            for (int i = 0; i < AttrPropertyNames.Count; i++)
            {
                string name = AttrPropertyNames[i];
                JLong value = GetConfigAttrValue<T>(config, name);
                if (value > 0)
                {
                    AttributeType attrId = (AttributeType)(AttrConfigs[i].Id / 10);
                    BaseModify(attrComp, attrId, AttributeCalcType.Add, (AttributeValueType)(AttrConfigs[i].Id % 10), value);
                }
            }
        }
        
        /// <summary>
        /// 将协议中的属性加到基础属性
        /// </summary>
        public void AddBaseAttr(MapField<int, long> mapDic, AttrComponent attrComp)
        {
            AddBaseAttr((IReadOnlyDictionary<int, long>)mapDic, attrComp);
        }

        /// <summary>
        /// 按属性配置 ID 将数值加到基础属性
        /// </summary>
        public void AddBaseAttr(IReadOnlyDictionary<int, long> values, AttrComponent attrComp)
        {
            foreach (var item in values)
            {
                AttributeType attrId = (AttributeType)(item.Key / 10);
                int valueType = item.Key % 10;
                if (valueType != 0)
                {
                    BaseModify(attrComp, attrId, AttributeCalcType.Add, (AttributeValueType)valueType, item.Value);
                }
            }
        }
        
        public void AddBaseAttr(MapList<AttributeType, Attribute> mapDic, AttrComponent attrComp)
        {
            foreach (var key in mapDic.Keys)
            {
                if (!attrComp.BaseAttrs.TryGetValue(key, out var baseAttr))
                {
                    baseAttr = BattleCache.GetAttribute();
                    attrComp.BaseAttrs.Add(key, baseAttr);
                }
                AddAttrToAttr(baseAttr, mapDic[key]);
            }
        }

        public void ReSetAttrs(AttrComponent attrComp)
        {
            MapList<AttributeType, Attribute> attrs = attrComp.BuffAttrs;
            foreach (var key in attrs.Keys)
            {
                Attribute attribute = attrs[key];
                attribute.Clear();
            }
        }

        public void RefreshAttr(BuffComponent buffComponent, AttrComponent attrComp)
        {
            //重新计算buff的属性
            ReSetAttrs(attrComp);
            //计算buff的属性
            JInt count = buffComponent.TriggerDatas.Count;
            for (int i = 0; i < count; i++)
            {
                TriggerData triggerData = buffComponent.TriggerDatas[i];
                if (triggerData.AttrId > 0)
                {
                    AttributeType key = (AttributeType)(triggerData.AttrId / 10);
                    BuffModify(attrComp, key, triggerData.AddType, (AttributeValueType)(triggerData.AttrId % 10), triggerData.GetAttrValue());
                    triggerData.IsModify = true;
                }
            }
        }

        public void BaseModify(AttrComponent attrComp, AttributeType id, AttributeCalcType cType, AttributeValueType vType, JLong val)
        {
            if (!attrComp.BaseAttrs.TryGetValue(id, out var baseAttr))
            {
                baseAttr = BattleCache.GetAttribute();
                attrComp.BaseAttrs.Add(id, baseAttr);
            }
            
            baseAttr.Modify(id, cType, vType, val);
        }

        public void BuffModify(AttrComponent attrComp, AttributeType id, AttributeCalcType cType, AttributeValueType vType, JLong val)
        {
            ModifyMode(attrComp, attrComp.BuffAttrs, id, cType, vType, val);
        }
        
        public void ClearSKills(AttrComponent attrComp)
        {
            ClearAttr(attrComp.SkillsMapAttrs);
        }

        public void SKillsModify(AttrComponent attrComp, AttributeType id, AttributeCalcType cType, AttributeValueType vType, JLong val)
        {
            ModifyMode(attrComp, attrComp.SkillsMapAttrs, id, cType, vType, val);
        }
        
        private void ModifyMode(AttrComponent attrComp, MapList<AttributeType, Attribute> attrs, AttributeType id, AttributeCalcType cType, AttributeValueType vType, JLong val)
        {
            if (!attrs.TryGetValue(id, out var attri))
            {
                attri = BattleCache.GetAttribute();
                attrs.Add(id, attri);
            }
            attri.Modify(id, cType, vType, val);
            //属性同步
            if (!attrComp.BaseAttrs.TryGetValue(id, out var baseAttr))
            {
                baseAttr = BattleCache.GetAttribute();
                attrComp.BaseAttrs.Add(id, baseAttr);
            }
            switch (id)
            {
                case AttributeType.GeneralSpeed:
                    ListenerUtils.CheckListener(ListenerType.SkillCDToHurt, attrComp.Entity, null, ref val);
                    break;
            }
        }

        public void ClearBase(AttrComponent attrComp)
        {
            ClearAttr(attrComp.BaseAttrs);
        }

        private void ClearAttr(MapList<AttributeType, Attribute> attrs)
        {
            List<AttributeType> attributes = attrs.Keys;
            foreach (AttributeType attrData in attributes)
            {
                Attribute attribute = attrs[attrData];
                attribute.Clear();
            }
        }


        public static JLong GetAllAttrVal(AttrComponent attrComp, AttributeType attrType, bool isBuff = true)
        {
            if (attrComp == null)
                return 0;
            //判断是否要重新修改
            bool isChangeB = CheckAttrChange(attrComp.BaseAttrs, attrType);
            bool isChangeS = CheckAttrChange(attrComp.SkillsMapAttrs, attrType);
            bool isChangeBuff = CheckAttrChange(attrComp.BuffAttrs, attrType);
            Attribute attr2;
            attrComp.AttrAllDatas.TryGetValue(attrType, out attr2);
            if (isChangeB || isChangeS || isChangeBuff || (attr2 != null && attr2.IsHaveBuffAttr != isBuff) || (attr2 != null && attr2.IsChange))
            {
                //清除所有其他模块属性重新计算
                Attribute Attr = null;
                if (attrComp.AttrAllDatas.TryGetValue(attrType, out Attr))
                    Attr.Clear();
                else
                {
                    Attr = BattleCache.GetAttribute();
                    attrComp.AttrAllDatas.Add(attrType, Attr);
                }

                Attr.IsHaveBuffAttr = isBuff;
                if (attrComp.SkillsMapAttrs.TryGetValue(attrType, out Attribute skillAttr))
                    AddAttrToAttr(Attr, skillAttr);
                if (attrComp.BaseAttrs.TryGetValue(attrType, out Attribute baseAttr))
                    AddAttrToAttr(Attr, baseAttr);
                if (isBuff)
                {
                    if (attrComp.BuffAttrs.TryGetValue(attrType, out Attribute buffAttr))
                        AddAttrToAttr(Attr, buffAttr);
                }
                if (Attr.IsChange)
                {
                    Attr.CalcAttribute();
                }
            }
            JLong allVal = 0;
            if (attrComp.AttrAllDatas.TryGetValue(attrType, out attr2))
                allVal = attr2.GetValue();
            return allVal;
        }

        //todo 优化
        private static bool CheckAttrChange(MapList<AttributeType, Attribute> attrDatas, AttributeType attrType)
        {
            if (attrDatas.TryGetValue(attrType, out Attribute attr))
            {
                bool isChange = attr.IsChange;
                if (isChange)
                    attr.SetChange(false);
                return isChange;
            }
            return false;
        }

        private static void AddAttrToAttr(Attribute a, Attribute b)
        {
            a.AdAllVal(b);
        }

        public void CleatAttr(AttrComponent attrComp, AttributeType attrType)
        {
            CleatAttr(attrComp.BaseAttrs, attrType);
            CleatAttr(attrComp.SkillsMapAttrs, attrType);
            CleatAttr(attrComp.BuffAttrs, attrType);
        }

        private void CleatAttr(MapList<AttributeType, Attribute> attrDatas, AttributeType attrType)
        {
            if (attrDatas.TryGetValue(attrType, out Attribute attr))
            {
                attr.Clear();
            }
        }
    }
}
