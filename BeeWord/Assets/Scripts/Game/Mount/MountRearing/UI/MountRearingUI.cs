using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using System.Linq;
namespace Slot.Game
{
	public class MountRearingUI : MountRearingUIBase
	{
        public TagGroup tagGroup;
        public MountSpineObj mountSpine;
        public override void Init()
        {
            base.Init();
        }
        public override void Refresh()
        {
            tagGroup.SetLightingIdx(0);
            MountEntity mount = (MountEntity)this.uiParams[0];
            mountSpine.SetData(mount);
            tagGroup.SetClickCallback((int index) => 
            {
                if(index == 0)
                    mountSpine.SetData(mount);
                mountSpine.SetLvShow(index == 0);
            });
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}
