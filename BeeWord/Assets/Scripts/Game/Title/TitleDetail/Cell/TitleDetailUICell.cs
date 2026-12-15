using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;

namespace Slot.Game
{
    public class TitleDetailUICell : TitleDetailUICellBase
    {
        public CommonAttrItem4Obj AttrObj;
        public override void Init()
        {
            base.Init();
            AttrObj.SetBaseUI(baseUI);
            AttrObj.Init();
        }

        public void Refresh(Attribute attr)
        {
            bool showBg = dataIndex % 2 == 0;
            AttrObj.Refresh(attr.Id, attr.Count, showBg);
        }
    }
}
