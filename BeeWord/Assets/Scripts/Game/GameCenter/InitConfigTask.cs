using DH.Config;
using DHFramework;
using Slot.Config;
using SP.Framework;
using ConfigLoader = SP.Framework.ConfigLoader;

namespace Slot.Game
{
    public class InitConfigTask : TaskBase
    {
        public override void StartTask()
        {
            var loader = new ConfigLoader();
            DataTableManager.SetLoadAdapter(loader);

#if UNITY_EDITOR
                DataTableManager.CurSerializerType = DataTableManager.SerializerType.Json;
#else
                DataTableManager.CurSerializerType = DataTableManager.SerializerType.MsgPack;
#endif
            using (var bench = new Benchmark("[Slot] 配置初始化"))
            {
                ConfigCenter.InitConfigs(() => {
                    IsDone = true;
                });
            }
        }
    }
}