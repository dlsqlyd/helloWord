//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class CommonNormalAttrItemObjBase : UIObject
	{
		public TextMeshProUGUI e_attrNameTxt; //root/e_attr_name_txt
		public TextMeshProUGUI e_attrValueTxt; //root/e_attr_value_txt
		public UIClickEvent e_detailBtn; //root/e_detail_btn
		public override void Init()
		{
			e_detailBtn.AddClickListener(OnDetailBtn);
		}
		protected virtual void OnDetailBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
