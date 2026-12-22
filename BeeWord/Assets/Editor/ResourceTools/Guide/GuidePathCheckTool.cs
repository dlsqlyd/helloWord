#if false  // [disabled] Config/Proto/Data 已删除，老工具脚本注解
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using DH.Config;
using Slot.Config;
using Slot.Game.Match3;
using SP.Framework;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEngine;

namespace Slot.Editor
{
    /// <summary>
    /// 引导路径检查的问题分类
    /// </summary>
    internal enum GuidePathIssueType
    {
        ConfigValueFormat,     // 配置取值形态异常 例如反斜杠或空路径段
        UiPathMissing,         // uiPath 指向的界面 Prefab 资产不存在
        UiAddressMissing,      // 界面 Prefab 物理存在但未注册 Addressables 地址
        UiPathRequired,        // 路径字段非空但 uiPath 为空 运行时目标必然解析不到
        ComponentPathMissing,  // compentPath 在界面 Prefab 中不存在
        DragTargetPathMissing, // dragTargetCompentPath 在界面 Prefab 中不存在
        DragPairInvalid,       // 拖拽步骤缺少起点或终点
        RuntimeDependent,      // 路径含运行时动态段 静态无法判定 需人工验证
    }

    /// <summary>
    /// 路径逐段解析的结论
    /// </summary>
    internal enum GuidePathResolveStatus
    {
        Ok,            // 全部路径段在 Prefab 静态层级中命中
        OkWithRuntime, // 全部命中 但途中经过运行时动态段 结论属于推断
        RuntimeDynamic, // 遇到无法静态展开的动态段 该段之后的路径无法判定
        Missing,       // 静态段缺失 可确定为配置错误
    }

    /// <summary>
    /// 路径逐段解析的中间结果
    /// </summary>
    internal class GuidePathResolveResult
    {
        internal GuidePathResolveStatus Status;                             // 解析结论
        internal string FailSegment;                                        // 未命中的路径段 仅 Missing 与 RuntimeDynamic 有值
        internal string FailPrefix;                                         // 未命中段之前的已解析前缀
        internal Transform FailParent;                                      // 未命中段的父节点 用于给出候选子节点
        internal readonly List<string> RuntimeSegments = new List<string>(); // 路径中命中的运行时动态段
        internal readonly List<string> CrossPrefabHops = new List<string>(); // 跨 Prefab 推断链 记录每跳进入的资产
    }

    /// <summary>
    /// 单条检查结果
    /// </summary>
    internal class GuidePathCheckItem
    {
        internal GuidePathIssueType IssueType; // 问题分类
        internal string Title;                 // 结果标题 一句话描述问题
        internal string Detail;                // 明细 含配置定位串或解析过程
        internal string Hint;                  // 附加提示 例如近似节点名与跨 Prefab 推断链
        internal UnityEngine.Object Asset;      // 用于窗口内定位的资源对象 可能为空
    }

    /// <summary>
    /// 引导(Tutorial)目标路径检查工具 只读校验 uiPath / compentPath / dragTargetCompentPath 是否真实可达
    /// 校验语义对齐 GuideUI 的 FindBaseUI 与 FindComponent 不修改任何配置与资源
    /// </summary>
    public class GuidePathCheckTool : EditorWindow
    {
        #region Field

        private const string ResourceRoot = "Assets/GameRes";              // 资源根目录 Addressables 地址即去掉该前缀后的相对路径
        private const string PrefabSearchRoot = "Assets/GameRes/prefabs";  // 运行时动态子界面的同名 Prefab 搜索范围
        private const string SceneObjectPrefix = "scene_root";             // compentPath 以该前缀开头时运行时走 GameObject.Find
        private const int MaxCandidateCount = 20;                          // 提示中最多列出的候选子节点数量

        private const string ComponentPathField = "compentPath";            // 点击或拖拽起点的字段标识
        private const string DragTargetPathField = "dragTargetCompentPath"; // 拖拽终点的字段标识

        private static readonly GuidePathIssueType[] IssueTypeOrder = (GuidePathIssueType[])Enum.GetValues(typeof(GuidePathIssueType)); // 报告与界面中的分类展示顺序

        private readonly List<GuidePathCheckItem> _items = new List<GuidePathCheckItem>(); // 全部检查结果
        private readonly Dictionary<GuidePathIssueType, bool> _foldouts = new Dictionary<GuidePathIssueType, bool>(); // 分组展开状态
        private readonly Dictionary<string, GameObject> _prefabAssetCache = new Dictionary<string, GameObject>(); // 同名 Prefab 查找缓存 避免重复 FindAssets

        private HashSet<string> _addressSet; // 全部 Addressables 地址 为空表示地址检查不可用
        private Vector2 _scrollPos;          // 结果区滚动位置
        private string _loadError;           // 配置加载错误 为空表示加载成功
        private string _addressError;        // 地址收集错误 为空表示地址检查可用
        private string _summary;             // 摘要文本
        private string _lastExportPath;      // 最近一次导出报告的路径
        private int _stepCount;              // 本次检查的引导步骤条数
        private int _pathCount;              // 本次检查的路径字段条数
        private int _codeResolvedPathCount;  // 根据界面加载或节点生成代码确认可达的动态路径条数
        private int _runtimePathCount;       // 依赖运行时动态段的路径条数

        #endregion

        #region Interface

        public static void OpenWindow()
        {
            var window = GetWindow<GuidePathCheckTool>();
            window.titleContent = new GUIContent("引导路径检查");
            window.minSize = new Vector2(760f, 420f);
            window.RunCheck();
        }

        #endregion

        #region Window

        private void OnGUI()
        {
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("开始检查", GUILayout.Width(90f)))
                RunCheck();
            if (GUILayout.Button("导出报告", GUILayout.Width(90f)))
                ExportReport();
            if (GUILayout.Button("复制报告", GUILayout.Width(90f)))
                CopyReport();
            EditorGUILayout.LabelField("范围：Tutorial 表的 uiPath / compentPath / dragTargetCompentPath", EditorStyles.miniLabel);
            EditorGUILayout.EndHorizontal();

            if (!string.IsNullOrEmpty(_loadError))
                EditorGUILayout.HelpBox($"配置加载失败：{_loadError}", MessageType.Error);
            if (!string.IsNullOrEmpty(_addressError))
                EditorGUILayout.HelpBox(_addressError, MessageType.Warning);
            if (!string.IsNullOrEmpty(_summary))
                EditorGUILayout.LabelField(_summary);
            if (!string.IsNullOrEmpty(_lastExportPath))
                EditorGUILayout.LabelField($"最近导出：{_lastExportPath}", EditorStyles.miniLabel);

            _scrollPos = EditorGUILayout.BeginScrollView(_scrollPos);
            foreach (var issueType in IssueTypeOrder)
            {
                var group = _items.Where(i => i.IssueType == issueType).ToList();
                if (group.Count == 0)
                    continue;

                bool isFoldout;
                if (!_foldouts.TryGetValue(issueType, out isFoldout))
                    isFoldout = true;
                isFoldout = EditorGUILayout.Foldout(isFoldout, $"{GetIssueTypeName(issueType)}（{group.Count}）");
                _foldouts[issueType] = isFoldout;
                if (!isFoldout)
                    continue;

                EditorGUI.indentLevel++;
                foreach (var item in group)
                    DrawItem(item);
                EditorGUI.indentLevel--;
            }

            if (_items.Count == 0 && string.IsNullOrEmpty(_loadError))
                EditorGUILayout.LabelField("未发现问题");
            EditorGUILayout.EndScrollView();
        }

        private static void DrawItem(GuidePathCheckItem item)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField(item.Title, EditorStyles.boldLabel);
            if (!string.IsNullOrEmpty(item.Detail))
                EditorGUILayout.LabelField(item.Detail);
            if (!string.IsNullOrEmpty(item.Hint))
                EditorGUILayout.LabelField($"提示：{item.Hint}");

            EditorGUILayout.BeginHorizontal();
            if (item.Asset != null && GUILayout.Button("定位资源", GUILayout.Width(80f)))
            {
                Selection.activeObject = item.Asset;
                EditorGUIUtility.PingObject(item.Asset);
            }
            if (GUILayout.Button("复制明细", GUILayout.Width(80f)))
            {
                EditorGUIUtility.systemCopyBuffer = $"{item.Title}\n{item.Detail}";
                Debug.Log($"引导路径检查：已复制明细 {item.Title}");
            }
            EditorGUILayout.EndHorizontal();
            EditorGUILayout.EndVertical();
        }

        #endregion

        #region Check

        private void RunCheck()
        {
            _items.Clear();
            _foldouts.Clear();
            _prefabAssetCache.Clear();
            _addressSet = null;
            _loadError = null;
            _addressError = null;
            _summary = null;
            _stepCount = 0;
            _pathCount = 0;
            _codeResolvedPathCount = 0;
            _runtimePathCount = 0;

            float startTime = (float)EditorApplication.timeSinceStartup;
            try
            {
                InitializeConfigLoader();
                try
                {
                    CollectAddressables();
                }
                catch (Exception e)
                {
                    // 地址收集失败只影响地址校验 不应中断路径检查
                    _addressSet = null;
                    _addressError = $"Addressables 地址收集失败，地址检查已跳过：{e.Message}";
                }
                CheckTutorialSteps();
            }
            catch (Exception e)
            {
                // 配置加载或读取异常必须暴露 否则会被误读成"路径不存在"
                _loadError = e.Message;
                Debug.LogError($"[GuidePathCheckTool] 检查中断：{e}");
            }

            float cost = (float)EditorApplication.timeSinceStartup - startTime;
            _summary = $"检查完成：引导步骤 {_stepCount} 条 / 路径字段 {_pathCount} 条（代码确认动态路径 {_codeResolvedPathCount} 条）" +
                       $" / 问题 {_items.Count - _runtimePathCount} 条 / 需人工验证 {_runtimePathCount} 条 / 耗时 {cost:F2}s";
            Debug.Log($"[GuidePathCheckTool] {_summary}");
            Repaint();
        }

        private static void InitializeConfigLoader()
        {
            // 与 SkillResCheckTool 保持一致 只加载本工具需要的表 不触碰 ConfigCenter 全局状态
            DataTableManager.SetLoadAdapter(new ConfigLoader());
            DataTableManager.CurSerializerType = DataTableManager.SerializerType.Json;
        }

        private void CollectAddressables()
        {
            var settings = AddressableAssetSettingsDefaultObject.Settings;
            if (settings == null)
            {
                _addressError = "Addressables 设置不可用，地址检查已跳过（物理资源检查仍然有效）";
                return;
            }

            _addressSet = new HashSet<string>();
            foreach (var group in settings.groups)
            {
                if (group == null)
                    continue;
                foreach (var entry in group.entries)
                {
                    if (entry == null || string.IsNullOrEmpty(entry.address))
                        continue;
                    _addressSet.Add(entry.address);
                }
            }
        }

        private void CheckTutorialSteps()
        {
            var collection = new TutorialCfgCollection();
            collection.Load();

            foreach (var cfg in collection.DataItems)
            {
                if (cfg == null)
                    continue;

                _stepCount++;
                string uiPath = cfg.UiPath;
                GameObject uiPrefab = null;

                if (!string.IsNullOrEmpty(uiPath))
                {
                    _pathCount++;
                    uiPrefab = CheckUiPath(cfg, uiPath);
                }

                CheckStepPath(cfg, uiPrefab, uiPath, cfg.CompentPath, ComponentPathField, GuidePathIssueType.ComponentPathMissing);
                CheckStepPath(cfg, uiPrefab, uiPath, cfg.DragTargetCompentPath, DragTargetPathField, GuidePathIssueType.DragTargetPathMissing);
                CheckDragPair(cfg);
            }
        }

        /// <summary>
        /// 校验 uiPath 并返回可继续向内解析的界面 Prefab 加载失败返回 null
        /// </summary>
        private GameObject CheckUiPath(TutorialCfg cfg, string uiPath)
        {
            if (HasInvalidPathFormat(uiPath))
            {
                AddItem(new GuidePathCheckItem
                {
                    IssueType = GuidePathIssueType.ConfigValueFormat,
                    Title = $"Tutorial/{cfg.Id} uiPath 取值形态异常：\"{DescribeValue(uiPath)}\"",
                    Detail = "uiPath 应为 Assets/GameRes 下的相对路径 例如 prefabs/ui/main/main_ui.prefab",
                    Hint = "取值不应含反斜杠或空路径段 需要回到 fa_excel 源表修改",
                });
                // 形态异常必然导致加载失败 不再追加资源缺失结论 避免同根因双报
                return null;
            }

            string assetPath = $"{ResourceRoot}/{uiPath}";
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            if (prefab == null)
            {
                AddItem(new GuidePathCheckItem
                {
                    IssueType = GuidePathIssueType.UiPathMissing,
                    Title = $"Tutorial/{cfg.Id} uiPath 界面资源缺失：{uiPath}",
                    Detail = $"期望资产：{assetPath} / 运行时 UIManager.LoadNewUI 通过 ResMgr.InstantiateAsync(uiPath) 加载 该界面永远打不开",
                    Hint = BuildApproximateAssetHint(uiPath),
                });
                return null;
            }

            if (_addressSet != null && !_addressSet.Contains(uiPath))
            {
                AddItem(new GuidePathCheckItem
                {
                    IssueType = GuidePathIssueType.UiAddressMissing,
                    Title = $"Tutorial/{cfg.Id} uiPath 未注册 Addressable 地址：{uiPath}",
                    Detail = "资产存在但 Addressables 中无该地址 运行时 UIManager.LoadNewUI 会加载失败",
                    Asset = prefab,
                });
            }

            return prefab;
        }

        /// <summary>
        /// 校验单个目标路径字段 语义对齐 GuideUI.FindBaseUI 与 GuideUI.FindComponent
        /// </summary>
        private void CheckStepPath(TutorialCfg cfg, GameObject uiPrefab, string uiPath, string path, string fieldName, GuidePathIssueType missingType)
        {
            if (string.IsNullOrEmpty(path))
                return;

            _pathCount++;

            if (HasInvalidPathFormat(path))
            {
                AddItem(new GuidePathCheckItem
                {
                    IssueType = GuidePathIssueType.ConfigValueFormat,
                    Title = $"Tutorial/{cfg.Id} {fieldName} 取值形态异常：\"{DescribeValue(path)}\"",
                    Detail = $"配置值：{path}",
                    Hint = "路径应为 / 分隔的层级路径 不应含反斜杠或空路径段",
                });
                // 形态异常已要求回源表修改 继续解析会把形态问题升级成"路径不存在"
                return;
            }

            // GuideUI 只用 compentPath 判断 scene_root 前缀 dragTargetCompentPath 始终按界面相对路径解析
            bool isSourceField = fieldName == ComponentPathField;
            bool isSceneObject = isSourceField && path.StartsWith(SceneObjectPrefix, StringComparison.Ordinal);
            if (string.IsNullOrEmpty(uiPath))
            {
                // GuideUI.FindBaseUI 在 uiPath 为空时直接回传 null FindComponent 随即回传 null 目标永远解析不到
                AddItem(new GuidePathCheckItem
                {
                    IssueType = GuidePathIssueType.UiPathRequired,
                    Title = $"Tutorial/{cfg.Id} {fieldName} 配置了目标但 uiPath 为空：{path}",
                    Detail = "GuideUI.FindBaseUI 在 uiPath 为空时回传 null，FindComponent 随之回传 null，目标永远解析不到",
                    Hint = "GuideUI 无法定位目标 手指与遮罩不会指向任何节点 步骤只能依赖 guideClickAll 或超时兜底推进 需要补 uiPath",
                });
                return;
            }

            if (isSceneObject)
            {
                AddItem(new GuidePathCheckItem
                {
                    IssueType = GuidePathIssueType.RuntimeDependent,
                    Title = $"Tutorial/{cfg.Id} {fieldName} 为场景对象路径：{path}",
                    Detail = "运行时走 GameObject.Find 场景对象由业务动态创建 静态无法校验存在性",
                    Hint = "需要在对应关卡或场景中人工确认该对象名与创建时机",
                });
                _runtimePathCount++;
                return;
            }

            if (uiPrefab == null)
                return; // uiPath 缺失时已单独报错 不再重复报同一根因

            var result = ResolvePath(uiPrefab, path);
            switch (result.Status)
            {
                case GuidePathResolveStatus.Missing:
                    AddItem(new GuidePathCheckItem
                    {
                        IssueType = missingType,
                        Title = result.CrossPrefabHops.Count > 0
                            ? $"Tutorial/{cfg.Id} {fieldName} 路径不存在（含跨 Prefab 推断）：{path}"
                            : $"Tutorial/{cfg.Id} {fieldName} 路径不存在：{path}",
                        Detail = BuildMissingDetail(cfg, uiPath, fieldName, path, result),
                        Hint = BuildCandidateHint(result.FailParent, result.FailSegment),
                        Asset = uiPrefab,
                    });
                    break;

                case GuidePathResolveStatus.RuntimeDynamic:
                    AddItem(new GuidePathCheckItem
                    {
                        IssueType = GuidePathIssueType.RuntimeDependent,
                        Title = $"Tutorial/{cfg.Id} {fieldName} 含运行时动态段：{path}",
                        Detail = $"已解析前缀：{result.FailPrefix} / 动态段：{result.FailSegment} 该段由运行时实例化 循环列表或代码按索引命名生成 之后的路径无法静态校验",
                        Hint = result.CrossPrefabHops.Count > 0 ? BuildRuntimeHint(result) : null,
                        Asset = uiPrefab,
                    });
                    _runtimePathCount++;
                    break;

                case GuidePathResolveStatus.OkWithRuntime:
                    // 已通过界面动态 Prefab 或节点生成规则完整验证 不再作为人工检查项输出
                    _codeResolvedPathCount++;
                    break;
            }
        }

        /// <summary>
        /// 校验拖拽步骤的起点与终点是否成对
        /// </summary>
        private void CheckDragPair(TutorialCfg cfg)
        {
            if (string.IsNullOrEmpty(cfg.DragTargetCompentPath))
                return;
            // uiPath 为空时已由 UiPathRequired 报出 避免同根因重复
            if (string.IsNullOrEmpty(cfg.UiPath))
                return;
            if (!string.IsNullOrEmpty(cfg.CompentPath))
                return;

            AddItem(new GuidePathCheckItem
            {
                IssueType = GuidePathIssueType.DragPairInvalid,
                Title = $"Tutorial/{cfg.Id} 拖拽步骤缺少起点：{cfg.DragTargetCompentPath}",
                Detail = "配置了 dragTargetCompentPath 但 compentPath 为空 / GuideUI.OnGuideBeginDrag 会在 canClickComplete 分支直接完成步骤 拖拽不会发生",
                Hint = "需要补 compentPath 作为拖拽起点",
            });
        }

        /// <summary>
        /// 逐段解析路径 语义对齐 Transform.Find
        /// 遇到 xxx(Clone) 段时按同名 Prefab 资产向内继续 这是运行时由代码实例化子界面造成的静态盲区
        /// </summary>
        private GuidePathResolveResult ResolvePath(GameObject prefabRoot, string path)
        {
            var result = new GuidePathResolveResult();
            var resolvedPrefix = new StringBuilder();
            Transform current = prefabRoot.transform;
            string[] segments = path.Split('/');

            for (int i = 0; i < segments.Length; i++)
            {
                string segment = segments[i];

                Transform next = current.Find(segment);
                if (next != null)
                {
                    current = next;
                    AppendSegment(resolvedPrefix, segment);
                    continue;
                }

                string templateName = GetCloneTemplateName(segment);
                if (!string.IsNullOrEmpty(templateName))
                {
                    // 资源内可能直接以模板名存在 例如配置写 adventure_battle_main_obj(Clone) 而 Prefab 内是模板节点
                    Transform template = current.Find(templateName);
                    if (template != null)
                    {
                        result.RuntimeSegments.Add(segment);
                        AppendSegment(resolvedPrefix, segment);
                        current = template;
                        continue;
                    }

                    GameObject subPrefab = FindPrefabAssetByName(templateName);
                    result.RuntimeSegments.Add(segment);
                    if (subPrefab == null)
                    {
                        result.Status = GuidePathResolveStatus.RuntimeDynamic;
                        result.FailSegment = segment;
                        result.FailPrefix = resolvedPrefix.ToString();
                        result.FailParent = current;
                        return result;
                    }

                    result.CrossPrefabHops.Add($"{segment} -> {AssetDatabase.GetAssetPath(subPrefab)}");
                    AppendSegment(resolvedPrefix, segment);
                    current = subPrefab.transform;
                    continue;
                }

                if (IsRuntimeCellSegment(segment))
                {
                    result.Status = GuidePathResolveStatus.RuntimeDynamic;
                    result.FailSegment = segment;
                    result.FailPrefix = resolvedPrefix.ToString();
                    result.FailParent = current;
                    result.RuntimeSegments.Add(segment);
                    return result;
                }

                // GameManager 按 x + y * xColumn + 1 创建 gem_objN 可结合 Prefab 棋盘尺寸静态验证
                if (TryGetRuntimeGemIndex(segment, out int gemIndex))
                {
                    GameManager gameManager = prefabRoot.GetComponentInChildren<GameManager>(true);
                    bool isKnownGemContainer = gameManager != null && gameManager.sweetsContainer == current;
                    int maxGemIndex = gameManager == null ? 0 : gameManager.xColumn * gameManager.yRow;
                    if (!isKnownGemContainer || gemIndex <= 0 || gemIndex > maxGemIndex)
                    {
                        result.Status = GuidePathResolveStatus.Missing;
                        result.FailSegment = segment;
                        result.FailPrefix = resolvedPrefix.ToString();
                        result.FailParent = current;
                        return result;
                    }

                    result.RuntimeSegments.Add(segment);
                    AppendSegment(resolvedPrefix, segment);
                    if (i < segments.Length - 1)
                    {
                        // 当前代码只证明动态根节点存在 无法在未实例化时继续解析其子层级
                        result.Status = GuidePathResolveStatus.RuntimeDynamic;
                        result.FailSegment = segments[i + 1];
                        result.FailPrefix = resolvedPrefix.ToString();
                        result.FailParent = current;
                        return result;
                    }
                    continue;
                }

                result.Status = GuidePathResolveStatus.Missing;
                result.FailSegment = segment;
                result.FailPrefix = resolvedPrefix.ToString();
                result.FailParent = current;
                return result;
            }

            result.Status = result.RuntimeSegments.Count > 0
                ? GuidePathResolveStatus.OkWithRuntime
                : GuidePathResolveStatus.Ok;
            return result;
        }

        #endregion

        #region Report

        private void ExportReport()
        {
            string logDir = Path.Combine(Application.dataPath, "../Logs");
            try
            {
                Directory.CreateDirectory(logDir);
                string filePath = Path.GetFullPath(Path.Combine(logDir, $"GuidePathCheck_{DateTime.Now:yyyyMMdd_HHmmss}.txt"));
                File.WriteAllText(filePath, BuildReport(), new UTF8Encoding(true));
                _lastExportPath = filePath;
                Debug.Log($"[GuidePathCheckTool] 报告已导出：{filePath}");
            }
            catch (Exception e)
            {
                // 磁盘写入可能失败 必须暴露而不是让 OnGUI 抛出
                Debug.LogError($"[GuidePathCheckTool] 报告导出失败：{e.Message}");
            }
            Repaint();
        }

        private void CopyReport()
        {
            EditorGUIUtility.systemCopyBuffer = BuildReport();
            Debug.Log("[GuidePathCheckTool] 报告已复制到剪贴板");
        }

        private string BuildReport()
        {
            var builder = new StringBuilder();
            builder.AppendLine("引导(Tutorial)路径检查报告");
            builder.AppendLine($"生成时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            builder.AppendLine("检查范围：Tutorial 表的 uiPath / compentPath / dragTargetCompentPath");
            builder.AppendLine($"引导步骤：{_stepCount} 条，路径字段：{_pathCount} 条（代码确认动态路径 {_codeResolvedPathCount} 条），"
                               + $"问题：{_items.Count - _runtimePathCount} 条，需人工验证：{_runtimePathCount} 条");
            if (!string.IsNullOrEmpty(_loadError))
                builder.AppendLine($"配置加载错误：{_loadError}");
            if (!string.IsNullOrEmpty(_addressError))
                builder.AppendLine($"地址检查提示：{_addressError}");

            foreach (var issueType in IssueTypeOrder)
            {
                var group = _items.Where(i => i.IssueType == issueType).ToList();
                if (group.Count == 0)
                    continue;

                builder.AppendLine();
                builder.AppendLine($"【{GetIssueTypeName(issueType)}】共 {group.Count} 条");
                foreach (var item in group)
                {
                    builder.AppendLine($"- {item.Title}");
                    if (!string.IsNullOrEmpty(item.Detail))
                        builder.AppendLine($"  明细：{item.Detail}");
                    if (!string.IsNullOrEmpty(item.Hint))
                        builder.AppendLine($"  提示：{item.Hint}");
                }
            }

            if (_items.Count == 0)
            {
                builder.AppendLine();
                builder.AppendLine("未发现问题");
            }

            builder.AppendLine();
            builder.AppendLine("说明：Assets/Scripts/Config/json 为导表生成输出 配置取值问题需回到 fa_excel 源表修改；本工具只读检查 不会自动修复");
            return builder.ToString();
        }

        #endregion

        #region Utils

        private static string GetIssueTypeName(GuidePathIssueType issueType)
        {
            switch (issueType)
            {
                case GuidePathIssueType.ConfigValueFormat:
                    return "配置取值形态异常";
                case GuidePathIssueType.UiPathMissing:
                    return "uiPath 界面资源缺失";
                case GuidePathIssueType.UiAddressMissing:
                    return "uiPath 未注册 Addressables 地址";
                case GuidePathIssueType.UiPathRequired:
                    return "compentPath 非空但 uiPath 为空";
                case GuidePathIssueType.ComponentPathMissing:
                    return "compentPath 路径不存在";
                case GuidePathIssueType.DragTargetPathMissing:
                    return "dragTargetCompentPath 路径不存在";
                case GuidePathIssueType.DragPairInvalid:
                    return "拖拽步骤配置不完整";
                case GuidePathIssueType.RuntimeDependent:
                    return "运行时动态路径（需人工验证）";
                default:
                    return issueType.ToString();
            }
        }

        /// <summary>
        /// 取 xxx(Clone) 的模板名 非运行时实例段返回 null
        /// </summary>
        private static string GetCloneTemplateName(string segment)
        {
            const string cloneSuffix = "(Clone)";
            if (segment.Length <= cloneSuffix.Length
                || !segment.EndsWith(cloneSuffix, StringComparison.Ordinal))
                return null;

            return segment.Substring(0, segment.Length - cloneSuffix.Length);
        }

        /// <summary>
        /// 解析三消棋盘运行时生成的宝石节点索引 例如 gem_obj8
        /// </summary>
        private static bool TryGetRuntimeGemIndex(string segment, out int index)
        {
            index = 0;
            const string gemPrefix = "gem_obj";
            if (segment.Length <= gemPrefix.Length || !segment.StartsWith(gemPrefix, StringComparison.Ordinal))
                return false;

            for (int i = gemPrefix.Length; i < segment.Length; i++)
            {
                if (!char.IsDigit(segment[i]))
                    return false;
            }
            return int.TryParse(segment.Substring(gemPrefix.Length), out index);
        }

        /// <summary>
        /// 判断是否为循环列表运行时生成的 cell 节点名 例如 cell0
        /// </summary>
        private static bool IsRuntimeCellSegment(string segment)
        {
            if (segment.Length <= 4 || !segment.StartsWith("cell", StringComparison.OrdinalIgnoreCase))
                return false;

            for (int i = 4; i < segment.Length; i++)
            {
                if (!char.IsDigit(segment[i]))
                    return false;
            }
            return true;
        }

        /// <summary>
        /// 按名字查找同名 Prefab 资产 用于跨 Prefab 推断运行时实例化的子界面
        /// </summary>
        private GameObject FindPrefabAssetByName(string prefabName)
        {
            if (_prefabAssetCache.TryGetValue(prefabName, out var cached))
                return cached;

            // 按路径排序保证多次检查结果一致
            string[] assetPaths = AssetDatabase.FindAssets($"{prefabName} t:Prefab", new[] { PrefabSearchRoot })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Where(path => string.Equals(Path.GetFileNameWithoutExtension(path), prefabName, StringComparison.Ordinal))
                .OrderBy(path => path, System.StringComparer.Ordinal)
                .ToArray();

            // 同名 Prefab 无法证明运行时实际加载哪一个 宁可降级为人工验证也不误判可达
            GameObject result = null;
            if (assetPaths.Length == 1)
            {
                string assetPath = assetPaths[0];
                string address = assetPath.StartsWith(ResourceRoot + "/", StringComparison.Ordinal)
                    ? assetPath.Substring(ResourceRoot.Length + 1)
                    : string.Empty;
                bool addressExists = _addressSet == null || _addressSet.Contains(address);
                if (addressExists)
                    result = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            }

            // 未找到同样要缓存 避免同一批检查里反复扫描 AssetDatabase
            _prefabAssetCache[prefabName] = result;
            return result;
        }

        private static void AppendSegment(StringBuilder builder, string segment)
        {
            if (builder.Length > 0)
                builder.Append('/');
            builder.Append(segment);
        }

        private static string BuildMissingDetail(TutorialCfg cfg, string uiPath, string fieldName, string path, GuidePathResolveResult result)
        {
            var builder = new StringBuilder();
            builder.Append($"配置：Tutorial/{cfg.Id}.{fieldName} = {path} / 界面：{uiPath}");
            if (!string.IsNullOrEmpty(result.FailPrefix))
                builder.Append($" / 已解析前缀：{result.FailPrefix}");
            builder.Append($" / 缺失段：{result.FailSegment}");
            if (result.CrossPrefabHops.Count > 0)
                builder.Append($" / 跨 Prefab 推断：{string.Join("，", result.CrossPrefabHops)}");
            return builder.ToString();
        }

        private static string BuildRuntimeHint(GuidePathResolveResult result)
        {
            var builder = new StringBuilder();
            if (result.CrossPrefabHops.Count > 0)
                builder.Append($"跨 Prefab 推断链：{string.Join("，", result.CrossPrefabHops)} 需确认该子界面确实由当前标签页加载");
            if (result.RuntimeSegments.Count > 0)
            {
                if (builder.Length > 0)
                    builder.Append(" / ");
                builder.Append($"运行时动态段：{string.Join("、", result.RuntimeSegments)}");
            }
            return builder.Length > 0 ? builder.ToString() : null;
        }

        /// <summary>
        /// 缺失段给出父节点下的近似节点或候选子节点 帮助快速定位拼写差异
        /// </summary>
        private static string BuildCandidateHint(Transform parent, string failSegment)
        {
            if (parent == null || string.IsNullOrEmpty(failSegment))
                return null;

            string normalized = NormalizeNodeName(failSegment);
            var candidates = new List<string>();
            for (int i = 0; i < parent.childCount; i++)
            {
                string childName = parent.GetChild(i).name;
                if (NormalizeNodeName(childName) == normalized)
                    return $"父节点 {GetNodePath(parent)} 下存在近似节点：{childName} 疑似拼写不一致";

                if (candidates.Count < MaxCandidateCount)
                    candidates.Add(childName);
            }

            if (candidates.Count == 0)
                return $"父节点 {GetNodePath(parent)} 下没有任何子节点";

            return $"父节点 {GetNodePath(parent)} 的子节点：{string.Join("、", candidates)}";
        }

        /// <summary>
        /// 归一化节点名 忽略下划线 连字符与大小写差异
        /// </summary>
        private static string NormalizeNodeName(string name)
        {
            var builder = new StringBuilder(name.Length);
            for (int i = 0; i < name.Length; i++)
            {
                char c = name[i];
                if (c == '_' || c == '-' || c == ' ')
                    continue;
                builder.Append(char.ToLowerInvariant(c));
            }
            return builder.ToString();
        }

        private static string GetNodePath(Transform node)
        {
            var builder = new StringBuilder(node.name);
            Transform current = node.parent;
            while (current != null)
            {
                builder.Insert(0, '/');
                builder.Insert(0, current.name);
                current = current.parent;
            }
            return builder.ToString();
        }

        /// <summary>
        /// uiPath 缺失时给出磁盘上的近似资产名
        /// </summary>
        private static string BuildApproximateAssetHint(string uiPath)
        {
            string fileName = Path.GetFileName(uiPath);
            if (string.IsNullOrEmpty(fileName))
                return "Assets/GameRes 下不存在该路径";

            string expectKey = NormalizeNodeName(Path.GetFileNameWithoutExtension(fileName));
            var candidatePaths = AssetDatabase.FindAssets($"{Path.GetFileNameWithoutExtension(fileName)} t:Prefab", new[] { PrefabSearchRoot })
                .Select(AssetDatabase.GUIDToAssetPath)
                .OrderBy(path => path, System.StringComparer.Ordinal);
            foreach (var assetPath in candidatePaths)
            {
                string candidateName = Path.GetFileNameWithoutExtension(assetPath);
                if (NormalizeNodeName(candidateName) == expectKey && !string.Equals(candidateName, Path.GetFileNameWithoutExtension(fileName), StringComparison.Ordinal))
                    return $"磁盘上存在近似名资产：{assetPath}";

                if (string.Equals(Path.GetFileName(assetPath), fileName, StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(assetPath, $"{ResourceRoot}/{uiPath}", StringComparison.Ordinal))
                    return $"磁盘上存在同名资产：{assetPath}";
            }
            return null;
        }

        /// <summary>
        /// 路径形态校验 与资源名字段不同 引导路径必须是 / 分隔的非空层级路径
        /// </summary>
        private static bool HasInvalidPathFormat(string path)
        {
            if (path.IndexOf('\\') >= 0)
                return true;

            // 首尾斜杠与连续斜杠都会在 Split 之后产生空段
            string[] segments = path.Split('/');
            for (int i = 0; i < segments.Length; i++)
            {
                if (segments[i].Length == 0)
                    return true;
            }
            return false;
        }

        private static string DescribeValue(string value)
        {
            var builder = new StringBuilder(value.Length);
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (!char.IsWhiteSpace(c))
                    builder.Append(c);
                else if (c == ' ')
                    builder.Append("<空格>");
                else
                    builder.Append($"<U+{(int)c:X4}>");
            }
            return builder.ToString();
        }

        private void AddItem(GuidePathCheckItem item)
        {
            _items.Add(item);
        }

        #endregion
    }
}

#endif  // [disabled]
