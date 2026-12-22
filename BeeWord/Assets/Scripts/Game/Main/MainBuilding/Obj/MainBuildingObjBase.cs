#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class MainBuildingObjBase : UIObject
	{
		public UIClickEvent e_buildingBtn; //root/e_building_btn
		public GameObject e_maskGo; //root/e_mask_go
		public TextMeshProUGUI e_buildingTxt; //root/e_mask_go/e_building_txt
		public TextMeshProUGUI e_buildingNameTxt; //root/bg/e_buildingName_txt
		public override void Init()
		{
			e_buildingBtn.AddClickListener(OnBuildingBtn);
		}
		protected virtual void OnBuildingBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}

#endif  // [disabled]
