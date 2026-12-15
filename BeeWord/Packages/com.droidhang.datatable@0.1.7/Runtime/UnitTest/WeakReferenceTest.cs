#if DH_CONFIG_EXAMPLE
using System;
using DH.Config.Template;
using UnityEngine;

namespace DH.Config.Editor.UnitTest
{
    public class WeakReferenceTest : MonoBehaviour
    {
        [ContextMenu("Test")]
        private void Test()
        {
            Create();
            DataTableManager.LanguageChanged("cn");
            GC.Collect();
            DataTableManager.LanguageChanged("en");
        }

        private void Create()
        {
            for (int i = 0; i < 10; i++)
            {
                var item = new LocalizeCollectionBase<TemplateCfg>();
            }
        }
    }
}
#endif