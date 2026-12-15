//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class PetListObjBase : UIObject
	{
		public TextMeshProUGUI e_boundsTxt; //root/content/bg/e_bounds_txt
		public Image e_hpImg; //root/content/bg/attr_bg/e_hp_img
		public TextMeshProUGUI e_hpTxt; //root/content/bg/attr_bg/e_hp_img/e_hp_txt
		public Image e_atkImg; //root/content/bg/attr_bg/e_atk_img
		public TextMeshProUGUI e_atkTxt; //root/content/bg/attr_bg/e_atk_img/e_atk_txt
		public Image e_defImg; //root/content/bg/attr_bg/e_def_img
		public TextMeshProUGUI e_defTxt; //root/content/bg/attr_bg/e_def_img/e_def_txt
		public TextMeshProUGUI e_ownTxt; //root/content/bg/ownBg/e_own_txt
		public GameObject e_collectionGo; //root/content/bg/e_collection_go
		public TextMeshProUGUI e_titleTxt; //root/content/bg/e_collection_go/titleBg/e_title_txt
		public TextMeshProUGUI e_collecTipsTxt; //root/content/bg/e_collection_go/e_collecTips_txt
		public TextMeshProUGUI e_curLvTitleTxt; //root/content/bg/e_collection_go/layout/curLvAttrGo/title/e_curLvTitle_txt
		public GameObject e_arrowGo; //root/content/bg/e_collection_go/layout/e_arrow_go
		public GameObject e_arrowIconGo; //root/content/bg/e_collection_go/layout/e_arrow_go/e_arrowIcon_go
		public GameObject e_nextLvAttrGo; //root/content/bg/e_collection_go/layout/e_nextLvAttr_go
		public TextMeshProUGUI e_curLvTitleTxt1; //root/content/bg/e_collection_go/layout/e_nextLvAttr_go/title/e_curLvTitle_txt
		public REScrollRectBase e_listScroll; //root/content/e_list_scroll
		public RectTransform e_petRootRtf; //root/content/e_list_scroll/Viewport/e_pet_root_rtf
		public UIClickEvent e_collecInfoBtn; //root/content/e_collecInfo_btn
		public GameObject e_safeGo; //root/e_safe_go
		public UIClickEvent e_petSkillTipsBtn; //root/e_safe_go/e_pet_skill_tips_btn
		public override void Init()
		{
			e_collecInfoBtn.AddClickListener(OnCollecInfoBtn);
			e_petSkillTipsBtn.AddClickListener(OnPetSkillTipsBtn);
			e_listScroll.SetOnInstantiateCellAction(OnListScrollInit);
			e_listScroll.SetRefreshAction(OnListScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnCollecInfoBtn()
		{
		}
		protected virtual void OnPetSkillTipsBtn()
		{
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
