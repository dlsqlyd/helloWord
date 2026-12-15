using UnityEngine;
using Slot.Config;
using SP.Framework;
using Slot.Data;
namespace Slot.Game
{
	public class SoulGearUI : SoulGearUIBase
	{
        public SoulGearObj soulGearObj;
        public SoulGearRefineObj soulGearRefineObj;
        public TagGroup tagGroup;
        public CommonResObj commonResObj;
        public CommonResObj RefineResObj;
        public override void Refresh()
        {
            base.Refresh();
            tagGroup.SetLightingIdx(0);
            RefreshResObj(0);

            tagGroup.SetClickCallback((int index) =>
            {
                RefreshResObj(index);
                soulGearObj.gameObject.CheckSetActive(index == 0);
                soulGearRefineObj.gameObject.CheckSetActive(index == 1);
                if(index == 0)
                {
                    commonResObj.SetData(ItemConst.SoulGearUP);
                    soulGearObj.Refresh();
                }
                else
                {
                    RefineResObj.SetData(ItemConst.SoulRefine);
                    soulGearRefineObj.Refresh();
                    soulGearRefineObj.RefreshContent();
                }
            }); 
        }

        public void ShowGearSuitPopObj(int suitId)
        {
            soulGearObj.gearSuitPopObj.SetData(suitId);
        }

        private void RefreshResObj(int index)
        {
            commonResObj.gameObject.SetActive(index == 0);
            RefineResObj.gameObject.SetActive(index == 1);
        }

        public override void InitEventListener()
        {
        }

        public override void RemoveEventListener()
        {
        } 


        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnTipsBtn()
        {
           
        }
    }
}
