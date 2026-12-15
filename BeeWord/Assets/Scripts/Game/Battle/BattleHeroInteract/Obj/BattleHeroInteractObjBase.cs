//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class BattleHeroInteractObjBase : UIObject
	{
		public UIClickEvent e_heroInteractDetailBtn; //root/e_hero_interact_detail_btn
		public UIClickEvent e_heroInteractCastSkillBtn; //root/e_hero_interact_castSkill_btn
		public Image e_activeSkillImg; //root/e_active_skill_img
		public override void Init()
		{
			e_heroInteractDetailBtn.AddClickListener(OnHeroInteractDetailBtn);
			e_heroInteractCastSkillBtn.AddClickListener(OnHeroInteractCastSkillBtn);
		}
		protected virtual void OnHeroInteractDetailBtn()
		{
		}
		protected virtual void OnHeroInteractCastSkillBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
