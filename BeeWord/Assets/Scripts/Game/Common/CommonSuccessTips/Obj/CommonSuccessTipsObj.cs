#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using SP.Base;
namespace Slot.Game
{
	public class CommonSuccessTipsObj : CommonSuccessTipsObjBase
	{
		private int _tipsTimerId;

		public void Show(string str)
		{
			StopTipsTimer();
			gameObject.CheckSetActive(true);
			e_tipsTxt.SetText(str);
			StarTipsTimer();
		}

		public void Hide()
		{
			gameObject.CheckSetActive(false);
			e_tipsTxt.SetText(string.Empty);
		}

		/// <summary>
		/// 开始tips定时器
		/// </summary>
		private void StarTipsTimer()
		{
			_tipsTimerId = RETime.Instance.CreateSchedule(OnTipsTimer, 1f, false);
		}

		private void OnTipsTimer()
		{
			Hide();
			_tipsTimerId = 0;
		}

		/// <summary>
		/// 停止tips定时器
		/// </summary>
		private void StopTipsTimer()
		{
			if (_tipsTimerId > 0)
			{
				RETime.Instance.UnSchedule(_tipsTimerId);
			}
			Hide();
			_tipsTimerId = 0;
		}
	}
}

#endif  // [disabled]
