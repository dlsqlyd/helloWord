//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	//带颜色的格子
	public class GamemainGridObj : UIObject
	{
		public TextMeshProUGUI e_numberTxt;
		public Image e_bgImg;
		public UIClickEvent eBtn;
		public ColorBatch ColorBatchData;
        [SerializeField] internal BeeTileOrbit orbit;

		public override void Init()
		{
		}
		public override void Refresh()
		{
		}

	}
}
