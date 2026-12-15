using System;
using UnityEngine;
using UnityEngine.EventSystems;
using SP.Framework;
using Slot.Config;

namespace Slot.Game
{
    public class ChapterTxtObj : ChapterTxtObjBase, IPointerClickHandler
    {
        // 由所属界面注入的点击回调
        private Action _clickAction;

        public void SetClickAction(Action clickAction)
        {
            _clickAction = clickAction;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData == null || eventData.button != PointerEventData.InputButton.Left)
                return;

            _clickAction?.Invoke();
        }

        // 按调用方传入的关卡刷新标题 保持章节名与章关编号一致
        public void SetChapterText(int levelId)
        {
            if (levelId <= 0)
            {
                e_chapterTxt.text = string.Empty;
                Debug.LogError($"ChapterTxtObj 关卡编号无效 LevelId={levelId}", this);
                return;
            }

            string levelText = GameUtils.GetChapter(levelId);
            var chapterCfg = ConfigCenter.MainChapterCfgColl.GetDataById(levelId);
            if (chapterCfg == null)
                return;
            var languageConfig = ConfigCenter.ChapterTextLanguageCfgColl.GetDataById(levelId);
            if (languageConfig == null)
            {
                Debug.LogError($"levelId : {levelId} 语言配置不存在");
                return;
            }

            e_chapterTxt.text = languageConfig.Text + levelText;
        }

        public void IsWin(bool win)
        {
            e_chapter1Img.gameObject.transform.SetActive(win);
            e_chapter12Img.gameObject.transform.SetActive(!win);
        }
    }
}
