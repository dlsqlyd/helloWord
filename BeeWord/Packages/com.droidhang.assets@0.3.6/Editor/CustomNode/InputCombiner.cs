using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.AssetGraph;
using UnityEngine.AssetGraph.DataModel.Version2;

namespace DH.Asset.Editor.CustomNode
{
    /// <summary>
    /// 将多个输入组合成一个输出
    /// </summary>
    
    [UnityEngine.AssetGraph.CustomNode("数据处理/数据合并", 100)]
    public class InputCombiner : Node
    {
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
            data.AddDefaultInputPoint();
            data.AddDefaultOutputPoint();
        }

        public override Node Clone(NodeData newData)
        {
            newData.AddDefaultInputPoint();
            newData.AddDefaultOutputPoint();
            return new InputCombiner();
        }

        public override bool OnAssetsReimported(NodeData nodeData, AssetReferenceStreamManager streamManager, BuildTarget target,
            AssetPostprocessorContext ctx, bool isBuilding)
        {
            return !isBuilding;
        }

        public override void OnInspectorGUI(NodeGUI node, AssetReferenceStreamManager streamManager, NodeGUIEditor editor,
            Action onValueChanged)
        { 
            EditorGUILayout.HelpBox("将多个输入数据合并为一个通道", MessageType.Info);
            editor.UpdateNodeName(node);
        }

        public override void Prepare(BuildTarget target, NodeData nodeData,
            IEnumerable<PerformGraph.AssetGroups> incoming, IEnumerable<ConnectionData> connectionsToOutput,
            PerformGraph.Output Output)
        {
            if(connectionsToOutput == null || Output == null) {
                return;
            }
            
            var outputSource = new List<AssetReference>();
            if (incoming != null)
            {
                foreach (var group in incoming)
                {
                    foreach (var item in group.assetGroups)
                    {
                        outputSource.AddRange(item.Value);
                    }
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