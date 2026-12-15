using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Qd.Proto;
using Slot.Data;
using Google.Protobuf;
namespace Slot.Game
{
	public class GlyphsSummonUI : GlyphsSummonUIBase
	{
        private int maxAd;
        private int maxNum;
        private int dailyFreeNum;
        private int maxFreeNum;
        public override void Refresh()
        {
            base.Refresh();
            RefreshInfo();

            //审核模式
            bool isIOSExamine = PayController.Instance.IsIOSExamine;
            this.e_svipGoBtn.gameObject.SetActive(!isIOSExamine);
            this.e_adBtn.gameObject.SetActive(!isIOSExamine);
        }

        private void RefreshInfo()
        {
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossyDay);
            //DataCenter.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGlyphsGaCha,HandleGlyphsGaCha);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossyDay);
            //DataCenter.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGlyphsGaCha,HandleGlyphsGaCha);
        }

		private void HandleGlyphsGaCha(IMessage message)
        {
   //         RspGlyphsGaCha rspGlyphsGaCha = message as RspGlyphsGaCha;
   //         if(rspGlyphsGaCha.Status != 0)
   //             return;
			//Refresh();
   //         DataEvent.SkillContainer.TriggerEvent(SkillEventType.Summon);
        }

        private void HandleCrossyDay()
        {
            RefreshInfo();
        }

        protected override void OnCloseBtn()
        {
			CloseUI();
        }
        protected override void OnSummon1Btn()
        {
            //有免费次数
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
        }

        protected override void OnAdBtn()
        {
        }

        protected override void OnTipsBtn()
        {
			
        }

        protected override void OnSvipGoBtn()
        {
            GameEvent.MainUIContainer.TriggerEvent(MainUIType.SwitchTag, MainTagType.Battle);
            //ShopController.Instance.OpenShopMainUI(BottomPageTag.ShopMonthCard, 0);
            CloseUI();
        }
    }
}
