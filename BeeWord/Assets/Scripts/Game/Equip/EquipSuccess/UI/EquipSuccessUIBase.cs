//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class EquipSuccessUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/content/e_close_btn
		public TextMeshProUGUI e_closeTxt; //root/content/e_close_txt
		public ScrollRect e_affixUscroll; //root/content/affix/e_affix_uscroll
		public BaseCell e_affixCell; //root/content/affix/e_affix_uscroll/Content/e_affix_cell
		public TextMeshProUGUI e_ulockTxt; //root/content/affix/e_ulock_txt
		public TextMeshProUGUI e_equipnameTxt; //root/content/equipment/e_equipname_txt
		public GameObject e_equip1Go; //root/content/equipment/e_equip_1_go
		public Image e_languageImg; //root/content/title/e_language_img
		public TextMeshProUGUI e_successTitleTxt; //root/content/title/e_success_title_txt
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
	public class EquipSuccessUIAffixCellBase : BaseCell
	{
		public Image e_bottomImg; //root/equip_success_ui/content/affix/e_affix_uscroll/Content/e_affix_cell/e_bottom_img
		public TextMeshProUGUI e_attriTxt; //root/equip_success_ui/content/affix/e_affix_uscroll/Content/e_affix_cell/e_attri_txt
		public Image e_pointQuality2Img; //root/equip_success_ui/content/affix/e_affix_uscroll/Content/e_affix_cell/e_point_quality_2_img
		public TextMeshProUGUI e_rankTxt; //root/equip_success_ui/content/affix/e_affix_uscroll/Content/e_affix_cell/e_point_quality_2_img/e_rank_txt
		public virtual void Init()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
