using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using SP.Base;

namespace Slot.Game
{
	public class ActivityCastleItemObj : ActivityCastleItemObjBase
	{
        private enum BtnState
        { 
            Current,
            UnLock,
            Locked,
            Passed,
        }

		public ActivityCastleType castleType;

        private ActivityCastleDataHub dataHub => DataCenter.ActivityCastleData;

        private readonly string[] colors = new string[] { "#f9da81ff" , "#b2f086ff" }; // 黄字，绿字

        private ActivityCastleFightCfg castleCfg;
        private int castleId;
        private int curPeopleNum;
        private BtnState btnState;

        public override void Refresh()
        {
            castleCfg = ConfigCenter.ActivityCastleFightCfgColl.GetDataById((int)castleType);
            if (castleCfg == null)
            {
                RELog.LogError($"ActivityCastleFightCfg is null and id = {castleType}");
                return;
            }
            castleId = castleCfg.Id;
            e_nameTxt.text = ConfigCenter.GetGlobalString(castleCfg.CastleName);
            RefreshScore();
            RefreshContent();
        }

        private void RefreshScore()
        {
            // e_scoreTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCastleFightText5, castleCfg.PointIncome, dataHub.InComeSecond);
        }

        public override void RefreshContent()
        {
            if (castleCfg == null) return;

            curPeopleNum = dataHub.GetCastleNum(castleId);
            SetState();
            RefreshBgNode();
            RefreshPeople();
            RefreshBtn();
        }

        private void SetState()
        {
            int curCastId = dataHub.curCastleId;
            if (castleId == curCastId) btnState = BtnState.Current;
            else if (castleId < curCastId) btnState = BtnState.Passed;
            else if (castleId == curCastId + 1) btnState = BtnState.UnLock;
            else btnState = BtnState.Locked;
        }

        private void RefreshBgNode()
        {
            e_lightGo.SetActive(castleCfg.Id == dataHub.curCastleId);
        }

        private void RefreshPeople()
        {
            string str = castleCfg.NumLimit > 999 ? "999+" : castleCfg.NumLimit.ToString();
            // e_peopleContainTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCastleFightText4, GameUtils.Num2Str(curPeopleNum), str);
        }

        private void RefreshBtn()
        {
            e_curMarkGo.SetActive(btnState == BtnState.Current);
            e_joinBtn.gameObject.SetActive(btnState != BtnState.Passed);
            if (btnState == BtnState.Passed) return;

            string strFree = string.Empty;
            string strCost = string.Empty;
            // if (btnState == BtnState.Current)
            // {
            //     strFree = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText3);
            //     strCost = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfBossInvasionText3);
            // }
            // else
            // {
            //     strFree = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCastleFightText1);
            //     strCost = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCastleFightText1);
            // }
            int remainFreeTime = dataHub.GetRemainFreeTime();
            e_joinBtnCostGo.SetActive(remainFreeTime == 0);
            e_joinBtnFreeTxt.gameObject.SetActive(remainFreeTime > 0);

            strFree = remainFreeTime > 0 ? $"{strFree}({remainFreeTime}/{dataHub.DayFreeChallengeTimes})" : strFree;
            e_joinBtnFreeTxt.text = strFree;
            e_joinBtnCostTxt.text = strCost;

            e_joinBtnGreyImg.gameObject.SetActive(btnState == BtnState.Locked);
            e_joinBtnGreenImg.gameObject.SetActive(btnState == BtnState.UnLock);
            e_joinBtnImg.gameObject.SetActive(btnState == BtnState.Passed || btnState == BtnState.Current);

            Color color;
            if (btnState == BtnState.UnLock)
            {
                ColorUtility.TryParseHtmlString(colors[1], out color);

            }
            else
            {
                ColorUtility.TryParseHtmlString(colors[0], out color);
            }
            e_joinBtnFreeTxt.color = color;
            e_joinBtnCostTxt.color = color;
            e_joinBtnCostNumTxt.color = color;

            bool ticketEnough = DataCenter.BagData.GetItemNum(ItemConst.ActCastleTicket) >= dataHub.needCostTicket;
            if (ticketEnough)
            {
                dataHub.needCostTicket.ToString();
                e_joinBtnCostNumTxt.text = $"{dataHub.needCostTicket}";
            }
            else
            {
                e_joinBtnCostNumTxt.text = $"<color={GameConst.Red1Color}>{GameUtils.Num2Str(dataHub.needCostTicket)}</color>";
            }

            if (btnState == BtnState.Current)
            {
                baseUI.SetCircleImageSprite(e_headCimg, GameConst.IconItemPath, ConfigCenter.HeadIconCfgColl.GetDataById(DataCenter.RoleData.CurRole.Logo).HeadIcon);
            }

            //GameUtils.SetGrey(e_joinBtnImg, btnState == BtnState.Locked);
            GameUtils.SetGreyText(e_joinBtnFreeTxt, btnState == BtnState.Locked);
            GameUtils.SetGreyText(e_joinBtnCostTxt, btnState == BtnState.Locked);


        }

        protected override void OnJoinBtn()
        {
            if (castleCfg == null) return;

            if (btnState == BtnState.Locked)
            {
                int lastCastleId = castleId - 1;
                if (lastCastleId <= 0) return;
                var lastCfg = ConfigCenter.ActivityCastleFightCfgColl.GetDataById(lastCastleId);
                string lastCaslteName = ConfigCenter.GetGlobalString(lastCfg?.CastleName);
                // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfCastleFightText13, lastCaslteName));
                return;
            }

            if (!ActivityController.Instance.CheckCastleCanHaveTicket(true)) return;

            if (btnState == BtnState.Current) // 在当前古堡只需要走匹配流程
            {
                ActivityController.Instance.OpenActCastleMatchPVPUI(castleId);
                return;
            }

            ActivityController.Instance.SendJoinCastle(dataHub.ActId, castleCfg.Id);
        }
    }
}
