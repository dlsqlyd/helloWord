#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using Slot.Config;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Spine;
using Spine.Unity;
using System.Collections.Generic;

namespace Slot.Game
{
	public class GuildPVPFightResultUI : GuildPVPFightResultUIBase
	{
		public override bool FullScreen => false;
		public UISpineRoleObject characterSpine; 

		private GameObject spineGo;

        private GameObject pet1SpineGo;
        private GameObject pet2SpineGo;


        public override void Init()
		{
			base.Init();
		}

		public override void Refresh()
		{
			bool isFail = (bool)uiParams[0];
			ShowAllTitleTxt(isFail);

		}

		private void ShowAllTitleTxt(bool isFail)
		{
			// e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText24);
			// e_myScoreTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText17);
			// e_guildScoreTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText27);
			//
			// e_guildScoreTxt.text = DataCenter.GuildPVPData.GuildScore + "";
			// e_myScoreTxt.text = DataCenter.GuildPVPData.SelfScore + "";
			// e_confirmTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfOk);
			// if (isFail)
			// {
			// 	e_streakGo.SetActive(false);
			// 	e_streakTxt.text = "";
			// 	int fightCount = DataCenter.GuildPVPData.GwMatchRoles?.Count ?? 0;
			// 	if (fightCount <= 0)
			// 		e_tips1Txt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText28);
			// 	else
			// 		e_tips1Txt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText26), DataCenter.GuildPVPData.DefGuildEntity.Name, fightCount);
			// }
			// else
			// {
			// 	e_streakGo.SetActive(true);
			// 	e_streakTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText25), DataCenter.GuildPVPData.GwMatchRoles.Count);
			// 	e_tips1Txt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText26), DataCenter.GuildPVPData.DefGuildEntity.Name, DataCenter.GuildPVPData.DefGuildEntity.Members.Count);
			// }
			// e_tips2Txt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText14), DataCenter.GuildPVPData.TotalChangeScore);
			RefreshPetSpine();

			characterSpine.SetAnimation(0, "idle", true);
            int mountId = DataCenter.MountData.GetMountId();
            var dressArr = GameUtils.GetSelfDressSkinIdsArray();
            characterSpine.ChangeSkin(GameUtils.GetSkinsByEquip(dressArr), mountId);
            characterSpine.SetShadowActive(false);
		}


		private void RefreshPetSpine()
		{
            ClearPetsObject();
            for (int i = 0; i < 2; i++)
            {
                var pet = DataCenter.PetData.GetCarryPetBySlot(i);
                if (pet == null) continue;
                var cfg = pet.PartnerCfg;
                if (i == 0)
                {
                    RefreshPetInfo(pet1SpineGo, e_pet1NodeRtf, cfg, pet);
                }
                else
                {
                    RefreshPetInfo(pet2SpineGo, e_pet2NodeRtf, cfg, pet);
                }
            }
        }

        private void RefreshPetInfo(GameObject spineGo, RectTransform parentTf, PartnerCfg cfg, PetEntity pet)
        {
            for (int i = 0; i < parentTf.childCount; i++)
            {
                Destroy(parentTf.GetChild(i).gameObject);
            }

            if (spineGo != null)
            {
                ReleaseGameObject(spineGo);
                spineGo = null;
            }

            string uipath = string.Format(GameConst.PartnerUISpinesPath, cfg.Model);
            InstantiateGameObjectAsync(string.Format(GameConst.PartnerUISpinesPath, cfg.Model), parentTf, (go) =>
            {
                if (go == null)
                {
                    //RELog.LogWarning($"--->>>>>  model = {cfg.Model}   uipath = {uipath}");
                    return;
                }

                if (spineGo != null)
                {
                    ReleaseGameObject(spineGo);
                    spineGo = null;
                }

                spineGo = go;
                spineGo.name = cfg.Model;
            });
        }

        private void ClearPetsObject()
        {
            for (int i = 0; i < e_pet1NodeRtf.childCount; i++)
            {
                Destroy(e_pet1NodeRtf.GetChild(i).gameObject);
            }

            for (int i = 0; i < e_pet2NodeRtf.childCount; i++)
            {
                Destroy(e_pet2NodeRtf.GetChild(i).gameObject);
            }

            if (pet1SpineGo != null)
            {
                ReleaseGameObject(pet1SpineGo);
                pet1SpineGo = null;
            }

            if (pet2SpineGo != null)
            {
                ReleaseGameObject(pet2SpineGo);
                pet2SpineGo = null;
            }
        }


        protected override void OnCloseBtn()
		{
			CloseUI();
		}

		protected override void OnConfirmBtn()
		{
			CloseUI();
		}

        public override void OnClose() 
        {
            base.OnClose();
            ClearPetsObject();
            GuildPVPController.Instance.SendGuildWarAbandon();
		}

	}
}

#endif  // [disabled]
