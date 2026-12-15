using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Qd.Proto;
using Slot.Data;

namespace Slot.Game
{
	public class MainBossPlayerObj : MainBossPlayerObjBase
	{
        public UISpineRoleObject CharacterSpine;
        private GameObject partnerGo;
        private int roleId;
        public override void Init()
        {
            base.Init();
        }

        public void RefreshMainBossPlayer(NormalRankInfo info, CampDigestDetail campDetail, int parternId = 0)
        {
            bool haveData = info != null && info.Index > 0;
            e_haveRankGo.SetActive(haveData);
            if (!haveData) return;

            var roleDigest = info.RoleDigest;
            roleId = roleDigest.RoleId;
            e_nameTxt.text = roleDigest.Name;
            e_levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, roleDigest.LeaderLv);
            e_guildTxt.text = roleDigest.GuildName;
            e_serverTxt.text = $"S{info.RoleDigest.Sid}";

            GameUtils.SetTitle(baseUI, roleDigest.Title, e_titleTxt);
            e_chapterTxt.text = GameUtils.GetChapter((int)info.Score);
            RefreshHeroAndPartner(partnerGo, parternId, CharacterSpine.transform);
            RefreshPlayerFashion(CharacterSpine, campDetail);
        }

        public void RefreshInvasion(NormalRankInfo info, CampDigestDetail campDetail, int parternId = 0, bool showIconNode = false)
        {
            bool haveData = info != null && info.Index > 0;
            e_haveRankGo.SetActive(haveData);
            if (!haveData) return;

            var roleDigest = info.RoleDigest;
            roleId = roleDigest.RoleId;
            e_nameTxt.text = roleDigest.Name;
            e_levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, roleDigest.LeaderLv);
            e_guildTxt.text = roleDigest.GuildName;
            e_serverTxt.text = $"S{info.RoleDigest.Sid}";
            GameUtils.SetTitle(baseUI, roleDigest.Title, e_titleTxt);
            GameUtils.SetTitle(baseUI, roleDigest.Title, e_titleTxt);
            e_chapterTxt.text = GameUtils.Num2Str(info.Score);
            RefreshHeroAndPartner(partnerGo, parternId, CharacterSpine.transform);
            RefreshPlayerFashion(CharacterSpine, campDetail);
            e_itemIconImg.gameObject.SetActive(showIconNode);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_scoreNodeLayoutRtf);
        }

        public void RefreshActTurkeyPlayer(NormalRankInfo info, CampDigestDetail campDetail, int parternId = 0)
        {
            bool haveData = info != null && info.Index > 0;
            e_haveRankGo.SetActive(haveData);
            if (!haveData) return;

            var roleDigest = info.RoleDigest;
            roleId = roleDigest.RoleId;
            e_nameTxt.text = roleDigest.Name;
            e_levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, roleDigest.LeaderLv);
            e_guildTxt.text = null;
            e_serverTxt.text = $"S{info.RoleDigest.Sid}";

            GameUtils.SetTitle(baseUI, roleDigest.Title, e_titleTxt);
            e_chapterTxt.text = GameUtils.Num2Str(info.Score);
            RefreshHeroAndPartner(partnerGo, parternId, CharacterSpine.transform);
            RefreshPlayerFashion(CharacterSpine, campDetail);
        }

        public void RefreshShadow(NormalRankInfo info, CampDigestDetail campDetail, int parternId = 0)
        {
            bool haveData = info != null && info.Index > 0;
            e_haveRankGo.SetActive(haveData);
            if (!haveData) return;

            var roleDigest = info.RoleDigest;
            roleId = roleDigest.RoleId;
            e_nameTxt.text = roleDigest.Name;
            e_guildTxt.text = roleDigest.GuildName;
            e_levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, roleDigest.LeaderLv);
            GameUtils.SetTitle(baseUI, roleDigest.Title, e_titleTxt);
            // e_chapterTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBattlePass7, info.Score);
            RefreshHeroAndPartner(partnerGo, parternId, CharacterSpine.transform);
            RefreshPlayerFashion(CharacterSpine, campDetail);
        }

        private void RefreshPlayerFashion(UISpineRoleObject characterSpine, CampDigestDetail detail)
        {
            characterSpine.SetAnimation(0, "idle", true);
            if (detail == null) return;

            // var dressArr = GameUtils.GetDressSkinArray(detail.Equip, detail.WearDress);
            // characterSpine.ChangeSkin(GameUtils.GetSkinsByEquip(dressArr));
            characterSpine.SetShadowActive(true);
        }


        /// <summary>
        /// 加载坐骑。
        /// </summary>
        private void RefreshHeroAndPartner(GameObject partnerGo, int partnerId, Transform role)
        {
            //重新加载随从
            if (partnerGo != null)
            {
                role.SetParent(partnerGo.transform.parent, false);
                Destroy(partnerGo);
                partnerGo = null;
            }
            // partnerId = 100501;
            PartnerCfg partner = ConfigCenter.PartnerCfgColl.GetDataById(partnerId);
            if (partner == null) return;

            string partnerPath = $"prefabs/model/ui_partner/{partner.Model}.prefab";
            ManagerCenter.ResMgr.InstantiateAsync(partnerPath, role.parent, false, (go) => {

                partnerGo = go;
                partnerGo.transform.localScale = Vector3.one;
                role.SetParent(partnerGo.transform.Find("hero_pos"), false);
                role.localPosition = Vector3.zero;
                role.localScale = Vector3.one;
                role.localRotation = Quaternion.Euler(Vector3.zero);
                role.gameObject.CheckSetActive(true);
                // roleObject.ChangeSkin(EquipController.Instance.GetSkinsByEquip());
            });
        }


        protected override void OnRoleInfoBtn()
        {
            GameUtils.OpenPlayerSimpleInfo(roleId);
        }

    }
}
