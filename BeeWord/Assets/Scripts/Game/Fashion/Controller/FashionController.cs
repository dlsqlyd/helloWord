using SP.Framework;
using Qd.Proto;
using System.Collections.Generic;
using Google.Protobuf.Collections;
using Slot.Data;
using UnityEngine.Scripting;
using Google.Protobuf;
using BGame.Battle;
using BGame.Battle.Client;

namespace Slot.Game
{
    public class FashionController : BaseController<FashionController>
    {
        public const string FashionUIPath = "prefabs/ui/fashion/fashion_ui.prefab";

        public const string AutoWearFashion = "Fashion_Wear_Fashion_Key";

        [Preserve]
        public FashionController()
        {
            
        }
        
        public void OpenFashionUI()
        {
            ManagerCenter.UiMgr.OpenUI<FashionUI>(FashionUIPath);
        }

        public void SendWearDress(int typ, int part, int dressId)
        {
            var data = new ReqWearDress();
            data.Typ = typ;
            data.DressIds.Add(part, dressId);
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqWearDress, data);
        }
        
        public void SendUnlockDress(int goodsId)
        {
            var data = new ReqUnlockDress();
            data.GoodId = goodsId;

            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqUnlockDress, data);
        }

        public void SendReqDressFirstReward(List<int> dressIds)
        {
            var data = new ReqDressFirstReward();
            data.DressId.AddRange(dressIds);

            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqDressFirstReward, data);
        }

        public void SendUnlockSuit(int suitId)
        {
            var data = new ReqUnlockDressSuit();
            data.SuitId = suitId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqUnlockDressSuit, data);
        }

        // �����װ��ʱ�Ƿ��Զ��滻���
        public bool IsAutoReplaceWhenGetNewEquip(int part)
        {
            int fashionId =  DataCenter.FashionData.GetWearFashionId(part);
            return fashionId == 0;
        }


        //public override void InitEventListener()
        //{
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspWearDress, HandleRspWearDress);
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspDressFirstReward, HandleRspDressFirstReward);
        //}

        //public override void RemoveEventListener()
        //{
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspWearDress, HandleRspWearDress);
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspDressFirstReward, HandleRspDressFirstReward);
        //}

        private void HandleRspWearDress(IMessage msg)
        {
            var data = msg as RspWearDress;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspWearDress, data.Status);
                return;
            }

            EntityBase entity = BattleDataManager.Instance.GetWorld().HeroEntity;
            if (entity != null)
            {
                BattleHero obj = entity.PrefabComponent.BattleObj as BattleHero;
                if (obj)
                {
                    string[] skinNames = GameUtils.GetSelfDressSkinNamesArray();
                }
            }
        }

        private void HandleRspDressFirstReward(IMessage msg)
        {
            var data = msg as RspDressFirstReward;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspDressFirstReward, data.Status);
            }
            else
            {
                GameUtils.ShowServerRewards(data.Rewards);
            }
        }

    }
}
