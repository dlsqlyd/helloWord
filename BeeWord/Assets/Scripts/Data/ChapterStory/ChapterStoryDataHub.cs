namespace Slot.Data
{
    public class ChapterStoryDataHub : BaseData
    {
        public const string FIRST_STORY_COMPLETE = "first_story_complete";

        public const string CHAPTER_STORY_COMPLETE = "chapter_story_complete";

        //序幕剧情是否完成
        public bool FirstStoryComplete => DataUtils.GetLocalPrivateIntData(FIRST_STORY_COMPLETE, 0) == 1;

        protected override void InitData()
        {
            base.InitData();
        }

        public bool IsCurChapterStoryComplete()
        {
            var chapter = DataCenter.AdventureData.BattleChapter;
            var chapterComplete = DataUtils.GetLocalPrivateIntData(CHAPTER_STORY_COMPLETE, 1); 
            return chapter <= chapterComplete;
        }
        
        public void SetFirstStoryComplete()
        {
            DataUtils.SetLocalPrivateIntData(FIRST_STORY_COMPLETE, 1);
        }
        
        public void SetChapterStoryComplete(int chapter)
        {
            DataUtils.SetLocalPrivateIntData(CHAPTER_STORY_COMPLETE, chapter);
        }
    }
}