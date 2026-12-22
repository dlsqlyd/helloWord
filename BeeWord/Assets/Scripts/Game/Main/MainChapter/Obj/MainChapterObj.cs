#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using BGame.Battle;
using SP.Base;
using Slot.Config;

namespace Slot.Game
{
	public class MainChapterObj : MainChapterObjBase
	{
        public override void Init()
        {
            //e_lastBgImg.gameObject.SetActive(false);
            // e_curBgImg.gameObject.SetActive(true);
        }

        public override void Refresh()
        {
        }

        public void OnMapChange(BattleMode battleMode, int chapterId)
        {
            string name = "";
            switch (battleMode)
            {
                case BattleMode.PVELineMain:
                    ChapterCfg chapterCfg = ConfigCenter.ChapterCfgColl.GetDataById(chapterId);
                    if (chapterCfg != null)
                        name = ConfigCenter.GetGlobalString(chapterCfg.NameChapter);
                    break;
            }
            e_curChapterNameTxt.text = name;
        }


    }
}

#endif  // [disabled]
