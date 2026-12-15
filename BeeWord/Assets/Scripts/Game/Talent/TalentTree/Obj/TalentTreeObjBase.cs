//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class TalentTreeObjBase : UIObject
	{
		public RectTransform e_treeNodeRtf; //root/e_tree_node_rtf
		public RectTransform e_treeSpineRtf; //root/e_tree_node_rtf/e_tree_spine_rtf
		public TextMeshProUGUI e_treeTitleTxt; //root/middle_node/tree_title_node/e_tree_title_txt
		public TextMeshProUGUI e_treeLevelTitleTxt; //root/middle_node/tree_level_title_bg/e_tree_level_title_txt
		public TextMeshProUGUI e_treeNextTitleTxt; //root/middle_node/e_tree_next_title_txt
		public Image e_sliderImg; //root/middle_node/slider_bg/e_slider_img
		public TextMeshProUGUI e_sliderValueTxt; //root/middle_node/slider_bg/e_slider_value_txt
		public TextMeshProUGUI e_treeLevelTxt; //root/middle_node/slider_bg/tree_level_bg/e_tree_level_txt
		public TextMeshProUGUI e_fruitTitleTxt; //root/bottom_node/fruit_title_bg/e_fruit_title_txt
		public override void Init()
		{
		}
		public override void Refresh()
		{
		}

	}
}
