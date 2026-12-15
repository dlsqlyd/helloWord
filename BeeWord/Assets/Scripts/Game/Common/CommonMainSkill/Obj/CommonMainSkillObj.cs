using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class CommonMainSkillObj : CommonMainSkillObjBase
	{
        public override void Init()
        {
            base.Init();
			e_commonCdImg.gameObject.SetActive(false);
        }
    }
}
