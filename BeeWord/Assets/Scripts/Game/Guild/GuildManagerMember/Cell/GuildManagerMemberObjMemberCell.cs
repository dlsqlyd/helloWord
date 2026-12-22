#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;

namespace Slot.Game
{
	public class GuildManagerMemberObjMemberCell : GuildManagerMemberObjMemberCellBase
	{
        public CommonHeadRObj HeadObj;
        public UIClickEvent iconBtn;
        private int roleId;
        private GuildDataHub dataHub => DataCenter.GuildData;
        private GuildEntity guild => DataCenter.GuildData.SelfGuild;

        public override void Init()
        {
            base.Init();
            HeadObj.SetBaseUI(baseUI);
            HeadObj.Init();
            iconBtn.AddClickListener(OnClickIcon);
        }

        public void Refresh(GuildRoleEntity role, GuildContributionType type)
        {
            roleId = role.RoleId;
            bool isSelf = roleId == DataCenter.RoleData.CurRole.Id;
            HeadObj.Refresh(role.HeadId, roleId, false);
            e_nameTxt.text = isSelf ? $"<color={GameConst.Green1Golor}>{role.Name}</color>" : role.Name;
            e_levelTxt.text = role.Level.ToString();
            e_powerTxt.text = GameUtils.Num2Str(role.Power);
            e_titleTxt.text = GameUtils.GetTitleName(role.Title);
            e_contributeTxt.text = GameUtils.Num2Str(type == GuildContributionType.Day ? role.DailyContrib : role.WeeklyContrib);
            e_stateTxt.text = GameUtils.GetOnLineState(role.State, role.OfflineTime);
            e_presidentImg.gameObject.SetActive(guild.PresidentId == roleId);
            e_vicepresidentImg.gameObject.SetActive(guild.VicePresidentId.Contains(roleId));
        }

        protected override void OnBgBtn()
        {
            GameUtils.OpenPlayerSimpleInfo(roleId, PlayerInfoType.Guild);
        }

        private void OnClickIcon()
        {
            string rewardName = GameUtils.GetRewardNameAndDesc(ItemConst.GuildContribId, (int)RewardType.Item, out string rewardDesc);
            var cfg = ConfigCenter.ItemCfgColl.GetDataById(ItemConst.GuildContribId);
            var pos = iconBtn.transform.position;
            var tipPos = new Vector3(pos.x, pos.y - 1, pos.z);

            var tipsData = new CommonIconTipsUI.IconTipsData()
            {
                Num = 0,
                Name = rewardName,
                Desc = rewardDesc,
                Pos = tipPos,
                ItemCfg = cfg
            };
            CommonPopUIController.Instance.OpenIconTips(tipsData);
        }
    }
}

#endif  // [disabled]
