namespace BGame.Battle
{
    public class TriggerData
    {
        public JInt BuffAutoId; //生成的buf自增id   按自增ID移除 
        public JInt BuffCfgId; //生成的buf配置表id 
        public int AttrId;
        public AttributeCalcType AddType;
        public JLong AttrValue { private get; set; }
        public BuffSpecialTag SpecialTag;
        public bool IsModify = false;
        public JLong TempAttrValue { private get; set; }
        public void CopyTriggerData(TriggerData triggerData)
        {
            triggerData.BuffAutoId = this.BuffAutoId;
            triggerData.BuffCfgId = this.BuffCfgId;
            triggerData.AttrId = this.AttrId;
            triggerData.AddType = this.AddType;
            triggerData.AttrValue = this.AttrValue;
            triggerData.SpecialTag = this.SpecialTag;
            triggerData.TempAttrValue = this.TempAttrValue;
            IsModify = false;
        }

        public void Clear()
        {
            this.BuffAutoId = 0;
            this.BuffCfgId = 0;
            this.AttrId = 0;
            this.AddType = 0;
            this.AttrValue = 0;
            this.SpecialTag = 0;
            this.TempAttrValue = 0;
            this.IsModify = false;
        }

        public JLong GetAttrValue()
        {
        return this.TempAttrValue + this.AttrValue;
        }
    }
}
