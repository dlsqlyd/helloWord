#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using Slot.Config;
using Qd.Proto;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
	public class GuildPVPLogUILogCell : GuildPVPLogUILogCellBase
	{
		public void Refresh(GuildWarLog logData)
		{
            DateTime origin = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            DateTime curTime = origin.AddSeconds(logData.LogAt).ToLocalTime();
			e_timeTxt.text = string.Format("{0:00}:{1:00}", curTime.Hour, curTime.Minute);
			// string descFormatStr = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfGuildFightText34);
			// e_desTxt.text = string.Format(descFormatStr,logData.SGuildName,logData.RoleName,logData.TGuildName,logData.Count);
            RectTransform selfRect = GetComponent<RectTransform>();
			LayoutRebuilder.ForceRebuildLayoutImmediate(selfRect);
			selfRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, selfRect.rect.height);
		}
	}
}

#endif  // [disabled]
