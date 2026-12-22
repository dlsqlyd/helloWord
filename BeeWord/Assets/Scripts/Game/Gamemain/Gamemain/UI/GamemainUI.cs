using System;
using UnityEngine;

namespace Slot.Game
{
    public class GamemainUI : GamemainUIBase
    {
        private int refreshVersion;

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
