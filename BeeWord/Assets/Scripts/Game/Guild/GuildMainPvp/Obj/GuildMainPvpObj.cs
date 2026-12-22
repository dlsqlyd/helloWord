#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
using Google.Protobuf;
using Qd.Proto;
using SP.Base;

namespace Slot.Game
{
	public class GuildMainPvpObj : GuildMainPvpObjBase
	{
		public enum RankType
        {
            Single,
            Guild
        }

		private GuildPVPDataHub HubData => DataCenter.GuildPVPData;
		private int autoSid;
		private int syncSid;
        private int matchBtnSid;
        private bool isHaveSync; //防止疯狂sync
		private RankType curRankType;
	/*	private RspGuildWarRank guildWarRankMsg;*/
		public CircleImage headImg;
		public CommonResObj matchCoinRes;
		public UIClickEvent rankImgBtn;


        public override void Init()
		{
			base.Init();
            e_rankScroll.baseUI = baseUI;
			matchCoinRes.SetBaseUI(baseUI);
            matchCoinRes.Init();
			isHaveSync = false;
			rankImgBtn.AddClickListener(OnRankImgBtn);
			AdaptUI();

        }

        private void AdaptUI()
        {
			float bgPaperSizeY = e_contentBgRtf.sizeDelta.y;
			float y = GameUtils.GetAdaptHeight(bgPaperSizeY);
            e_contentBgRtf.sizeDelta = new Vector2(e_contentBgRtf.sizeDelta.x, y);

			var scrollRect = e_rankScroll.GetComponent<ScrollRect>();
            var rectScroll = e_rankScroll.GetComponent<RectTransform>();
            var rectViewPort = scrollRect.viewport;
            rectScroll.sizeDelta = new Vector2(rectScroll.sizeDelta.x, GameUtils.GetAdaptHeight(rectScroll.sizeDelta.y));
            rectViewPort.sizeDelta = new Vector2(rectViewPort.sizeDelta.x, GameUtils.GetAdaptHeight(rectViewPort.sizeDelta.y));
        }


        public override void Refresh()
		{
			if (autoSid > 0)
			{
                RETime.Instance.UnSchedule(autoSid);
				autoSid = 0;
			}
			if (syncSid > 0)
			{
                RETime.Instance.UnSchedule(syncSid);
				syncSid = 0;
			}
            if (matchBtnSid > 0)
            {
                RETime.Instance.UnSchedule(matchBtnSid);
                matchBtnSid = 0;
            }
            autoSid = RETime.Instance.CreateSchedule(() =>
			{
				RefreshTime();
			}, 1f, true);
			matchCoinRes.Refresh();
			curRankType = RankType.Guild;
			e_titleState.SetState("guild");
			e_rankScroll.gameObject.SetActive(false);
			if (HubData.GwSeasonState != (int)GuildPVPState.SignUp)
			{
				GuildPVPController.Instance.SendGuildWarRank();
				RefreshBattleCount();
				e_noneGo.SetActive(false);
				e_rankGo.SetActive(true);
				e_bottomGo.SetActive(true);
				e_logBtn.gameObject.SetActive(true);
			}
			else
			{
				RefreshNoSignView();
				e_noneGo.SetActive(true);
				e_rankGo.SetActive(false);
				e_bottomGo.SetActive(false);
				e_logBtn.gameObject.SetActive(false);
			}
			RefreshTime();


			e_shopBtn.gameObject.SetActive(!PayController.Instance.IsIOSExamine); // 审核模式下直接隐藏礼包入口


            // e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightTitle);
			// e_noDataTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS101);
			// e_lineTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMyRank1);
			// e_shopTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText8);
			// e_rewardTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommonReward);
			// e_signupedTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS127);
			// e_signupTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS126);
			// e_singleTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText7);
			// e_guildTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS63);
			// e_logBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText9);
			// e_rankTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter2);
			// e_ruleTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText54);
		}
		
		public override void OnClose()
        {
            base.OnClose();
            if (autoSid > 0)
            {
                RETime.Instance.UnSchedule(autoSid);
                autoSid = 0;
            }
			if (syncSid > 0)
			{
                RETime.Instance.UnSchedule(syncSid);
				syncSid = 0;
			}
			if (matchBtnSid > 0)
			{
				RETime.Instance.UnSchedule(matchBtnSid);
				matchBtnSid = 0;
            }
        }

		protected override void OnLogBtn()
		{
			GuildPVPController.Instance.OpenGuildPVPLogUI();
		}

		private void RefreshBattleCount()
		{
			e_matchOtherTxt.text = null;

            if ((HubData.GwSeasonState == (int)GuildPVPState.Result))
			{
				// e_matchOtherTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText49);
				e_iconImg.gameObject.SetActive(false);
				baseUI.SetImageSprite(e_matchBtn.GetComponent<Image>(), GameConst.ImageCommonPath, "common_btn_grey");
				ColorUtility.TryParseHtmlString("#AFAFAFFF", out Color color1);
				e_matchTxt.color = color1;
                e_matchOtherTxt.color = color1;

                return;
			}

			if (!HubData.IsGuildWar)
			{
                // e_matchOtherTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS158);
				e_iconImg.gameObject.SetActive(false);
				baseUI.SetImageSprite(e_matchBtn.GetComponent<Image>(), GameConst.ImageCommonPath, "common_btn_grey");
				ColorUtility.TryParseHtmlString("#AFAFAFFF", out Color color1);
				e_matchTxt.color = color1;
                e_matchOtherTxt.color = color1;
                return;
			}
			//ColorUtility.TryParseHtmlString("#EDFFD5FF", out Color color2);
   //     	e_matchTxt.color = color2;
			baseUI.SetImageSprite(e_matchBtn.GetComponent<Image>(), GameConst.ImageCommonPath, "common_btn_yellow");
			long itemNum = DataCenter.BagData.GetItemNum(ItemConst.GuildPVPMatchItem);
			int maxCount = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.guild_fight_free).Value;
			e_iconImg.gameObject.SetActive(false);
			if (HubData.IsMatching())
			{
                // e_matchOtherTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightBtn);
			}
			else if (HubData.GwChallenge > 0)
			{
                // e_matchOtherTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText10), HubData.GwChallenge, maxCount);
			}
			else if (itemNum > 0)
			{
				e_iconImg.gameObject.SetActive(true);
				e_icomNumTxt.text = "<color=#3BCB3B>1</color>";
				// e_matchTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText45);			
			}
			else
			{
				e_iconImg.gameObject.SetActive(true);
				e_icomNumTxt.text =  "<color=#EF1A1A>1</color>";
				// e_matchTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText45);
			}
		}

		private void RefreshTime()
        {
            if (HubData.GwSeasonState == (int)GuildPVPState.SignUp)
            {
                // e_timeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS136) + GameUtils.FormatTime(HubData.GwSeasonCd);
            }
			else if (HubData.GwSeasonState == (int)GuildPVPState.Over)
			{
				// e_timeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS136) + GameUtils.FormatTime(HubData.GwSeasonCd);
			}
            else
            {
                // e_timeTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS135) + GameUtils.FormatTime(HubData.GwSeasonCd);
            }
			if (HubData.GwSeasonCd <= 0 && syncSid <= 0 && !isHaveSync) 
			{
				syncSid = RETime.Instance.CreateSchedule(() =>
				{
					syncSid = 0;
					isHaveSync = true;
					RELog.LogError("Countdown ends and send GuildWarSync message");
					GuildPVPController.Instance.SendGuildWarSync();
				}, 3.5f);
			}

			if (HubData.IsGuildWar && !HubData.IsMaxChallengeCount() && !HubData.IsMatching())
			{
				/*e_matchCdTimeTxt.text = GameUtils.FormatTime(HubData.GwLastRcvCd);*/
				RefreshBattleCount();
			}
			else
			{
				e_matchCdTimeTxt.text = "";
			}
        }

		private void RefreshNoSignView()
		{
			e_signupBtn.gameObject.SetActive(!HubData.IsGuildWar);
			e_signupedTxt.gameObject.SetActive(HubData.IsGuildWar);
			// e_introduceTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText1), DataCenter.RoleData.ZoneId);
		}

		private void RefreshRankhView()
		{
		/*	if (guildWarRankMsg == null)
			{
				RELog.LogError("RefreshRankhView no msg data!");
				return;
			}
			if (guildWarRankMsg.RoleRankList.Count <= 0 || guildWarRankMsg.GuildRankList.Count <= 0)
			{
				e_noDataGo.SetActive(true);
				e_titleBtnGo.SetActive(false);
				// e_selfCellGo.SetActive(false);
				if (curRankType == RankType.Single)
					RefreshSelfRank(guildWarRankMsg.RankSelfRoleInfo);
				else
					RefreshSelfRank(guildWarRankMsg.RankSelfGuildInfo);
				return;
			}
			e_noDataGo.SetActive(false);
			e_rankScroll.gameObject.SetActive(true);
			e_titleBtnGo.SetActive(true);
			// e_selfCellGo.SetActive(true);
			if (curRankType == RankType.Single)
			{
				e_rankScroll.RefillCells(guildWarRankMsg.RoleRankList.Count); 
				RefreshSelfRank(guildWarRankMsg.RankSelfRoleInfo);
			}
			else
			{
				e_rankScroll.RefillCells(guildWarRankMsg.GuildRankList.Count); 
				RefreshSelfRank(guildWarRankMsg.RankSelfGuildInfo);
			}*/
		}

		private void RefreshSelfRank(RankSelfInfo data)
		{
			e_applyGo.SetActive(data != null);
			e_notApplyGo.SetActive(data == null);
			// e_notApplyTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS158);
			if (data != null)
			{
				if (curRankType == RankType.Single)
				{
					GameUtils.SetRankNum(baseUI, data.Index, e_rankNumImg, e_rankNumTxt, e_rankNumGo);
                    GameUtils.SetSelfInfo(baseUI, headImg, e_nameTxt, e_levelTxt);
					e_scoreTxt.text = data.Score.ToString();
					e_guildNameTxt.text = DataCenter.GuildData.SelfGuild.Name.ToString();
					e_serverNameTxt.text = string.Format("S{0}", DataCenter.RoleData.CurRole.Sid);
					e_otherInfoState.SetState("single");
					// e_lineTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMyRank1);
				}
				else
				{
					GameUtils.SetRankNum(baseUI, data.Index, e_rankNumImg, e_rankNumTxt, e_rankNumGo);
					e_scoreTxt.text = data.Score.ToString();
					var guild = DataCenter.GuildData.SelfGuild;
                    e_nameTxt.text = guild.Name.ToString();
					e_guildNameTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13), guild.Level);
					e_serverNameTxt.text = string.Format("S{0}", guild.ServerId);
					e_otherInfoState.SetState("team");
					// e_lineTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS63);
				}
			}
		}

        private void OnRankImgBtn()
        {
            RectTransform iconRtf = (RectTransform)rankImgBtn.transform;
            CommonPopUIController.Instance.OpenIconTips(iconRtf.position, ItemConst.GuildPVPScoreId);
        }

        protected override void OnSignupBtn()
		{
			if ((HubData.GwSeasonState == (int)GuildPVPState.Result))
			{
				// GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS97));
				return;
			}

			if (!HubData.IsGuildWar && HubData.GwSeasonState != (int)GuildPVPState.SignUp)
			{
				// GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightTips2));
				return;
			}
			
			if (HubData.IsGuildWar && HubData.GwSeasonState == (int)GuildPVPState.SignUp)
			{
				// GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS127));
				return;
			}
			int limit = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.gulid_rank_SignUp_limit).Value;
			if (DataCenter.GuildData.SelfGuild == null || DataCenter.GuildData.SelfGuild.Members.Count < limit)
			{
				// GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightTips3));
				return;
			}
			GuildPVPController.Instance.SendGuildWarApply();
		}

		protected override void OnHelpBtn()
		{
		}

		protected override void OnShopBtn()
		{
			GuildPVPController.Instance.OpenGuildShopUI();
		}

		protected override void OnRewardBtn()
		{
			GuildPVPController.Instance.OpenGuildRewardUI();
		}

		protected override void OnMatchBtn()
		{
			if (HubData.GwSeasonState == (int)GuildPVPState.Over)
			{
				// GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText50));
				return;
			}

            if (!HubData.IsGuildWar)
			{
				// GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText50));
				return;
			}
			if (HubData.IsMatching())
			{
				GuildPVPController.Instance.OpenGuildPVPMainUI();
				return;
			}


            if ((HubData.GwSeasonState == (int)GuildPVPState.Result))
            {
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS97));
                return;
            }

            long itemNum = DataCenter.BagData.GetItemNum(ItemConst.GuildPVPMatchItem);
			int maxCount = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.guild_fight_free).Value;
			if (HubData.GwChallenge <= 0 && itemNum <= 0)
			{
				GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCommon3));
				return;
			}

			// 防止玩家连点或者快速点击
			if (matchBtnSid > 0) return;
            matchBtnSid = RETime.Instance.CreateSchedule(() =>
            {
                matchBtnSid = 0;
                GuildPVPController.Instance.SendGuildWarMatch(DataCenter.GuildPVPData.GwChallenge > 0 ? (int)GuildPVPMatchType.Free : (int)GuildPVPMatchType.UseItem);
            }, 2.0f);
        }

		protected override void OnRankSingleBtn()
		{
			if (curRankType == RankType.Single)
				return;
		 	curRankType = RankType.Single;
			e_titleState.SetState("single");
			RefreshRankhView();
		}
		protected override void OnRankGuildBtn()
		{
			if (curRankType == RankType.Guild)
				return;
		 	curRankType = RankType.Guild;
			e_titleState.SetState("guild");
			RefreshRankhView();
		}

		protected override void OnRankScrollInit(BaseCell baseCell)
		{
			var cell = baseCell as GuildMainPvpObjPvprankCell;
            cell.Init();
			cell.SetParentUI(baseUI);
		}

		protected override void OnRankScrollRefresh(int idx, BaseCell baseCell)
		{
		/*	var cell = baseCell as GuildMainPvpObjPvprankCell;
			if (curRankType == RankType.Single)
			{
				cell.Refresh(guildWarRankMsg.RoleRankList[idx]); 
			}
			else
			{
				cell.Refresh(guildWarRankMsg.GuildRankList[idx]); 
			}*/
		}

		public override void InitEventListener()
		{
			matchCoinRes.InitEventListener();

			/*GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildWarSync, HandleGuildWarSync);
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildWarMatch, HandleGuildWarMatch);
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildWarApply, HandleGuildWarApply);
			GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildWarRank, HandleGuildWarRank);*/
			DataEvent.GuildContainer.AddListener(GuildEventDataType.GuildPVPSignUpSuccess, HandleSignUpSuccess);
			DataEvent.TimeContainer.AddListener(TimeEventType.CrossDay, HandleCrossDay);
			/*GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspGuildWarBattle, HandleGuildWarBattle);*/

        }

		public override void RemoveEventListener()
		{
			matchCoinRes.RemoveEventListener();

			/*GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildWarSync, HandleGuildWarSync);
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildWarMatch, HandleGuildWarMatch);
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildWarApply, HandleGuildWarApply);
			GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildWarRank, HandleGuildWarRank);*/
			DataEvent.GuildContainer.RemoveListener(GuildEventDataType.GuildPVPSignUpSuccess, HandleSignUpSuccess);
			DataEvent.TimeContainer.RemoveListener(TimeEventType.CrossDay, HandleCrossDay);
			/*GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspGuildWarBattle, HandleGuildWarBattle);*/
		}
		

        private void HandleGuildWarBattle(IMessage message)
        {
           /* var data = message as RspGuildWarBattle;
            if (data.Status == 0)
            {
				GuildPVPController.Instance.SendGuildWarRank();
            }*/
        }

		public void HandleCrossDay()
		{
			Refresh();
		}

		private void HandleGuildWarSync(IMessage message)
        {
            /*var data = message as RspGuildWarSync;
            if (data.Status == 0)
            {
				Refresh();
			}*/
		}
		private void HandleSignUpSuccess()
		{
			Refresh();
		}

		private void HandleGuildWarMatch(IMessage message)
        {
            /*var data = message as RspGuildWarMatch;
            if (data.Status == 0)
            {
				RefreshBattleCount();
            }
			else
			{
				GameUtils.ShowServerCode(RspGameMsg.RspGuildWarMatch, data.Status);
			}*/
        }

        private void HandleGuildWarApply(IMessage message)
        {
            /*var data = message as RspGuildWarApply;
            if (data.Status == 0)
            {
				Refresh();
            }
			else
			{
				GameUtils.ShowServerCode(RspGameMsg.RspGuildWarApply, data.Status);
			}*/
        }


        private void HandleGuildWarRank(IMessage message)
        {
            /*var data = message as RspGuildWarRank;
            if (data.Status == 0)
            {
				guildWarRankMsg = data;
				RefreshRankhView();
            }
			else
			{
				GameUtils.ShowServerCode(RspGameMsg.RspGuildWarRank, data.Status);
			}*/
        }
	}
}

#endif  // [disabled]
