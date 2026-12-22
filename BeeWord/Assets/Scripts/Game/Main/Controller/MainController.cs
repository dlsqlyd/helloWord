#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using System;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using SP.Framework;
using UnityEngine;
using UnityEngine.Scripting;

namespace Slot.Game
{
    public class MainController : BaseController<MainController>
    {
        [Preserve]
        public MainController() { }
        public string uiPath => "prefabs/ui/main/main_ui.prefab";
        public string powerUIPath => "prefabs/ui/main/main_power_ui.prefab";
        public bool IsPlayHeroAni = true;
        //用于记录战斗结束之后的奖励
        public bool IsWin;
        public long ChangeScore;

        public MainUITagType CurTag { get; set; }


        // 主线战斗消耗古龙之核数量
        public int MainBattleConsumeNum
        {
            get
            {
                return 1;
            }
        }

        public void Open(bool isFight, bool isLogin, Action<MainUI> call = null)
        {
            // 检测是否优先打开章节剧情
            // bool isShowChapterStory = ChapterStoryController.Instance.IsShowChapterStory();
            // if (!isLogin && isShowChapterStory)
            // {
            //     ChapterStoryController.Instance.OpenChapterStoryUI(() =>
            //     {
            //         ManagerCenter.UiMgr.OpenUI<MainUI>(uiPath, call, isFight);
            //     });
            //     return;
            // }

            ManagerCenter.UiMgr.OpenUI<MainUI>(uiPath, call, isFight);
        }

        public void OpenAddPowerUI()
        {
            ManagerCenter.UiMgr.OpenUI<MainPowerUI>(powerUIPath);
        }
        
        public void ClosePowerUI()
        {
            ManagerCenter.UiMgr.CloseUI(powerUIPath);
        }


        // 设置自动战斗消耗
        public void SendReqMainLevelSetConsume(int consumeNum)
        {
            //var data = new ReqMainLevelSetConsume();
            //data.ConsumeNum = consumeNum;
            //ManagerCenter.NetMgr.Send(ReqGameMsg.ReqMainLevelSetConsume, data);
        }


        public override void InitEventListener()
        {
            GameEvent.MainUIContainer.AddListener<MainUITagType, int, int>(MainUIType.SwitchTag, HandleSwitchTag);
            DataEvent.MapReputationContainer.AddListener<int>(MapReputationEventType.ReputationLevelUp, HandleReputationLevelUp);
        }

        public override void RemoveEventListener()
        {
            GameEvent.MainUIContainer.RemoveListener<MainUITagType, int, int>(MainUIType.SwitchTag, HandleSwitchTag);
            DataEvent.MapReputationContainer.RemoveListener<int>(MapReputationEventType.ReputationLevelUp, HandleReputationLevelUp);
        }

        private void HandleSwitchTag(MainUITagType tag, int param1, int param2)
        {
            //只保留主页
            BaseUI baseUI = ManagerCenter.UiMgr.GetTopUI();
            if (baseUI != null && !(baseUI is MainUI))
                ManagerCenter.UiMgr.CloseAllUIFilterOther(uiPath);
        }

        private void HandleReputationLevelUp(int levelId)
        {
            var chapterCfg = ConfigCenter.ChapterCfgColl.GetDataById(levelId);
            if (chapterCfg == null)
                return;
            //var reputationData = DataCenter.ReputationData.GetReputationDataWithId(levelId);
            //if(reputationData == null)
            //    return;
            // string levelName = ConfigCenter.GetGlobalString(chapterCfg.NameLevel);
            // string reputationName = GameUtils.GetReputationNameWithLevel(reputationData.Level);

            // GameUtils.ShowToast(ConfigCenter.GetGlobalString(GlobalLanguageId.ConfReputation7, levelName, reputationName));
        }
    }
}

#endif  // [disabled]
