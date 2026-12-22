#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System.Collections.Generic;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{

    public class MainBottomObj : MainBottomObjBase
    {
        public override void Init()
        {
            base.Init();
        }


        public override void Refresh()
        {
            RefreshLanguage();

        }

        private void RefreshLanguage()
        {

        }


        public override void InitEventListener()
        {
            base.InitEventListener();
        }

        public override void RemoveEventListener()
        {
            base.RemoveEventListener();
        }

    }
}
#endif  // [disabled]
