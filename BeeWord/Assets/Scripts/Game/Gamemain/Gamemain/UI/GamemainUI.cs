using System;
using UnityEngine;

namespace Slot.Game
{
    public class GamemainUI : GamemainUIBase
    {
        private int refreshVersion;
        [SerializeField] private RectTransform leftEntrance;
        [SerializeField] private RectTransform rightEntrance;

        internal bool FlyHome(GamemainBeeObj view)
        {
            if (!leftEntrance || !rightEntrance || !view) return false;
            var pos = view.transform.position;
            var target = (pos - leftEntrance.position).sqrMagnitude <= (pos - rightEntrance.position).sqrMagnitude
                ? leftEntrance : rightEntrance;
            return view.EnterHole(e_beeRtf, target);
        }

        // 由派发逻辑在 Bee.Launch 成功后调用，终点使用棋盘局部坐标。
        public bool FlyBee(GamemainBeeObj view, Action onArrival = null)
        {
            if (!view || view.BeeData == null || view.BeeData.state != BeeState.Flying) return false;
            var bee = view.BeeData;
            var game = BeeGameManager.Instance.levelData;
            var cell = game?.GetCell(bee.targetCellId);
            if (cell == null) return false;
            bool claimed = false;
            if (onArrival == null)
            {
                var hive = game.GetHive(cell.hiveId);
                if (hive == null || !hive.CanBeHarvested || !hive.HasRemainingCells || bee.color != cell.color)
                    return false;
                if (cell.state == CellState.Idle) claimed = cell.Lock(bee.beeId);
                if (cell.state != CellState.Locked || cell.lockOwner != bee.beeId) return false;
            }
            bool started = view.FlyToCell(e_beeRtf, e_boardRtf, cell, BeeWordConst.BeeFlyDuration, () =>
            {
                if (!this || !view || view.BeeData != bee || game != BeeGameManager.Instance.levelData ||
                    bee.targetCellId != cell.id || !bee.BeginHarvest()) return;
                // 自定义采集回调负责结算并调用 Finish，默认流程只处理本蜂认领的小格。
                if (onArrival != null) onArrival();
                else StartCoroutine(CompleteHarvest(view, bee, game, cell));
            });
            if (!started && claimed) cell.ReleaseLock();
            return started;
        }

        private System.Collections.IEnumerator CompleteHarvest(GamemainBeeObj view, Bee bee, BeeWordGameData game, Cell cell)
        {
            if (cell.lockOwner != bee.beeId) yield break;
            if (cell.state == CellState.Locked) cell.BeginHarvest();
            yield return new WaitForSeconds(.18f);
            if (!this || !view || view.BeeData != bee || game != BeeGameManager.Instance.levelData ||
                bee.state != BeeState.Harvesting || bee.targetCellId != cell.id ||
                cell.lockOwner != bee.beeId || cell.state != CellState.Harvesting) yield break;
            var hive = game.GetHive(cell.hiveId);
            if (hive == null || !hive.CanBeHarvested || !hive.HasRemainingCells || !cell.Collect()) yield break;
            hive.OnCellCollected();
            bee.Finish();
        }

        // 恢复飞行中的蜜蜂时，等旧槽位销毁、布局计算完成后再读取起点。
        private System.Collections.IEnumerator RestoreFlights(int request)
        {
            yield return null;
            if (request != refreshVersion) yield break;
            UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)e_trayGo.transform);
            var slots = e_trayGo.GetComponentsInChildren<GamemainSlotObj>();
            foreach (var view in e_beeRtf.GetComponentsInChildren<GamemainBeeObj>())
            {
                var bee = view.BeeData;
                if (bee == null || bee.state != BeeState.Flying) continue;
                foreach (var slot in slots)
                {
                    if (slot.BeeSlotData?.slotIndex != bee.slotIndex || !slot.beeRoot) continue;
                    view.transform.position = slot.beeRoot.position;
                    FlyBee(view);
                    break;
                }
            }
        }

        public override async void Refresh()
        {
            int request = ++refreshVersion;
            var manager = BeeGameManager.Instance;
            if (manager.Ready == null || manager.Ready.IsFaulted || manager.Ready.IsCanceled)
                manager.ParseLevelJson(manager.levelData?.levelId ?? 1);
            var loading = manager.Ready;
            try
            {
                await loading;
                if (!this || request != refreshVersion || loading != manager.Ready) return;
                var columns = new[] { e_colorGrid1Rtf, e_colorGrid2Rtf, e_colorGrid3Rtf, e_colorGrid4Rtf, e_colorGrid5Rtf };
                GameUtils.RemoveAllChildren(e_boardRtf);
                GameUtils.RemoveAllChildren(e_beeRtf);
                GameUtils.RemoveAllChildren(e_letterRtf);
                GameUtils.RemoveAllChildren(e_trayGo.transform);
                manager.CreateHive(e_boardRtf);
                manager.CreateLetter(e_letterRtf);
                manager.CreateSlot(e_trayGo.transform);
                manager.CreateBee(e_beeRtf);
                if (isActiveAndEnabled && manager.levelData.bees.Exists(b => b.state == BeeState.Flying))
                    StartCoroutine(RestoreFlights(request));
                for (int i = 0; i < columns.Length; i++)
                {
                    GameUtils.RemoveAllChildren(columns[i]);
                    manager.CreateGrid(columns[i], i + 1);
                }
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }
    }
}
