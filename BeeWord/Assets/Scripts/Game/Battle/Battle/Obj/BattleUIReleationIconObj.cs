using BGame.Battle;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using SP.Base;

namespace Slot.Game
{
	public class BattleUIReleationIconObj : BattleUIReleationIconObjBase
	{
		public UIEffect uiBattleSelectIconEffect;
        public UIEffect ActivedLoopEffect; // 激活之后的特效
        public SkillFactionType curFactionType;
		private bool IsNeedStopGame = false;
		private int lastCount;
		protected override void OnTouchBtn()
		{
            bool isInGuide = GuideController.Instance.InGuide;
			if (isInGuide)
			{
                BattleUIController.Instance.OpenBattleRelationUI(curFactionType, IsNeedStopGame);
				return;
            }

            if (IsNeedStopGame)
			{
				EntityWorld world = BattleDataManager.Instance.GetWorld();
				if (!world.IsStart)
					return;
				if (world.Sim.IsBattleEnd == BattleUtils.GetBoolTrueValue())
					return;
			}

            BattleUIController.Instance.OpenBattleRelationUI(curFactionType, IsNeedStopGame);
		}

		public override void Refresh()
		{
        }

		public void RefreshSelfFactionType()
		{
			RefreshContent(curFactionType, IsNeedStopGame);
		}

		public void RefreshContent(SkillFactionType skillFactionType, bool isNeed)
		{
            IsNeedStopGame = isNeed;
			curFactionType = skillFactionType;
			baseUI.SetImageSprite(icon, GameConst.ImageSkillPath,  string.Format("skill_type_{0}", (int)curFactionType));
            var list = BattleController.Instance.GetSkillsByFactionType(curFactionType);
            int count = list.Count;
            e_numTxt.text = string.Format("{0}/{1}", count, 6);
            bool showMask = count < 2;
            ActivedLoopEffect.gameObject.SetActive(!showMask);
            e_maskGo.SetActive(showMask);
            if (count > lastCount)
				uiBattleSelectIconEffect.gameObject.SetActive(true);
            RETime.Instance.CreateSchedule(() =>
            {
				uiBattleSelectIconEffect.gameObject.SetActive(false);
				if (count > lastCount && count % 2 == 0)
				{
					var effectChild = transform.GetChild(transform.childCount - 1);
					if (effectChild != null)
					{
						effectChild.gameObject.SetActive(true);
						var effect = effectChild.GetComponent<UIEffect>();
						effect.Play();
					}
				}
				lastCount = count;
            },0.5f);
        }
	}
}
