using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using Google.Protobuf;
using Slot.Data; 
namespace Slot.Game
{
	public class SoulGearEquipUI : SoulGearEquipUIBase
	{
		public SoulGearEquipingObj[]soulGearEquipingObj;
        private int type = 0;
        public override void Refresh()
        {
            base.Refresh();
            //已经装备的
            long equipPid = (long)this.uiParams[0];
            //未装备的
            long pid = (long)this.uiParams[1];
            type = (int)this.uiParams[2];
            soulGearEquipingObj[0].SetShowPower(false);
            soulGearEquipingObj[0].SetShowEquip(false);
            soulGearEquipingObj[0].SetShowRefine(false);
            soulGearEquipingObj[0].SetShowStreng(false);
            soulGearEquipingObj[1].SetShowPower(false);
            soulGearEquipingObj[1].SetShowEquip(false);
            soulGearEquipingObj[1].SetShowRefine(false);
            soulGearEquipingObj[1].SetShowStreng(false);
            if (equipPid != 0)
            {
                soulGearEquipingObj[0].SetData(equipPid,false);
                if (pid == 0)
                    soulGearEquipingObj[0].SetShowStreng(true);
                soulGearEquipingObj[1].SetShowPower(false);
            }
            if (pid != 0)
            {
                soulGearEquipingObj[1].SetData(pid, false);
                soulGearEquipingObj[1].SetShowPower(true);
                soulGearEquipingObj[1].SetShowStreng(false);
                soulGearEquipingObj[1].SetShowTips(equipPid != 0);
                if (this.type == 0)
                {
                    soulGearEquipingObj[1].SetShowEquip(true);
                }
                else
                {
                    soulGearEquipingObj[1].SetShowRefine(true);
                    //判断是否穿戴
                    if(DataCenter.SoulGearData.IsEquip(pid) && equipPid == 0)
                    {
                        soulGearEquipingObj[1].SetShowPower(false);
                    }
                }
            }
            soulGearEquipingObj[0].gameObject.CheckSetActive(equipPid != 0);
            soulGearEquipingObj[1].gameObject.CheckSetActive(pid != 0);
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWearDinoSoul, HandleWearDinoSoul);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDismissDinoSoul, HandleDismissDinoSoul);     //分解
            DataEvent.SoulContainer.AddListener<SoulGearEntity>(SoulEventType.PutRefine, HandlePutRefine);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWearDinoSoul, HandleWearDinoSoul);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDismissDinoSoul, HandleDismissDinoSoul);     //分解
            DataEvent.SoulContainer.RemoveListener<SoulGearEntity>(SoulEventType.PutRefine, HandlePutRefine);
        }

        private void HandleDismissDinoSoul(IMessage message)
        {
            RspDismissDinoSoul data = message as RspDismissDinoSoul;
            if (data.Status != 0)
            {
                return;
            }
            CloseUI();
        }

        private void HandleWearDinoSoul(IMessage message)
        {
            var data = message as RspWearDinoSoul;
            if (data.Status != 0)
            { 
                return;
            }
            CloseUI();
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        // 放入洗练格子
        private void HandlePutRefine(SoulGearEntity entity)
        {
            CloseUI();
        }
    }
}
