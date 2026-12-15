//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ArenaFormationUIBase : BaseUI
	{
		public GameObject e_safeGo; //root/e_safe_go
		public TextMeshProUGUI e_skillListTitleTxt; //root/title_img/e_skill_list_title_txt
		public TextMeshProUGUI e_tipsTxt; //root/title_img/e_tips_txt
		public REScrollRectBase e_skillScroll; //root/e_skill_scroll
		public BaseCell e_cell; //root/e_skill_scroll/viewport/content/e_cell
		public UIClickEvent e_skillAllBtn; //root/e_skill_scroll/type_choose_list/e_skill_all_btn
		public TextMeshProUGUI e_skillAllTxt; //root/e_skill_scroll/type_choose_list/e_skill_all_btn/e_skill_all_txt
		public Image e_skillSelectImg; //root/e_skill_scroll/type_choose_list/e_skill_all_btn/e_skill_select_img
		public UIClickEvent e_skill1Btn; //root/e_skill_scroll/type_choose_list/e_skill1_btn
		public UIClickEvent e_skill2Btn; //root/e_skill_scroll/type_choose_list/e_skill2_btn
		public UIClickEvent e_skill3Btn; //root/e_skill_scroll/type_choose_list/e_skill3_btn
		public UIClickEvent e_skill4Btn; //root/e_skill_scroll/type_choose_list/e_skill4_btn
		public UIClickEvent e_skill5Btn; //root/e_skill_scroll/type_choose_list/e_skill5_btn
		public UIClickEvent e_saveBtn; //root/e_save_btn
		public TextMeshProUGUI e_saveBtnTxt; //root/e_save_btn/e_save_btn_txt
		public UIClickEvent e_challengeBtn; //root/e_challenge_btn
		public GameObject e_challengeCostGo; //root/e_challenge_btn/e_challenge_cost_go
		public TextMeshProUGUI e_challengeCostBtnTxt; //root/e_challenge_btn/e_challenge_cost_go/e_challenge_cost_btn_txt
		public TextMeshProUGUI e_challengeBtnTxt; //root/e_challenge_btn/e_challenge_btn_txt
		public UIClickEvent e_backBtn; //root/e_back_btn
		public GameObject e_fullBlockGo; //root/e_full_block_go
		public override void Init()
		{
			e_skillAllBtn.AddClickListener(OnSkillAllBtn);
			e_skill1Btn.AddClickListener(OnSkill1Btn);
			e_skill2Btn.AddClickListener(OnSkill2Btn);
			e_skill3Btn.AddClickListener(OnSkill3Btn);
			e_skill4Btn.AddClickListener(OnSkill4Btn);
			e_skill5Btn.AddClickListener(OnSkill5Btn);
			e_saveBtn.AddClickListener(OnSaveBtn);
			e_challengeBtn.AddClickListener(OnChallengeBtn);
			e_backBtn.AddClickListener(OnBackBtn);
			e_skillScroll.SetOnInstantiateCellAction(OnSkillScrollInit);
			e_skillScroll.SetRefreshAction(OnSkillScrollRefresh);
			var pos = e_safeGo.transform.localPosition;
			e_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);
		}
		protected virtual void OnSkillAllBtn()
		{
		}
		protected virtual void OnSkill1Btn()
		{
		}
		protected virtual void OnSkill2Btn()
		{
		}
		protected virtual void OnSkill3Btn()
		{
		}
		protected virtual void OnSkill4Btn()
		{
		}
		protected virtual void OnSkill5Btn()
		{
		}
		protected virtual void OnSaveBtn()
		{
		}
		protected virtual void OnChallengeBtn()
		{
		}
		protected virtual void OnBackBtn()
		{
		}
		protected virtual void OnSkillScrollInit(BaseCell baseCell)
		{
		}
		protected virtual void OnSkillScrollRefresh(int idx, BaseCell baseCell)
		{
		}
		public override void Refresh()
		{
		}

	}
	public class ArenaFormationUICellBase : BaseCell
	{
		public GameObject e_selectedGo; //root/arena_formation_ui/e_skill_scroll/viewport/content/e_cell/e_selected_go
		public UIClickEvent e_btn; //root/arena_formation_ui/e_skill_scroll/viewport/content/e_cell/e_btn
		public virtual void Init()
		{
			e_btn.AddClickListener(OnBtn);
		}
		protected virtual void OnBtn()
		{
		}
		public virtual void Refresh()
		{
		}

	}
}
