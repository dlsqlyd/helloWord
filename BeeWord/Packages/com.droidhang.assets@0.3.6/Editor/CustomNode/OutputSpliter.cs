using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;
using UnityEngine.AssetGraph;
using V1 = AssetBundleGraph;
using Model = UnityEngine.AssetGraph.DataModel.Version2;

namespace DH.Asset.Editor.CustomNode
{
    /// <summary>
    /// 将一个输入分成多个输出
    /// 每个输出节点数据相同
    /// </summary>
    [UnityEngine.AssetGraph.CustomNode("数据处理/数据分离", 100)]
    public class OutputSpliter : Node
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
        
        public override void Initialize(Model.NodeData data)
        {
            data.AddDefaultInputPoint();
            data.AddDefaultOutputPoint();
        }

        public override Node Clone(Model.NodeData newData)
        {
            var node = new OutputSpliter();
            newData.AddDefaultInputPoint();
            newData.AddDefaultOutputPoint();
            return node;
        }

        public override void OnInspectorGUI(NodeGUI node, AssetReferenceStreamManager streamManager, NodeGUIEditor editor,
            Action onValueChanged)
        {
            EditorGUILayout.HelpBox("将单个数据流分拆为多个，传递到多个节点进行处理", MessageType.Info);
            editor.UpdateNodeName(node);

            GUILayout.Space(10f);
            
            if (GUILayout.Button("增加通道"))
            {
                var point = node.Data.AddOutputPoint($"通道{node.Data.OutputPoints.Count}");
                onValueChanged();
                if (node != null) {
                    // event must raise to propagate change to connection associated with point
                    NodeGUIUtility.NodeEventHandler(new NodeEvent(NodeEvent.EventType.EVENT_CONNECTIONPOINT_LABELCHANGED, node, Vector2.zero, GetConnectionPoint(node.Data, point.Id)));
                }
            }
            
            if (GUILayout.Button("删除通道") && node.Data.OutputPoints.Count > 1)
            {
                var index = node.Data.OutputPoints.Count - 1;
                var point = node.Data.OutputPoints[index];
                // remove last
                node.Data.OutputPoints.RemoveAt(index);
                onValueChanged();
                // event must raise to remove connection associated with point
                NodeGUIUtility.NodeEventHandler(new NodeEvent(NodeEvent.EventType.EVENT_CONNECTIONPOINT_DELETED, node, Vector2.zero, point));
            }
        }
        
        public Model.ConnectionPointData GetConnectionPoint(Model.NodeData n, string pointId) {
            Model.ConnectionPointData p = n.OutputPoints.Find(v => v.Id == pointId);
            UnityEngine.Assertions.Assert.IsNotNull(p);
            return p;
        }
        
        public override void Prepare(BuildTarget target, Model.NodeData nodeData,
            IEnumerable<PerformGraph.AssetGroups> incoming, IEnumerable<Model.ConnectionData> connectionsToOutput,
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

            if (Output != null)
            {
                foreach (var item in connectionsToOutput)
                {
                    Output(item, new Dictionary<string, List<AssetReference>>() {{"0", outputSource}});
                }
            }
        }
    }
}