using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine.AssetGraph;
using UnityEngine.AssetGraph.DataModel.Version2;

namespace DH.Asset.Editor.CustomNode
{
    /// <summary>
    /// 
    /// </summary>
    
    [UnityEngine.AssetGraph.CustomNode("数据处理/数据排除", 100)]
    public class InputExcluder : Node
    {
        private const string ExcludeLabel = "排除数据";
        
        public override string ActiveStyle {
            get {
                return "node 1 on";
            }
        }

        public override string InactiveStyle {
            get {
                return "node 1";
            }
        }

        public override string Category {
            get {
                return "Processor";
            }
        }
        
        public override void Initialize(NodeData data)
        {
            data.AddInputPoint("整体数据");
            data.AddInputPoint(ExcludeLabel);
            data.AddDefaultOutputPoint();
        }

        public override Node Clone(NodeData newData)
        {
            newData.AddInputPoint("整体数据");
            newData.AddInputPoint(ExcludeLabel);
            newData.AddDefaultOutputPoint();
            return new InputCombiner();
        }

        public override void OnInspectorGUI(NodeGUI node, AssetReferenceStreamManager streamManager, NodeGUIEditor editor,
            Action onValueChanged)
        {
            EditorGUILayout.HelpBox("排除数据并输出", MessageType.Info);
            editor.UpdateNodeName(node);
        }
        
        public override bool OnAssetsReimported(NodeData nodeData, AssetReferenceStreamManager streamManager, BuildTarget target,
            AssetPostprocessorContext ctx, bool isBuilding)
        {
            return !isBuilding;
        }

        public override void Prepare(BuildTarget target, NodeData nodeData, IEnumerable<PerformGraph.AssetGroups> incoming, IEnumerable<ConnectionData> connectionsToOutput,
            PerformGraph.Output Output)
        {
            if(connectionsToOutput == null || Output == null) {
                return;
            }

            var excludePoint = nodeData.InputPoints.FirstOrDefault(x => x.Label == ExcludeLabel);
            var outputSource = new List<AssetReference>();
            var excludeSource = new List<AssetReference>();
            if (incoming != null)
            {
                foreach (var group in incoming)
                {
                    if (group.connection.ToNodeConnectionPointId == excludePoint?.Id)
                    {
                        foreach (var item in group.assetGroups)
                        {
                            excludeSource.AddRange(item.Value);
                        }
                    }
                    else
                    {
                        foreach (var item in group.assetGroups)
                        {
                            outputSource.AddRange(item.Value);
                        }
                    }
                }

                foreach (var item in excludeSource)
                {
                    outputSource.RemoveAll(x => x.path == item.path);
                }
            }

            var dst = (connectionsToOutput == null || !connectionsToOutput.Any())? 
                null : connectionsToOutput.First();

            if (Output != null)
            {
                Output(dst, new Dictionary<string, List<AssetReference>>() {{"0", outputSource}});
            }
        }
    }
}