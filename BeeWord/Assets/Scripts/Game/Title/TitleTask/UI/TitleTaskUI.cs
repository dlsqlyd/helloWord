using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;
using System.Collections.Generic;

namespace Slot.Game
{
	public class TitleTaskUI : TitleTaskUIBase
	{
        public override bool FullScreen => false;
        public TitleInfoItemObj TitleInfoObj;
        private TitleDataHub dataHub => DataCenter.TitleData;

        private List<TitleTaskEntity> tasks;

        public override void Init()
        {
            base.Init();
            TitleInfoObj.SetBaseUI(this);
            TitleInfoObj.Init();
            tasks = new List<TitleTaskEntity>();
        }

        public override void Refresh()
        {
            RefreshLanguage();
            RefreshPanel();
        }

        private void RefreshLanguage()
        {
            e_titleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTitle25);
            e_levelTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTitle26);
            e_scrollTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTitle27);
            e_nextLevelTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTitle9);
        }

        private void RefreshPanel()
        {
            RefreshExpInfo();
            RefreshNextTitleInfo();
            RefreshTasks();
        }

        private void RefreshNextTitleInfo()
        {
            int nextTitleId = dataHub.GetNextTitleId();
            var cfg = ConfigCenter.TitleMainCfgColl.GetDataById(nextTitleId);
            TitleInfoObj.Refresh(cfg);
        }

        private void RefreshTasks()
        {
            tasks.Clear();
            foreach (var item in dataHub.TasksDic)
            {
                tasks.Add(item.Value);
            }
            tasks.Sort((a, b)=> a.TaskState.CompareTo(b.TaskState));
            e_scroll.RefillCells(tasks.Count);
        }

        private void RefreshExpInfo()
        {
            e_levelTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMain13, dataHub.CurTitlePathLv);
            int totalExp = 0;
            TitleMasterPathCfg pathCfg = ConfigCenter.TitleMasterPathCfgColl.GetDataById(dataHub.CurTitlePathLv + 1);
            if (pathCfg != null)
            {
                totalExp = pathCfg.TitleExp;
            }
            else
            {
                var curCfg = ConfigCenter.TitleMasterPathCfgColl.GetDataById(dataHub.CurTitlePathLv);
                totalExp = curCfg.TitleExp;
            }
            e_sliderValueTxt.text = $"{dataHub.CurTitlePathExp}/{totalExp}";
            float r = dataHub.CurTitlePathExp / (float)totalExp;
            if (r > 1) r = 1;
            e_sliderImg.fillAmount = r;
        }

        protected override void OnScrollInit(BaseCell baseCell)
        {
            var cell = baseCell as TitleTaskUICell;
            cell.SetParentUI(this);
            cell.Init();
        }

        protected override void OnScrollRefresh(int idx, BaseCell baseCell)
        {
            var cell = baseCell as TitleTaskUICell;
            var task = tasks[idx];
            cell.Refresh(task);
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        public override void InitEventListener()
        {
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspTaskReward, HandleTaskReward);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspUnlockPath, HandleUnlockPath);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspTaskReward, HandleTaskReward);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspUnlockPath, HandleUnlockPath);
        }

        private void HandleTaskReward(IMessage message)
        {
            var data = message as RspTaskReward;
            if (data.Status == 0)
            {
                e_scroll.RefreshAll();
                RefreshExpInfo();
            }
        }

        private void HandleUnlockPath(IMessage message)
        {
            var data = message as RspUnlockPath;
            if (data.Status != 0) return;

            bool allTaskFinished = DataCenter.TitleData.IsAllTaskFinished();
            if (allTaskFinished)
            {
                CloseUI(false);
            }
            else
            {
                RefreshPanel();
            }
        }
    }
}
