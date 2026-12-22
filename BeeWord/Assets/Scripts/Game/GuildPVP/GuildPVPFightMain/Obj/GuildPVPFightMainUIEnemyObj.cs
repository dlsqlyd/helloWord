#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using Qd.Proto;
using Google.Protobuf;
using System.Collections.Generic;
using Spine.Unity;
using SP.Base;

namespace Slot.Game
{
	public class GuildPVPFightMainUIEnemyObj : UIObject
	{	
		public UISpineRoleObject characterSpine; 
		private GuildRoleEntity curEntity;
		public UIClickEvent e_fightBtn; //root/guildPVP_fight_main_ui/players/e_enemy_obj/e_fight_btn
		public TextMeshProUGUI e_fightTxt; //root/guildPVP_fight_main_ui/players/e_enemy_obj/e_fight_btn/e_fight_txt
		public TextMeshProUGUI e_scoreTxt; //root/guildPVP_fight_main_ui/players/e_enemy_obj/layout/e_score_txt
		public TextMeshProUGUI e_playerLvTxt; //root/guildPVP_fight_main_ui/players/e_enemy_obj/e_player_lv_txt
		public TextMeshProUGUI e_playerNameTxt; //root/guildPVP_fight_main_ui/players/e_enemy_obj/e_player_name_txt
		public GameObject e_killedGo; //root/guildPVP_fight_main_ui/players/e_enemy_obj/e_killed_go
		public UIClickEvent e_ClickHeroBtn;
		public GameObject ScoreGo;
		public TextMeshProUGUI KilledText;
		private RspRoleInfo msgData;
		
		public override void Init()
		{
			base.Init();
			e_fightBtn.AddClickListener(OnFightBtn);
			e_ClickHeroBtn.AddClickListener(OnClickHeroBtn);
		}
	

		public void Refresh(GuildRoleEntity entity, BaseUI ui)
		{
			RoleInfoController.Instance.SendRoleInfo(entity.RoleId);
			baseUI = ui;
			curEntity = entity;
			e_fightBtn.SetTouchEnable(true);
	
			e_scoreTxt.text =  DataCenter.GuildPVPData.GetBattleRewardScore(entity.Level).ToString();
			e_playerLvTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, entity.Level);
			e_playerNameTxt.text = entity.Name;

			// KilledText.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips18);

            bool isWin = DataCenter.GuildPVPData.IsBattleWin(entity.RoleId);

			ScoreGo.SetActive(!isWin);
			e_fightBtn.gameObject.SetActive(!isWin);
            ColorUtility.TryParseHtmlString("#767676", out Color color1);
            ColorUtility.TryParseHtmlString("#FFFFFF", out Color color2);
            characterSpine.skeletonGraphic.color = isWin ? color1 : color2;

            if (isWin)
			{
				// e_fightTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips18);
				e_killedGo.SetActive(true);
				//var image = e_fightBtn.GetComponent<Image>();
				//ColorUtility.TryParseHtmlString("#AFAFAFFF", out Color color1);
    //            e_fightTxt.color = color1;
    //            baseUI.SetImageSprite(image, GameConst.ImageCommonPath, "common_btn_grey");
			}
			else
			{
				// e_fightTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText3);
				e_killedGo.SetActive(false);
				//var image = e_fightBtn.GetComponent<Image>();
				//ColorUtility.TryParseHtmlString("#EDFFD5FF", out Color color0);
    //            e_fightTxt.color = color0;
                //baseUI.SetImageSprite(image, GameConst.ImageCommonPath, "common_btn_yellow");
			}

		}

		public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspRoleInfo, HandleRoleInfo);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspRoleInfo, HandleRoleInfo);
	    }

   		private void HandleRoleInfo(IMessage message)
        {
            var data = message as RspRoleInfo;
			if (curEntity != null && data.CampDigest.RoleId == curEntity.RoleId)
			{
				msgData = data;
				// int[] dressList = GameUtils.GetDressSkinArray(data.CampDigest.Equip, data.CampDigest.WearDress);
                // characterSpine.ChangeSkin(GameUtils.GetSkinsByEquip(dressList));
				characterSpine.SetShadowActive(true);
				characterSpine.SetAnimation(0, "idle", true);
			}
        }

		protected void OnFightBtn()
		{
			if (ManagerCenter.NetMgr.Waitting)  // ������...
				return;

			if (!DataCenter.GuildData.HaveGuild)
			{
				// GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS99));
				return;
			}
			bool isWin = DataCenter.GuildPVPData.IsBattleWin(curEntity.RoleId);
			if (isWin)
			{
				// GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfActivity_tips18));
				return;
			}
			if (GuildPVPController.Instance.isLockFight)
			{
				RELog.LogWarning("guild pvp fight btn is locking!");
				return;
			}
			GuildPVPController.Instance.SendGuildWarChallenge(curEntity.RoleId);
		}


		private void OnClickHeroBtn()
		{
			if (msgData == null)
				return;
			var data = msgData;
			var entity = new PlayerInfoEntity(data.RoleDigest, data.ExRoleDigest?.SingleScore ?? 0, data.CampDigest);
            //entity.SetTopArenaInfo(data.TopArenaScore);
            DataCenter.PlayerInfoData.Add(entity);
            RoleInfoController.Instance.OpenPlayerInfoUI(data);
		}
	}
}

#endif  // [disabled]
