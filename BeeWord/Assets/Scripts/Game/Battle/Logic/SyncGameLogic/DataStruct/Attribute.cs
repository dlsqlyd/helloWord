using BGame.Battle.TrueSync;

namespace BGame.Battle
{
    public class Attribute
    {
        //是否改变。
        public bool IsChange {get;private set;}
        private JLong Value;
        private JLong ValGrow;
        private JLong ValBasePer; 
        private JLong ValAdd;
        private JLong ValTotalPer;
        private JLong ValBase;
        private JLong ValInherit;

        public bool IsHaveBuffAttr = false;


        public Attribute()
        {
            Clear();
            // BattleLog.LogError("clock = " + clock + " / index = " + index + " / ValueReal=" + ValueReal + " /ValueStatic =" + ValueStatic + " / ValueFull =" + ValueFull);
        }

        public void SetChange(bool val)
        {
            this.IsChange = val;
            // BattleLog.LogError("SetChange = " + val);
        }
        public JLong GetValue()
        {
            return Value;
        }

        public void Clear()
        {
            Value = 0;
            ValGrow = 0;
            ValBasePer = 0;
            ValAdd = 0;
            ValTotalPer = 0;
            ValBase = 0;
            ValInherit = 0;
            IsHaveBuffAttr = false;
            SetChange(true);
        }
        
        public JLong CalcAttribute(int lv = 1)
        {
            JLong base1 = ValBase + ValGrow * (lv - 1);
            float base2 = base1 * ((1000f + ValBasePer) / 1000f) * ((1000f + ValInherit) / 1000f);
            float total1 = base2 + ValAdd;
            float total2 = total1 * ((1000f + ValTotalPer) / 1000f);
            Value = (JLong)total2;
            return Value;
        }


        public void Modify(AttributeType id, AttributeCalcType cType, AttributeValueType vType, JLong val)
        {
            switch (vType)
            {
                case AttributeValueType.ValGrow:
                    Calculate(ref ValGrow, cType, val);
                    break;
                case AttributeValueType.ValAdd:
                    Calculate(ref ValAdd, cType, val);
                    break;
                case AttributeValueType.ValBasePer:
                    Calculate(ref ValBasePer, cType, val);
                    break;
                case AttributeValueType.ValTotalPer:
                    Calculate(ref ValTotalPer, cType, val);
                    break;
                case AttributeValueType.ValBase:
                    Calculate(ref ValBase, cType, val);
                    break;
                case AttributeValueType.ValInherit:
                    Calculate(ref ValInherit, cType, val);
                    break;
                default:
                    return;
            }
        }
  
        public void AdAllVal(Attribute B)
        {
            ValBase += B.ValBase;
            ValBasePer += B.ValBasePer;
            ValGrow += B.ValGrow;
            ValAdd += B.ValAdd;
            ValTotalPer += B.ValTotalPer;
            ValInherit += B.ValInherit;
            SetChange(true);
        }

        private void Calculate(ref JLong value, AttributeCalcType cType, JLong val)
        {
            if (cType == AttributeCalcType.Add)     
                value += val;
            else if (cType == AttributeCalcType.Sub) 
                value -= val;
            else
            {
                BattleLog.LogError("Calculate attr error, cType error,  cType = " + (int)cType);
            }
            // BattleLog.LogError("===========  addvalue = " + val + " / fpValue = " + value + "  / ret = " + value);
            // if (val != 0)
            //     Value = CalcAttribute();
            SetChange(true);
        }
        
        #region 序列化
        public void Serialize(ByteBuffer buffer)
        {   
            buffer.WriteInt64(this.ValBase);  
            buffer.WriteInt64(this.ValBasePer); 
            buffer.WriteInt64(this.ValGrow); 
            buffer.WriteInt64(this.ValAdd); 
            buffer.WriteInt64(this.ValTotalPer); 
            buffer.WriteInt64(this.ValInherit); 
        }

        public Attribute Deserialize(ByteBuffer buffer)
        {   
            this.ValBase = buffer.ReadInt64();
            this.ValBasePer = buffer.ReadInt64();  
            this.ValGrow = buffer.ReadInt64(); 
            this.ValAdd = buffer.ReadInt64();
            this.ValTotalPer = buffer.ReadInt64();
            this.ValInherit = buffer.ReadInt64();
            return this;
        }
        #endregion
    } 
}
