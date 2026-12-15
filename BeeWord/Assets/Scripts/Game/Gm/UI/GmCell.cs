using SP.Framework;
using TMPro;
using Slot.Data;
using Qd.Proto;

namespace Slot.Game
{
    public class GmCell : BaseCell
    {
        public UIClickEvent btn;
        public TextMeshProUGUI nameText;

        private Gm gm;

        public void Refresh()
        {
            gm = DataCenter.GmData.gmList[dataIndex];
            nameText.text = gm.gmName;
        }
    }
}