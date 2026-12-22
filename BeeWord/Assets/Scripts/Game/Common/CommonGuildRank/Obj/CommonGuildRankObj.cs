#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;

namespace Slot.Game
{
	public class CommonGuildRankObj : CommonGuildRankObjBase
	{
        public override void Init()
        {
            base.Init();
        }

        public void Refresh(int rank, string name, int level, long value, string valueTitle)
        {
            if (rank >= 1000)
            {
                e_rankNumTxt.text = "999+";
            }
            else
            {
                e_rankNumTxt.text = rank <= 0 ? ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapter4) : rank.ToString();
            }
            e_nameTxt.text = name.ToString();
            e_levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, level);
            e_valueTitleTxt.text = valueTitle;
            e_valueTxt.text = GameUtils.Num2Str(value);
        }
    }
}

#endif  // [disabled]
