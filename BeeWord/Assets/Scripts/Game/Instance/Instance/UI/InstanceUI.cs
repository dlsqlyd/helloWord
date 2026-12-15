using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using Google.Protobuf;
using Qd.Proto;

namespace Slot.Game
{
    public class InstanceUI : InstanceUIBase
    {
        private InstacneType instanceType;

        public override void Init()
        {
            base.Init();
        }

        public override void Refresh()
        {
            instanceType = (InstacneType)uiParams[0];

            RefreshLanguage();
            RefreshSingleArenaInfo();
            RefreshWorldBossInfo();
            RefreshTowerInfo();
            ArenaController.Instance.SyncArenaData();

            if (instanceType == InstacneType.Arena)
            {
                OnSingleArenaBtn();
            }
            else if (instanceType == InstacneType.WorldBoss)
            {
                OnWorldBossBtn();
            }
            else if (instanceType == InstacneType.Tower)
            {
                OnTowerBtn();
            }
        }

        private void RefreshLanguage()
        {
            e_singleArenaTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaTitle);
            e_worldBossTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfWorldBossTips1);
            e_towerTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTowerTips1);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_arenaTitleBgRtf);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_bossTitleBgRtf);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_towerTitleBgRtf);
        }


        private void RefreshSingleArenaInfo()
        {
            bool isUnLock = GameUtils.CheckModuleIsOpen((int)FunctionType.Arena, true);
            e_singleArenaLockGo.SetActive(!isUnLock);
            RefreshSingleArenaTime();
        }

        private void RefreshWorldBossInfo()
        {
            bool isUnLock = GameUtils.CheckModuleIsOpen((int)FunctionType.WorldBoss, false);
            e_worldBossLockGo.SetActive(!isUnLock);
        }

        private void RefreshTowerInfo()
        {
            bool isUnLock = GameUtils.CheckModuleIsOpen((int)FunctionType.Tower, false);
            e_towerLockGo.SetActive(!isUnLock);
        }

        private void RefreshSingleArenaTime()
        {
            var arenaDataHub = DataCenter.ArenaData;
            //string str = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfArenaSeasonEnd);
            e_singleArenaTimeTxt.text = GameUtils.FormatTime(arenaDataHub.SeasonCd);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_singleArenaTimeLayoutRtf);
        }

        protected override void OnSingleArenaBtn()
        {
            ArenaController.Instance.SyncArenaData(true);
        }

        protected override void OnWorldBossBtn()
        {
            WorldBossController.Instance.SendWorldBossSync(true);
        }

        protected override void OnTowerBtn()
        {
            bool isUnLock = GameUtils.CheckModuleIsOpen(FunctionType.Tower, true);
            if (!isUnLock) return;

            TowerController.Instance.OpenTowerMainUI();
        }

        protected override void OnBackBtn()
        {
            CloseUI();
        }

        protected override void OnFree1Btn()
        {
            base.OnFree1Btn();
        }

        protected override void OnFree2Btn()
        {
            base.OnFree2Btn();
        }

        public override void InitEventListener()
        {
            DataEvent.TimeContainer.AddListener(TimeEventType.Tick, HandleTimeTick);
            GameEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspSyncSingleArena, HandleSyncSingleArena);
        }

        public override void RemoveEventListener()
        {
            DataEvent.TimeContainer.RemoveListener(TimeEventType.Tick, HandleTimeTick);
            GameEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspSyncSingleArena, HandleSyncSingleArena);
        }

        private void HandleTimeTick()
        {
            RefreshSingleArenaTime();
        }

        private void HandleSyncSingleArena(IMessage message)
        {
            var data = message as RspSyncSingleArena;
            if (data.Status != 0) return;
            RefreshSingleArenaInfo();
        }
    }
}
