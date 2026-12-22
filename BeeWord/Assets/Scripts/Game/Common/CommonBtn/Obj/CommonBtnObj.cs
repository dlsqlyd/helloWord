#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System;

namespace Slot.Game
{
	public class CommonBtnObj : CommonBtnObjBase
	{
        private UIClickEvent clickBtn;
        private int index;

        private Action<int> btnCallBack;

        public override void Init()
        {
            base.Init();
            clickBtn = GetComponent<UIClickEvent>();
            clickBtn.AddClickListener(OnClickBtn);
        }

        public void Refresh(int idx, string btnGlobalId, Action<int> callback)
        {
            index = idx;
            e_normalTxt.text = ConfigCenter.GetGlobalString(btnGlobalId);
            e_lightTxt.text = ConfigCenter.GetGlobalString(btnGlobalId);
            btnCallBack = callback;
        }


        public void Select(bool select, GameObject obj = null)
        {
            e_normalGo.SetActive(!select);
            e_selectedGo.SetActive(select);
            if (obj != null)
            {
                obj.SetActive(select);
            }
        }

        private void OnClickBtn()
        {
            btnCallBack?.Invoke(index);
        }
    }
}

#endif  // [disabled]
