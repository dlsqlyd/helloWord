using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEditor;
using UnityEditor.AddressableAssets.Build;
using UnityEditor.AddressableAssets.Build.DataBuilders;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEditor.Build.Content;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.AddressableAssets.Initialization;
using UnityEngine.AddressableAssets.ResourceLocators;
using UnityEngine.AddressableAssets.ResourceProviders;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.ResourceManagement.Util;
using Debug = UnityEngine.Debug;

namespace DH.Asset.Editor
{

    public static class AssetEntryExtension
    {
        /// <summary>
        /// Create all entries for this addressable asset.  This will expand subassets (Sprites, Meshes, etc) and also different representations.
        /// </summary>
        /// <param name="entries">The list of entries to fill in.</param>
        /// <param name="isBundled">Whether the entry is bundles or not.  This will affect the load path.</param>
        /// <param name="providerType">The provider type for the main entry.</param>
        /// <param name="dependencies">Keys of dependencies</param>
        /// <param name="extraData">Extra data to append to catalog entries.</param>
        /// <param name="providerTypes">Any unknown provider types are added to this set in order to ensure they are not stripped.</param>
        public static void CreateCatalogEntriesCustom(this AddressableAssetEntry entry, List<ContentCatalogDataEntry> entries, bool isBundled, string providerType, IEnumerable<object> dependencies, object extraData, HashSet<Type> providerTypes)
        {
            string assetPath = entry.GetAssetLoadPath(isBundled, null);
            if (assetPath.EndsWith(".lua"))
            {
                List<object> keyList = entry.CreateKeyList();
                if (keyList.Count == 0)
                {
                    return;
                }
                entries.Add(new ContentCatalogDataEntry(typeof(TextAsset), assetPath, providerType, keyList, dependencies, extraData));
            }
            else
            {
                entry?.CreateCatalogEntries(entries, isBundled, providerType, dependencies, extraData, providerTypes);
            }
        }
    }
    
    [CreateAssetMenu(fileName = "SyncFastModeBuild.asset", menuName = "Addressable Assets/Data Builders/Sync Fast")]
    public class SyncFastModeBuild : BuildScriptFastMode
    {
        public override string Name
        {
            get { return "Sync Fast"; }
        }

        protected override TResult BuildDataImplementation<TResult>(AddressablesDataBuilderInput context)
        {
            TResult result = default(TResult);

            var timer = new Stopwatch();
            timer.Start();
            var aaSettings = context.AddressableSettings;
            var pathFormat = "{0}Library/com.unity.addressables/{1}_BuildScriptFastMode.json";

            //create runtime data
            var aaContext = new AddressableAssetsBuildContext
            {
                Settings = aaSettings,
                runtimeData = new ResourceManagerRuntimeData(),
                bundleToAssetGroup = null,
                locations = new List<ContentCatalogDataEntry>(),
                providerTypes = new HashSet<Type>() {typeof(AssetDatabaseProvider)}
            };
            aaContext.runtimeData.BuildTarget = context.Target.ToString();
            aaContext.runtimeData.LogResourceManagerExceptions = aaSettings.buildSettings.LogResourceManagerExceptions;
            aaContext.runtimeData.ProfileEvents = context.ProfilerEventsEnabled;
            aaContext.runtimeData.CatalogLocations.Add(new ResourceLocationData(
                new[] {ResourceManagerRuntimeData.kCatalogAddress},
                string.Format(pathFormat, "file://{UnityEngine.Application.dataPath}/../", "catalog"),
                typeof(ContentCatalogProvider),
                typeof(ContentCatalogData)));

            var errorString = ProcessAllGroups(aaContext);
            if (!string.IsNullOrEmpty(errorString))
                result = AddressableAssetBuildResult.CreateResult<TResult>(null, 0, errorString);

            if (result == null)
            {
                foreach (var io in aaSettings.InitializationObjects)
                {
                    if (io is IObjectInitializationDataProvider)
                        aaContext.runtimeData.InitializationObjects.Add((io as IObjectInitializationDataProvider)
                            .CreateObjectInitializationData());
                }

                var settingsPath = string.Format(pathFormat, "", "settings");
                WriteFile(settingsPath, JsonUtility.ToJson(aaContext.runtimeData), context.Registry);

                //save catalog
                var catalogData = new ContentCatalogData(aaContext.locations);
                if (m_legacy)
                    catalogData.ResourceProviderData.Add(
                        ObjectInitializationData.CreateSerializedInitializationData(typeof(LegacyResourcesProvider)));
                catalogData.ResourceProviderData.Add(ObjectInitializationData
                    .CreateSerializedInitializationData<AssetDatabaseProvider>());
                catalogData.InstanceProviderData =
                    ObjectInitializationData.CreateSerializedInitializationData(instanceProviderType.Value);
                catalogData.SceneProviderData =
                    ObjectInitializationData.CreateSerializedInitializationData(sceneProviderType.Value);
                WriteFile(string.Format(pathFormat, "", "catalog"), JsonUtility.ToJson(catalogData), context.Registry);


                //inform runtime of the init data path
                var runtimeSettingsPath =
                    string.Format(pathFormat, "file://{UnityEngine.Application.dataPath}/../", "settings");
                PlayerPrefs.SetString(Addressables.kAddressablesRuntimeDataPath, runtimeSettingsPath);
                result = AddressableAssetBuildResult.CreateResult<TResult>(settingsPath, aaContext.locations.Count);
            }

            if (result != null)
                result.Duration = timer.Elapsed.TotalSeconds;

            return result;
        }

        bool m_legacy = false;

        protected override string ProcessGroup(AddressableAssetGroup assetGroup,
            AddressableAssetsBuildContext aaContext)
        {
            var errorString = string.Empty;

            PlayerDataGroupSchema playerSchema = assetGroup.GetSchema<PlayerDataGroupSchema>();
            if (playerSchema != null)
            {
                m_legacy = CreateLocationsForPlayerData(playerSchema, assetGroup, aaContext.locations,
                    aaContext.providerTypes);
                return errorString;
            }

            BundledAssetGroupSchema bundleSchema = assetGroup.GetSchema<BundledAssetGroupSchema>();
            var typeName = typeof(AssetDatabaseProvider).FullName;

            var allEntries = new List<AddressableAssetEntry>();
            foreach (var a in assetGroup.entries)
                a.GatherAllAssets(allEntries, true, true, true);

            foreach (var a in allEntries)
                a.CreateCatalogEntriesCustom(aaContext.locations, false, typeName, null, null, aaContext.providerTypes);

            return errorString;
        }
    }
}