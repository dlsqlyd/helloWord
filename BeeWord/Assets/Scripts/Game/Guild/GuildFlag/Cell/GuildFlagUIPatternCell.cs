#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System;

namespace Slot.Game
{
	public class GuildFlagUIPatternCell : GuildFlagUIPatternCellBase
	{
        private Action<int> callback;
        private int patternId;

        public override void Init()
        {
            base.Init();
        }

        public void AddClickListener(Action<int> callback)
        {
            this.callback = callback;
        }

        public void Refresh(int patternId, int choosePatternId)
        {
            this.patternId = patternId;
            e_lockGo.SetActive(false); // 暂时隐藏上锁状态
            e_chooseGo.SetActive(patternId == choosePatternId);
            baseUI.SetImageSprite(e_iconImg, GameConst.IconGuildFlagPath, $"guild_pattern_{patternId}");
        }

        protected override void OnBtn()
        {
            callback?.Invoke(patternId);
        }
    }
}

#endif  // [disabled]
