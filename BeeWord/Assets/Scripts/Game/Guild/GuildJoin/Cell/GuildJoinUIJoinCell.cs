#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System.Collections.Generic;
using Slot.Config;
using Slot.Data;
using Qd.Proto;
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;

namespace Slot.Game
{
  /*  public class GuildJoinUIJoinCell : GuildJoinUIJoinCellBase
    {
        public enum ApplyState
        { 
            Apply,
            Join,
            Applied
        }

        private GuildDataHub data => DataCenter.GuildData;
        private GuildDigest guildDigest;
        private ApplyState applyState;

        protected override void OnJoinBtn()
        {
            //if (applyState == ApplyState.Apply)
            //{
            //    GuildController.Instance.SendGuildApply(guildDigest.GuildId);
            //}
            //else if (applyState == ApplyState.Join)
            //{
            //    if (guildDigest.Num == ConfigCenter.GuildExpCfgColl.GetDataById(guildDigest.Lv).Member)
            //    {
            //        GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS32));
            //    }
            //    else
            //    {
            //        GuildController.Instance.SendGuildJoin(guildDigest.GuildId);
            //    }
            //}
        }

        public void Refresh(GuildDigest guildDigest, List<long> appliedList)
        {
            this.guildDigest = guildDigest;
            e_nameTxt.text = guildDigest.Name;
            e_levelTxt.text = string.Format(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13), guildDigest.Lv);
            e_numberTxt.text = string.Format("{0}/{1}", guildDigest.Num, ConfigCenter.GuildExpCfgColl.GetDataById(guildDigest.Lv).Member);

            var applied = false;
            foreach (var item in guildDigest.Applies)
            {
                if (item == DataCenter.RoleData.CurRole.Id)
                {
                    applied = true;
                    break;
                }
            }

            foreach (var item in appliedList)
            {
                if (item == guildDigest.GuildId)
                {
                    applied = true;
                    break;
                }
            }

            if (applied)
            {
                applyState = ApplyState.Applied;
            }
            else
            {
                if (guildDigest.Type == (int)GuildJoinType.Direct)
                {
                    applyState = ApplyState.Join;
                    e_joinTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS11);
                }
                else
                {
                    applyState = ApplyState.Apply;
                    e_joinTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS12);
                }
            }

            e_appliedBtn.gameObject.SetActive(applyState == ApplyState.Applied);
            e_joinBtn.gameObject.SetActive(applyState != ApplyState.Applied);
            e_appliedBtnTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildTIPS72);
        }
    }*/
}
#endif  // [disabled]
