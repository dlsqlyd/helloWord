using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	/*public class ShopMainUITabCell : ShopMainUITabCellBase
	{
		private int tabIndex;
		private RedPointObj lightBoxRedObj;
		private RedPointObj normalBoxRedObj;
		
		public void Refresh(int index, string titleName, BaseUI ui)
		{
			tabIndex = index;
			e_nameTxt.text = titleName;
			baseUI = ui;


			lightBoxRedObj = e_selectGo.GetComponentStrict<RedPointObj>();
			normalBoxRedObj = e_noSelectGo.GetComponentStrict<RedPointObj>();
            lightBoxRedObj.ClearData();
            normalBoxRedObj.ClearData();
            lightBoxRedObj.InitPointData((RPListenerId)listenerId, RPLiftType.RealTime, e_tabBtn);
			normalBoxRedObj.InitPointData((RPListenerId)listenerId, RPLiftType.RealTime, e_tabBtn);
		}

        public void SetSelected(bool isSelected)
		{
			// normalBox.SetActive(!isSelected);
			e_selectGo.SetActive(isSelected);
			e_tabBtn.SetTouchEnable(!isSelected);
			ColorUtility.TryParseHtmlString("#cebc88",out Color color);
			ColorUtility.TryParseHtmlString("#ffe490",out Color selctColor);
			e_nameTxt.color = isSelected ? selctColor : color;
		}

        private void OnDestroy()
        {
            lightBoxRedObj?.ClearData();
			normalBoxRedObj?.ClearData();
        }
    }*/
}
