#if false  // [disabled] Config/Proto/Data å·²åˆ é™¤ï¼Œè€å·¥å…·è„šæœ¬æ³¨è§£
using SP.Framework;
using Qd.Proto;
using System.Collections.Generic;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public class XXXXController : BaseController<XXXXController>
    {
        public const string XXXXUIPath = "prefabs/ui/++++/++++_ui.prefab";

        //ĞèÒª±£ÁôÄ¬ÈÏ¹¹Ôìº¯Êı£¬·ñÔòÔÚwebglÉÏ»á±¨´í
        [Preserve]
        public XXXXController() { }


        public void OpenXXXXUI()
        {
            ManagerCenter.UiMgr.OpenUI<XXXXUI>(XXXXUIPath);
        }

// TODO Method
    }
}

#endif  // [disabled]
