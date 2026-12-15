#if DH_CONFIG_EXAMPLE
using System;
using System.IO;
using DH.Config.Template;
using Newtonsoft.Json;
using Newtonsoft.Json.Bson;
using UnityEngine;

namespace DH.Config.Editor.UnitTest
{
    public class BsonTest : MonoBehaviour
    {
        [ContextMenu("Deserialize")]
        public void Deserialize()
        {
            DataTable<TemplateCfg> dataContainer;
            var serializer = new JsonSerializer();
            try
            {
                var configFile = File.ReadAllBytes("Assets/achievement.bson");
                using (var stream = new MemoryStream(configFile))
                {
                    using (var reader = new BsonDataReader(stream))
                    {
                        dataContainer = serializer.Deserialize<DataTable<TemplateCfg>>(reader);
                    }
                }
            }
            catch (Exception e)
            {
                Debug.LogError(e.ToString());
                return;
            }
        }
    }
}
#endif