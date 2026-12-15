using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;
namespace Slot.Game
{
	public class PetUpStarSuccessUI : PetUpStarSuccessUIBase
	{
		public PetAttrObj petAttrObj;
		private PetEntity _curPetEntity;
		private string _spineModel;
		private GameObject _heroSpine;
        public override void Refresh()
        {
			_curPetEntity = (PetEntity)this.uiParams[0];
			PetController.Instance.SetStar(e_startGo.transform,_curPetEntity.StarLv,this);
			int starId = _curPetEntity.GetStarId();
			PartnerStarRaiseCfg partnerStar = ConfigCenter.PartnerStarRaiseCfgColl.GetDataById(starId);
			e_limitTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText21") + $"{partnerStar.LevelLimitAdd}";
			e_appedTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText4");
			e_continueTxt.text = ConfigCenter.GetGlobalString("ConfSkill16");
			e_attrDescTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText9");
			List<int> attributeGive = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.partner_attribute_give).ValueList;
			for(int i=0;i<attributeGive.Count;i++)
			{
				int id = attributeGive[i];
				switch(i)
				{
					case 0:
						e_atkTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id).AttribName + $"+{partnerStar.AttributeAdd/10f}%"; 
						break;
					case 1:
						e_defTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id).AttribName + $"+{partnerStar.AttributeAdd/10f}%"; 
						break;
					case 2:
						e_hpTxt.text = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id).AttribName + $"+{partnerStar.AttributeAdd/10f}%"; 
						break;
				}
			}
			e_attrContentRtf.SetShowChild(false);
			PetAttrObj petAttr;
			foreach(int id in _curPetEntity.Talent.Keys)
			{
				int index = id  - 1;
				var talenper =  _curPetEntity.Talent[id];
				if (talenper.Id == 0)
					continue;
				if(index < e_attrContentRtf.childCount)
				{
					petAttr = e_attrContentRtf.GetChild(index).GetComponent<PetAttrObj>();
				}
				else
				{
					petAttr = GameObject.Instantiate(petAttrObj,e_attrContentRtf);
				}
				petAttr.gameObject.SetActive(true);
				petAttr.SetData(index,talenper.Id,talenper.SlotLv, _curPetEntity.CfgId, this);
				if(DataCenter.PetData.PetAttrChange.TryGetValue(id,out int val))
				{
					petAttr.SetAttrChange(val);
				}
			}
			DataCenter.PetData.PetAttrChange.Clear();
			if(_curPetEntity.StarLv == 1)
				GameUtils.SetLanImage(this, e_titleImg, "obtained_img_title");
			else
				GameUtils.SetLanImage(this, e_titleImg, "follow_img_ascend_title");
			RefreshSpine();
        }
        protected override void OnCloseBtn()
        {
			CloseUI();
        }

		private void RefreshSpine()
		{
			if (string.Equals(_curPetEntity.PartnerCfg.Model, _spineModel))
			{
				return;
			}
			InstantiateGameObjectAsync($"prefabs/model/ui_partner/{_curPetEntity.PartnerCfg.Model}.prefab", (obj) =>
			{
				if (_heroSpine != null)
				{
					ReleaseGameObject(_heroSpine);
					_heroSpine = null;
				}
				_heroSpine = obj;
				_spineModel = _curPetEntity.PartnerCfg.Model;
				_heroSpine.transform.SetParent(e_nodeGo.transform);
				if (_heroSpine.transform is RectTransform rectTransform)
				{
					rectTransform.anchoredPosition3D = Vector2.zero;
					rectTransform.localScale = Vector3.one;
				}
			});
		}
    }
}
