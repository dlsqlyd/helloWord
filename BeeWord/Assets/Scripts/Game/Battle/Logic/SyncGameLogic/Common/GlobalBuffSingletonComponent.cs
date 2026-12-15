using System.Collections.Generic;

namespace BGame.Battle
{
    public class GlobalBuffSingletonComponent : SingletonComponent
    {
        public MapList<int, int> AtkGlobalBuffDatas = new MapList<int, int>();
        public MapList<int, int> DefGlobalBuffDatas = new MapList<int, int>();

        public override void Clear()
        {
            AtkGlobalBuffDatas.Clear();
            DefGlobalBuffDatas.Clear();
        }
    }
}