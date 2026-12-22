#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System;

namespace Slot.Game
{
	public class CommonHeadRObj : CommonHeadRObjBase
	{
        private UIClickEvent btn;
        private Action callback;
        private bool canClick;
        private Qd.Proto.RoleDigest playerData;
        private int roleId;
        public bool isBot;

        public override void Init()
        {
            base.Init();
            btn = GetComponent<UIClickEvent>();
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
            btn.playClickSound = canClick;
            btn.SetShowClickAnimation(canClick);
            GameUtils.SetHeadIcon(baseUI, e_headCimg, avatarId);
        }

        public void Refresh(string icon, bool canClick = false)
        {
            this.canClick = canClick;
            btn.playClickSound = canClick;
            btn.SetShowClickAnimation(canClick);
            GameUtils.SetHeadIcon(baseUI, e_headCimg, icon);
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
