using UnityEngine;
using SP.Framework;
using TMPro;
using UnityEngine.UI;
using Slot.Config;
using Slot.Data;
using Qd.Proto;
using Google.Protobuf;
using System;

namespace Slot.Game {

    public class RankCell : BaseCell {
        public UIClickEvent headBtn;
        public CircleImage headImg;
        public Image rankImg;
        public TextMeshProUGUI rankNumTxt;
        public TextMeshProUGUI nameTxt;
        public TextMeshProUGUI levelTxt;
        public TextMeshProUGUI rankTxt;
        public TextMeshProUGUI scoreTxt;
        public TextMeshProUGUI titleTxt;
        public TextMeshProUGUI serverTxt;
        public TextMeshProUGUI guildTxt;
        public UIClickEvent ImgBtn;

        private int roleId;

        private Action btnCallBack;

        public void Init() {
            headBtn.AddClickListener(OnHeadBtn);
            ImgBtn.AddClickListener(OnClickImgBtn);
        }

        private void OnHeadBtn() {
            GameUtils.OpenPlayerSimpleInfo(roleId);
        }

        private void OnClickImgBtn()
        {
            btnCallBack?.Invoke();
        }

        public void SetImgBtnCallBack(Action callback)
        {
            btnCallBack = callback;
        }

        public void Refresh(NormalRankInfo roleInfo) {

            guildTxt.text = null;
            serverTxt.text = null;
            scoreTxt.text = null;

            roleId = roleInfo.RoleDigest.RoleId;
            GameUtils.SetRank(baseUI, roleInfo.Score, rankImg, rankTxt);
            GameUtils.SetRankNum(baseUI, roleInfo.Index, null, rankNumTxt, null);
            GameUtils.SetPlayerInfo(baseUI, roleInfo.RoleDigest, headImg, nameTxt, levelTxt);
            scoreTxt.text = roleInfo.Score.ToString();
            guildTxt.text = roleInfo.RoleDigest.GuildName;
            GameUtils.SetTitle(baseUI, roleInfo.RoleDigest.Title, titleTxt);
            DataCenter.PlayerInfoData.Add(new PlayerInfoEntity(roleInfo.RoleDigest, roleInfo.Score));
        }

        public void RefreshInvasion(NormalRankInfo roleInfo)
        {
            guildTxt.text = null;
            serverTxt.text = null;
            scoreTxt.text = null;

            roleId = roleInfo.RoleDigest.RoleId;
            // rankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText9);

            scoreTxt.text = GameUtils.Num2Str(roleInfo.Score);
            GameUtils.SetRankNum(baseUI, roleInfo.Index, null, rankNumTxt, null);
            GameUtils.SetPlayerInfo(baseUI, roleInfo.RoleDigest, headImg, nameTxt, levelTxt);

            GameUtils.SetTitle(baseUI, roleInfo.RoleDigest.Title, titleTxt);
            DataCenter.PlayerInfoData.Add(new PlayerInfoEntity(roleInfo.RoleDigest, roleInfo.Score));
        }

        public void RefreshActCastle(NormalRankInfo roleInfo)
        {
            guildTxt.text = null;
            serverTxt.text = null;
            scoreTxt.text = null;
            roleId = roleInfo.RoleDigest.RoleId;
            scoreTxt.text = GameUtils.Num2Str(roleInfo.Score);
            serverTxt.text = $"S{roleInfo.RoleDigest.Sid}";
            GameUtils.SetRankNum(baseUI, roleInfo.Index, null, rankNumTxt, null);
            GameUtils.SetPlayerInfo(baseUI, roleInfo.RoleDigest, headImg, nameTxt, levelTxt);

            GameUtils.SetTitle(baseUI, roleInfo.RoleDigest.Title, titleTxt);
            DataCenter.PlayerInfoData.Add(new PlayerInfoEntity(roleInfo.RoleDigest, roleInfo.Score));
        }

        public void RefreshActTurkey(NormalRankInfo roleInfo)
        {
            guildTxt.text = null;
            serverTxt.text = null;
            scoreTxt.text = null;
            rankTxt.text = null;
            roleId = roleInfo.RoleDigest.RoleId;
            scoreTxt.text = GameUtils.Num2Str(roleInfo.Score);
            serverTxt.text = $"S{roleInfo.RoleDigest.Sid}";
            // rankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDamageTotal);
            GameUtils.SetRankNum(baseUI, roleInfo.Index, null, rankNumTxt, null);
            GameUtils.SetPlayerInfo(baseUI, roleInfo.RoleDigest, headImg, nameTxt, levelTxt);

            GameUtils.SetTitle(baseUI, roleInfo.RoleDigest.Title, titleTxt);
            DataCenter.PlayerInfoData.Add(new PlayerInfoEntity(roleInfo.RoleDigest, roleInfo.Score));
        }

        public void RefreshTopArenaHallRank(NormalRankInfo roleInfo)
        {
            guildTxt.text = null;
            serverTxt.text = null;
            scoreTxt.text = null;
            roleId = roleInfo.RoleDigest.RoleId;
            scoreTxt.text = GameUtils.Num2Str(roleInfo.Score);
            guildTxt.text = roleInfo.RoleDigest.GuildName;
            serverTxt.text = $"S{roleInfo.RoleDigest.Sid}";
            GameUtils.SetRankNum(baseUI, roleInfo.Index, null, rankNumTxt, null);
            GameUtils.SetPlayerInfo(baseUI, roleInfo.RoleDigest, headImg, nameTxt, levelTxt);
            GameUtils.SetTitle(baseUI, roleInfo.RoleDigest.Title, titleTxt);
            DataCenter.PlayerInfoData.Add(new PlayerInfoEntity(roleInfo.RoleDigest, roleInfo.Score));
        }

        public void RefreshShadow(NormalRankInfo roleInfo)
        {
            guildTxt.text = null;
            serverTxt.text = null;
            scoreTxt.text = null;

            roleId = roleInfo.RoleDigest.RoleId;
            // rankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips73);
            // scoreTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBattlePass7, roleInfo.Score);
            GameUtils.SetRankNum(baseUI, roleInfo.Index, null, rankNumTxt, null);
            GameUtils.SetPlayerInfo(baseUI, roleInfo.RoleDigest, headImg, nameTxt, levelTxt);
            guildTxt.text = roleInfo.RoleDigest.GuildName;
            GameUtils.SetTitle(baseUI, roleInfo.RoleDigest.Title, titleTxt);
            DataCenter.PlayerInfoData.Add(new PlayerInfoEntity(roleInfo.RoleDigest, roleInfo.Score));
        }

        public void RefreshGuildBossRoleRank(GuildBossRankRoleScore roleInfo)
        {
            guildTxt.text = null;
            serverTxt.text = null;
            scoreTxt.text = null;

            roleId = roleInfo.RoleDigest.RoleId;
            // rankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText9);
            scoreTxt.text = GameUtils.Num2Str(roleInfo.Score);
            guildTxt.text = roleInfo.RoleDigest.GuildName;
            GameUtils.SetRankNum(baseUI, roleInfo.Index, null, rankNumTxt, null);
            GameUtils.SetPlayerInfo(baseUI, roleInfo.RoleDigest, headImg, nameTxt, levelTxt);

            GameUtils.SetTitle(baseUI, roleInfo.RoleDigest.Title, titleTxt);
            DataCenter.PlayerInfoData.Add(new PlayerInfoEntity(roleInfo.RoleDigest, roleInfo.Score));
        }

        public void RefreshMainBossRank(NormalRankInfo roleInfo)
        {
            guildTxt.text = null;
            serverTxt.text = null;
            scoreTxt.text = null;

            roleId = roleInfo.RoleDigest.RoleId;
            // rankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon7);
            scoreTxt.text = GameUtils.GetChapter((int)roleInfo.Score);
            guildTxt.text = roleInfo.RoleDigest.GuildName;
            GameUtils.SetRankNum(baseUI, roleInfo.Index, null, rankNumTxt, null);
            GameUtils.SetPlayerInfo(baseUI, roleInfo.RoleDigest, headImg, nameTxt, levelTxt);

            titleTxt.text = null;
            GameUtils.SetTitle(baseUI, roleInfo.RoleDigest.Title, titleTxt);
            DataCenter.PlayerInfoData.Add(new PlayerInfoEntity(roleInfo.RoleDigest, roleInfo.Score));
        }

        public void Refresh(ElementRankScore roleInfo) {
            roleId = roleInfo.RoleDigest.RoleId;
            rankImg.gameObject.SetActive(false);
            // rankTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTowerFloor), roleInfo.TowerLv);
            GameUtils.SetRankNum(baseUI, roleInfo.Index, null, rankNumTxt, null);
            GameUtils.SetPlayerInfo(baseUI, roleInfo.RoleDigest, headImg, nameTxt, levelTxt);
            // scoreTxt.text = roleInfo.TowerLv.ToString();
            scoreTxt.gameObject.SetActive(false);
            guildTxt.text = roleInfo.RoleDigest.GuildName;
            GameUtils.SetTitle(baseUI, roleInfo.RoleDigest.Title, titleTxt);
            DataCenter.PlayerInfoData.Add(new PlayerInfoEntity(roleInfo.RoleDigest, roleInfo.TowerLv));
        }

        public void RefreshSelfTowerRank(RankSelfInfo selfInfo) {
            guildTxt.text = null;
            serverTxt.text = null;
            scoreTxt.text = null;

            roleId = DataCenter.RoleData.CurRole.Id;
            rankImg.gameObject.SetActive(false);
            rankTxt.gameObject.SetActive(true);
            levelTxt.text = DataCenter.RoleData.RoleLv.ToString();
            nameTxt.text = DataCenter.RoleData.CurRole.Name;
            guildTxt.text = DataCenter.GuildData.SelfGuild?.Name ?? string.Empty;
            GameUtils.SetTitle(baseUI, DataCenter.TitleData.CurTitle, titleTxt);
            // rankTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTowerFloor), selfInfo.Score);
            baseUI.SetCircleImageSprite(headImg, GameConst.IconItemPath, ConfigCenter.HeadIconCfgColl.GetDataById(DataCenter.RoleData.CurRole.Logo).HeadIcon);

            GameUtils.SetRankNum(baseUI, selfInfo.Index, null, rankNumTxt, null);
        }

        public void RefreshSelfInvasionRank(RankSelfInfo selfInfo)
        {
            guildTxt.text = null;
            serverTxt.text = null;
            scoreTxt.text = null;

            roleId = DataCenter.RoleData.CurRole.Id;
            rankImg.gameObject.SetActive(false);
            rankTxt.gameObject.SetActive(true);
            levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, DataCenter.RoleData.RoleLv);
            nameTxt.text = DataCenter.RoleData.CurRole.Name;
            GameUtils.SetTitle(baseUI, DataCenter.TitleData.CurTitle, titleTxt);
            // rankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText9);
            baseUI.SetCircleImageSprite(headImg, GameConst.IconItemPath, ConfigCenter.HeadIconCfgColl.GetDataById(DataCenter.RoleData.CurRole.Logo).HeadIcon);
            scoreTxt.text = GameUtils.Num2Str(selfInfo.Score);
            guildTxt.text = DataCenter.GuildData.SelfGuild?.Name ?? string.Empty;
            rankNumTxt.text = selfInfo.Index == 0 ? ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter4) : selfInfo.Index.ToString();
        }

        public void RefreshSelfActCastleRank(RankSelfInfo selfInfo)
        {
            guildTxt.text = null;
            serverTxt.text = null;
            scoreTxt.text = null;

            roleId = DataCenter.RoleData.CurRole.Id;
            levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, DataCenter.RoleData.RoleLv);
            nameTxt.text = DataCenter.RoleData.CurRole.Name;
            GameUtils.SetTitle(baseUI, DataCenter.TitleData.CurTitle, titleTxt);
            rankTxt.text = null;
            baseUI.SetCircleImageSprite(headImg, GameConst.IconItemPath, ConfigCenter.HeadIconCfgColl.GetDataById(DataCenter.RoleData.CurRole.Logo).HeadIcon);
            scoreTxt.text = GameUtils.Num2Str(selfInfo.Score);
            serverTxt.text = $"S{DataCenter.RoleData.CurRole.Sid}";
            rankNumTxt.text = selfInfo.Index == 0 ? ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter4) : selfInfo.Index.ToString();
        }

        public void RefreshSelfActTurkeyRank(RankSelfInfo selfInfo)
        {
            guildTxt.text = null;
            serverTxt.text = null;
            scoreTxt.text = null;
            rankTxt.text = null;

            roleId = DataCenter.RoleData.CurRole.Id;
            levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, DataCenter.RoleData.RoleLv);
            nameTxt.text = DataCenter.RoleData.CurRole.Name;
            GameUtils.SetTitle(baseUI, DataCenter.TitleData.CurTitle, titleTxt);
            baseUI.SetCircleImageSprite(headImg, GameConst.IconItemPath, ConfigCenter.HeadIconCfgColl.GetDataById(DataCenter.RoleData.CurRole.Logo).HeadIcon);
            scoreTxt.text = GameUtils.Num2Str(selfInfo.Score);
            serverTxt.text = $"S{DataCenter.RoleData.CurRole.Sid}";
            rankNumTxt.text = selfInfo.Index == 0 ? ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter4) : selfInfo.Index.ToString();
            // rankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfDamageTotal);
        }


        public void RefreshSelfShadowRank(RankSelfInfo selfInfo)
        {
            guildTxt.text = null;
            serverTxt.text = null;
            scoreTxt.text = null;

            roleId = DataCenter.RoleData.CurRole.Id;
            rankImg.gameObject.SetActive(false);
            rankTxt.gameObject.SetActive(true);
            scoreTxt.gameObject.SetActive(true);
            levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, DataCenter.RoleData.RoleLv);
            nameTxt.text = DataCenter.RoleData.CurRole.Name;
            GameUtils.SetTitle(baseUI, DataCenter.TitleData.CurTitle, titleTxt);
            // rankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivityShadow_Tips73);
            baseUI.SetCircleImageSprite(headImg, GameConst.IconItemPath, ConfigCenter.HeadIconCfgColl.GetDataById(DataCenter.RoleData.CurRole.Logo).HeadIcon);
            // scoreTxt.text =  ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBattlePass7, selfInfo.Score);
            //serverTxt.text = $"S{DataCenter.RoleData.CurRole.Sid}";
            rankNumTxt.text = selfInfo.Index == 0 ? ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter4) : selfInfo.Index.ToString();
            guildTxt.text = DataCenter.GuildData.SelfGuild?.Name ?? string.Empty;
        }

        public void RefreshSelfTopArenaHallRank(RankSelfInfo selfInfo)
        {
            guildTxt.text = null;
            serverTxt.text = null;
            scoreTxt.text = null;

            roleId = DataCenter.RoleData.CurRole.Id;
            levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, DataCenter.RoleData.RoleLv);
            nameTxt.text = DataCenter.RoleData.CurRole.Name;
            GameUtils.SetTitle(baseUI, DataCenter.TitleData.CurTitle, titleTxt);
            rankTxt.text = null;
            serverTxt.text = $"S{DataCenter.RoleData.CurRole.Sid}";
            baseUI.SetCircleImageSprite(headImg, GameConst.IconItemPath, ConfigCenter.HeadIconCfgColl.GetDataById(DataCenter.RoleData.CurRole.Logo).HeadIcon);
            scoreTxt.text = GameUtils.Num2Str(selfInfo.Score);
            guildTxt.text = DataCenter.GuildData.SelfGuild?.Name ?? string.Empty;
            rankNumTxt.text = selfInfo.Index == 0 ? ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter4) : selfInfo.Index.ToString();
        }


        public void RefreshBossRoleRank(RankSelfInfo selfInfo)
        {
            guildTxt.text = null;
            serverTxt.text = null;
            scoreTxt.text = null;

            roleId = DataCenter.RoleData.CurRole.Id;
            rankImg.gameObject.SetActive(false);
            rankTxt.gameObject.SetActive(true);
            scoreTxt.gameObject.SetActive(true);
            levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, DataCenter.RoleData.RoleLv);
            nameTxt.text = DataCenter.RoleData.CurRole.Name;
            GameUtils.SetTitle(baseUI, DataCenter.TitleData.CurTitle, titleTxt);
            // rankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildBossText4);
            baseUI.SetCircleImageSprite(headImg, GameConst.IconItemPath, ConfigCenter.HeadIconCfgColl.GetDataById(DataCenter.RoleData.CurRole.Logo).HeadIcon);
            scoreTxt.text = GameUtils.Num2Str(selfInfo.Score);
            rankNumTxt.text = selfInfo.Index == 0 ? ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter4) : selfInfo.Index.ToString();
        }


        public void RefreshSelfMainBossRank(RankSelfInfo selfInfo)
        {
            guildTxt.text = null;
            serverTxt.text = null;
            scoreTxt.text = null;

            int rank = selfInfo.Index;
            roleId = DataCenter.RoleData.CurRole.Id;
            rankImg.gameObject.SetActive(false);
            rankTxt.gameObject.SetActive(true);
            scoreTxt.gameObject.SetActive(true);
            levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, DataCenter.RoleData.RoleLv);
            nameTxt.text = DataCenter.RoleData.CurRole.Name;
            GameUtils.SetTitle(baseUI, DataCenter.TitleData.CurTitle, titleTxt);
            // rankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon7);
            baseUI.SetCircleImageSprite(headImg, GameConst.IconItemPath, ConfigCenter.HeadIconCfgColl.GetDataById(DataCenter.RoleData.CurRole.Logo).HeadIcon);
            // scoreTxt.text = rank == 0 ? ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaText36) : GameUtils.GetChapter(DataCenter.AdventureData.PassLevel );
            rankNumTxt.text = rank == 0 ? ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter4) : rank.ToString();
            guildTxt.text = DataCenter.GuildData.SelfGuild?.Name ?? string.Empty;
        }

        public void Refresh(GuildRoleEntity info) 
        {
            roleId = info.RoleId;
           /* scoreTxt.text = info.LeagueScore.ToString();*/
            //levelTxt.text = string.Format("lv{0}", DataCenter.CharacterDataHub.Lv);
            levelTxt.text = info.Level.ToString();
            nameTxt.text = info.Name;
            baseUI.SetCircleImageSprite(headImg, GameConst.IconItemPath, ConfigCenter.HeadIconCfgColl.GetDataById(info.HeadId).HeadIcon);

          /*  GameUtils.SetRankNum(baseUI, info.LeagueRank, null, rankNumTxt, null);*/
            GameUtils.SetTitle(baseUI, info.Position, titleTxt);
            rankTxt.gameObject.SetActive(false);
        }

        public void RefreshSelfGuildRank(GuildRoleEntity selfInfo) 
        {
            roleId = selfInfo.RoleId;
         /*   scoreTxt.text = selfInfo.LeagueScore.ToString();*/
            levelTxt.text = selfInfo.Level.ToString();
            nameTxt.text = selfInfo.Name;
            baseUI.SetCircleImageSprite(headImg, GameConst.IconItemPath, ConfigCenter.HeadIconCfgColl.GetDataById(selfInfo.HeadId).HeadIcon);

        /*    GameUtils.SetRankNum(baseUI, selfInfo.LeagueRank, null, rankNumTxt, null);*/
            rankTxt.gameObject.SetActive(false);
        }

      /*  public void Refresh(ActInvasionRankScore roleInfo)
        {
            roleId = roleInfo.RoleDigest.RoleId;
            rankImg.gameObject.SetActive(false);
            GameUtils.SetRankNum(baseUI, roleInfo.Index, null, rankNumTxt, null);
            ArenaController.Instance.SetPlayerInfo(baseUI, roleInfo.RoleDigest, headImg, nameTxt, levelTxt);
            scoreTxt.text = GameUtils.Num2Str(roleInfo.Score);
            // rankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfInstanceRankTitle3);
            ArenaController.Instance.SetTitle(baseUI, roleInfo.RoleDigest.Title, titleTxt);
        }*/

        public void RefreshSelfActInvasionRank(RankSelfInfo selfInfo)
        {
            roleId = DataCenter.RoleData.CurRole.Id;
            rankImg.gameObject.SetActive(false);
            // rankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfInstanceRankTitle3);
            levelTxt.text = DataCenter.RoleData.RoleLv.ToString();
            nameTxt.text = DataCenter.RoleData.CurRole.Name;
            scoreTxt.text = GameUtils.Num2Str(selfInfo.Score);
            baseUI.SetCircleImageSprite(headImg, GameConst.IconItemPath, ConfigCenter.HeadIconCfgColl.GetDataById(DataCenter.RoleData.CurRole.Logo).HeadIcon);

            GameUtils.SetRankNum(baseUI, selfInfo.Index, null, rankNumTxt, null);
            guildTxt.text = DataCenter.GuildData.SelfGuild?.Name ?? string.Empty;

        }

        public void RefreshSelfActPictureRank(RankSelfInfo selfInfo)
        {
            roleId = DataCenter.RoleData.CurRole.Id;
            rankImg.gameObject.SetActive(false);
            rankTxt.gameObject.SetActive(false);
            serverTxt.gameObject.SetActive(true);
            serverTxt.text = string.Format("S{0}", DataCenter.RoleData.CurRole.Sid);
            levelTxt.text = DataCenter.RoleData.RoleLv.ToString();
            nameTxt.text = DataCenter.RoleData.CurRole.Name;
            scoreTxt.text = GameUtils.Num2Str(selfInfo.Score);
            baseUI.SetCircleImageSprite(headImg, GameConst.IconItemPath, ConfigCenter.HeadIconCfgColl.GetDataById(DataCenter.RoleData.CurRole.Logo).HeadIcon);

            GameUtils.SetRankNum(baseUI, selfInfo.Index, null, rankNumTxt, null);

        }

        public void Refresh(RankSelfInfo selfInfo, bool mainBossRank = false)
        {
            roleId = DataCenter.RoleData.CurRole.Id;
            rankImg.gameObject.SetActive(false);
            rankTxt.gameObject.SetActive(false);
            serverTxt.gameObject.SetActive(true);
            serverTxt.text = string.Format("S{0}", DataCenter.RoleData.CurRole.Sid);
            levelTxt.text = DataCenter.RoleData.CurRole.ToString();
            nameTxt.text = DataCenter.RoleData.CurRole.Name;
            if (mainBossRank)
            {
                scoreTxt.text = GameUtils.GetChapter((int)selfInfo.Score);
            }
            else
            {
                scoreTxt.text = GameUtils.Num2Str(selfInfo.Score);
            }
            guildTxt.text = DataCenter.GuildData.SelfGuild?.Name ?? string.Empty;
            baseUI.SetCircleImageSprite(headImg, GameConst.IconItemPath, ConfigCenter.HeadIconCfgColl.GetDataById(DataCenter.RoleData.CurRole.Logo).HeadIcon);

            GameUtils.SetRankNum(baseUI, selfInfo.Index, null, rankNumTxt, null);

        }

        public void Refresh(ActGameMemoryRankScore roleInfo)
        {
            roleId = roleInfo.RoleDigest.RoleId;
            rankTxt.gameObject.SetActive(false);
            serverTxt.gameObject.SetActive(true);
            serverTxt.text = string.Format("S{0}", roleInfo.RoleDigest.Sid);
            rankImg.gameObject.SetActive(false);
            GameUtils.SetRankNum(baseUI, roleInfo.Index, null, rankNumTxt, null);
            GameUtils.SetPlayerInfo(baseUI, roleInfo.RoleDigest, headImg, nameTxt, levelTxt);
            scoreTxt.text = roleInfo.Score.ToString();
            GameUtils.SetTitle(baseUI, roleInfo.RoleDigest.Title, titleTxt);
        }

        public void Refresh(MainLevelRankScore roleInfo)
        {
            roleId = roleInfo.RoleDigest.RoleId;
            rankTxt.gameObject.SetActive(false);
            serverTxt.gameObject.SetActive(true);
            serverTxt.text = string.Format("S{0}", roleInfo.RoleDigest.Sid);
            rankImg.gameObject.SetActive(false);
            GameUtils.SetRankNum(baseUI, roleInfo.Index, null, rankNumTxt, null);
            GameUtils.SetPlayerInfo(baseUI, roleInfo.RoleDigest, headImg, nameTxt, levelTxt);
            scoreTxt.text = GameUtils.GetChapter((int)roleInfo.Score);
            GameUtils.SetTitle(baseUI, roleInfo.RoleDigest.Title, titleTxt);
        }
    }
}