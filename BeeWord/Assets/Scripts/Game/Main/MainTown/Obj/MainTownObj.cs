using Slot.Config;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
namespace Slot.Game
{
	public class MainTownObj : MainTownObjBase
	{

        public override void Refresh()
        {
			this.RefreshChild();
        }

        public override void InitEventListener()
        {
            DataEvent.FunctionOpenContainer.AddListener(FunctionOpenType.UnlockCaseTriger, HandleUnlockCaseTriger);
        }

        public override void RemoveEventListener()
        {
            DataEvent.FunctionOpenContainer.RemoveListener(FunctionOpenType.UnlockCaseTriger, HandleUnlockCaseTriger);
        }

        private void HandleUnlockCaseTriger()
        {
            this.RefreshChild();
        }
    }
}
