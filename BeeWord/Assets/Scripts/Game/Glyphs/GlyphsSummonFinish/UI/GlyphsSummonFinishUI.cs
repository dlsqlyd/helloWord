using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Google.Protobuf.Collections;
using Slot.Config;
using Slot.Data;
namespace Slot.Game
{
	public class GlyphsSummonFinishUI : GlyphsSummonFinishUIBase
	{
		public GlyphsSummonObj [] glyphsSummonObjs;
		public GlyphsSummonObj glyphsSummonObj;

        private int dailyFreeNum;
        private int maxFreeNum;
        public override void Refresh()
        {

        }

		private void SetShowSummon(RepeatedField<global::Qd.Proto.RewardShow> showData)
		{
			glyphsSummonObj.gameObject.SetActive(false);
			foreach (GlyphsSummonObj item in glyphsSummonObjs)
				item.gameObject.SetActive(false);
			if(showData.Count == 1)
			{
				glyphsSummonObj.gameObject.SetActive(true);
				glyphsSummonObj.SetData(showData[0],this);
			}
			else
			{
				for(int i = 0;i<showData.Count;i++)
				{
					GlyphsSummonObj item = glyphsSummonObjs[i];
					item.gameObject.SetActive(true);
					item.SetData(showData[i],this);
				} 
			}
		}

        protected override void OnCloseBtn()
        {
			CloseUI();
        }

        protected override void OnSummon1Btn()
        {
            //����Ѵ���
            if (maxFreeNum - dailyFreeNum > 0)
            {
                GlyphsController.Instance.SendGlyphsGaCha((int)SummonType.SummonFree);
                return;
            }

            long num = DataCenter.BagData.GetItemNum(ItemConst.Summon);
            if(num <= 0)
            {
                ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfSkill20"));
                return;
            }
			GlyphsController.Instance.SendGlyphsGaCha((int)SummonType.SummonOne);
			//CloseUI();
        }

        protected override void OnSummon10Btn()
        {
			long num = DataCenter.BagData.GetItemNum(ItemConst.Summon);
            if(num < 10)
            {
                ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfSkill20"));
                return;
            }
			GlyphsController.Instance.SendGlyphsGaCha((int)SummonType.SummonTen);
			//CloseUI();
        }
    }
}
