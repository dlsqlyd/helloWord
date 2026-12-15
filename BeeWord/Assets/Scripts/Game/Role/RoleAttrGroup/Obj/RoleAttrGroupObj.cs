using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System.Collections.Generic;

namespace Slot.Game
{
	public class RoleAttrGroupObj : RoleAttrGroupObjBase
	{
        public List<CommonAttrRoleUIItemObj> AttrObjs;
        public override void Init()
        {
            base.Init();
            for (int i = 0; i < AttrObjs.Count; i++)
            {
                var obj = AttrObjs[i];
                obj.Init();
                obj.SetBaseUI(baseUI);
            }
        }

        public override void Refresh()
        {

        }

        public override void RefreshContent()
        {
            for (int i = 0; i < AttrObjs.Count; i++)
            {
                var obj = AttrObjs[i];
                obj.Refresh();
            }
        }

    }
}
