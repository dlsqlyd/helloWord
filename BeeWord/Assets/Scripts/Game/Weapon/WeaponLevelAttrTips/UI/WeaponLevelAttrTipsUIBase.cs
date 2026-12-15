//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class WeaponLevelAttrTipsUIBase : BaseTipsUI
	{
		public UIClickEvent e_closeBtn; //root/e_close_btn
		public RectTransform e_nodeRtf; //root/e_node_rtf
		public RectTransform e_curLevelNodeRtf; //root/e_node_rtf/e_cur_level_node_rtf
		public TextMeshProUGUI e_curTitleTxt; //root/e_node_rtf/e_cur_level_node_rtf/title_bg/e_cur_title_txt
		public RectTransform e_curAttrsLayoutRtf; //root/e_node_rtf/e_cur_level_node_rtf/e_cur_attrs_layout_rtf
		public RectTransform e_nextLevelNodeRtf; //root/e_node_rtf/e_next_level_node_rtf
		public TextMeshProUGUI e_nextTxt; //root/e_node_rtf/e_next_level_node_rtf/title_bg/e_next_txt
		public RectTransform e_nextAttrsLayoutRtf; //root/e_node_rtf/e_next_level_node_rtf/e_next_attrs_layout_rtf
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
