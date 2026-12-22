#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class MailUIMailCell : MailUIMailCellBase
	{
		private MailMgr curMailData;
		
		public void Refresh(MailMgr mailData)
		{
			curMailData = mailData;

			RefreshTitle();
			RefreshTime();
			RefreshRewardObjShow();
		}
		
		private void RefreshTitle()
        {
            if (curMailData.CfgId == 0)
            {
                string languageName = ManagerCenter.I18NMgr.CurLanguageName;
                e_titleTxt.text = DataCenter.MailData.GetLanguageMail(languageName, curMailData.Title);
                return;
            }
            // else if (curMailData.CfgId == 31)
            // {
            //     var lanConfig2 = ConfigCenter.MailLanguageCfgColl.GetDataById(curMailData.CfgId);
            //     e_titleTxt.text = string.Format(lanConfig2.Title, GetGuildMailContentFirstArg(curMailData.Args));
            //     return;
            // }
            var lanConfig = ConfigCenter.MailLanguageCfgColl.GetDataById(curMailData.CfgId);
            e_titleTxt.text = lanConfig?.Title ?? string.Empty;
        }

        private void RefreshTime()
        {
            long seconds = DataCenter.ServerTime / 1000 - curMailData.SendTime;
            e_timeTxt.text = GameUtils.FormatTimeNow(seconds);
        }

        public void RefreshRewardObjShow()
        {
            var hasReward = curMailData.Type == 1;
            e_boxGo.SetActive(hasReward && curMailData.RewardFlag == 0);
            // e_openedBoxGo.SetActive(hasReward && curMailData.RewardFlag == 1);
            // rewardObj.SetActive(curMailData.Type == 1);
            // if (curMailData.RewardFlag == 0)
            // {
            //     SetImageSprite(rewardImg, GameConst.ImageMailPath, "mail_icon2");
            // }
            // else
            // {
            //     SetImageSprite(rewardImg, GameConst.ImageMailPath, "mail_icon3");
            // }
        }

        public void ShowSelect(bool selected)
        {
            bool bShowReadState = curMailData.ReadFlag == 1 || (curMailData.Type == 1 && curMailData.RewardFlag == 1);
            e_maskGo.SetActive(bShowReadState);
            // e_openedBoxGo.SetActive(bShowReadState);
            e_readIconGo.SetActive(bShowReadState);
            e_unreadIconGo.SetActive(!bShowReadState);
            // if (bShowReadState)
            // {
            //     SetImageSprite(mailBg, GameConst.ImageMailPath, "mail_bg2");
            //     SetImageSprite(mailIconImg, GameConst.ImageMailPath, "mail_icon1");
            // }
            // else
            // {
            //     SetImageSprite(mailBg, GameConst.ImageMailPath, "mail_bg1");
            //     SetImageSprite(mailIconImg, GameConst.ImageMailPath, "mail_icon0");
            // }
            // mailBg.SetNativeSize();
        }

        // private string GetGuildMailContentFirstArg(string argsStr)
        // {
        //     string[] sArray = argsStr.Split(new string[] { ":", ",", "}" }, StringSplitOptions.RemoveEmptyEntries);
        //     if (sArray.Length <= 1)
        //         return "";
        //     return sArray[1];
        // }
	}
}

#endif  // [disabled]
