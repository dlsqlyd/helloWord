using SP.Framework;
namespace Slot.Game
{
    public class GameMainUIBase : BaseUI
    {
        public const string PrefabPath = "prefabs/ui/gamemain/game_main_ui.prefab";
        public override void Init() { }
        public override void Refresh() { }
        public GameMainItem[] Items => GetComponentsInChildren<GameMainItem>(true);
    }
}
