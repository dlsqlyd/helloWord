#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
    public class GuildMainGuildObjMemberCell : GuildMainGuildObjMemberCellBase
    {
        public UIClickEvent iconBtn;
        private long id;
        private GuildDataHub data => DataCenter.GuildData;
        private GuildEntity guild => DataCenter.GuildData.SelfGuild;

        public override void Init()
        {
            base.Init();
            e_headCimg.GetComponent<UIClickEvent>().AddClickListener(OnHeadBtn);
            iconBtn.AddClickListener(OnClickIcon);
        }

        private void OnHeadBtn()
        {
            GameUtils.OpenPlayerSimpleInfo((int)id);
        }

        protected override void OnBgBtn()
        {
            if (data.SelfPos == GuildPos.President)
            {
                if (id == guild.PresidentId)
                {
                    return;
                }

                if (guild.VicePresidentId.Contains(id))
                {
                    CommonPopUIController.Instance.OpenGuildManageTips(GetComponent<RectTransform>(), id, true, false, true, true);
                }
                else
                {
                    CommonPopUIController.Instance.OpenGuildManageTips(GetComponent<RectTransform>(), id, true, true, false, true);
                }
            }
            else if (data.SelfPos == GuildPos.VicePresident)
            {
                if (id == guild.PresidentId)
                {
                    return;
                }

                if (guild.VicePresidentId.Contains(id))
                {
                    return;
                }

                CommonPopUIController.Instance.OpenGuildManageTips(GetComponent<RectTransform>(), id, false, false, false, true);
            }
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

        public void Refresh(GuildRoleEntity role, GuildContributionType type)
        {
            id = role.RoleId;
            HeadIconCfg cfg = ConfigCenter.HeadIconCfgColl.GetDataById(role.HeadId);
            baseUI.SetCircleImageSprite(e_headCimg, GameConst.IconItemPath, cfg?.HeadIcon);
            e_nameTxt.text = role.Name;
            e_levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, role.Level);

            GameUtils.SetTitle(baseUI, role.Position, e_titleTxt);

            if (type == GuildContributionType.Day)
            {
                e_contributeTxt.text = GameUtils.Num2Str(role.DailyContrib);
            }
            else
            {
                e_contributeTxt.text = GameUtils.Num2Str(role.WeeklyContrib);
            }

            if (role.State == OnlineType.Online) //在线
            {
                // e_stateTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS45);
            }
            else //离线
            {
                var ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
                long seconds = Convert.ToInt64(ts.TotalSeconds) - role.OfflineTime;
                e_stateTxt.text = GameUtils.FormatTimeNow(seconds);
            }

            e_presidentImg.gameObject.SetActive(false);
            e_vicepresidentImg.gameObject.SetActive(false);
            var info = DataCenter.GuildData.SelfGuild;
            if (info.PresidentId == role.RoleId)
            {
                e_presidentImg.gameObject.SetActive(true);
            }
            else if (info.VicePresidentId.Contains(role.RoleId))
            {
                e_vicepresidentImg.gameObject.SetActive(true);
            }
        }
    }
}
#endif  // [disabled]
