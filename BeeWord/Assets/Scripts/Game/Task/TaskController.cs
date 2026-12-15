using System;
using System.Collections.Generic;
using BGame.Battle;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Base;
using SP.Framework;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public class TaskController : BaseController<TaskController>
    {
        [Preserve]
        public TaskController() { }
        public const string TaskMainUIPath = "prefabs/ui/task/task_main_ui.prefab";
        
        public const string TaskListUIPath = "prefabs/ui/task/task_list_ui.prefab";
        
        public const string TaskInfoUIPath = "prefabs/ui/task/task_info_ui.prefab";

        private int _offerTaskSid;

    }
}