#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System;

namespace Slot.Game
{
	public class GuildFlagUIFlagCell : GuildFlagUIFlagCellBase
	{
        private Action<int> callback;
        private int flagId;

        public override void Init()
        {
            base.Init();
        }

        public void AddClickListener(Action<int> callback)
        {
            this.callback = callback;
        }

        public void Refresh(int flagId, int chooseFlagId)
        {
            this.flagId = flagId;
            e_lockGo.SetActive(false); // 暂时隐藏上锁状态
            e_chooseGo.SetActive(flagId == chooseFlagId);
            baseUI.SetImageSprite(e_iconImg, GameConst.IconGuildFlagPath, $"guild_flag_{flagId}");
        }

        protected override void OnBtn()
        {
            callback?.Invoke(flagId);
        }
    }
}

#endif  // [disabled]
