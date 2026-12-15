//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class MainBossFailUIBase : BaseUI
	{
		public UIClickEvent e_closeBtn; //root/bg/e_close_btn
		public TextMeshProUGUI e_tipsTxt; //root/bg/e_tips_txt
		public Image e_titleImg; //root/bg/title_img/e_title_img
		public UIClickEvent e_equipBtn; //root/bg/e_equip_btn
		public TextMeshProUGUI e_equipBtnTxt; //root/bg/e_equip_btn/e_equip_btn_txt
		public UIClickEvent e_skillBtn; //root/bg/e_skill_btn
		public TextMeshProUGUI e_skillBtnTxt; //root/bg/e_skill_btn/e_skill_btn_txt
		public UIClickEvent e_darkMatterBtn; //root/bg/e_dark_matter_btn
		public TextMeshProUGUI e_darkMatterBtnTxt; //root/bg/e_dark_matter_btn/e_dark_matter_btn_txt
		public override void Init()
		{
			e_closeBtn.AddClickListener(OnCloseBtn);
			e_equipBtn.AddClickListener(OnEquipBtn);
			e_skillBtn.AddClickListener(OnSkillBtn);
			e_darkMatterBtn.AddClickListener(OnDarkMatterBtn);
		}
		protected virtual void OnCloseBtn()
		{
		}
		protected virtual void OnEquipBtn()
		{
		}
		protected virtual void OnSkillBtn()
		{
		}
		protected virtual void OnDarkMatterBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
