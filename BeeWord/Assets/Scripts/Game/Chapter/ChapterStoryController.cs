using System;
using Slot.Config;
using Slot.Data;
using SP.Framework;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public class ChapterStoryController : BaseController<ChapterStoryController>
    {
        [Preserve]
        public ChapterStoryController()
        {
        }

        public const string ChapterStoryUIPath = "prefabs/ui/chapter_story/chapter_story_ui.prefab";

        // 是否可以打开序幕
        // public bool IsShowFirstStory()
        // {
        //     var curBattleChapter = DataCenter.AdventureData.BattleChapter;
        //     bool isShowFirstStory = curBattleChapter <= 1 && !DataCenter.ChapterStoryData.FirstStoryComplete; // 暂时写死，第一章还没打完肯定是序幕
        //     return isShowFirstStory;
        // }
        //
        // // 是否可以打开章节剧情
        // public bool IsShowChapterStory()
        // {
        //     var curBattleChapter = DataCenter.AdventureData.BattleChapter;
        //     var chapterCfg = ConfigCenter.ChapterTextCfgColl.GetDataById(curBattleChapter);
        //     var curChapterShown = DataUtils.GetLocalPrivateIntData(ChapterStoryDataHub.CHAPTER_STORY_COMPLETE, 1);
        //     bool isShowChapterStory = curChapterShown < curBattleChapter && chapterCfg != null;
        //     return isShowChapterStory;
        // }
        //
        // public void OpenFirstStoryUI(Action cb)
        // {
        //     ManagerCenter.UiMgr.OpenUI<ChapterStoryUI>(ChapterStoryUIPath, true, cb);
        // }
        //
        // public void OpenChapterStoryUI(Action cb)
        // {
        //     ManagerCenter.UiMgr.OpenUI<ChapterStoryUI>(ChapterStoryUIPath, false, cb);
        // }
    }
}