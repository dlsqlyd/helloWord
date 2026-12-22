#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using SP.Framework;
using TMPro;
using Slot.Config;
namespace Slot.Game
{
	public class MainChatObj : MainChatObjBase
	{
        public override void Init()
        {
            base.Init();
        }

        public override void Refresh()
        {
            // e_chatBtn.gameObject.SetActive(GameUtils.CheckModuleIsOpen(FunctionType.Chat, false));
            e_chatBtn.gameObject.SetActive(true);
        }

        protected override void OnChatBtn()
        {
            // if (!GameUtils.CheckModuleIsOpen(FunctionType.Chat, true))
            // {
            //     return;
            // }
            //
            // DH.UChat.UChat.Instance.Open(DH.UChat.ChannelType.World,
            //     new List<long> { (long)DH.UChat.ChannelType.World });
            // ChatGuildBridge.RefreshRedPoint(false);
        }
    }
}

#endif  // [disabled]
