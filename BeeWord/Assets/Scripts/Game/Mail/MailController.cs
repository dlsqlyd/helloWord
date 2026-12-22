#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections.Generic;
using BGame.Battle;
using Google.Protobuf;
using Qd.Proto;
using Slot.Data;
using SP.Framework;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public enum MailTypeData
    {
        // new
        SendGift = 1, //福利派送
        UpdateGift = 2, //更新补偿
        System = 3, //官方社区
        RechargeGift = 4, //充值补单
        ArenaDailyMailId = 6, // 竞技场每日奖励邮件
        ArenaSeasonMailId = 7, // 竞技场赛季奖励邮件
        GuildJoin = 8, // 加入公会邮件
        GuildQuit = 9, // 退出公会邮件
        GuildKickOut = 10, // 被踢出公会邮件
        GuildViceChairman = 11, // 成为副会长邮件
        GuildChairman = 12, // 成为会长邮件
        GuildFireViceChairman = 13, // 副会长被撤职邮件
        GuildBossDailyReward = 14, // 公会boss战每日奖励邮件
        GuildBossRankReward = 15, // 公会boss排名奖励
        WorldBossDailyReward = 29, // 世界boss每日奖励邮件

        // old
        // Season = 5, //赛季邮件
        // SeasonEnd = 6, //赛季邮件
        // CellBattle = 7, // 细胞战争
        // GuildPVPTeamId = 14, // 公会乱斗公会奖励邮件
        // GuildPVPSingleId = 15, // 公会乱斗个人奖励邮件
        // GuilBossRewardId = 16, // 公会Boss击败邮件
        // ActCastleRewardId = 19, // 古堡争夺战邮件
        // TopArenaTrailDailyReward = 20, // 巅峰竞技场选拔赛每日奖励邮件
        // TopArenaSeasonReward = 21, // 巅峰竞技场赛季奖励邮件
        // TopArenaEnterGroup = 22, // 巅峰竞技场晋级小组赛邮件
        // TopArenaRankGroup = 23, // 巅峰竞技场获得x强邮件
        // TopArenaEnterChampion = 24, // 巅峰竞技场晋级冠亚军邮件
        // TopArenaChampionGroup = 25, // 巅峰竞技场夺冠邮件
        // TopArenaClose = 26, // 巅峰竞技场关闭邮件
        // ActTurkeyKillBoss = 27, // 感恩节活动boss击败奖励邮件
        // ActTurkeyRank = 28, // 感恩节活动排名奖励邮件
    }

    public class MailController : BaseController<MailController>
    {
        [Preserve]
        public MailController() { }
        public const string MailUIPath = "prefabs/ui/mail/mail_ui.prefab";
        public const string MailContentUIPath = "prefabs/ui/mail/mail_content_ui.prefab";
        public void OpenMailUI()
        {
            DataCenter.MailData.MailDataSort();
            ManagerCenter.UiMgr.OpenUI<MailUI>(MailUIPath);
        }

        public void OpenMailContentUI(int index)
        {
            ManagerCenter.UiMgr.OpenUI<MailContentUI>(MailContentUIPath, index);
        }


        public void SendMailSync()
        { 
            var data = new ReqMailSync();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqMailSync, data);
        }

        public void SendMailRead(int mailId)
        {
            var data = new ReqMailRead();
            data.MailId = mailId;
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqMailRead, data);
        }

        public void SendMailReward(List<int> mailIds)
        {
            var data = new ReqMailReward();
            for (int i = 0; i < mailIds.Count; i++)
            {
                data.MailIds.Add(mailIds[i]);
            }

            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqMailReward, data);
        }

        public void SendMailDel(List<int> mailIds)
        {
            var data = new ReqMailDel();
            for (int i = 0; i < mailIds.Count; i++)
            {
                data.MailIds.Add(mailIds[i]);
            }

            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqMailDel, data);
        }

        public bool IsMailUIOpen()
        {
            if (ManagerCenter.UiMgr.GetUI(MailUIPath))
            {
                return true;
            }

            return false;
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspNewSysMail, HandleNewSysMail);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMailSync, HandleRspMailSync);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspNewSysMail, HandleNewSysMail);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMailSync, HandleRspMailSync);
        }

        private void HandleRspMailSync(IMessage message)
        {
            var data = message as RspMailSync;
            if (data.Rewards != null)
            {
                GameUtils.ShowServerRewards(data.Rewards);
            }
        }

        private void HandleNewSysMail(IMessage message)
        { 
            var data = message as RspNewSysMail;
            var content = new ReqMailSync();
            ManagerCenter.NetMgr.Send(ReqGameMsg.ReqMailSync, content);
        }
    }
}
#endif  // [disabled]
