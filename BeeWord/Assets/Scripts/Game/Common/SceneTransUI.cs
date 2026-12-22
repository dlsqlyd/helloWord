#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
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

#endif  // [disabled]
