using System.Collections;
using System.Collections.Generic;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Qd.Proto;
using Slot.Data;
using SP.Framework;
using UnityEngine;
namespace Slot.Game
{
    public class GlyphsController : BaseController<GlyphsController>
    {
        private const string skillUIPath = "prefabs/ui/glyphs/glyphs_summon_ui.prefab";
        private const string glyphsSummonFinishUIPath = "prefabs/ui/glyphs/glyphs_summon_finish_ui.prefab";
        public void OpenGlyphsSummonFinishUI(RepeatedField<global::Qd.Proto.RewardShow> showData)
        {
            ManagerCenter.UiMgr.OpenUI<GlyphsSummonFinishUI>(glyphsSummonFinishUIPath,showData);
        }

        public void OpenGlyphsSummonUI()
        {
            ManagerCenter.UiMgr.OpenUI<GlyphsSummonUI>(skillUIPath);
        }

        public override void InitController()
        {
    //        DataCenter.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGlyphsGaCha,HandleGlyphsGaCha);
        }

        public override void RemoveEventListener()
        {
            //DataCenter.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGlyphsGaCha,HandleGlyphsGaCha);
        }

        public void SendGlyphsGaCha(int type)
        {
   //         ReqGlyphsGaCha reqGlyphsGaCha = new ReqGlyphsGaCha();
			//reqGlyphsGaCha.Typ = type;
			//ManagerCenter.NetMgr.Send(ReqGameMsg.ReqGlyphsGaCha,reqGlyphsGaCha);
        }

        private void HandleGlyphsGaCha(IMessage message)
        {
            //RspGlyphsGaCha rspGlyphsGaCha = message as RspGlyphsGaCha;
            //if(rspGlyphsGaCha.Status != 0)
            //    return;
            //OpenGlyphsSummonFinishUI(rspGlyphsGaCha.RewardShow);
        }
    }
}