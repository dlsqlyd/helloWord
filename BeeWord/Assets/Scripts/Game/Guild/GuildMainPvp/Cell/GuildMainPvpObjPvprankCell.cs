#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;
using Slot.Config;


namespace Slot.Game
{

	public class GuildMainPvpObjPvprankCell : GuildMainPvpObjPvprankCellBase
	{
		private long id;
        public CircleImage headImg;
        public UIClickEvent rankImgBtn;
        public override void Init()
        {
            base.Init();
            headImg.GetComponent<UIClickEvent>().AddClickListener(OnHeadBtn);
            rankImgBtn.AddClickListener(OnRankImgBtn);
        }

        private void OnRankImgBtn()
        {
            RectTransform iconRtf = (RectTransform)rankImgBtn.transform;
            CommonPopUIController.Instance.OpenIconTips(iconRtf.position, ItemConst.GuildPVPScoreId);
        }

        private void OnHeadBtn()
        {
            GameUtils.OpenPlayerSimpleInfo((int)id);
        }

    /*    public void Refresh(GuildLeagueRankRoleScore rankData)
        {
			var role = rankData.RoleDigest;
            id = role.RoleId;
            headImg.transform.parent.gameObject.SetActive(true);
            baseUI.SetCircleImageSprite(headImg, GameConst.IconItemPath, ConfigCenter.HeadIconCfgColl.GetDataById(role.Avatar).HeadIcon);
            e_nameTxt.text = role.Name;
            e_levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, role.LeaderLv);
			e_guildNameTxt.text = role.GuildName.ToString();
			e_serverNameTxt.text = string.Format("S{0}", role.Sid);
			e_scoreTxt.text = rankData.Score.ToString();
			GameUtils.SetRankNum(baseUI, rankData.Index, e_rankNumImg, e_rankNumTxt, e_rankNumGo);
            e_otherInfoState.SetState("single");
        }

        public void Refresh(GuildLeagueRankGuildScore rankData)
        {
            e_scoreTxt.text = rankData.Score.ToString();
            // headImg.transform.parent.gameObject.SetActive(false);
             e_otherInfoState.SetState("team");
            e_nameTxt.text = rankData.GuildDigest.Name.ToString();
            e_levelTxt.text = "";
			e_guildNameTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13), rankData.GuildDigest.Lv);
			e_serverNameTxt.text = string.Format("S{0}", rankData.GuildDigest.Sid);
            GameUtils.SetRankNum(baseUI, rankData.Index, e_rankNumImg, e_rankNumTxt, e_rankNumGo);
        }*/
	}
}

#endif  // [disabled]
