#if false  // [disabled] 依赖 AssetGraph/WeChatWASM/ToolSet 的旧打包工具，已整体注解
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;

using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;
using UnityEngine.AssetGraph;
using V1 = AssetBundleGraph;
using Model = UnityEngine.AssetGraph.DataModel.Version2;

namespace DH.Asset.Editor.CustomNode
{
    [UnityEngine.AssetGraph.CustomNode("Addressables/设置Addressable Group", 100)]
    public class SetAddressableGroup : Node
    {
        [SerializeField] private bool isAddressable;
        [SerializeField] private bool isAllLowerCase;
        [SerializeField] private string matchPattern;
        [SerializeField] private string addressPattern;
        [SerializeField] private string groupName;
        [SerializeField] private bool includeAddressInCatalog = true;
        [SerializeField] private bool includeGuidInCatalog = false;
        [SerializeField] private bool includeLabelsInCatalog = false;
        [SerializeField] private bool includeInBuild = true;
        [SerializeField] private BundledAssetGroupSchema.BundlePackingMode bundleMode = BundledAssetGroupSchema.BundlePackingMode.PackTogether;

        public override string ActiveStyle
        {
            get { return "node 3 on"; }
        }

        public override string InactiveStyle
        {
            get { return "node 3"; }
        }

        public override string Category
        {
            get { return groupName; }
        }

        public override void Initialize(Model.NodeData data)
        {
            isAddressable = true;
            isAllLowerCase = false;
            matchPattern = string.Empty;
            addressPattern = string.Empty;
            includeAddressInCatalog = true;
            includeGuidInCatalog = false;
            includeLabelsInCatalog = false;
            includeInBuild = true;
            bundleMode = BundledAssetGroupSchema.BundlePackingMode.PackTogether;

            data.AddDefaultInputPoint();
            data.AddDefaultOutputPoint();
        }

        public override Node Clone(Model.NodeData newData)
        {
            var newNode = new SetAddressableGroup
            {
                isAddressable = isAddressable,
                isAllLowerCase = isAllLowerCase,
                matchPattern = matchPattern,
                addressPattern = addressPattern,
                includeAddressInCatalog = includeAddressInCatalog,
                includeGuidInCatalog = includeGuidInCatalog,
                includeLabelsInCatalog = includeLabelsInCatalog,
                includeInBuild = includeInBuild,
                bundleMode = bundleMode,
            };

            newData.AddDefaultInputPoint();
            newData.AddDefaultOutputPoint();
            return newNode;
        }


        public override void OnInspectorGUI(NodeGUI node, AssetReferenceStreamManager streamManager,
            NodeGUIEditor editor, Action onValueChanged)
        {
            EditorGUILayout.HelpBox("Asset Address: Configure Asset Address with pattern.", MessageType.Info);
            editor.UpdateNodeName(node);

            GUILayout.Space(10f);

            var newAddressable = EditorGUILayout.ToggleLeft("Addressable", isAddressable);
            if (newAddressable != isAddressable)
            {
                isAddressable = newAddressable;
                onValueChanged();
            }

            var newGroupName = EditorGUILayout.TextField("Group Name", groupName);
            if (newGroupName != groupName)
            {
                groupName = newGroupName;
                onValueChanged();
            }

            var newMatchPattern = EditorGUILayout.TextField("Path Match Pattern", matchPattern);
            if (newMatchPattern != matchPattern)
            {
                matchPattern = newMatchPattern;
                onValueChanged();
            }

            using (new EditorGUI.DisabledScope(string.IsNullOrEmpty(newMatchPattern)))
            {
                var newAddressPattern = EditorGUILayout.TextField("Address Pattern", addressPattern);
                if (newAddressPattern != addressPattern)
                {
                    addressPattern = newAddressPattern;
                    onValueChanged();
                }

                var newAllLowerCase = EditorGUILayout.ToggleLeft("Set Address to Lower Case", isAllLowerCase);
                if (newAllLowerCase != isAllLowerCase)
                {
                    isAllLowerCase = newAllLowerCase;
                    onValueChanged();
                }
            }

            DrawToggle(ref includeAddressInCatalog,"Catalog是否写入地址",onValueChanged);
            DrawToggle(ref includeInBuild,"是否需要构建",onValueChanged);

            {
                var newValue = (BundledAssetGroupSchema.BundlePackingMode)EditorGUILayout.EnumPopup("资源打包方式",bundleMode);
                if (newValue != bundleMode)
                {
                    bundleMode = newValue;
                    onValueChanged();
                }
            }

            EditorGUILayout.HelpBox(
                "You can configure address with regular expression. Leave Path Match Pattern blank if you just want to use asset path as address.",
                MessageType.Info);
        }

        private void DrawToggle(ref bool value, string desc,Action onValueChanged)
        {
            var newValue = EditorGUILayout.Toggle(desc, value);
            if (value != newValue)
            {
                value = newValue;
                onValueChanged();
            }
        }


        public override bool OnAssetsReimported(Model.NodeData nodeData, AssetReferenceStreamManager streamManager, BuildTarget target,
            AssetPostprocessorContext ctx, bool isBuilding)
        {
            return !isBuilding;
        }

        public override void Prepare(BuildTarget target,
            Model.NodeData node,
            IEnumerable<PerformGraph.AssetGroups> incoming,
            IEnumerable<Model.ConnectionData> connectionsToOutput,
            PerformGraph.Output Output)
        {
            if (!AddressableAssetSettingsDefaultObject.SettingsExists)
            {
                throw new NodeException("Addressable Asset Settings not found.",
                    "Create Addressable Asset Settings object from Addressables window.");
            }

            ConfigureAddress(incoming);

            if (Output != null)
            {
                var dst = (connectionsToOutput == null || !connectionsToOutput.Any())
                    ? null
                    : connectionsToOutput.First();

                if (incoming != null)
                {
                    foreach (var ag in incoming)
                    {
                        Output(dst, ag.assetGroups);
                    }
                }
                else
                {
                    Output(dst, new Dictionary<string, List<AssetReference>>());
                }
            }
        }

        private static void ConfigureBundle(BundledAssetGroupSchema schema)
        {
            // New Addressables schemas use Unity's own providers by default.
#if UNITY_WEBGL
            schema.UseAssetBundleCache = false;
            schema.BundleNaming = BundledAssetGroupSchema.BundleNamingStyle.AppendHash;
#else
            schema.UseAssetBundleCache = true;
            schema.BundleNaming = BundledAssetGroupSchema.BundleNamingStyle.NoHash;
#endif
        }

        private void ConfigureAddress(IEnumerable<PerformGraph.AssetGroups> incoming)
        {
            var aaSettings = AddressableAssetSettingsDefaultObject.GetSettings(false);
            if (incoming == null || !incoming.Any(a => a.assetGroups.Values.Any(list => list.Any(item => item != null))))
            {
                return;
            }

            if (string.IsNullOrEmpty(groupName))
            {
                throw new NodeException("未设置组名称",
                    "在Inspector窗口设置groupName");
            }

            Regex match = null;
            var group = aaSettings.FindGroup(groupName);
            if (!group)
                group = aaSettings.CreateGroup(groupName, false, false, false, null, typeof(ContentUpdateGroupSchema), typeof(BundledAssetGroupSchema));

            foreach (var schema in group.Schemas)
            {
                var assetSchema = schema as BundledAssetGroupSchema;
                if (assetSchema != null)
                {
                    assetSchema.IncludeInBuild = includeInBuild;
                    assetSchema.UseAssetBundleCrc = false;
                    assetSchema.IncludeAddressInCatalog = includeAddressInCatalog;
                    assetSchema.IncludeLabelsInCatalog = includeLabelsInCatalog;
                    assetSchema.IncludeGUIDInCatalog = includeGuidInCatalog;
                    assetSchema.BundleMode = bundleMode;
                    assetSchema.BundleNaming = BundledAssetGroupSchema.BundleNamingStyle.NoHash;
                    assetSchema.InternalBundleIdMode =
                        BundledAssetGroupSchema.BundleInternalIdMode.GroupGuid;
                    assetSchema.Compression = BundledAssetGroupSchema.BundleCompressionMode.LZ4;
                    assetSchema.InternalIdNamingMode = BundledAssetGroupSchema.AssetNamingMode.GUID;
                    ConfigureBundle(assetSchema);
                }
            }

            HashSet<string> entries = new HashSet<string>();
            var oldEntries = group.entries;
            foreach (var item in oldEntries)
            {
                entries.Add(item.guid);
            }

            if (!string.IsNullOrEmpty(matchPattern))
            {
                match = new Regex(matchPattern);
            }

            foreach (var ag in incoming)
            {
                foreach (var g in ag.assetGroups.Keys)
                {
                    var assets = ag.assetGroups[g];
                    foreach (var a in assets)
                    {
                        if (a == null)
                        {
                            continue;
                        }

                        var guid = AssetDatabase.AssetPathToGUID(a.path);
                        if (string.IsNullOrEmpty(guid))
                            throw new NodeException("无法获取资源 GUID: " + a.path, "请检查资源路径。");
                        if (!isAddressable)
                        {
                            aaSettings.RemoveAssetEntry(guid, false);
                            continue;
                        }
                        var entry = group.GetAssetEntry(guid) ??
                                    aaSettings.CreateOrMoveEntry(guid, group, postEvent: false);
                        if (entry == null)
                            throw new NodeException("无法加入分组: " + a.path, "请检查 Addressables 配置。");

                        entries.Remove(guid);

                        if (match != null)
                        {
                            if (match.IsMatch(a.path))
                            {
                                entry.address = match.Replace(a.path, addressPattern);
                            }
                        }
                        else
                        {
                            entry.address = entry.AssetPath;
                        }

                        if (isAllLowerCase)
                        {
                            entry.address = entry.address.ToLower();
                        }
                    }
                }
            }

            foreach (var item in entries)
            {
                aaSettings.RemoveAssetEntry(item,postEvent:false);
            }
        }
    }
}

#endif  // [disabled]
