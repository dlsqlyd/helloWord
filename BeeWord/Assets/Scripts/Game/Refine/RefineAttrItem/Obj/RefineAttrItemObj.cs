#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using Slot.Data;
using Slot.Config;
using System.Linq;
namespace Slot.Game
{
	public class RefineAttrItemObj : RefineAttrItemObjBase
	{
		public PetAttrObj[] petAttrObjs;
		private int petId;
		private TalentSlotPer talentSlot;
		private int slotIndex;
		public void SetData(int petId,int slotIndex,TalentSlotPer talentSlot,BaseUI baseUI)
		{
			this.baseUI = baseUI;
			this.petId = petId;
			this.slotIndex = slotIndex;
			this.talentSlot = talentSlot;
			Image lockImg = e_lockBtn.GetComponent<Image>();
			petAttrObjs[0].SetBaseUI(baseUI);
			petAttrObjs[1].SetBaseUI(baseUI);
			e_lockBtn.gameObject.SetActive(true);
			if(talentSlot == null)
			{
				e_contentGo.SetActive(false);
				e_lockBtn.gameObject.SetActive(false);
				return;
			}
			else
			{
				//不等于0
				e_lockBtn.gameObject.SetActive(talentSlot.Id != 0);
				e_arrowGo.SetActive(true);
				e_contentGo.SetActive(true);
				if(talentSlot.Id == 0 && talentSlot == null)
				{ 
					petAttrObjs[0].SetEmpty(baseUI,petId);
					petAttrObjs[1].gameObject.SetActive(false);
				}
				else
				{
					petAttrObjs[0].SetData(slotIndex,talentSlot.Id,talentSlot.SlotLv,petId,baseUI);
				}
				e_arrowGo.SetActive(talentSlot.WashId != 0);
				if(talentSlot.WashId != 0)
				{
					petAttrObjs[1].SetData(slotIndex,talentSlot.WashId,talentSlot.SlotLv, petId, baseUI);
					petAttrObjs[1].gameObject.SetActive(true);
				}
				else
					petAttrObjs[1].gameObject.SetActive(false);
				baseUI.SetImageSprite(lockImg,GameConst.ImageCommonPath,talentSlot.IsLock ? "common_icon_lock":"common_icon_lock2");
			}
		}

        protected override void OnLockBtn()
        {
			PetEntity petEntity = DataCenter.PetData.GetPet(petId);
			foreach(var talentData in petEntity.Talent.Values)
			{
				if(talentData.WashId != 0)
				{
					//需要执行丢弃或者保存
					return;
				}
			}
			var lockData = petEntity.Talent.Values.ToList().FindAll(p=>!p.IsLock && p.Id != 0);
			if(lockData.Count <= 1 && !talentSlot.IsLock)
			{
				ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfPartnerText28"));
				return;
			}
			PetController.Instance.SendLockPetTalent(petId,slotIndex,talentSlot.IsLock? 2 : 1);
        }
    }
}

#endif  // [disabled]
