using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
namespace Slot.Game
{
	public class PetAllBuffUI : PetAllBuffUIBase
	{
		public PetAttrObj petAttrObj;
        public override void Refresh()
        {
			var datas = ConfigCenter.PartnerTalentCfgColl.DataItems;
			int maxLv = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_talent_lv_max).Value;
			PetAttrObj petAttr;
			for(int i=0;i<datas.Count;i++)
			{
				if(i < e_contentRtf.childCount)
					petAttr = e_contentRtf.GetChild(i).GetComponent<PetAttrObj>();
				else
					petAttr = GameObject.Instantiate(petAttrObj,e_contentRtf,false);
				petAttr.gameObject.SetActive(true);
				PartnerTalentCfg talentCfg = datas[i];
				petAttr.SetData(i,talentCfg.Id,maxLv,0,this);
			}
			e_titleTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText9");
        }
        protected override void OnCloseBtn()
        {
			CloseUI();
        }
    }
}
