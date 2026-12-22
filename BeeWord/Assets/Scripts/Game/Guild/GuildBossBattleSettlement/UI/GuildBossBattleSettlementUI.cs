#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using System.Collections.Generic;
using Slot.Config;

namespace Slot.Game
{
	public class GuildBossBattleSettlementUI : GuildBossBattleSettlementUIBase
	{
        public CommonRewardsObj RewardsObj;

        public override void Init()
        {
            base.Init();
            RewardsObj.SetBaseUI(this);
            RewardsObj.Init();
        }

        public override void Refresh()
        {
            bool isWin = (bool)uiParams[0];
            var rewards = (List<RewardData>)uiParams[1];
            long dmg = (long)uiParams[2];

            RewardsObj.RefreshRewards(rewards);
            e_thisTimeDmgNumTxt.text = GameUtils.Num2Str(dmg);
            e_newRecordDmgTxt.gameObject.SetActive(DataCenter.GuildData.IsNewHighDmg);
        }

        public override void LanguageChange()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips20);
            e_thisTimeDmgTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips19);
            e_newRecordDmgTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips18);
            e_rewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText30);
            e_tipsTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIAdventureText37);
        }

        protected override void OnCloseBtn()
        {
            BattleController.Instance.GotoMainBattle(FunctionType.Guild, false, ()=>
            {
                GuildController.Instance.SendGuildSync(true, ()=>
                {
                    GuildController.Instance.OpenGuildBossUI();
                });
            }, (int)GuildMainTabType.Boss);
        }
    }
}

#endif  // [disabled]
