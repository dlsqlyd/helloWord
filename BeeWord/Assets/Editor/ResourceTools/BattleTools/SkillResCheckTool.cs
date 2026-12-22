#if false  // [disabled] Config/Proto/Data 已删除，老工具脚本注解
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using BGame.Battle.Client;
using DH.Config;
using Slot.Config;
using Slot.Game;
using SP.Framework;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEngine;

namespace Slot.Editor
{
    /// <summary>
    /// 技能特效资源检查的问题分类
    /// </summary>
    internal enum SkillResIssueType
    {
        ConfigValueFormat, // 配置取值形态异常 例如含空白字符 路径分隔符或扩展名
        ResourceMissing,   // 按代码相对路径拼接后物理资源或目录不存在
        AddressMissing,    // 物理资源存在但未注册为 Addressables 地址
        ComponentMissing,  // 子弹或陷阱预制体根节点未挂载必需脚本
        FileNameSpace,     // 特效目录内预制体文件名含空白字符
        FallbackResource,  // 代码兜底资源不可用 例如 alpha_bullet_0 与 alpha_trap_0
    }

    /// <summary>
    /// 技能相关配置的特效字段规则 描述配置字段到资源路径模板与代码拼接位置的映射
    /// </summary>
    internal class SkillResFieldRule
    {
        internal string TableName;  // 配置表名 与 Assets/Scripts/Config/json 下的文件名一致
        internal string FieldPath;  // 字段路径标识 仅用于规则匹配与报告展示
        internal string PathFormat; // 资源相对路径模板 必须与代码中的拼接模板一致
        internal string CodeRef;    // 拼接该路径的代码位置 用于报告追溯
    }

    /// <summary>
    /// 特效目录的整体检查规则 与配置引用无关
    /// </summary>
    internal class SkillResDirRule
    {
        internal string PrefabDir;      // 待扫描的预制体目录 相对 Assets/GameRes
        internal Type RequireComponent; // 根节点必须挂载的脚本类型 为空表示只检查文件名
    }

    /// <summary>
    /// 单条检查结果
    /// </summary>
    internal class SkillResCheckItem
    {
        internal SkillResIssueType IssueType; // 问题分类
        internal string Title;                // 结果标题 一句话描述问题
        internal string Detail;               // 明细 含配置定位串或资源路径
        internal string ReferenceInfo;        // 引用来源 说明哪些配置引用了该资源
        internal string Hint;                 // 附加提示 例如忽略空白后的近似文件名
        internal UnityEngine.Object Asset;    // 用于窗口内定位的资源对象 可能为空
    }

    /// <summary>
    /// 技能特效资源检查工具 只读检查技能链路配置引用的特效预制体 不修改任何配置与资源
    /// </summary>
    public class SkillResCheckTool : EditorWindow
    {
        #region Field

        private const string ResourceRoot = "Assets/GameRes"; // 资源根目录 Addressables 地址即去掉该前缀后的相对路径
        private const string FallbackBulletPath = "prefabs/model/alpha_bullet_0.prefab"; // Bullet.bulletRes 为空时 ViewBornManager 加载的兜底子弹
        private const string FallbackTrapPath = "prefabs/model/trap/alpha_trap_0.prefab"; // SkillTrap.fxTrap 为空时 ViewBornManager 加载的兜底陷阱

        // 路径模板与运行时拼接处保持一致 如下改动必须同步对应代码 否则报告与实际加载路径不符
        private const string BattleEffectPathFormat = "prefabs/battle_effect/{0}.prefab"; // 技能与 Buff 特效 来自 BattleViewObject.PlaySimpleEffect 等处
        private const string BulletPathFormat = GameConst.BulletSceneSpinePath;            // 子弹预制体 复用运行时常量避免两处漂移
        private const string TrapPathFormat = "prefabs/model/trap/{0}.prefab";             // 陷阱特效 来自 ViewBornManager.CreateSpecialEffect

        private const string SkillFxSelfField = "fxSelf[].fxName";         // Skill 表自身特效字段路径标识
        private const string SkillFxTargetField = "fxTarget[].fxName";     // Skill 表命中特效字段路径标识
        private const string SkillFxFullField = "fxFull";                  // Skill 表全屏特效字段路径标识
        private const string EffectFxTargetField = "fxTarget[].fxName";    // SkillEffect 表命中特效字段路径标识
        private const string EffectFxSpecialField = "fxSpecial";           // SkillEffect 表特殊区域特效字段路径标识
        private const string StatusFxScenesField = "fxSelfScenes.fxName";  // SkillStatus 表场景 Buff 特效字段路径标识
        private const string StatusFxUiField = "fxSelfUi.fxName";          // SkillStatus 表界面 Buff 特效字段路径标识
        private const string BulletResField = "bulletRes";                 // Bullet 表子弹资源字段路径标识
        private const string BulletFxTargetField = "fxTarget";             // Bullet 表全屏特效字段路径标识
        private const string BulletSpecialFxField = "specialFx[].fxName";  // Bullet 表分裂特效字段路径标识
        private const string TrapFxField = "fxTrap";                       // SkillTrap 表陷阱特效字段路径标识

        private static readonly SkillResIssueType[] IssueTypeOrder = (SkillResIssueType[])Enum.GetValues(typeof(SkillResIssueType)); // 报告与界面中的分类展示顺序

        private static readonly List<SkillResFieldRule> FieldRules = new List<SkillResFieldRule> // 配置字段到资源路径模板的映射
        {
            new SkillResFieldRule { TableName = "Skill", FieldPath = SkillFxSelfField, PathFormat = BattleEffectPathFormat, CodeRef = "CommandManager.OnCommand -> BattleViewObject.PlaySimpleEffect" },
            new SkillResFieldRule { TableName = "Skill", FieldPath = SkillFxTargetField, PathFormat = BattleEffectPathFormat, CodeRef = "当前无代码使用点" },
            new SkillResFieldRule { TableName = "Skill", FieldPath = SkillFxFullField, PathFormat = BattleEffectPathFormat, CodeRef = "当前无代码使用点" },
            new SkillResFieldRule { TableName = "SkillEffect", FieldPath = EffectFxTargetField, PathFormat = BattleEffectPathFormat, CodeRef = "CommandManager.OnCommand -> BattleViewObject.Hurt -> PlaySimpleEffect" },
            new SkillResFieldRule { TableName = "SkillEffect", FieldPath = EffectFxSpecialField, PathFormat = TrapPathFormat, CodeRef = "CommandManager.OnCommand -> ViewBornManager.CreateSpecialEffect" },
            new SkillResFieldRule { TableName = "SkillStatus", FieldPath = StatusFxScenesField, PathFormat = BattleEffectPathFormat, CodeRef = "BattleViewObject.GetBuffEffectName -> AddBuffEffct" },
            new SkillResFieldRule { TableName = "SkillStatus", FieldPath = StatusFxUiField, PathFormat = BattleEffectPathFormat, CodeRef = "BattleViewObject.GetBuffEffectName -> AddBuffEffct" },
            new SkillResFieldRule { TableName = "Bullet", FieldPath = BulletResField, PathFormat = BulletPathFormat, CodeRef = "ViewBornManager.CreateBattleEntity" },
            new SkillResFieldRule { TableName = "Bullet", FieldPath = BulletFxTargetField, PathFormat = BattleEffectPathFormat, CodeRef = "ViewBornManager.CreateFullEffect" },
            new SkillResFieldRule { TableName = "Bullet", FieldPath = BulletSpecialFxField, PathFormat = BattleEffectPathFormat, CodeRef = "BattleUtils.PlaySplitSpecialFx -> PlaySimpleEffect" },
            new SkillResFieldRule { TableName = "SkillTrap", FieldPath = TrapFxField, PathFormat = TrapPathFormat, CodeRef = "ViewBornManager.CreateBattleEntity" },
        };

        private static readonly List<SkillResDirRule> DirRules = new List<SkillResDirRule> // 需要整体扫描的特效目录
        {
            new SkillResDirRule { PrefabDir = "prefabs/battle_effect", RequireComponent = null },
            new SkillResDirRule { PrefabDir = "prefabs/model/bullet", RequireComponent = typeof(BattleBullet) },
            new SkillResDirRule { PrefabDir = "prefabs/model/trap", RequireComponent = typeof(BattleTrap) },
        };

        private readonly List<SkillResCheckItem> _items = new List<SkillResCheckItem>(); // 全部检查结果
        private readonly Dictionary<SkillResIssueType, bool> _foldouts = new Dictionary<SkillResIssueType, bool>(); // 分组展开状态
        private readonly Dictionary<string, List<string>> _pathRefMap = new Dictionary<string, List<string>>(); // 资源相对路径到配置引用来源的倒排索引

        private HashSet<string> _addressSet; // 全部 Addressables 地址 为空表示地址检查不可用
        private Vector2 _scrollPos;          // 结果区滚动位置
        private string _loadError;           // 配置加载错误 为空表示加载成功
        private string _addressError;        // 地址收集错误 为空表示地址检查可用
        private string _summary;             // 摘要文本
        private string _lastExportPath;      // 最近一次导出报告的路径
        private int _referenceCount;         // 本次检查收集到的配置引用条数

        #endregion

        #region Interface

        public static void OpenWindow()
        {
            var window = GetWindow<SkillResCheckTool>();
            window.titleContent = new GUIContent("技能特效资源检查");
            window.minSize = new Vector2(720f, 400f);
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
            EditorGUILayout.LabelField("范围：Skill / SkillEffect / SkillStatus / Bullet / SkillTrap + battle_effect、model/bullet、model/trap 目录扫描", EditorStyles.miniLabel);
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

        private static void DrawItem(SkillResCheckItem item)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField(item.Title, EditorStyles.boldLabel);
            if (!string.IsNullOrEmpty(item.Detail))
                EditorGUILayout.LabelField(item.Detail);
            if (!string.IsNullOrEmpty(item.ReferenceInfo))
                EditorGUILayout.LabelField($"引用：{item.ReferenceInfo}");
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
                Debug.Log($"技能特效资源检查：已复制明细 {item.Title}");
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
            _pathRefMap.Clear();
            _addressSet = null;
            _loadError = null;
            _addressError = null;
            _summary = null;
            _referenceCount = 0;

            float startTime = (float)EditorApplication.timeSinceStartup;
            bool isCanceled = false;
            try
            {
                InitializeConfigLoader();
                CollectAddressables();
                CollectConfigReferences();
                isCanceled = CheckResourceDirectories();
                CheckFallbackResources();
            }
            catch (Exception e)
            {
                // 配置加载或读取异常必须暴露 否则会被误读成"资源缺失"
                _loadError = e.Message;
                Debug.LogError($"[SkillResCheckTool] 检查中断：{e}");
            }
            finally
            {
                EditorUtility.ClearProgressBar();
            }

            float cost = (float)EditorApplication.timeSinceStartup - startTime;
            string prefix = isCanceled ? "检查已取消" : "检查完成";
            _summary = $"{prefix}：配置引用 {_referenceCount} 条 / 问题 {_items.Count} 条 / 耗时 {cost:F2}s";
            Debug.Log($"[SkillResCheckTool] {_summary}");
            Repaint();
        }

        private static void InitializeConfigLoader()
        {
            // 与 InitConfigTask 的编辑器分支保持一致 只加载本工具需要的表 不触碰 ConfigCenter 全局状态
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

        private void CollectConfigReferences()
        {
            var skillColl = new SkillCfgCollection();
            foreach (var cfg in skillColl.DataItems)
            {
                if (cfg.FxSelf != null)
                {
                    foreach (var fx in cfg.FxSelf)
                        AddConfigReference("Skill", cfg.Id, SkillFxSelfField, fx?.FxName);
                }
                if (cfg.FxTarget != null)
                {
                    foreach (var fx in cfg.FxTarget)
                        AddConfigReference("Skill", cfg.Id, SkillFxTargetField, fx?.FxName);
                }
                AddConfigReference("Skill", cfg.Id, SkillFxFullField, cfg.FxFull);
            }

            var effectColl = new SkillEffectCfgCollection();
            foreach (var cfg in effectColl.DataItems)
            {
                if (cfg.FxTarget != null)
                {
                    foreach (var fx in cfg.FxTarget)
                        AddConfigReference("SkillEffect", cfg.Id, EffectFxTargetField, fx?.FxName);
                }
                AddConfigReference("SkillEffect", cfg.Id, EffectFxSpecialField, cfg.FxSpecial);
            }

            var statusColl = new SkillStatusCfgCollection();
            foreach (var cfg in statusColl.DataItems)
            {
                AddConfigReference("SkillStatus", cfg.Id, StatusFxScenesField, cfg.FxSelfScenes?.FxName);
                AddConfigReference("SkillStatus", cfg.Id, StatusFxUiField, cfg.FxSelfUi?.FxName);
            }

            var bulletColl = new BulletCfgCollection();
            foreach (var cfg in bulletColl.DataItems)
            {
                AddConfigReference("Bullet", cfg.Id, BulletResField, cfg.BulletRes);
                AddConfigReference("Bullet", cfg.Id, BulletFxTargetField, cfg.FxTarget);
                if (cfg.SpecialFx != null)
                {
                    foreach (var fx in cfg.SpecialFx)
                        AddConfigReference("Bullet", cfg.Id, BulletSpecialFxField, fx?.FxName);
                }
            }

            var trapColl = new SkillTrapCfgCollection();
            foreach (var cfg in trapColl.DataItems)
                AddConfigReference("SkillTrap", cfg.Id, TrapFxField, cfg.FxTrap);
        }

        private void AddConfigReference(string tableName, int configId, string fieldPath, string value)
        {
            // 空值由代码兜底处理 由 CheckFallbackResources 单独校验 这里不计为配置错误
            if (string.IsNullOrEmpty(value))
                return;

            var rule = FindFieldRule(tableName, fieldPath);
            if (rule == null)
            {
                // 规则缺失属于工具自身缺陷 必须暴露 避免静默漏检
                Debug.LogError($"[SkillResCheckTool] 缺少字段规则：{tableName}.{fieldPath}");
                return;
            }

            _referenceCount++;
            string source = $"{tableName}/{configId}/{fieldPath}";
            string relativePath = string.Format(rule.PathFormat, value);
            string assetPath = $"{ResourceRoot}/{relativePath}";
            AddPathReference(relativePath, source);

            if (HasInvalidFormat(value))
            {
                AddItem(new SkillResCheckItem
                {
                    IssueType = SkillResIssueType.ConfigValueFormat,
                    Title = $"[{tableName}/{configId}] {fieldPath} 取值形态异常：\"{DescribeValue(value)}\"",
                    Detail = $"{source} / 代码拼接模板：{rule.PathFormat} / 代码位置：{rule.CodeRef}",
                    Hint = "取值应为不含空白与扩展名的资源名 需要回到 fa_excel 源表修改",
                });
            }

            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);
            if (asset == null)
            {
                AddItem(new SkillResCheckItem
                {
                    IssueType = SkillResIssueType.ResourceMissing,
                    Title = $"[{tableName}/{configId}] {fieldPath} 资源缺失：{relativePath}",
                    Detail = $"{source} / 期望资产：{assetPath} / 代码位置：{rule.CodeRef}",
                    ReferenceInfo = source,
                    Hint = BuildApproximateHint(rule, value),
                });
                return;
            }

            if (_addressSet != null && !_addressSet.Contains(relativePath))
            {
                AddItem(new SkillResCheckItem
                {
                    IssueType = SkillResIssueType.AddressMissing,
                    Title = $"[{tableName}/{configId}] {fieldPath} 未注册 Addressable 地址：{relativePath}",
                    Detail = $"{source} / 资产存在但 Addressables 中无该地址 运行时 ResMgr.InstantiateAsync 会失败",
                    ReferenceInfo = source,
                    Asset = asset,
                });
            }
        }

        private bool CheckResourceDirectories()
        {
            int total = 0;
            foreach (var rule in DirRules)
            {
                string assetDir = $"{ResourceRoot}/{rule.PrefabDir}";
                if (!AssetDatabase.IsValidFolder(assetDir))
                {
                    AddItem(new SkillResCheckItem
                    {
                        IssueType = SkillResIssueType.ResourceMissing,
                        Title = $"特效目录不存在：{assetDir}",
                        Detail = "目录契约可能已变更 请核对代码中的特效路径模板",
                    });
                    continue;
                }
                total += AssetDatabase.FindAssets("t:Prefab", new[] { assetDir }).Length;
            }

            if (total <= 0)
                return false;

            int index = 0;
            foreach (var rule in DirRules)
            {
                string assetDir = $"{ResourceRoot}/{rule.PrefabDir}";
                if (!AssetDatabase.IsValidFolder(assetDir))
                    continue;

                // 按路径排序保证多次检查结果顺序稳定
                var prefabPaths = AssetDatabase.FindAssets("t:Prefab", new[] { assetDir })
                    .Select(AssetDatabase.GUIDToAssetPath)
                    .OrderBy(path => path, System.StringComparer.Ordinal)
                    .ToArray();

                foreach (var prefabPath in prefabPaths)
                {
                    index++;
                    if (EditorUtility.DisplayCancelableProgressBar("技能特效资源检查", prefabPath, index / (float)total))
                        return true;
                    CheckPrefabFile(rule, prefabPath);
                }
            }

            return false;
        }

        private void CheckPrefabFile(SkillResDirRule rule, string assetPath)
        {
            string fileName = Path.GetFileName(assetPath);
            string relativePath = $"{rule.PrefabDir}/{fileName}";
            string referenceInfo = GetReferenceInfo(relativePath);
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath);

            if (HasWhitespace(fileName))
            {
                AddItem(new SkillResCheckItem
                {
                    IssueType = SkillResIssueType.FileNameSpace,
                    Title = $"{rule.PrefabDir} 下预制体文件名含空白字符：{DescribeValue(fileName)}",
                    Detail = $"资产：{assetPath}",
                    ReferenceInfo = referenceInfo,
                    Hint = $"建议重命名为 {RemoveWhitespace(fileName)} 并同步 Addressables 地址与配置取值",
                    Asset = prefab,
                });
            }

            if (rule.RequireComponent == null || prefab == null)
                return;
            if (prefab.GetComponent(rule.RequireComponent) != null)
                return;

            AddItem(new SkillResCheckItem
            {
                IssueType = SkillResIssueType.ComponentMissing,
                Title = $"{rule.PrefabDir} 下预制体根节点未挂载 {rule.RequireComponent.Name}：{fileName}",
                Detail = $"资产：{assetPath} / 运行时 ViewBornManager.InitPrefabObj 通过根节点 GetComponent<BattleViewObject> 取表现对象",
                ReferenceInfo = referenceInfo,
                Asset = prefab,
            });
        }

        private void CheckFallbackResources()
        {
            var fallbackPaths = new[] { FallbackBulletPath, FallbackTrapPath };
            foreach (var relativePath in fallbackPaths)
            {
                string assetPath = $"{ResourceRoot}/{relativePath}";
                bool isAssetExist = AssetDatabase.LoadAssetAtPath<GameObject>(assetPath) != null;
                if (isAssetExist && (_addressSet == null || _addressSet.Contains(relativePath)))
                    continue;

                AddItem(new SkillResCheckItem
                {
                    IssueType = SkillResIssueType.FallbackResource,
                    Title = $"兜底资源不可用：{relativePath}",
                    Detail = $"资产：{assetPath}",
                    Hint = isAssetExist ? "物理资源存在但未注册 Addressables 地址" : "物理资源不存在",
                });
            }
        }

        #endregion

        #region Report

        private void ExportReport()
        {
            string logDir = Path.Combine(Application.dataPath, "../Logs");
            Directory.CreateDirectory(logDir);
            string filePath = Path.GetFullPath(Path.Combine(logDir, $"SkillResCheck_{DateTime.Now:yyyyMMdd_HHmmss}.txt"));
            File.WriteAllText(filePath, BuildReport(), new UTF8Encoding(true));
            _lastExportPath = filePath;
            Debug.Log($"[SkillResCheckTool] 报告已导出：{filePath}");
            Repaint();
        }

        private void CopyReport()
        {
            EditorGUIUtility.systemCopyBuffer = BuildReport();
            Debug.Log("[SkillResCheckTool] 报告已复制到剪贴板");
        }

        private string BuildReport()
        {
            var builder = new StringBuilder();
            builder.AppendLine("技能特效资源检查报告");
            builder.AppendLine($"生成时间：{DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            builder.AppendLine("检查范围：Skill / SkillEffect / SkillStatus / Bullet / SkillTrap 的特效字段，以及 prefabs/battle_effect、prefabs/model/bullet、prefabs/model/trap 的目录扫描");
            builder.AppendLine($"配置引用：{_referenceCount} 条，问题：{_items.Count} 条");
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
                    if (!string.IsNullOrEmpty(item.ReferenceInfo))
                        builder.AppendLine($"  引用：{item.ReferenceInfo}");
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
            builder.AppendLine("说明：Assets/Scripts/Config/json 为导表生成输出，配置取值问题需回到 fa_excel 源表修改；本工具只读检查，不会自动修复");
            return builder.ToString();
        }

        #endregion

        #region Utils

        private static SkillResFieldRule FindFieldRule(string tableName, string fieldPath)
        {
            foreach (var rule in FieldRules)
            {
                if (rule.TableName == tableName && rule.FieldPath == fieldPath)
                    return rule;
            }
            return null;
        }

        private static string GetIssueTypeName(SkillResIssueType issueType)
        {
            switch (issueType)
            {
                case SkillResIssueType.ConfigValueFormat:
                    return "配置取值形态异常";
                case SkillResIssueType.ResourceMissing:
                    return "资源或目录缺失";
                case SkillResIssueType.AddressMissing:
                    return "未注册 Addressables 地址";
                case SkillResIssueType.ComponentMissing:
                    return "预制体缺少必需脚本";
                case SkillResIssueType.FileNameSpace:
                    return "预制体文件名含空白字符";
                case SkillResIssueType.FallbackResource:
                    return "兜底资源不可用";
                default:
                    return issueType.ToString();
            }
        }

        private static bool HasWhitespace(string value)
        {
            for (int i = 0; i < value.Length; i++)
            {
                if (char.IsWhiteSpace(value[i]))
                    return true;
            }
            return false;
        }

        private static bool HasInvalidFormat(string value)
        {
            if (value != value.Trim() || HasWhitespace(value))
                return true;
            return value.IndexOf('/') >= 0
                   || value.IndexOf('\\') >= 0
                   || value.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase);
        }

        private static string RemoveWhitespace(string value)
        {
            var builder = new StringBuilder(value.Length);
            for (int i = 0; i < value.Length; i++)
            {
                if (!char.IsWhiteSpace(value[i]))
                    builder.Append(value[i]);
            }
            return builder.ToString();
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

        private static string GetPrefabDir(string pathFormat)
        {
            return Path.GetDirectoryName(pathFormat).Replace('\\', '/');
        }

        private static string BuildApproximateHint(SkillResFieldRule rule, string value)
        {
            string prefabDir = GetPrefabDir(rule.PathFormat);
            string assetDir = $"{ResourceRoot}/{prefabDir}";
            if (!AssetDatabase.IsValidFolder(assetDir))
                return $"目录不存在：{assetDir}";

            string expectName = $"{value}.prefab";
            string expectKey = RemoveWhitespace(expectName);
            foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { assetDir }))
            {
                string fileName = Path.GetFileName(AssetDatabase.GUIDToAssetPath(guid));
                if (RemoveWhitespace(fileName) == expectKey && fileName != expectName)
                    return $"磁盘上存在同名（忽略空白）文件：{DescribeValue(fileName)} 疑似此资源";
            }
            return null;
        }

        private void AddPathReference(string relativePath, string source)
        {
            if (!_pathRefMap.TryGetValue(relativePath, out var sources))
            {
                sources = new List<string>();
                _pathRefMap[relativePath] = sources;
            }
            if (!sources.Contains(source))
                sources.Add(source);
        }

        private string GetReferenceInfo(string relativePath)
        {
            if (_pathRefMap.TryGetValue(relativePath, out var sources))
                return string.Join("，", sources);

            // 磁盘文件名可能带空白字符 用归一化路径回查配置引用 便于定位根因
            string normalizedPath = RemoveWhitespace(relativePath);
            if (normalizedPath != relativePath && _pathRefMap.TryGetValue(normalizedPath, out var normalizedSources))
                return $"{string.Join("，", normalizedSources)}（按忽略空白匹配）";

            return "未被技能相关配置引用";
        }

        private void AddItem(SkillResCheckItem item)
        {
            _items.Add(item);
        }

        #endregion
    }
}

#endif  // [disabled]
