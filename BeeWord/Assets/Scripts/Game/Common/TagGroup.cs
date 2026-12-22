#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Slot.Config;
using SP.Framework;
using TMPro;
using UnityEngine;

namespace Slot.Game
{
    public class TagGroup : UIObject
    {
        public TagBtn[] TagBtns;

        private Action<int> clickCallback;
        private Action<int> clickBeforeCallback;
        public int lightingIdx;
        public int lastLightenIdx;
        public bool isAutoLighting = true;
        public delegate bool checkingOpen(); //检查页签开启委托 返回true为开启

        public override void Init()
        {
            for (int i = 0; i < TagBtns.Length; i++)
            {
                int idx = i;
                TagBtns[i].SetCb(() =>
                {
                    if (lightingIdx == idx)
                        return;
                    SetLightingIdx(idx);
                }, i);
            }
        }

        public override void Refresh()
        {
            base.Refresh();
            if (isAutoLighting)
                SetLightingIdx(lightingIdx);
        }

        //public void SetClickBeforeCallback(Action<int> clickBeforeCallback)
        //{
        //    this.clickBeforeCallback = clickBeforeCallback;
        //}

        public void SetClickCallback(Action<int> clickCallback)
        {
            this.clickCallback = clickCallback;
        }


        public void SetLightingIdx(int idx)
        {
            clickBeforeCallback?.Invoke(idx);
            lastLightenIdx = lightingIdx;
            if (lightingIdx >= 0 && lightingIdx != idx)
            {
                if (TagBtns.Length > 0)
                    TagBtns[lightingIdx].Hide();
            }
            lightingIdx = idx;
            if (TagBtns.Length > 0)
                TagBtns[lightingIdx].Show();
            clickCallback?.Invoke(idx);
        }

        public void SetActiveCount(int activeCount)
        {
            for (int i = 0; i < TagBtns.Length; i++)
            {
                TagBtns[i].gameObject.SetActive(i < activeCount);
            }
        }
    }
}
#endif  // [disabled]
