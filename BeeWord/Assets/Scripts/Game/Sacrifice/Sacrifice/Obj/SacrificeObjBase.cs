//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class SacrificeObjBase : UIObject
	{
		public TextMeshProUGUI e_collNumTxt; //root/bg/bg/attr_bg/statue_num/e_coll_num_txt
		public TextMeshProUGUI e_allLvTxt; //root/bg/bg/attr_bg/statue_lv/e_all_lv_txt
		public REScrollRectBase e_listScroll; //root/bg/e_list_scroll
		public override void Init()
		{
			e_listScroll.SetOnInstantiateCellAction(OnListScrollInit);
			e_listScroll.SetRefreshAction(OnListScrollRefresh);
		}
		protected virtual void OnListScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnListScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
}
