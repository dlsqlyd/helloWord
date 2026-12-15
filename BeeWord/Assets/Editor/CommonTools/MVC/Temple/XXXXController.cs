using SP.Framework;
using Qd.Proto;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public class XXXXController : BaseController<XXXXController>
    {
        public const string XXXXUIPath = "prefabs/ui/++++/++++_ui.prefab";

        //需要保留默认构造函数，否则在webgl上会报错
        [Preserve]
        public XXXXController() { }


        public void OpenXXXXUI()
        {
            ManagerCenter.UiMgr.OpenUI<XXXXUI>(XXXXUIPath);
        }

// TODO Method
    }
}
