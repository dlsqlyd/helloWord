using System;
using Slot.Config;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class InventryMainUITabCell : InventryMainUITabCellBase
	{
		public event Action<int, GameObject> ClickTab;

		private int _bagType;
		
		public void Refresh(int bagType, int lastBagType)
		{
			_bagType = bagType;
			if (GameConst.BagTypeNameMap.TryGetValue(bagType, out var nameStr))
			{
				e_tabNameTxt.text = ConfigCenter.GetGlobalString(nameStr);
			}
			e_lightGo.SetActive(false);
			if (dataIndex == lastBagType)
			{
				OnTabBtn();
			}
		}

		protected override void OnTabBtn()
		{
			e_lightGo.SetActive(true);
			ClickTab?.Invoke(_bagType, e_lightGo);
		}

		/// <summary>
		/// 当滑动窗口实际数量小于最大显示数量时，居中对齐
		/// </summary>
		/// <param name="scroll">滑动窗口</param>
		/// <param name="cellCount">cell总数</param>
		public void RefreshCellCenterPos(REScrollRectCommon scroll, int cellCount)
		{
			float cellWidth = scroll.cell.Width + scroll.spacing;
			float viewportWidth = scroll.GetComponent<ScrollRect>().viewport.sizeDelta.x + scroll.spacing;

			SetCellCenterPos(viewportWidth, cellWidth, cellCount);
		}

		/// <summary>
		/// 设置cell居中对齐位置
		/// </summary>
		/// <param name="viewportWidth">窗口显示宽度</param>
		/// <param name="cellWidth">cell宽度</param>
		/// <param name="cellCount">cell数量</param>
		public void SetCellCenterPos(float viewportWidth, float cellWidth, int cellCount)
		{
			int maxNum = (int)(viewportWidth / cellWidth);

			if (cellCount > maxNum)
				return;

			float posXOffest = (viewportWidth - maxNum * cellWidth) / 2;
			float posX = 0;
			if ((cellCount % 2 == 0 && maxNum % 2 == 0) || (cellCount % 2 == 1 && maxNum % 2 == 1))
			{
				posX = (maxNum - cellCount) / 2 * cellWidth + dataIndex * cellWidth;
			}
			else
			{
				posX = cellWidth / 2 + (maxNum - cellCount) / 2 * cellWidth + dataIndex * cellWidth;
			}

			this.gameObject.GetComponent<RectTransform>().anchoredPosition = new Vector3(posXOffest + posX, 0, 0);
		}
	}
}
