using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class DungeonSelectUI : DungeonSelectUIBase
	{
		public override bool NeedRelease => false;
		public TagGroup tagGroup;
	/*	FunctionType[] functionTypes = new[] { FunctionType.TowerBattle, FunctionType.Invasion, FunctionType.Shadow};*/

		public override bool FullScreen => true;
		protected override void OnCloseBtn()
		{
			base.OnCloseBtn();
			CloseUI(true);
		}

		public override void Init()
		{
		/*	base.Init();
			tagGroup.SetClickCallback(i =>
			{
				if (i == 2)
				{
					if (GameUtils.CheckModuleIsOpen((int)FunctionType.Shadow))
					{
						ActivityShadowController.Instance.SendSyncShadow(DataCenter.ActivityShadowData.ActId, true);
					}
				}
			});

            tagGroup.gameObject.SetActive(false);*/
        }

		public override void Refresh()
		{
			base.Refresh();
			SetTag(); 
			int index = (int)this.uiParams[0];
			tagGroup.SetLightingIdx(index);
		}

		void SetTag()
		{
		/*	for (int i = 0; i < functionTypes.Length; i++)
			{
				int j = i;
				tagGroup.TagBtns[i].SetLock(GameUtils.CheckModuleIsOpen((int)functionTypes[j]),() =>
				{
					return GameUtils.CheckModuleIsOpen((int)functionTypes[j],true);
				});
			}*/
		}

		public override void InitEventListener()
		{
			base.InitEventListener();
			DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay,OnCrossDay);	
			GameEvent.GeneralContainer.AddListener<FunctionType,int>(GeneralType.MapChange,OnMapChange);

		}

		public override void RemoveEventListener()
		{
			base.RemoveEventListener();            
			DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay,OnCrossDay);
			GameEvent.GeneralContainer.RemoveListener<FunctionType,int>(GeneralType.MapChange,OnMapChange);

		}


		void OnCrossDay()
		{
			if (!gameObject.activeSelf) return;

			if (e_towerObj.gameObject.activeSelf)
			{
                e_towerObj.Refresh();
            }

            if (e_invasionObj.gameObject.activeSelf)
            {
                e_invasionObj.Refresh();
            }
		}

	 
		void OnMapChange(FunctionType func, int id)
		{
			CloseUI(true);
		}
	}
}
