using System.Collections.Generic;
using System.Diagnostics;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Framework;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public class GeniusController : BaseController<GeniusController>
    {
        [Preserve]
        public GeniusController() { }
        private bool IsResetData = false;
        public const string GeniusUIPath = "prefabs/ui/genius/genius_ui.prefab";
        public void OpenGeniusUI()
        {
            DataCenter.GeniusData.CopyGeniusDataToUI();
            ManagerCenter.UiMgr.OpenUI<GeniusUI>(GeniusUIPath);
        }

        public void SendReqTalentAttrSetting(Dictionary<int, int> map, bool isReset)
        {
            IsResetData = isReset;
            ReqTalentAttrSetting data = new ReqTalentAttrSetting();
            IReadOnlyList<TalentAttributesCfg> list = ConfigCenter.TalentAttributesCfgColl.DataItems;
            foreach (TalentAttributesCfg item in list)
            {
                int num;
                map.TryGetValue(item.Id, out num);
                data.Talents.Add(item.Id, num);
            }
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqTalentAttrSetting, data);
        }

        public void SendReqHashTest()
        {
            ReqSettleActGruads data = new ReqSettleActGruads();
            data.LevelId = -100;
            data.IsWin = true;
            for (int i = 0; i < 10; i++) 
            {
                BattleReq req = new BattleReq();
                req.MsgId = i * 100;
                req.Frame = 0;
                data.Reqs.Add(req);
            }
            string str = data.ToString().Replace(" ", "");;
            data.Signature = ProgramHash.Hash(str);
            UnityEngine.Debug.Log("str = " + str + " / Signature = " + data.Signature);
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqSettleActGruads, data);
        }


        //public override void InitEventListener()
        //{
        //    GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTalentAttrSetting, HandleRspTalentAttrSetting);
        //}

        //public override void RemoveEventListener()
        //{
        //    GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTalentAttrSetting, HandleRspTalentAttrSetting);
        //}


        private void HandleRspTalentAttrSetting(IMessage message)
        {
            var data = message as RspTalentAttrSetting;
            if (data.Status != 0)
            {
                GameUtils.ShowServerCode(RspGameMsg.RspTalentAttrSetting, data.Status);
                return;
            }
            // if (IsResetData)
            //     GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalent14));
            // else
            //     GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalent13));
        }
    }
}