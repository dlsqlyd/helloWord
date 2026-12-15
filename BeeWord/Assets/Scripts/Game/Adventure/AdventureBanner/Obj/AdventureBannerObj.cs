using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using Slot.Config;
namespace Slot.Game
{
	public class AdventureBannerObj : AdventureBannerObjBase
	{
        private enum LevelType
        {
            Normal = 1, // 普通关卡
            Elite = 2, // 精英关卡
            Boss = 3, // boss关卡
        }

        private enum LevelState
        {
            Passed = 1, // 通关
            Cur = 2, // 当前关卡
            Locked = 3, // 未解锁
        }

        private MainChapterCfg chapterCfg;
        private LevelState state;
        public bool IsFree { get; private set; }

        public override void Init()
        {
            base.Init();
            Recycle();
        }

        public void Refresh(MainChapterCfg cfg)
        {
            IsFree = false;
            chapterCfg = cfg;
            int cfgId = cfg.Id;
            CheckLevelState(cfgId);
            e_levelTxt.text = $"{cfgId / 100}-{cfgId % 100}";
            int stageType = cfg.StageType;
            e_curObjGo.SetActive(state == LevelState.Cur);
            e_passObjGo.SetActive(state == LevelState.Passed);
            e_lockObjGo.SetActive(state == LevelState.Locked && stageType != (int)LevelType.Boss);
            e_bossNormalGo.SetActive(state == LevelState.Locked && stageType == (int)LevelType.Boss);

            gameObject.name = $"banner_obj{cfgId}";
            gameObject.SetActive(true);
        }

        public void Recycle()
        {
            IsFree = true;
            chapterCfg = null;
            gameObject.SetActive(false);
        }

        private void CheckLevelState(int levelId)
        {
            if (levelId == DataCenter.AdventureData.CurLevel)
            {
                state = LevelState.Cur;
                return;
            }

            if (levelId <= DataCenter.AdventureData.PassLevel)
            {
                state = LevelState.Passed;
                return;
            }

            state = LevelState.Locked;
        }

        protected override void OnBtn()
        {
            //if (cfg.Id <= DataCenter.AdventureData.PassLevel)
            //{
            //    GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfStageTIps2));
            //    return;
            //}

            //if (cfg.Id > DataCenter.AdventureData.CurLevel)
            //{
            //    GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfStageLockTips));
            //    return;
            //}
        }
    }
}
