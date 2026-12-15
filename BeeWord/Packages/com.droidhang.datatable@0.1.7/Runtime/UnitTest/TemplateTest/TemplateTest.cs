#if DH_CONFIG_EXAMPLE
using DH.Config;
using DH.Config.Editor.UnitTest;
using UnityEngine;

namespace DH.Config.Template
{
    public class TemplateTest : MonoBehaviour
    {
        [ContextMenu("LoadTemplateCfg")]
        private void LoadTemplateCfg()
        {
            var loader = new AssetsConfigLoader();
            DataTableManager.SetLoadAdapter(loader);
            
            TemplateCfgCollection cfgCollection = new TemplateCfgCollection();
            var itemList = cfgCollection.GetDataByType(TestEnumType.Hero);

            foreach (var item in itemList)
            {
                Debug.Log(item.Id + " ");
            }

            var item1 = cfgCollection.GetDataById(2001);

            Debug.Log(item1.Type + " ");
        }

        [ContextMenu("LoadMultiLanguageConfig")]
        private void LoadMultiLanguageConfig()
        {
            MultiLanguageCfgCollection cfgCollection = new MultiLanguageCfgCollection();

            DataTableManager.LanguageChanged("cn");

            var item = cfgCollection.GetDataById("use_desc");

            Debug.Log(item.Name);

            DataTableManager.LanguageChanged("en");

            item = cfgCollection.GetDataById("use_desc");

            Debug.Log(item.Name);
        }
    }
}
#endif
