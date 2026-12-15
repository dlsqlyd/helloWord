//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class EquipSlotObjBase : UIObject
	{
		public GameObject e_occupiedGo; //root/e_occupied_go
		public Image e_qualityImg; //root/e_occupied_go/e_quality_img
		public Image e_iconImg; //root/e_occupied_go/e_icon_img
		public Image e_arrowImg; //root/e_occupied_go/e_arrow_img
		public Image e_upImg; //root/e_occupied_go/e_up_img
		public TextMeshProUGUI e_equipLevelTxt; //root/e_occupied_go/e_equip_level_txt
		public Image e_grade3Img; //root/e_occupied_go/e_grade_3_img
		public TextMeshProUGUI e_gradeTxt; //root/e_occupied_go/e_grade_3_img/e_grade_txt
		public GameObject e_emptyGo; //root/e_empty_go
		public Image e_quality0Img; //root/e_empty_go/e_quality0_img
		public Image e_partImg; //root/e_empty_go/e_part_img
		public Image e_addImg; //root/e_empty_go/e_add_img
		public Image e_commonRedotImg; //root/e_empty_go/e_common_redot_img
		public override void Init()
		{
		}
		public override void Refresh()
		{
		}

	}
}
