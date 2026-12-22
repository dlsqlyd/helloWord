#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections.Generic;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using SP.Framework;
using SP.Base;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine.UI;
using System;

namespace Slot.Game
{
    public class MailContentUI : MailContentUIBase
    {
        public override bool FullScreen => false;
        private int curDataIndex;
        public RectTransform rewardScrollRtf;
        public UIPreRewardsObj uiPreRewardsObj;
        public override void Init()
        {
            base.Init();
            uiPreRewardsObj.baseUI = this;
            uiPreRewardsObj.Init();
        }

        public override void Refresh()
        {
            base.Refresh();
            curDataIndex = (int)uiParams[0];
            RefreshTexts();
            RefreshParts();
        }

        private void RefreshTexts()
        {
            e_deleteReadTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMailTips6);
            e_claimAllTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfIdleRewardText4);
            e_rewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMailTips11);
        }

        private void RefreshParts()
        {
            RefreshRightPart();
        }

        private void RefreshRightPart()
        {
            var mailData = DataCenter.MailData.GetMailDataByIndex(curDataIndex);
            if (mailData == null)
            {
                CloseUI();
                return;
            }

            RefreshReward();
            MailLanguageCfg lanConfig = null;
            int mailCfgId = mailData.CfgId;
            if (mailCfgId == 0)
            {
                string languageName = ManagerCenter.I18NMgr.CurLanguageName;
                e_contentTitleTxt.text = DataCenter.MailData.GetLanguageMail(languageName, mailData.Title);
                RefreshContent(DataCenter.MailData.GetLanguageMail(languageName, mailData.Content));
                e_authorTxt.text = string.Empty;
                return;
            }

            lanConfig = ConfigCenter.MailLanguageCfgColl.GetDataById(mailCfgId);
            if (lanConfig == null)
            {
                RELog.LogError("未处理的id:" + mailData.CfgId);
                return;
            }

            e_contentTitleTxt.text = lanConfig.Title;
            e_authorTxt.text = lanConfig.From;

            if (mailCfgId == (int)MailTypeData.ArenaDailyMailId)
            {
                RefreshContent(GameUtils.FormatString(lanConfig.Content, GetFirstParam(mailData.Args), GetSecondParam(mailData.Args)));
                var score = Convert.ToInt64(GetSecondParam(mailData.Args));
                var cfg = ArenaController.Instance.CalRank(score);
                RefreshContent(GameUtils.FormatString(lanConfig.Content, ConfigCenter.ArenaScoreLanguageCfgColl.GetDataById(cfg.Id).ArenaLv));
            }
            else if (mailCfgId == (int)MailTypeData.ArenaSeasonMailId)
            {
                RefreshContent(GameUtils.FormatString(lanConfig.Content, GetFirstParam(mailData.Args)));
            }
            else if (mailCfgId >= (int)MailTypeData.GuildJoin && mailCfgId <= (int)MailTypeData.GuildFireViceChairman)
            {
                RefreshContent(GameUtils.FormatString(lanConfig.Content, GetGuildMailContentFirstArg(mailData.Args)));
            }
            else if (mailCfgId == (int)MailTypeData.GuildBossDailyReward)
            {
                RefreshContent(GameUtils.FormatString(lanConfig.Content, GetFirstParam(mailData.Args), GetSecondParam(mailData.Args)));
            }
            else if (mailCfgId == (int)MailTypeData.GuildBossRankReward)
            {
                RefreshContent(GameUtils.FormatString(lanConfig.Content, GetFirstParam(mailData.Args), GetSecondParam(mailData.Args)));
            }
            else if (mailCfgId == (int)MailTypeData.WorldBossDailyReward)
            {
                RefreshContent(GameUtils.FormatString(lanConfig.Content, GetFirstParam(mailData.Args)));
            }
            else if (mailCfgId >= (int)MailTypeData.SendGift && mailCfgId <= (int)MailTypeData.RechargeGift)
            {
                RefreshContent(lanConfig.Content);
            }

            // old
            // else if (mailCfgId == (int)MailTypeData.SeasonEnd)
            // {
            //     JObject data = JsonConvert.DeserializeObject<JObject>(mailData.Args);
            //     int score = ((int)data["score"]);
            //     var cfg = ConfigCenter.ArenaScoreCfgColl.GetData((ArenaScoreCfg cfg) => { return (cfg.Score[0] <= score && cfg.Score[1] >= score); });
            //     string content = "";
            //     if (cfg != null)
            //     {
            //         var scoreCfg = ConfigCenter.ArenaScoreLanguageCfgColl.GetDataById(cfg.Id);
            //         if (scoreCfg != null)
            //             content = string.Format(lanConfig.Content, scoreCfg.ArenaLv);
            //     }
            //     RefreshContent(content);
            // }
            // else if (mailCfgId == (int)MailTypeData.CellBattle)
            // {
            //     JObject data = JsonConvert.DeserializeObject<JObject>(mailData.Args);
            //     long score = ((long)data["index"]);
            //     string content = string.Format(lanConfig.Content, score);
            //     RefreshContent(content);
            // }
            // else if (mailCfgId == (int)MailTypeData.GuildPVPTeamId)
            // {
            //     RefreshContent(GameUtils.FormatString(lanConfig.Content, GetFirstParam(mailData.Args), GetSecondParam(mailData.Args)));
            // }
            // else if (mailCfgId == (int)MailTypeData.GuildPVPSingleId)
            // {
            //     RefreshContent(GameUtils.FormatString(lanConfig.Content, GetFirstParam(mailData.Args)));
            // }
            // else if (mailCfgId == (int)MailTypeData.GuilBossRewardId)
            // {
            //     RefreshContent(GameUtils.FormatString(lanConfig.Content, GetFirstParam(mailData.Args), GetSecondParam(mailData.Args)));
            // }
            // else if (mailCfgId == (int)MailTypeData.ActCastleRewardId)
            // {
            //     RefreshContent(GameUtils.FormatString(lanConfig.Content, GetFirstParam(mailData.Args)));
            // }
            // else if (mailCfgId == (int)MailTypeData.TopArenaTrailDailyReward)
            // {
            //     RefreshContent(GameUtils.FormatString(lanConfig.Content, GetFirstParam(mailData.Args)));
            // }
            // else if (mailCfgId == (int)MailTypeData.TopArenaSeasonReward)
            // {
            //     RefreshContent(GameUtils.FormatString(lanConfig.Content, GetFirstParam(mailData.Args)));
            // }
            // else if (mailCfgId == (int)MailTypeData.TopArenaEnterGroup)
            // {
            //     RefreshContent(GameUtils.FormatString(lanConfig.Content, GetFirstParam(mailData.Args)));
            // }
            // else if (mailCfgId == (int)MailTypeData.TopArenaRankGroup)
            // {
            //     RefreshContent(GameUtils.FormatString(lanConfig.Content, GetFirstParam(mailData.Args), GetSecondParam(mailData.Args)));
            // }
            // else if (mailCfgId == (int)MailTypeData.ActTurkeyKillBoss)
            // {
            //     RefreshContent(GameUtils.FormatString(lanConfig.Content, GetFirstParam(mailData.Args)));
            // }
            // else if (mailCfgId == (int)MailTypeData.ActTurkeyRank)
            // {
            //     RefreshContent(GameUtils.FormatString(lanConfig.Content, GetFirstParam(mailData.Args)));
            // }
            // else
            // {
            //     RefreshContent(lanConfig.Content);
            // }
        }

        private void RefreshContent(string str)
        {
            str = str.Replace("\\n", "\n");
            e_contentTxt.text = str;
        }

        private string GetGuildMailContentSecondArg(string argsStr)
        {
            string[] sArray = argsStr.Split(new string[] { ":", ",", "}" }, StringSplitOptions.RemoveEmptyEntries);
            if (sArray.Length <= 3)
                return "";
            return sArray[3];
        }

        private string GetFirstParam(string argsStr)
        {
            string[] sArray = argsStr.Split(new string[] { ":", ",", "}" }, StringSplitOptions.RemoveEmptyEntries);
            if (sArray.Length <= 1)
                return "";
            return sArray[1];
        }

        private string GetSecondParam(string argsStr)
        {
            string[] sArray = argsStr.Split(new string[] { ":", ",", "}" }, StringSplitOptions.RemoveEmptyEntries);
            if (sArray.Length <= 3)
                return "";
            return sArray[3];
        }

        private string GetGuildMailContentFirstArg(string argsStr)
        {
            string[] sArray = argsStr.Split(new string[] { ":", ",", "}" }, StringSplitOptions.RemoveEmptyEntries);
            if (sArray.Length <= 1)
                return "";
            return sArray[1];
        }

        private void RefreshReward()
        {
            var curMailData = DataCenter.MailData.GetMailDataByIndex(curDataIndex);
            var rewards = DataCenter.MailData.GetMailReward((int)curMailData.Id);
            if (rewards != null && rewards.Count > 0)
            {
                int count = rewards.Count;
                e_rewardNodeGo.SetActive(true);
                uiPreRewardsObj.RefreshRewards(rewards,center: true);
                // e_rewardScroll.RefillCells(count, 0);
                // if (count <= 4)
                // {
                //     rewardScrollRtf.sizeDelta =
                //         new Vector2(180 * count + 14 * (count - 1), rewardScrollRtf.sizeDelta.y);
                //     e_rewardScroll.GetComponent<ScrollRect>().enabled = false;
                // }
                // else
                // {
                //     rewardScrollRtf.sizeDelta = new Vector2(760, rewardScrollRtf.sizeDelta.y);
                //     e_rewardScroll.GetComponent<ScrollRect>().enabled = true;
                // }

                e_infoRtf.sizeDelta = new Vector2(e_infoRtf.sizeDelta.x, 360);
                e_claimAllBtn.gameObject.SetActive(curMailData.RewardFlag == 0);
                e_deleteReadBtn.gameObject.SetActive(curMailData.RewardFlag == 1);
            }
            else
            {
                e_rewardNodeGo.SetActive(false);
                e_infoRtf.sizeDelta = new Vector2(e_infoRtf.sizeDelta.x, 596);
                e_deleteReadBtn.gameObject.SetActive(true);
                e_claimAllBtn.gameObject.SetActive(false);
            }
        }

        // protected override void OnRewardScrollInit(BaseCell baseCell)
        // {
        //     var rewardCell = baseCell as RewardCell;
        //     rewardCell.SetParentUI(this);
        //     rewardCell.InitShowTipsClickListener();
        // }
        //
        // protected override void OnRewardScrollRefresh(int idx, BaseCell baseCell)
        // {
        //     var rewardCell = baseCell as RewardCell;
        //     var curMailData = DataCenter.MailData.GetMailDataByIndex(curDataIndex);
        //     var rewards = DataCenter.MailData.GetMailReward((int)curMailData.Id);
        //     var reward = rewards[idx];
        //     bool selectedFlag = curMailData.RewardFlag == 1;
        //     var rewardData = new RewardData(reward.Type, reward.Id, reward.Count);
        //
        //     // if (reward.Type == (int)RewardType.Sprit)
        //     // {
        //     //     if (reward.Pet_Ext == null) rewardData.Level = 1;
        //     //     else rewardData.Level = DataCenter.PetData.GetLevelByExp(reward.Id, reward.Pet_Ext.Exp);
        //     // }
        //
        //     // bool bShowLevel = reward.Type != (int)RewardType.Constellation;
        //     // bool bShowNum = reward.Type != (int)RewardType.Sprit && reward.Type != (int)RewardType.Artifact;
        //     rewardCell.Refresh(rewardData, selectedFlag);
        // }

        protected override void OnClaimAllBtn()
        {
            var mailData = DataCenter.MailData.GetMailDataByIndex(curDataIndex);
            if (mailData != null)
            {
                var rewards = DataCenter.MailData.GetMailReward(mailData.Id);
                if (rewards.Count > 0)
                {
                    List<RewardData> tempRewards = new List<RewardData>();
                    foreach (var reward in rewards)
                    {
                        RewardData rewardData = new RewardData(reward.Type, reward.Id, reward.Count);
                        tempRewards.Add(rewardData);
                    }
                    if (!GameUtils.CanGetReward(tempRewards))
                        return;
                }

                var mailList = new List<int>();
                mailList.Add(mailData.Id);
                MailController.Instance.SendMailReward(mailList);
            }
        }

        protected override void OnDeleteReadBtn()
        {
            var mailData = DataCenter.MailData.GetMailDataByIndex(curDataIndex);
            if (mailData != null)
            {
                var mailList = new List<int>();
                mailList.Add(mailData.Id);
                MailController.Instance.SendMailDel(mailList);
            }
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMailRead, HandleMailRead);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMailReward, HandleMailReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspMailDel, HandleMailDel);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspNewMail, HandleNewMail);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMailRead, HandleMailRead);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMailReward, HandleMailReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspMailDel, HandleMailDel);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspNewMail, HandleNewMail);
        }

        private void HandleMailRead(IMessage message)
        {
            var data = message as RspMailRead;

            if (data.Status == 0)
            {
            }
            else
            {
                GameUtils.ShowServerCode(RspGameMsg.RspMailRead, data.Status);
            }
        }

        private void HandleMailReward(IMessage message)
        {
            var data = message as RspMailReward;

            if (data.Status == 0)
            {
                RefreshParts();
            }
        }

        private void HandleMailDel(IMessage message)
        {
            var data = message as RspMailDel;

            if (data.Status == 0)
            {
                RefreshParts();
            }
            else
            {
                GameUtils.ShowServerCode(RspGameMsg.RspMailReward, data.Status);
            }
        }

        private void HandleNewMail(IMessage message)
        {
            var data = message as RspNewMail;
            RefreshParts();
        }
    }
}

#endif  // [disabled]
