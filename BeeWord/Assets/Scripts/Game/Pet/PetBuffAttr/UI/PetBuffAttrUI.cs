using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
namespace Slot.Game
{
	public class PetBuffAttrData
	{
		public RectTransform TargetRectTransform;
		public int Id;
		public int Lv;
	}
	public class PetBuffAttrUI : PetBuffAttrUIBase
	{
		private TipsAlignType tipsAlignType = TipsAlignType.LeftCenter;
        public override void Refresh()
        {
			PetBuffAttrData data = (PetBuffAttrData)this.uiParams[0]; 
			PartnerTalentCfg talentCfg = ConfigCenter.PartnerTalentCfgColl.GetDataById(data.Id); 
			AttributesLanguageCfg languageCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(talentCfg.RandomAttributesId);
			AttributesCfg attributesCfg = ConfigCenter.AttributesCfgColl.GetDataById(talentCfg.RandomAttributesId);
			e_nameTxt.text = languageCfg.AttribName + " "+ConfigCenter.GetGlobalString("ConfMain13",data.Lv) ;
			int count = talentCfg.Attributes;// + data.Lv * talentCfg.AttributesAdd;
			if(data.Lv > 1)
			{
				count = talentCfg.Attributes + (data.Lv - 1) * talentCfg.AttributesAdd;
			}
			e_descTxt.text = languageCfg.AttribName + "+"+(attributesCfg.AttribType == 1 ? count.ToString() : ((count/10f) +"%"));
			LayoutRebuilder.ForceRebuildLayoutImmediate(e_nameTxt.rectTransform);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_descTxt.rectTransform);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_bgRtf);
            Locate(data.TargetRectTransform, tipsAlignType, Vector2.zero, e_bgRtf);
        }
        protected override void OnCloseBtn()
        {
			CloseUI();
        }
    }
}
