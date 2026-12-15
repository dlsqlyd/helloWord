using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public class PrefabUtil
{
    static Dictionary<string, PrefabInfo> localIdDic; //<localId,PrefabInfo>
    static Dictionary<GameObject, string> scriptLocalIdDic; //记录挂在某个物体下面的脚本的LocalId <GameObject,localId>
    static string prefabPath;

    const string LOG_TAG = "[UIScriptGenerator]";

    public static bool Read(GameObject prefab)
    {
        // 失败一律说清楚原因。以前这里直接 return false，调用方也直接 return，
        // 用户点完菜单什么反应都没有，只能猜是没选中、还是选错了、还是文件坏了。
        if (prefab == null)
        {
            Debug.LogError($"{LOG_TAG} 读取失败：当前没有选中任何物体。"
                           + "请先在 Project 面板里选中要生成脚本的 _ui / _obj prefab，再执行菜单。");
            return false;
        }

        prefabPath = AssetDatabase.GetAssetPath(prefab);
        if (string.IsNullOrEmpty(prefabPath))
        {
            Debug.LogError($"{LOG_TAG} 读取失败：「{prefab.name}」不在 Assets 目录里（不是工程资源），"
                           + "拿不到资源路径。请选中 Project 面板里的 prefab 资源，而不是场景里的实例。");
            return false;
        }

        if (!prefabPath.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
        {
            string ext = Path.GetExtension(prefabPath);
            Debug.LogError($"{LOG_TAG} 读取失败：「{prefabPath}」不是 .prefab 文件"
                           + (string.IsNullOrEmpty(ext) ? "（没有扩展名）" : $"（扩展名是 {ext}）")
                           + "。常见原因是选中了 prefab 里面的子节点、或者选中了 .cs / .asset。"
                           + "请选中 prefab 资源本身。");
            return false;
        }

        if (!File.Exists(prefabPath))
        {
            Debug.LogError($"{LOG_TAG} 读取失败：文件不存在 —— {prefabPath}。"
                           + "可能是资源被删了但 Project 面板没刷新，先右键 Refresh 一次。");
            return false;
        }

        localIdDic = new Dictionary<string, PrefabInfo>();
        scriptLocalIdDic = new Dictionary<GameObject, string>();
        try
        {
            var lines = File.ReadAllLines(prefabPath);
            FillPrefabInfo(lines);
        }
        catch (Exception e)
        {
            // 解析炸了也要说清楚炸在哪一行附近，不然只有一条 NullReference 无从下手。
            Debug.LogError($"{LOG_TAG} 解析 prefab 失败：{prefabPath}\n{e}");
            localIdDic = new Dictionary<string, PrefabInfo>();
            scriptLocalIdDic = new Dictionary<GameObject, string>();
            return false;
        }

        return true;
    }

    private static void FillPrefabInfo(string[] lines)
    {
        List<string> lineList = new List<string>();
        PrefabInfo select = null;
        string selectLocalId = string.Empty;
        foreach (var line in lines)
        {
            if (line.StartsWith("%"))
                continue;

            if (line.StartsWith("---"))
            {
                if (select == null)
                {
                    selectLocalId = FindLocalId(line);
                    select = new PrefabInfo();
                    lineList.Add(line);
                }
                else
                {
                    select.Fill(lineList);
                    PutInfo(selectLocalId, select);
                    selectLocalId = FindLocalId(line);
                    lineList = new List<string>();
                    select = new PrefabInfo();
                    lineList.Add(line);
                }

                continue;
            }

            lineList.Add(line);
        }

        if (select == null)
            throw new InvalidDataException(
                $"文件里没有任何以 --- 开头的 YAML 对象，不是有效的 prefab：{prefabPath}");

        select.Fill(lineList);
        PutInfo(selectLocalId, select);
    }

    /// <summary>
    /// 收进 localId 表。同一个 localId 出现两次说明文件已损坏，
    /// 这里直接抛出去让 Read 的 catch 带上路径一起报，别让它变成一个没有上下文的 ArgumentException。
    /// </summary>
    private static void PutInfo(string localId, PrefabInfo info)
    {
        if (localIdDic.ContainsKey(localId))
            throw new InvalidDataException(
                $"localId {localId} 在 prefab 里重复出现，文件可能已损坏：{prefabPath}");
        localIdDic.Add(localId, info);
    }

    private static string FindLocalId(string str)
    {
        bool temp = false;
        StringBuilder sb = new StringBuilder();
        foreach (var item in str)
        {
            if (item == ' ')
            {
                temp = false;
            }

            if (temp)
            {
                sb.Append(item);
            }

            if (item == '&')
            {
                temp = true;
            }
        }

        return sb.ToString();
    }

    public static void AddScript(string selfGuid, string selfLocalId, string parentLocalId, Dictionary<string, string> baseVariableDic)
    {
        if (localIdDic.TryGetValue(selfLocalId, out PrefabInfo value))
        {
            value.ReinitBaseVariable(baseVariableDic);
        }
        else
        {
            var prefabInfo = PrefabInfo.CreatePrefabInfo(selfGuid, selfLocalId, parentLocalId, baseVariableDic);
            localIdDic.Add(selfLocalId, prefabInfo);
            localIdDic[parentLocalId].AddComponent(selfLocalId);
        }
    }

    public static string GetScriptLocalId(GameObject go, Type type)
    {
        if (scriptLocalIdDic.TryGetValue(go, out string value))
        {
            return value;
        }
        else
        {
            string selfLocalId = string.Empty;
            if (go.GetComponent(type) != null)
                selfLocalId = GlobalObjectId.GetGlobalObjectIdSlow(go.GetComponent(type)).targetObjectId.ToString();
            else
            {
                var tempGo = new GameObject(go.name);
                selfLocalId = GlobalObjectId.GetGlobalObjectIdSlow(tempGo).targetObjectId.ToString();
                GameObject.DestroyImmediate(tempGo);
            }

            scriptLocalIdDic.Add(go, selfLocalId);
            return selfLocalId;
        }
    }

    public static void Write()
    {
        StringBuilder sb = new StringBuilder();
        sb.AppendLine("%YAML 1.1");
        sb.AppendLine("%TAG !u! tag:unity3d.com,2011:");
        foreach (var item in localIdDic.Values)
        {
            sb.AppendLine(item.ToString());
        }

        File.WriteAllText(prefabPath, sb.ToString());
    }

    class PrefabInfo
    {
        List<string> beforeComponent = new List<string>();
        List<string> components = new List<string>();
        List<string> afterComponent = new List<string>();
        List<string> baseVariable = new List<string>(); //脚本自动生成的变量值≈
        List<string> variable = new List<string>(); //派生类加上的变量值

        enum LineType
        {
            beforeComponent,
            components,
            afterComponent,
            baseVariable,
            variable
        }

        public void Fill(List<string> lines)
        {
            LineType lineType = LineType.beforeComponent;
            foreach (var line in lines)
            {
                if (lineType == LineType.beforeComponent && line.StartsWith("  - component"))
                {
                    lineType = LineType.components;
                }

                if (lineType == LineType.components && !line.StartsWith("  - component"))
                {
                    lineType = LineType.afterComponent;
                }

                if (line.StartsWith("  e_"))
                {
                    lineType = LineType.baseVariable;
                }

                if (lineType == LineType.baseVariable && !line.StartsWith("  e_"))
                {
                    lineType = LineType.variable;
                }

                switch (lineType)
                {
                    case LineType.beforeComponent:
                        beforeComponent.Add(line);
                        break;
                    case LineType.components:
                        components.Add(line);
                        break;
                    case LineType.afterComponent:
                        afterComponent.Add(line);
                        break;
                    case LineType.baseVariable:
                        baseVariable.Add(line);
                        break;
                    case LineType.variable:
                        variable.Add(line);
                        break;
                }
            }
        }

        public void AddComponent(string localId)
        {
            components.Add($"  - component: {{fileID: {localId}}}");
        }

        public void ReinitBaseVariable(Dictionary<string, string> baseVariableDic)
        {
            baseVariable.Clear();
            foreach (var item in baseVariableDic)
            {
                baseVariable.Add($"  {item.Key}: {{fileID: {item.Value}}}");
            }
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var line in beforeComponent)
            {
                sb.AppendLine(line);
            }

            foreach (var line in components)
            {
                sb.AppendLine(line);
            }

            foreach (var line in afterComponent)
            {
                sb.AppendLine(line);
            }

            foreach (var line in baseVariable)
            {
                sb.AppendLine(line);
            }

            foreach (var line in variable)
            {
                sb.AppendLine(line);
            }

            return sb.ToString().Substring(0, sb.Length - 1); //去掉新的空行\n
        }

        public static PrefabInfo CreatePrefabInfo(string selfGuid, string selfLocalId, string parentLocalId, Dictionary<string, string> baseVariableDic)
        {
            var prefabInfo = new PrefabInfo();
            prefabInfo.beforeComponent.Add($"--- !u!114 &{selfLocalId}");
            prefabInfo.beforeComponent.Add($"MonoBehaviour:");
            prefabInfo.beforeComponent.Add("  m_ObjectHideFlags: 0");
            prefabInfo.beforeComponent.Add("  m_CorrespondingSourceObject: {fileID: 0}");
            prefabInfo.beforeComponent.Add("  m_PrefabInstance: {fileID: 0}");
            prefabInfo.beforeComponent.Add("  m_PrefabAsset: {fileID: 0}");
            prefabInfo.beforeComponent.Add($"  m_GameObject: {{fileID: {parentLocalId}}}");
            prefabInfo.beforeComponent.Add("  m_Enabled: 1");
            prefabInfo.beforeComponent.Add("  m_EditorHideFlags: 0");
            prefabInfo.beforeComponent.Add($"  m_Script: {{fileID: 11500000, guid: {selfGuid}, type: 3}}");
            prefabInfo.beforeComponent.Add("  m_Name: ");
            prefabInfo.beforeComponent.Add("  m_EditorClassIdentifier: ");
            prefabInfo.ReinitBaseVariable(baseVariableDic);
            return prefabInfo;
        }
    }
}