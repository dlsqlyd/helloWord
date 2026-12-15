using SP.Framework;
using UnityEngine;

namespace Slot.Game
{
    public class InitI18NTask : TaskBase
    {
        public override void StartTask()
        {
            ManagerCenter.I18NMgr.Init(RefreshUiText);
            IsDone = true;
        }

        private void RefreshUiText()
        {
            var list = ManagerCenter.UiMgr.GetShowUIList();
            foreach (var ui in list)
            {
                ui.Refresh();
                ui.RefreshUIObj();
            }

        }
    }
}