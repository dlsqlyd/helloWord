using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using System;
using Slot.Config;
namespace Slot.Game
{
	public class PetItemObj : PetItemObjBase
	{
		private UIClickEvent clickEvent;
		private Action<PetEntity> _onClick;
		private PetEntity _petEntity;
        public override void Init()
        {
            base.Init();
			clickEvent = e_iconImg.GetComponent<UIClickEvent>();
			clickEvent.AddClickListener(OnClick);
        }

		public void Refresh(PetEntity petEntity,BaseUI baseUI)
		{
			this._petEntity = petEntity;
			this.baseUI = baseUI;
			e_lvTxt.text = ConfigCenter.GetGlobalString("ConfMain13",petEntity.Lv.ToString()) ;
			baseUI.SetImageSprite(e_iconImg,GameConst.IconPetHeadPath, petEntity.PartnerCfg.HeadPartner);
			bool isUnlock = petEntity.IsUnlock();
			e_lockGo.SetActive(!isUnlock);
			e_starItemGo.gameObject.SetActive(isUnlock);
			if(isUnlock)
				SetStar(petEntity.StarLv);
			baseUI.SetImageSprite(e_qualityBgImg,GameConst.ImageCommonPath,$"common_frame_{petEntity.PartnerCfg.Qlt}");
			baseUI.SetImageSprite(e_flagImg,GameConst.ImagePartnerPath,petEntity.PartnerCfg.Class==1?"follow_icon_melee" : "follow_icon_remote");
			e_fightGo.SetActive(petEntity.IsBattle);
			if(_petEntity.BuffLv == 0)
				e_prossTxt.text = "";
			else
				e_prossTxt.text = _petEntity.BuffLv.ToString();
		}

		private void SetStar(int star1)
        {  
            int startIndex = Mathf.RoundToInt(star1 / 5f + 0.4f);
			if(startIndex == 0)
				startIndex = 1;
            string starIconPath = $"follow_icon_star{startIndex}";
			for(int i = 0; i < e_starItemGo.transform.childCount; i++)
				e_starItemGo.transform.GetChild(i).SetActive(false);
			Image starIcon;
			int showNum = star1 % 5;
			for(int i=0;i<showNum;i++)
			{
				if(e_starItemGo.transform.childCount > i)
					starIcon = e_starItemGo.transform.GetChild(i).GetComponent<Image>();
				else
					starIcon = GameObject.Instantiate(e_starItemGo.transform.GetChild(0),e_starItemGo.transform).GetComponent<Image>(); 
				starIcon.gameObject.SetActive(true);
				baseUI.SetImageSprite(starIcon,GameConst.ImagePartnerPath,starIconPath);
			}
        }

		public void Show()
		{
			gameObject.CheckSetActive(true);
		}

		public void Hide()
		{
			gameObject.CheckSetActive(false);
		}

		public void SetSelect(bool isSelect)
		{
			e_selectGo.SetActive(isSelect);
		}

		private void OnClick()
		{
			_onClick?.Invoke(_petEntity);
		}

		public void SetClick(Action<PetEntity> btnCall)
		{
			this._onClick = btnCall;
		}
    }
}
