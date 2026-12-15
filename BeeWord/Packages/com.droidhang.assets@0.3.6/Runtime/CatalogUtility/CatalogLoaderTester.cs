using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.AddressableAssets.ResourceLocators;
using Debug = UnityEngine.Debug;

namespace DH.Asset.CatalogUtility
{
    public class CatalogLoaderTester : MonoBehaviour
    {
        [ContextMenu("DoSerializeTest")]
        public void DoSerializeTest()
        {
            var sw = Stopwatch.StartNew();
            const string dataPath = "catalog_server.json";
            var data = File.ReadAllText(dataPath);
            var contentCatalog = JsonUtility.FromJson<ContentCatalogData>(data);
            var locatorMap = contentCatalog.CreateLocator();
            List<ContentCatalogDataEntry> entries = new List<ContentCatalogDataEntry>();
            foreach (var item in locatorMap.Locations)
            {
                foreach (var loc in item.Value)
                {
                    var dep = new List<string>();
                    if (loc.Dependencies == null)
                    {
                        dep = null;
                    }
                    else
                    {
                        foreach (var dependency in loc.Dependencies)
                        {
                            dep.Add(dependency.PrimaryKey);
                        }
                    }
            
                    entries.Add(new ContentCatalogDataEntry(loc.ResourceType,
                        loc.InternalId,
                        loc.ProviderId,
                        new List<object>(){loc.PrimaryKey},
                        dep
                        ,loc.Data));
                }
            }
            sw.Stop();
            Debug.Log($"Read original used time {sw.ElapsedMilliseconds} ms");
            
            if (File.Exists("custom_catalog.bytes"))
            {
                File.Delete("custom_catalog.bytes");
            }
            
            sw = Stopwatch.StartNew();
            using (var stream = new FileStream("custom_catalog.bytes",FileMode.OpenOrCreate,FileAccess.Write))
            {
                stream.Position = 0;
                using (var writer = new BinaryWriter(stream))
                {
                    CustomCatalogSerializer.CustomSerializeToStream(entries,writer);
                }
            }
            sw.Stop();
            Debug.Log($"Write file used time {sw.ElapsedMilliseconds} ms");

            sw = Stopwatch.StartNew();
            using (var stream = new FileStream("custom_catalog.bytes",FileMode.Open,FileAccess.Read))
            {
                using (var writer = new BinaryReader(stream))
                {
                    var locator = CustomCatalogSerializer.CustomDeserializeStream(writer);
                }
            }
            sw.Stop();
            Debug.Log($"Read file used time {sw.ElapsedMilliseconds} ms");
        }
    }
}