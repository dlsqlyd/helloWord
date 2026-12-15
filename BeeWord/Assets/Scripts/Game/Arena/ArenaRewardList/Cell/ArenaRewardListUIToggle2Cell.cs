using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ArenaRewardListUIToggle2Cell : ArenaRewardListUIToggle2CellBase
	{
		public ArenaRewardListObj Obj;
		public override void Init()
		{
			base.Init();
			Obj.SetBaseUI(baseUI);
			Obj.Init();
		}

		public void Refresh(int index)
		{
			Obj.Refresh(1, index);
		}

		public virtual void LanguageChange()
		{
			Obj.LanguageChange();
		}
	}
}
