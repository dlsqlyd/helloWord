using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using Slot.Data;
using Slot.Config;

namespace Slot.Game
{
	public class ToparenaPlayerObj : ToparenaPlayerObjBase
	{
        public UISpineRoleObject CharacterSpine;
        private NormalRankInfo rankInfo;
        private int roleId;


        public override void Init()
        {
            base.Init();
        }

        public void Refresh(NormalRankInfo data, bool isChampion, bool inGroup, int rank = -1)
        {
            rankInfo = data;
            roleId = data.RoleDigest.RoleId;

            e_lightImg.gameObject.SetActive(roleId == DataCenter.RoleData.CurRole.Id);
            e_rankBgGo.SetActive(!isChampion);

            // e_challengeBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText3);
            e_nameTxt.text = data.RoleDigest.Name;
            GameUtils.SetTitle(baseUI, data.RoleDigest.Title, e_titleTxt);
            int r = rank > 0 ? rank : data.Index;
            // e_rankTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfRankNumber, r);
            e_powerTxt.text = GameUtils.Num2Str(data.RoleDigest.Power);
            e_levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, data.RoleDigest.LeaderLv);
            e_serverTxt.text = $"S{data.RoleDigest.Sid}";
            e_scoreTxt.text = GameUtils.Num2Str(data.Score);
            e_guildTxt.text = data.RoleDigest.GuildName;

            e_rank1Go.SetActive(r == 1);
            e_rank2Go.SetActive(r == 2);
            e_rank3Go.SetActive(r > 2 && r <= 4);
            e_rank4Go.SetActive(r > 4 && r <= 8);

            bool showChallenge = true;
            CampDigestDetail campdetail;
            if (isChampion)
            {
                showChallenge = inGroup && roleId != DataCenter.RoleData.CurRole.Id && DataCenter.ToparenaData.CurState == TopArenaState.Taschampion;
                campdetail = DataCenter.ToparenaData.GetChampionRankCampDetail(roleId);
            }
            else
            {
                showChallenge = inGroup && roleId != DataCenter.RoleData.CurRole.Id && DataCenter.ToparenaData.CurState == TopArenaState.Tasgroup;
                campdetail = DataCenter.ToparenaData.GetGroupRankCampDetail(roleId);
            }
            RefreshPlayerFashion(CharacterSpine, campdetail);

            e_challengeBtn.gameObject.SetActive(showChallenge);
            bool isGrey = DataCenter.ToparenaData.IsRoleChallenged(roleId);
            GameUtils.SetGrey(e_challengeBtn.transform, isGrey);
            GameUtils.SetGreyText(e_challengeBtnTxt, isGrey);
        }

        private void RefreshPlayerFashion(UISpineRoleObject characterSpine, CampDigestDetail detail)
        {
            characterSpine.SetAnimation(0, "idle", true);
            if (detail == null) return;

            // var dressArr = GameUtils.GetDressSkinArray(detail.Equip, detail.WearDress);
            // characterSpine.ChangeSkin(GameUtils.GetSkinsByEquip(dressArr));
            characterSpine.SetShadowActive(true);
        }

        protected override void OnClickBtn()
        {
            ToparenaController.Instance.SendTopArenaOtherDigest(roleId, false);
        }

        protected override void OnChallengeBtn()
        {
            bool ischallenged = DataCenter.ToparenaData.IsRoleChallenged(roleId);
            if (ischallenged)
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTopAreanText4));
                return;
            }

            var entity = new PlayerInfoEntity(rankInfo.RoleDigest);
            entity.SetTopArenaScore(rankInfo.Score);
            DataCenter.PlayerInfoData.Add(entity);
            ToparenaController.Instance.SendFightOneGroupCampTopArena(roleId);
        }

    }
}
