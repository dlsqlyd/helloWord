// PSD → UI 工具窗口
// 两个按钮：
//   1. 生成资源与预制体 —— 跑 python 出 ir.json + png，再在工程里搭 prefab（不出脚本）
//   2. 生成脚本       —— 手动触发，走工程原有的 UIScriptGenerator

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;
using Debug = UnityEngine.Debug;

namespace Psd2UI
{
    public class Psd2UIWindow : EditorWindow
    {
        const string Menu = "Tools/PSD → UI 工具";

        const string K_PSD = "Psd2UI.psd";
        const string K_MODULE = "Psd2UI.module";
        const string K_SPRITE_DIR = "Psd2UI.spriteDir";
        const string K_PREFAB_DIR = "Psd2UI.prefabDir";
        const string K_PYTHON = "Psd2UI.python";
        const string K_FORCE = "Psd2UI.force";
        const string K_NOREUSE = "Psd2UI.noReuse";
        const string K_SLIDER = "Psd2UI.sliderMode";
        const string K_AI_AUTO = "Psd2UI.aiAuto";
        const string K_AI_BASE = "Psd2UI.aiBase";
        const string K_AI_MODEL = "Psd2UI.aiModel";
        const string K_AI_KEY = "Psd2UI.aiKey";

        string _psdPath;
        string _module = "setting";
        string _spriteDir;
        string _prefabDir;
        string _python;
        bool _force;
        bool _noReuse;
        int _sliderMode;              // 0 = Unity Slider（可拖动），1 = RESlider

        // 可选：填了就顺手让视觉模型把「像不像同一张图」判掉，不填就走人工回路
        bool _aiAuto;
        string _aiBase = "";
        string _aiModel = "";
        string _aiKey = "";

        Vector2 _logScroll;
        readonly List<string> _log = new List<string>();
        BuildResult _last;

        // 撤销按钮的状态缓存：OnGUI 每帧都跑，不能每帧去读清单文件
        bool _undoReady;
        string _undoHint = "没有可回退的记录（先点①生成一次）";

        // 上一次①产出的预制体。关窗口 / 重启 Unity 后 _last 就没了，
        // 但清单还在 —— ② 靠这个兜底，不然每次重开都得先白跑一遍①。
        readonly List<string> _lastPrefabs = new List<string>();

        [MenuItem(Menu)]
        public static void Open()
        {
            var w = GetWindow<Psd2UIWindow>("PSD → UI");
            w.minSize = new Vector2(560, 520);
        }

        void OnEnable()
        {
            _psdPath = EditorPrefs.GetString(K_PSD, "");
            _module = EditorPrefs.GetString(K_MODULE, "setting");
            _python = EditorPrefs.GetString(K_PYTHON, "");
            // 换机器/换系统后，上次记住的绝对路径多半已经不存在了 —— 重新探测，
            // 别让输入框里挂着一个死路径还照抄进命令。
            if (!Psd2UIPython.LooksUsable(_python)) _python = Psd2UIPython.Resolve();
            _force = EditorPrefs.GetBool(K_FORCE, false);
            _noReuse = EditorPrefs.GetBool(K_NOREUSE, false);
            _sliderMode = EditorPrefs.GetInt(K_SLIDER, 0);

            _aiAuto = EditorPrefs.GetBool(K_AI_AUTO, false);
            _aiBase = EditorPrefs.GetString(K_AI_BASE, "");
            _aiModel = EditorPrefs.GetString(K_AI_MODEL, "");
            _aiKey = EditorPrefs.GetString(K_AI_KEY, "");

            _spriteDir = EditorPrefs.GetString(K_SPRITE_DIR, DefaultSpriteDir(_module));
            _prefabDir = EditorPrefs.GetString(K_PREFAB_DIR, DefaultPrefabDir(_module));

            RefreshUndo();
        }

        void RefreshUndo()
        {
            _undoReady = Psd2UIUndo.HasManifest;
            _undoHint = Psd2UIUndo.Describe();
            if (_last == null)
            {
                _lastPrefabs.Clear();
                _lastPrefabs.AddRange(Psd2UIUndo.PrefabPaths());
            }
        }

        static string DefaultSpriteDir(string module) { return "Assets/GameRes/ui/img/" + module; }
        static string DefaultPrefabDir(string module) { return "Assets/GameRes/prefabs/ui/" + module; }

        void OnDisable()
        {
            EditorPrefs.SetString(K_PSD, _psdPath ?? "");
            EditorPrefs.SetString(K_MODULE, _module ?? "");
            EditorPrefs.SetString(K_SPRITE_DIR, _spriteDir ?? "");
            EditorPrefs.SetString(K_PREFAB_DIR, _prefabDir ?? "");
            EditorPrefs.SetString(K_PYTHON, _python ?? "");
            EditorPrefs.SetBool(K_FORCE, _force);
            EditorPrefs.SetBool(K_NOREUSE, _noReuse);
            EditorPrefs.SetInt(K_SLIDER, _sliderMode);
            EditorPrefs.SetBool(K_AI_AUTO, _aiAuto);
            EditorPrefs.SetString(K_AI_BASE, _aiBase ?? "");
            EditorPrefs.SetString(K_AI_MODEL, _aiModel ?? "");
            EditorPrefs.SetString(K_AI_KEY, _aiKey ?? "");
        }

        static string ProjectRoot
        {
            get
            {
                var d = new DirectoryInfo(Application.dataPath);
                return d.Parent.FullName;
            }
        }

        // ------------------------------------------------------------ 绘制

        void OnGUI()
        {
            EditorGUILayout.LabelField("输入", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                _psdPath = EditorGUILayout.TextField("PSD 路径", _psdPath);
                if (GUILayout.Button("…", GUILayout.Width(28)))
                {
                    // 路径为空时 Path.GetDirectoryName("") 会抛 ArgumentException，
                    // 异常从按钮回调里冒出去，弹窗那行压根执行不到 —— 表现就是「点了没反应」。
                    string p = EditorUtility.OpenFilePanel("选择 PSD", StartDirOf(_psdPath), "psd");
                    if (!string.IsNullOrEmpty(p))
                    {
                        _psdPath = p;
                        GUI.FocusControl(null);
                    }
                }
            }

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("输出", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                _spriteDir = EditorGUILayout.TextField("图集目录", _spriteDir);
                if (GUILayout.Button("…", GUILayout.Width(28)))
                {
                    string p = EditorUtility.OpenFolderPanel("选择图集输出目录", AbsDirOf(_spriteDir), "");
                    string rel = ToAssetPath(p);
                    if (!string.IsNullOrEmpty(rel)) _spriteDir = rel;
                }
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                _prefabDir = EditorGUILayout.TextField("Prefab 目录", _prefabDir);
                if (GUILayout.Button("…", GUILayout.Width(28)))
                {
                    string p = EditorUtility.OpenFolderPanel("选择 Prefab 输出目录", AbsDirOf(_prefabDir), "");
                    string rel = ToAssetPath(p);
                    if (!string.IsNullOrEmpty(rel)) _prefabDir = rel;
                }
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                string old = _module;
                _module = EditorGUILayout.TextField("模块名", _module);
                if (old != _module)
                {
                    // 目录还是上一轮的默认值就跟着模块走，手动改过的不动
                    if (_spriteDir == DefaultSpriteDir(old)) _spriteDir = DefaultSpriteDir(_module);
                    if (_prefabDir == DefaultPrefabDir(old)) _prefabDir = DefaultPrefabDir(_module);
                }
            }
            EditorGUILayout.HelpBox(
                "预制体名由 PSD 里的顶层组决定：一个 e_xxx_ui 组出一个 xxx_ui.prefab。\n" +
                "PSD 里放几个 e_xxx_ui，这里就会出几个预制体，名字去掉 e_ 前缀。",
                MessageType.None);

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("高级", EditorStyles.boldLabel);
            using (new EditorGUILayout.HorizontalScope())
            {
                _python = EditorGUILayout.TextField("Python", _python);
                if (GUILayout.Button("检测", GUILayout.Width(48)))
                {
                    _log.Clear();
                    if (Psd2UIPython.Check(_python, out string ver)) Log("python ok：" + ver);
                    else Log("python 不可用：" + ver);
                    Log("提示：这个框只是「本机 python 在哪」，存在 EditorPrefs 里，不进 git。");
                    Log("依赖装一次就够：pip3 install -r " + Psd2UIPython.REQUIREMENTS);
                }
            }
            _force = EditorGUILayout.Toggle("覆盖已有预制体", _force);
            _noReuse = EditorGUILayout.Toggle("不做图片复用（全部重新导出）", _noReuse);
            _sliderMode = EditorGUILayout.Popup("Slider 形态", _sliderMode,
                new[] { "Unity Slider（可拖动）", "RESlider（只显示，脚本生成器认这个）" });

            EditorGUILayout.Space(2);
            _aiAuto = EditorGUILayout.Toggle("生成后自动让 AI 判候选图", _aiAuto);
            using (new EditorGUI.DisabledScope(!_aiAuto))
            using (new EditorGUI.IndentLevelScope())
            {
                _aiBase = EditorGUILayout.TextField("接口地址", _aiBase);
                _aiModel = EditorGUILayout.TextField("模型", _aiModel);
                _aiKey = EditorGUILayout.PasswordField("Key", _aiKey);
                EditorGUILayout.HelpBox(
                    "OpenAI 兼容的 /chat/completions 接口，需要支持图片输入。\n" +
                    "不填也能用：工具会出对照图，你在 WorkBuddy 里看完把 JSON 粘回来。",
                    MessageType.None);
            }

            EditorGUILayout.Space(8);
            using (new EditorGUILayout.HorizontalScope())
            {
                GUI.backgroundColor = new Color(0.6f, 0.85f, 0.6f);
                if (GUILayout.Button("① 生成资源与预制体", GUILayout.Height(34)))
                    BuildResources();
                GUI.backgroundColor = Color.white;

                using (new EditorGUI.DisabledScope(TargetPrefabs().Count == 0))
                {
                    GUI.backgroundColor = new Color(0.75f, 0.82f, 1f);
                    if (GUILayout.Button("② 生成脚本", GUILayout.Height(34)))
                        GenerateScripts();
                    GUI.backgroundColor = Color.white;
                }
            }

            EditorGUILayout.Space(4);
            using (new EditorGUILayout.HorizontalScope())
            {
                GUI.backgroundColor = new Color(1f, 0.76f, 0.70f);
                using (new EditorGUI.DisabledScope(!_undoReady))
                {
                    if (GUILayout.Button("↩ 撤销上一次导出", GUILayout.Height(26)))
                        UndoLastBuild();
                }
                GUI.backgroundColor = Color.white;
            }
            EditorGUILayout.HelpBox(_undoHint, MessageType.None);

            if (_last != null)
            {
                EditorGUILayout.Space(6);
                var type = _last.errors.Count > 0 ? MessageType.Error : MessageType.Info;
                EditorGUILayout.HelpBox(
                    string.Format("预制体 {0} 个，节点合计 {1}，新图 {2}，复用 {3}，提示 {4} 条，错误 {5} 条\n{6}",
                        _last.prefabPaths.Count, _last.nodes, _last.spritesNew, _last.spritesReused,
                        _last.warnings.Count, _last.errors.Count,
                        string.Join("\n", _last.prefabPaths.ToArray())),
                    type);
            }

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("日志", EditorStyles.boldLabel);
            _logScroll = EditorGUILayout.BeginScrollView(_logScroll, GUILayout.MinHeight(140));
            foreach (var line in _log)
                EditorGUILayout.SelectableLabel(line, EditorStyles.miniLabel, GUILayout.Height(15));
            EditorGUILayout.EndScrollView();

            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("清空日志")) _log.Clear();
                if (GUILayout.Button("打开图集目录")) RevealAsset(_spriteDir);
                if (GUILayout.Button("打开 Prefab 目录")) RevealAsset(_prefabDir);
            }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("复用对照图")) OpenReuseSheet();
                if (GUILayout.Button("粘贴复核结论")) PasteReuseMap();
                if (GUILayout.Button("清空复核结论")) ClearReuseMap();
            }
        }

        // ------------------------------------------------------------ 按钮 1

        void BuildResources()
        {
            _log.Clear();
            _last = null;

            if (string.IsNullOrEmpty(_psdPath) || !File.Exists(_psdPath))
            {
                Log("PSD 不存在：" + _psdPath);
                return;
            }
            // 目录被手动清空时别带着空串往下走（Directory.CreateDirectory("") 会抛异常）
            if (string.IsNullOrEmpty(_spriteDir)) _spriteDir = DefaultSpriteDir(_module);
            if (string.IsNullOrEmpty(_prefabDir)) _prefabDir = DefaultPrefabDir(_module);
            if (!_spriteDir.Replace('\\', '/').StartsWith("Assets/") ||
                !_prefabDir.Replace('\\', '/').StartsWith("Assets/"))
            {
                Log("图集目录 / Prefab 目录必须是工程内的 Assets/ 相对路径");
                return;
            }
            if (!Psd2UIPython.Check(_python, out string ver))
            {
                Log("python 不可用：" + ver);
                Log("装依赖：pip3 install -r " + Psd2UIPython.REQUIREMENTS);
                return;
            }
            Log("python：" + ver);

            string root = ProjectRoot;
            string script = Path.Combine(root, "Tools/Psd2UI/build_ir.py");
            if (!File.Exists(script))
            {
                Log("找不到 " + script);
                return;
            }

            string work = WorkDir;
            Directory.CreateDirectory(work);
            string irPath = Path.Combine(work, "ir.json");

            string args = Psd2UIPython.BuildIrArgs(script, _psdPath, root, _module, work, _spriteDir,
                                                   BuildIrExtra());

            try
            {
                EditorUtility.DisplayProgressBar("PSD → UI", "解析 PSD 并切图…", 0.4f);
                int code = Psd2UIPython.Run(_python, args, root, out string stdout, out string stderr);
                foreach (var line in (stdout ?? "").Split('\n'))
                    if (!string.IsNullOrWhiteSpace(line)) Log(line.TrimEnd());
                if (!string.IsNullOrWhiteSpace(stderr))
                    foreach (var line in stderr.Split('\n'))
                        if (!string.IsNullOrWhiteSpace(line)) Log("[err] " + line.TrimEnd());
                if (code != 0)
                {
                    Log("切图失败，退出码 " + code);
                    return;
                }
                if (!File.Exists(irPath))
                {
                    Log("没生成 ir.json：" + irPath);
                    return;
                }

                EditorUtility.DisplayProgressBar("PSD → UI", "在工程里搭预制体…", 0.75f);
                _last = Psd2UIBuilder.Build(irPath, _prefabDir, _spriteDir, _force, _sliderMode == 0);

                foreach (var e in _last.errors) Log("[错误] " + e);
                foreach (var w in _last.warnings) Log("[提示] " + w);
                Log(string.Format("完成：预制体 {0} 个，节点合计 {1}，新图 {2}，复用 {3}",
                    _last.prefabPaths.Count, _last.nodes, _last.spritesNew, _last.spritesReused));
                foreach (var p in _last.prefabPaths) Log("  · " + p);

                var prefab = _last.prefabPaths.Count > 0
                    ? AssetDatabase.LoadAssetAtPath<GameObject>(_last.prefabPaths[0])
                    : null;
                if (prefab != null)
                {
                    Selection.activeObject = prefab;
                    EditorGUIUtility.PingObject(prefab);
                }
            }
            catch (Exception e)
            {
                Log("失败：" + e.Message);
                Debug.LogException(e);
            }
            finally
            {
                EditorUtility.ClearProgressBar();
                RefreshUndo();
            }
        }

        // ------------------------------------------------------------ 撤销

        void UndoLastBuild()
        {
            _log.Clear();
            if (!_undoReady)
            {
                Log("没有可回退的记录（先点①生成一次）");
                return;
            }
            if (!EditorUtility.DisplayDialog("撤销上一次导出",
                    _undoHint + "\n\n只回退最近一次，确定？", "回退", "算了"))
                return;
            try
            {
                Log(Psd2UIUndo.UndoLast());
                _last = null;
                AssetDatabase.Refresh();
            }
            catch (Exception e)
            {
                Log("回退失败：" + e.Message);
                Debug.LogException(e);
            }
            finally
            {
                RefreshUndo();
            }
        }

        // ------------------------------------------------------------ 按钮 2

        /// <summary>② 要处理的预制体：刚跑完①就用内存那份，否则用清单里那份。</summary>
        List<string> TargetPrefabs()
        {
            return _last != null ? _last.prefabPaths : _lastPrefabs;
        }

        void GenerateScripts()
        {
            _log.Clear();
            var targets = TargetPrefabs();
            if (targets.Count == 0)
            {
                Log("先点①生成资源与预制体，再生成脚本");
                return;
            }
            if (_last == null)
                Log("按上次①留下的清单生成脚本，共 " + targets.Count + " 个预制体");

            // 一个 PSD 可能出了好几个预制体，每个都要走一遍脚本生成器
            int ok = 0, fail = 0;
            foreach (var prefabPath in targets)
            {
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                if (prefab == null)
                {
                    Log("找不到预制体：" + prefabPath);
                    fail++;
                    continue;
                }
                if (!prefab.name.EndsWith("_ui") && !prefab.name.EndsWith("_obj"))
                {
                    Log("预制体名必须以 _ui 或 _obj 结尾：" + prefab.name);
                    fail++;
                    continue;
                }
                try
                {
                    Selection.activeObject = prefab;
                    Selection.activeGameObject = prefab;
                    Log("调用 UIScriptGenerator：" + prefabPath);
                    UIScriptGenerator.UIScriptGenerator.CreateScript(false);
                    ok++;
                }
                catch (Exception e)
                {
                    Log("脚本生成失败：" + prefab.name + "：" + e.Message);
                    Debug.LogException(e);
                    fail++;
                }
            }

            AssetDatabase.Refresh();
            Log(string.Format("脚本生成流程执行完：成功 {0} 个，失败 {1} 个（同父重名等错误看 Console）", ok, fail));
        }

        // ------------------------------------------------------------ 工具

        /// <summary>文件选择框的起始目录：文件所在目录 → 桌面 → 工程根。保证给的一定是存在的绝对路径。</summary>
        static string StartDirOf(string filePath)
        {
            if (!string.IsNullOrEmpty(filePath))
            {
                try
                {
                    string d = Path.GetDirectoryName(filePath);
                    if (!string.IsNullOrEmpty(d) && Directory.Exists(d)) return d;
                }
                catch (ArgumentException) { }
                catch (NotSupportedException) { }
            }
            string desk = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            if (Directory.Exists(desk)) return desk;
            return ProjectRoot;
        }

        /// <summary>工程内相对目录 → 绝对目录；不存在就退到最近的已存在父目录，最后退工程根。</summary>
        static string AbsDirOf(string assetDir)
        {
            string root = ProjectRoot;
            if (string.IsNullOrEmpty(assetDir)) return root;
            try
            {
                string abs = Path.IsPathRooted(assetDir) ? assetDir : Path.Combine(root, assetDir);
                abs = Path.GetFullPath(abs);
                if (Directory.Exists(abs)) return abs;
                string parent = Path.GetDirectoryName(abs);
                if (!string.IsNullOrEmpty(parent) && Directory.Exists(parent)) return parent;
            }
            catch (ArgumentException) { }
            catch (NotSupportedException) { }
            return root;
        }

        static string WorkDir { get { return Path.Combine(ProjectRoot, "Psd2UIWork"); } }

        /// <summary>拼给 build_ir.py 的附加参数：复用开关 + 可选的 AI 接口。</summary>
        string BuildIrExtra()
        {
            var sb = new StringBuilder();
            if (_noReuse) sb.Append(" --no-reuse");
            if (_aiAuto
                && !string.IsNullOrEmpty(_aiBase)
                && !string.IsNullOrEmpty(_aiModel)
                && !string.IsNullOrEmpty(_aiKey))
            {
                sb.AppendFormat(" --ai-base-url \"{0}\" --ai-model \"{1}\" --ai-key \"{2}\"",
                    _aiBase.Trim(), _aiModel.Trim(), _aiKey.Trim());
            }
            return sb.Length == 0 ? null : sb.ToString();
        }

        void OpenReuseSheet()
        {
            string sheet = Path.Combine(WorkDir, "reuse_candidates.png");
            string report = Path.Combine(WorkDir, "reuse_report.json");
            string prompt = Path.Combine(WorkDir, "ai_review_prompt.md");

            if (File.Exists(sheet))
            {
                EditorUtility.OpenWithDefaultApp(sheet);
                Log("对照图：" + sheet);
            }
            else if (File.Exists(report))
            {
                EditorUtility.RevealInFinder(report);
                Log("还没有待复核的图（或已经全部判完）：" + report);
            }
            else
            {
                Log("还没有复核产物，先点①生成资源与预制体");
                return;
            }
            if (File.Exists(prompt)) Log("复核说明：" + prompt);
        }

        /// <summary>把 AI 回的 JSON 从剪贴板落到 reuse_map.json，下次跑①直接生效。</summary>
        void PasteReuseMap()
        {
            string json = ExtractJsonObject(EditorGUIUtility.systemCopyBuffer);
            if (json == null)
            {
                Log("剪贴板里没有 JSON 对象（形如 {\"e_bg_img\": \"Assets/...png\"}）");
                return;
            }
            Directory.CreateDirectory(WorkDir);
            string dst = Path.Combine(WorkDir, "reuse_map.json");
            try
            {
                File.WriteAllText(dst, json, new UTF8Encoding(false));
                Log("已写入复核结论：" + dst);
                Log("再点一次①，就会按这份结论复用图片。");
            }
            catch (Exception e)
            {
                Log("写 reuse_map.json 失败：" + e.Message);
            }
        }

        void ClearReuseMap()
        {
            string dst = Path.Combine(WorkDir, "reuse_map.json");
            if (!File.Exists(dst))
            {
                Log("没有 reuse_map.json，无需清空");
                return;
            }
            if (!EditorUtility.DisplayDialog("清空复核结论",
                    "删掉 reuse_map.json？之后所有图片都会重新判定。", "删掉", "算了"))
                return;
            File.Delete(dst);
            Log("已删除 reuse_map.json");
        }

        /// <summary>从任意文本里抠出第一个完整的 JSON 对象（AI 爱在前后加解释）。</summary>
        static string ExtractJsonObject(string text)
        {
            if (string.IsNullOrEmpty(text)) return null;
            int start = text.IndexOf('{');
            if (start < 0) return null;
            int depth = 0;
            bool inStr = false, esc = false;
            for (int i = start; i < text.Length; i++)
            {
                char c = text[i];
                if (inStr)
                {
                    if (esc) esc = false;
                    else if (c == '\\') esc = true;
                    else if (c == '"') inStr = false;
                    continue;
                }
                if (c == '"') inStr = true;
                else if (c == '{') depth++;
                else if (c == '}')
                {
                    depth--;
                    if (depth == 0) return text.Substring(start, i - start + 1);
                }
            }
            return null;
        }

        static string ToAssetPath(string abs)
        {
            if (string.IsNullOrEmpty(abs)) return null;
            string root = ProjectRoot.Replace('\\', '/').TrimEnd('/');
            abs = abs.Replace('\\', '/').TrimEnd('/');
            if (!abs.StartsWith(root, StringComparison.Ordinal)) return null;
            return abs.Substring(root.Length).TrimStart('/');
        }

        static void RevealAsset(string assetPath)
        {
            if (string.IsNullOrEmpty(assetPath)) return;
            var obj = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(assetPath);
            if (obj != null) EditorGUIUtility.PingObject(obj);
            else EditorUtility.RevealInFinder(Path.Combine(ProjectRoot, assetPath));
        }

        void Log(string line)
        {
            _log.Add(line);
            Debug.Log("[PSD2UI] " + line);
        }
    }
}
