using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;
namespace Slot.Game
{
	public class SoulResolvePopUI : SoulResolvePopUIBase
	{
        public CommonItemObj commonItemObj;
        private List<long> pkIds;
        private Dictionary<int,long> itemNum = new Dictionary<int, long>();
        public override void LanguageChange()
        {
            pkIds = (List<long>)this.uiParams[0];
            itemNum.Clear();
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDinoSoul_Tips14);
            // e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDinoSoul_Tips15);
            e_confirmTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfOk);
            e_cancelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCancel);
            foreach (long pkId in pkIds) 
            {
                SoulGearEntity gearEntity = DataCenter.SoulGearData.GetSoulGearEntity(pkId);
                foreach(var reward in gearEntity.Cfg.Sale)
                {
                    if (!itemNum.ContainsKey(reward.Id))
                        itemNum.Add(reward.Id, reward.Count);
                    else
                        itemNum[reward.Id] = itemNum[reward.Id] + reward.Count;
                }
            }
            foreach(int id in itemNum.Keys)
            {
                long num = itemNum[id];
                commonItemObj.SetParentUI(this);
                commonItemObj.SetData(RewardType.Item, id , num);
            }
        }

        protected override void OnConfirmBtn()
        {
            SoulGearController.Instance.SendReqDismissDinoSoul(pkIds);
            CloseUI();
        }

        protected override void OnCancelBtn()
        {

            CloseUI();
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }
    }
}
