using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using System;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
	public class ActivityCastleSearchPlayerObj : ActivityCastleSearchPlayerObjBase
	{
        private readonly string noStr = "???";

        public override void Init()
        {
            base.Init();
        }

        public override void Refresh()
        {
            RefreshTexts();
        }

        public void RefreshContent(Qd.Proto.RoleDigest roleDigest, CampDigestDetail campDigest, long score)
        {
            e_nonePlayerTxt.gameObject.SetActive(false);
            e_headIconCimg.gameObject.SetActive(true);
            string strName = roleDigest.Name;
            string strGuildName = roleDigest.GuildName;
            string strScore = GameUtils.Num2Str(score);
            string strServer = string.Format("S{0}", roleDigest.Sid);
            SetHead(roleDigest.Avatar);
            SetLevel(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, campDigest.Leader.LeaderLv));
            SetName(strName);
            SetGuildName(strGuildName);
            SetScore(strScore);
            SetServer(strServer);
        }

        public void Init(bool bSelf)
        {
            e_nonePlayerTxt.gameObject.SetActive(!bSelf);
            e_headIconCimg.gameObject.SetActive(bSelf);

            string strName = noStr;
            string strGuildName = noStr;
            string strScore = noStr;
            string strServer = noStr;
            if (bSelf)
            {
                var roleInfo = DataCenter.RoleData.CurRole;
                SetHead(roleInfo.Logo);
                SetLevel(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, DataCenter.RoleData.RoleLv));
                strName = roleInfo.Name;
                strGuildName = DataCenter.GuildData.HaveGuild ? DataCenter.GuildData.SelfGuild.Name : string.Empty;
                strScore = GameUtils.Num2Str(DataCenter.BagData.GetItemNum(ItemConst.ActCastleScore));
                strServer = string.Format("S{0}", roleInfo.Sid);
            }
            else
            {
                SetLevel(string.Empty);
            }

            // e_titleTxt.text = ConfigCenter.GetGlobalString(bSelf ? GlobalLanguageId.ConfCastleFightText24 : GlobalLanguageId.ConfCastleFightText25);

            SetName(strName);
            SetGuildName(strGuildName);
            SetScore(strScore);
            SetServer(strServer);
        }

        private void RefreshTexts()
        {
            // e_scoreTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText17);
        }

        private void SetHead(int headId)
        {
            baseUI.SetCircleImageSprite(e_headIconCimg, GameConst.IconItemPath, ConfigCenter.HeadIconCfgColl.GetDataById(headId).HeadIcon);
        }

        private void SetLevel(string strLevel)
        {
            e_playerLevelTxt.text = strLevel;
        }

        private void SetName(string name)
        {
            e_nameTxt.text = name;
        }

        private void SetServer(string server)
        {
            e_serverTxt.text = server;
        }

        private void SetGuildName(string guildName)
        {
            e_guildNameTxt.text = guildName;
        }

        private void SetScore(string score)
        {
            e_scoreTxt.text = score;
        }
    }
}
