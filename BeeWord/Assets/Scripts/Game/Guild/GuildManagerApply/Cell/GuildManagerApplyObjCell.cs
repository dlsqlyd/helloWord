#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using System;
using Slot.Config;

namespace Slot.Game
{
	public class GuildManagerApplyObjCell : GuildManagerApplyObjCellBase
	{
        public CommonHeadRObj HeadObj;
        private int id;
        public override void Init()
        {
            base.Init();
            HeadObj.SetBaseUI(baseUI);
            HeadObj.Init();
        }

        public void Refresh(GuildRoleEntity info)
        {
            id = info.RoleId;
            HeadObj.Refresh(info.HeadId, id);
            e_nameTxt.text = info.Name;
            e_levelTxt.text = info.Level.ToString();
            var ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            long seconds = Convert.ToInt64(ts.TotalSeconds) - info.ApplyTime;
            e_timeTxt.text = GameUtils.FormatTimeNow(seconds);
            e_powerTxt.text = GameUtils.Num2Str(info.Power);
        }

        protected override void OnAgreeBtn()
        {
            if (DataCenter.GuildData.SelfPos == GuildPos.Member)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild98));
                return;
            }

            GuildController.Instance.SendGuildApplyCheck(id, 1);
        }

        protected override void OnRefuseBtn()
        {
            if (DataCenter.GuildData.SelfPos == GuildPos.Member)
            {
                GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuild98));
                return;
            }

            GuildController.Instance.SendGuildApplyCheck(id, 2);
        }
    }
}

#endif  // [disabled]
