//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using SP.Base;

namespace Slot.Game
{
	public class SceneTransUI : BaseUI
	{
		public override void Init()
		{
			
		}
		

		public override void Refresh()
		{
			RETime.Instance.CreateSchedule(() =>
            {
                CloseUI(false, true);
            }, 3);
		}

	}
}
