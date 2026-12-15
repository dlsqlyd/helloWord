using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
	public class ToparenaWinFailUI : ToparenaWinFailUIBase
	{

        public UIPreRewardsObj rewardsObj;
		public UIClickEvent closeBtn;
		
        public Image winBg;
        public Image winTitle;
		public override void Init()
		{
			base.Init();
			rewardsObj.Init();
			closeBtn.AddClickListener(CloseUI);
		}

		public override void Refresh()
		{
			bool isWin = (bool)uiParams[0];
			Qd.Proto.Rewards rewards = (Qd.Proto.Rewards)uiParams[1];
			long atkScore = (long)uiParams[2];
			long defScore = (long)uiParams[3];
			e_leftScoreTxt.text = atkScore >= 0 ? "+" + atkScore.ToString() : atkScore.ToString();
			e_rightScoreTxt.text = defScore >= 0 ? "+" + defScore.ToString() : defScore.ToString();
			e_leftScoreTxt.color = isWin ? new Color(0.95f, 0.86f, 0.27f) : new Color(0.67f, 0.50f, 0.96f);
			e_rightScoreTxt.color = isWin ? new Color(0.67f, 0.50f, 0.96f) : new Color(0.95f, 0.86f, 0.27f);
			RefreshLan();
			RefreshContent();
			rewardsObj.RefreshRewards(rewards, false, true);
			RefreshWinFail(isWin);
		}
		

        private void RefreshWinFail(bool isWin)
        {
            if (isWin)
            {
                SetImageSprite(winBg, GameConst.ImageCommonBigPath, "common_img_reward");
                GameUtils.SetLanImage(this, winTitle, "win_img_title");
            }
            else
            {
                SetImageSprite(winBg, GameConst.ImageCommonBigPath, "common_img_defeat");
                GameUtils.SetLanImage(this, winTitle, "defeat_img_title");
            }
        }

		private void RefreshLan()
		{
			e_rewardTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMailTips11); ;
		}
		
		private void RefreshContent()
		{
			//PlayerInfoEntity atkEntity = DataCenter.PlayerInfoData.Get(DataCenter.ArenaData.atkObj.RoleId);
			//PlayerInfoEntity defEntity = DataCenter.PlayerInfoData.Get(DataCenter.ArenaData.defObj.RoleId);
   //         GameUtils.SetPlayerInfo(this, atkEntity.roleInfo, e_leftHeadCimg, e_leftNameTxt, null);
   //         GameUtils.SetPlayerInfo(this, defEntity.roleInfo, e_rightHeadCimg, e_rightNameTxt, null);
	
		}
		

        public override void OnClose()
        {
          /*  BattleController.Instance.GotoMainBattle(FunctionType.TopArena);*/
        }
	}
}
