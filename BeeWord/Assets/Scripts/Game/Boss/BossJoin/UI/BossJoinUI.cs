#if BEEWORD_DH_ONLINE
using DH.NativeCore.Platform;
#endif
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class BossJoinUI : BossJoinUIBase
	{
		public TMP_InputField input;
		public override void Refresh()
		{
			base.Refresh();
			// e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss13);
			// e_inputTipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss44);
			// e_joinPriviteTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRuinBoss9);
			input.text = string.Empty;
		}

		protected override void OnCloseBtn()
		{
			base.OnCloseBtn();
			CloseUI();
		}

		protected override void OnJoinPriviteBtn()
		{
			//base.OnJoinPriviteBtn();
			//int.TryParse(input.text, out int password);
			//WorldBossController.Instance.SendJoinTeam(0,(bool)uiParams[0],password);
		}

		public override void InitEventListener()
		{
			base.InitEventListener();

		}

		public override void RemoveEventListener()
		{
			base.RemoveEventListener();
		}

		void HandleJoin(IMessage msg)
		{
			
			CloseUI();
		}
	}
}
