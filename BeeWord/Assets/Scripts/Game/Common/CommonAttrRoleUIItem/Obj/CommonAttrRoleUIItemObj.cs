#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
    public enum RoleUIAttrType
    {
        HP = 10, // 生命值
        ATK = 20, // 攻击力
        ATKSPEED = 30, // 攻击速度
        DODGE = 40, // 闪避
        COOLREDUCE = 60, // 冷却缩短
        ADCRIT = 80,// 暴击
        HOLYDMGADD = 230, // 神圣伤害加成
        ELECTRICDMGADD = 250, // 电击伤害加成
        FIREDMGADD = 270, // 火焰伤害加成
    }

    public class CommonAttrRoleUIItemObj : CommonAttrRoleUIItemObjBase
    {
        public RoleUIAttrType AttrType;

        public void SetAttrType(RoleUIAttrType attr)
        {
            AttrType = attr;
        }

        public override void Refresh()
        {
            GetStr(AttrType);
            RefreshValue();
        }

        private void GetStr(RoleUIAttrType attr)
        {
            e_attrNameTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById((int)attr).AttribName;
        }

        private void RefreshValue()
        {
            switch (AttrType)
            {
                case RoleUIAttrType.HP:
                case RoleUIAttrType.ATK:                
                    e_attrValueTxt.text = GameUtils.Num2Str(DataCenter.RoleData.GetAttrValueById((int)AttrType));
                    break;
                default:
                    e_attrValueTxt.text = ((float)DataCenter.RoleData.GetAttrValueById((int)AttrType) / 10).ToString("#0.0") + "%";
                    break;
            }
        }

    }
}

#endif  // [disabled]
