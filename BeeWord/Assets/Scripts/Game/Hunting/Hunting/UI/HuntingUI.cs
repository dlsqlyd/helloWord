using UnityEngine;
using Spine.Unity;
using SP.Base;
using Slot.Data;
using Slot.Config;
using SP.Framework;
using Qd.Proto;
using Google.Protobuf;
namespace Slot.Game
{
	public class HuntingUI : HuntingUIBase
	{
        public TagGroup tagGroup;
        public CommonRes3Obj commonRes3Obj;
        public HuntingObj huntingObj;
        public SacrificeObj sacrificeObj;
        public override void Init()
        {
            base.Init(); 
        }
        public override void Refresh()
        {
            SetItemTime();
            tagGroup.SetLightingIdx(0); 
            tagGroup.SetClickCallback((int index) =>
            {
                huntingObj.gameObject.SetActive(false);
                huntingObj.gameObject.CheckSetActive(index == 0);
                sacrificeObj.gameObject.CheckSetActive(index == 1);
            });
            tagGroup.SetLightingIdx(0); 
        }

        private void SetItemTime()
        {
            int maxCount = DataCenter.HuntingData.MaxCount;
            int[] restoreItem = HuntingController.Instance.RestoreItem;
            int nextTime = DataCenter.HuntingData.GetNextRestoreTime();
            commonRes3Obj.SetDatat(RewardType.Item, ItemConst.HuntingArrow, maxCount, nextTime, restoreItem[0]);
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntPrey, HandleHuntPrey);                           //狩猎
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntStatueUnlock, HandleHuntStatueUnlock);           //狩猎雕像解锁
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntStatueLvUp, HandleHuntStatueLvUp);               //狩猎雕像升级
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspHuntSync, HandleHuntSync);               
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntPrey, HandleHuntPrey);                           //狩猎
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntStatueUnlock, HandleHuntStatueUnlock);           //狩猎雕像解锁
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntStatueLvUp, HandleHuntStatueLvUp);               //狩猎雕像升级
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspHuntSync, HandleHuntSync);               
        }

        private void HandleHuntSync(IMessage message)
        {
            RspHuntSync data = message as RspHuntSync;
            if (data.Status != 0)
            {
                return;
            }
            SetItemTime();
        }

        private void HandleHuntStatueUnlock(IMessage message)
        {
            RspHuntStatueUnlock data = message as RspHuntStatueUnlock;
            if (data.Status != 0)
            {
                return;
            }
            HuntStatueCfg statueCfg = ConfigCenter.HuntStatueCfgColl.GetDataById(data.Statue.Id);
            if (statueCfg.StatueAddEffectId == 3)
                HuntingController.Instance.SendReqHuntSync();
        }

        private void HandleHuntStatueLvUp(IMessage message)
        {
            RspHuntStatueLvUp data = message as RspHuntStatueLvUp;
            if (data.Status != 0)
            {
                return;
            }
            HuntStatueCfg statueCfg = ConfigCenter.HuntStatueCfgColl.GetDataById(data.Statue.Id);
            if (statueCfg.StatueAddEffectId == 3)
                HuntingController.Instance.SendReqHuntSync();
        }

        private void HandleHuntPrey(IMessage message)
        {
            RspHuntPrey data = message as RspHuntPrey;
            if (data.Status != 0)
            {
                return;
            }
            SetItemTime();
        }

        protected override void OnTipsBtn()
        {
          
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}
