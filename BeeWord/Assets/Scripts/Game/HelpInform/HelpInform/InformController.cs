using Slot.Config;
using SP.Framework;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public class InformController : BaseController<InformController>
    {
        [Preserve]
        public InformController() { }
        public void OpenInformUI(HelpInfoType type)
        {
            CommonTipsMsgPopUI.TipsMSgData tipsMSg = new CommonTipsMsgPopUI.TipsMSgData();
            tipsMSg.Title = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips);
            tipsMSg.Content = ConfigCenter.HelpLanguageCfgColl.GetDataById((int)type).Text;
            CommonPopUIController.Instance.OpenTipsMsg(tipsMSg);
        }
    }
}