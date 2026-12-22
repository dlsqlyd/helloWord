#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
    public class MainUIHomeObjBase : UIObject
    {
        public override void Init()
        {
        }
        public override void Refresh()
        {
        }

    }

    public class MainUIHomeObj : MainUIHomeObjBase
	{
		public override void Refresh()
        {
			this.RefreshChild();
        }

		public override void InitEventListener()
        {
            DataEvent.MainContainer.AddListener<int>(MainDataType.PlayerUP,OnPlayerUP);
        }

        public override void RemoveEventListener()
        {
            DataEvent.MainContainer.RemoveListener<int>(MainDataType.PlayerUP,OnPlayerUP);
        }

        private void OnPlayerUP(int oldLv)
        {
            this.RefreshChild();
        }

		private void OnEnable()
		{
			//DataCenter.workShopData.CheckRedDot();
		}
	}
}

#endif  // [disabled]
