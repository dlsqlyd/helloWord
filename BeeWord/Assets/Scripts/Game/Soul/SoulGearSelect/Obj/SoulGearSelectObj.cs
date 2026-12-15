using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System;
using Slot.Config;
namespace Slot.Game
{
	public class SoulGearSelectObj : SoulGearSelectObjBase
	{
		public int Qlt;
		public bool IsSelect = false;
		private Action<SoulGearSelectObj> clickCall;
        public override void Init()
        {
            base.Init();
            e_selectGo.SetActive(false);
        }
        public override void Refresh()
        {
            base.Refresh();
            string strMsg = ConfigCenter.GetGlobalString($"ConfDinoSoul_Quality{Qlt - 1}");
            GameUtils.SetTmpTextQltColor(e_selectTxt, Qlt);
            e_selectTxt.text = strMsg;
        }

        public void SeSelect(bool isSelect)
        {
            IsSelect = isSelect;
            e_selectGo.CheckSetActive(IsSelect);
        }

        public void SetClickCall(Action<SoulGearSelectObj> clickCall)
		{
			this.clickCall = clickCall;
		}
        protected override void OnClickBtn()
        {
            IsSelect = !IsSelect;
            e_selectGo.CheckSetActive(IsSelect);
            clickCall?.Invoke(this);
        }
    }
}
