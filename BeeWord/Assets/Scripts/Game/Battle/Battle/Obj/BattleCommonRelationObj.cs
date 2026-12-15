using System;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using BGame.Battle;
using Qd.Proto;
using Slot.Config;
using System.Collections.Generic;
using Google.Protobuf; 

namespace Slot.Game
{
	public class BattleCommonRelationObj : UIObject
	{
		public TextMeshProUGUI title;
		public bool IsNeedStopGame = false;

		public List<BattleUIReleationIconObj> iconObjs;
		
		public override void Refresh()
		{
			
			for (int i = 0; i < iconObjs.Count; i++)
			{
				iconObjs[i].RefreshContent((SkillFactionType)(i+1), IsNeedStopGame);
			}
			
		}

		public override void InitEventListener()
		{
			// GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSelectSkillMainLevel, HandleSelectSkillMainLevel);
			// GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSelectSkillTowerFloor, HandleSelectSkillTowerFloor);
			GameEvent.BattleContainer.AddListener(BattleEventType.SelectSkillEffectEnd, HandleSelectSkillEffectEnd);
		}

		public override void RemoveEventListener()
		{
			// GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSelectSkillMainLevel, HandleSelectSkillMainLevel);
			// GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSelectSkillTowerFloor, HandleSelectSkillTowerFloor);
			GameEvent.BattleContainer.RemoveListener(BattleEventType.SelectSkillEffectEnd, HandleSelectSkillEffectEnd);
		}

		private void HandleSelectSkillTowerFloor(IMessage message)
		{
			var data = message as RspSelectSkillTowerFloor;
            if (data.Status != 0)
            {
                return;
            }
			for (int i = 0; i < iconObjs.Count; i++)
			{
				iconObjs[i].RefreshSelfFactionType();
			}
		}

		// private void HandleSelectSkillMainLevel(IMessage message)
  //       {
  //           var data = message as RspSelectSkillMainLevel;
  //           if (data.Status != 0)
  //           {
  //               return;
  //           }
		// 	for (int i = 0; i < iconObjs.Count; i++)
		// 	{
		// 		iconObjs[i].RefreshSelfFactionType();
		// 	}
  //       }

		private void HandleSelectSkillEffectEnd()
		{
			for (int i = 0; i < iconObjs.Count; i++)
			{
				iconObjs[i].RefreshSelfFactionType();
			}
		}
	}
}
