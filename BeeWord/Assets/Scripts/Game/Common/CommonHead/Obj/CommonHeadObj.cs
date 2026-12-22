#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System;
using Slot.Config;

namespace Slot.Game
{
	public class CommonHeadObj : CommonHeadObjBase
	{
        private Action callback;
        private bool canClick;
        private Qd.Proto.RoleDigest playerData;
        private int roleId;
        public bool isBot;

        public override void Init()
        {
            base.Init();
            var btn = GetComponent<UIClickEvent>();
            btn.AddClickListener(OnClick);
        }

        public void AddClickListener(Action callback)
        {
            this.callback = callback;
        }

        public void Refresh(int avatarId, int roleId = 0, bool canClick = true)
        {
            this.canClick = canClick;
            this.roleId = roleId;
            GameUtils.SetHeadIcon(baseUI, e_headImg, avatarId);
        }

        public void Refresh(string icon, bool canClick = false)
        {
            this.canClick = canClick;
            GameUtils.SetHeadIcon(baseUI, e_headImg, icon);
        }

        private void OnClick()
        {
            if (callback != null)
            {
                callback.Invoke();
                return;
            }

            if (canClick)
            {
                if (isBot)
                {
                    //GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaTips1));
                    return;
                }
                GameUtils.OpenPlayerSimpleInfo(roleId);
            }
        }
    }
}

#endif  // [disabled]
