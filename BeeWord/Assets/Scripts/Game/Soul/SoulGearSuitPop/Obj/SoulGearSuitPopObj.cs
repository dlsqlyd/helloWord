using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System.Collections.Generic;
using Slot.Data;
namespace Slot.Game
{
	public class SoulGearSuitPopObj : SoulGearSuitPopObjBase
	{
        private int suitId;
        public override void Init()
        {
            base.Init();
            UIClickEvent uIClick = e_suitCoop2DescTxt.GetComponent<UIClickEvent>();
            uIClick.AddClickListener(OnSuit2Click);
            uIClick = e_suitCoop4DescTxt.GetComponent<UIClickEvent>();
            uIClick.AddClickListener(OnSuit4Click);
            uIClick = e_suitCoop6DescTxt.GetComponent<UIClickEvent>();
            uIClick.AddClickListener(OnSuit6Click);
        }

        private void OnSuit2Click()
        {
            ShowSkill(suitId, 0, e_suitCoop2DescTxt.transform.position);
        }

        private void OnSuit4Click()
        {
            ShowSkill(suitId, 1, e_suitCoop4DescTxt.transform.position);
        }

        private void OnSuit6Click()
        { 
            ShowSkill(suitId,2, e_suitCoop6DescTxt.transform.position);
        }

        private void ShowSkill(int suitId,int index,Vector3 pos)
        {
        }

        public void SetData(int suitId)
        {
            gameObject.SetActive(true);
            this.suitId = suitId;
            DinoSoulSuitCfg dinoSoulSuit = ConfigCenter.DinoSoulSuitCfgColl.GetDataById(suitId);
            baseUI.SetImageSprite(e_suitIconImg, GameConst.ImageSoulGearPath, dinoSoulSuit.Icon);
            int index = 0;
            int qlt = 0;
            for (int i = 0; i < dinoSoulSuit.SuitCoop.Count; i++)
            {
                List<int> suits = dinoSoulSuit.SuitCoop[i];
                bool isHave = DataCenter.SoulGearData.IsHaveIds(suits);
                if (isHave)
                    index++;
            
            }
        }

        protected override void OnCloseBtn()
        {
            gameObject.SetActive(false);
        }
    }
}
