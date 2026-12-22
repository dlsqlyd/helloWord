#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System.Collections.Generic;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;
using SP.Base;

namespace Slot.Game
{
	public class GuildPVPShopUI : GuildPVPShopUIBase
	{
		private List<PackageCfg> CfgList;
		public override void Init()
		{
			base.Init();
			CfgList = ConfigCenter.PackageCfgColl.GetDataByRule((int)PackageRuleType.GuildPVPGift);
			CfgList.Sort((a, b) => a.Id.CompareTo(b.Id));
		}

		public override void Refresh()
		{
			e_viewScroll.RefillCells(CfgList.Count);
			RefreshTime();
			//GameUtils.SetLanImage(this, e_titleImg, "guild_pvp");
		}

        private void RefreshTime()
        {
            string time = $"<color={GameConst.Green2Golor}>{GameUtils.FormatTime(DataCenter.DayTimeData.crossDayRefreshCd)}</color>";
            // string strTime = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText12, time);
            // e_timeTxt.text = strTime;
        }

		protected override void OnBackBtn()
		{
			CloseUI();
		}

		protected override void OnViewScrollInit(BaseCell baseCell)
		{
			var cell = baseCell as GuildPVPShopUIRewardCell;
            cell.Init();
            cell.SetParentUI(this);
		}

		protected override void OnViewScrollRefresh(int idx, BaseCell baseCell)
		{
			var cell = baseCell as GuildPVPShopUIRewardCell;
            cell.Refresh(CfgList[idx], this);
		}

		public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
            GameEvent.PayContainer.AddListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
         /*   GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildWarDrawPackage, HandleRspGuildWarDrawPackage);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildWarSync, HandleGuildWarSync);*/
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
            GameEvent.PayContainer.RemoveListener<int, Rewards>(PayEventType.PayReward, HandlePayReward);
         /*   GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildWarDrawPackage, HandleRspGuildWarDrawPackage);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildWarSync, HandleGuildWarSync);*/
        }

        private void HandleTimeTick()
        {
            RefreshTime();
        }

        private void HandlePayReward(int id, Rewards reward)
        {
            var packageCfgList = ConfigCenter.PackageCfgColl.GetDataByRechargeId(id);
            if (DataUtils.IsNull(packageCfgList))
            {
                return;
            }

            var packageCfg = packageCfgList[0];
            if (packageCfg.Rule == (int)PackageRuleType.GuildPVPGift)
            {
                e_viewScroll.RefreshAll();
                GameUtils.ShowServerRewards(reward);
            }
        }

        private void HandleRspGuildWarDrawPackage(IMessage message)
        {
          /*  var data = message as RspGuildWarDrawPackage;
            if (data.Status != 0) return;
            e_viewScroll.RefreshAll();
            GameUtils.ShowServerRewards(data.Rewards);*/
        }

        private void HandleGuildWarSync(IMessage message)
        {
           /* var data = message as RspGuildWarSync;
            if (data.Status != 0) return;
            e_viewScroll.RefreshAll();*/
        }
	}
}

#endif  // [disabled]
