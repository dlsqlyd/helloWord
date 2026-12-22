#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections.Generic;
using Google.Protobuf;
using Slot.Config;
using Slot.Data;
using Qd.Proto;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class GuildBuildUI : GuildBuildUIBase
    {
        public override bool FullScreen => false;

        public CommonRes2Obj CostObj;

        private GuildDataHub data => DataCenter.GuildData;
        private GuildEntity guild => DataCenter.GuildData.SelfGuild;
        private const int guild_bonfire_cost = 57;

        public override void Init()
        {
            base.Init();
            e_rewardGo.GetComponent<UIPreRewardsObj>().Init();
            CostObj.SetBaseUI(this);
            CostObj.Init();
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnBuildBtn()
        {
            if (DataCenter.BagData.GetItemNum(ItemConst.DiamondId) < ConfigCenter.ConstCfgColl.GetDataById(guild_bonfire_cost).Value)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfServerCode48));
                return;
            }

            //GuildController.Instance.SendGuildCheckIn(1);
        }

        protected override void OnFreeBuildBtn()
        {
            //if (DataCenter.MonthCardData.AdCardIsBuy)
            //{
            //    GuildController.Instance.SendGuildCheckIn(2);
            //}
            //else
            //{
            //    AdsController.Instance.ShowRewardAds("guild_bonfire_ad", () => { GuildController.Instance.SendGuildCheckIn(2); });
            //}
        }

        public override void Refresh()
        {
            RefreshLanguage();
            RefreshReward();
            RefreshCost();
        }

        public void RefreshLanguage()
        {
            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS4);
            // e_rewardTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS59);
            // e_freeBuildTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS61);
            // e_buildTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS60);
            // e_tipTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS74);
        }

        public void RefreshReward()
        {
           /* var cfg = ConfigCenter.GuildExpCfgColl.GetDataById(guild.Lv);
            List<RewardData> list = new List<RewardData>();
            foreach (var item in cfg.Reward)
            {
                list.Add(new RewardData((RewardType)item.Type, item.Id, (int)item.Count));
            }

            list.Add(new RewardData(RewardType.Item, ItemConst.GuildContribId, cfg.Rewardmember));
            list.Add(new RewardData(RewardType.Item, ItemConst.GuildExpId, cfg.GuildExp));
            e_rewardGo.GetComponent<UIPreRewardsObj>().RefreshRewards(list);*/
        }

        private void RefreshCost()
        {
            var cost = ConfigCenter.ConstCfgColl.GetDataById(guild_bonfire_cost).Value;
            CostObj.SetData(ItemConst.DiamondId, cost);
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildCheckIn, HandleRspCheckIn);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildCheckIn, HandleRspCheckIn);
        }

        private void HandleRspCheckIn(IMessage message)
        {
            var data = message as RspGuildCheckIn;
            if (data.Status != 0)
            {
                return;
            }

            CloseUI();
        }
    }
}
#endif  // [disabled]
