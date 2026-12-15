//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class GemAmuletMainObjBase : UIObject
	{
		public TextMeshProUGUI e_attrTitleTxt; //root/attr_node/e_attr_title_txt
		public TextMeshProUGUI e_hpNameTxt; //root/attr_node/e_hp_name_txt
		public TextMeshProUGUI e_hpValueTxt; //root/attr_node/e_hp_name_txt/e_hp_value_txt
		public TextMeshProUGUI e_atkNameTxt; //root/attr_node/e_atk_name_txt
		public TextMeshProUGUI e_atkValueTxt; //root/attr_node/e_atk_name_txt/e_atk_value_txt
		public TextMeshProUGUI e_defNameTxt; //root/attr_node/e_def_name_txt
		public TextMeshProUGUI e_defValueTxt; //root/attr_node/e_def_name_txt/e_def_value_txt
		public GameObject e_safeGo; //root/e_safe_go
		public UIClickEvent e_helpBtn; //root/e_safe_go/e_help_btn
		public TextMeshProUGUI e_titleTxt; //root/e_safe_go/e_title_txt
		public REScrollRectBase e_scroll; //root/amulet_node/e_scroll
		public BaseCell e_cell; //root/amulet_node/e_scroll/viewport/content/e_cell
		public override void Init()
		{
			e_helpBtn.AddClickListener(OnHelpBtn);
			e_scroll.SetOnInstantiateCellAction(OnScrollInit);
			e_scroll.SetRefreshAction(OnScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnHelpBtn()
		{
		}
		protected virtual void OnScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class GemAmuletMainObjCellBase : BaseCell
	{
		public GameObject e_titleBg1Go; //root/gem_amulet_main_obj/amulet_node/e_scroll/viewport/content/e_cell/e_title_bg_1_go
		public GameObject e_titleBg2Go; //root/gem_amulet_main_obj/amulet_node/e_scroll/viewport/content/e_cell/e_title_bg_2_go
		public GameObject e_titleBg3Go; //root/gem_amulet_main_obj/amulet_node/e_scroll/viewport/content/e_cell/e_title_bg_3_go
		public TextMeshProUGUI e_titleTxt; //root/gem_amulet_main_obj/amulet_node/e_scroll/viewport/content/e_cell/e_title_txt
		public RectTransform e_amuletLayoutRtf; //root/gem_amulet_main_obj/amulet_node/e_scroll/viewport/content/e_cell/e_amulet_layout_rtf
		public TextMeshProUGUI e_tipTxt; //root/gem_amulet_main_obj/amulet_node/e_scroll/viewport/content/e_cell/e_tip_txt
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
