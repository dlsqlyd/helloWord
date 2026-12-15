// PSD → UI 预制体生成器
// 读 Tools/Psd2UI/build_ir.py 产出的 ir.json，在工程里搭出 _ui prefab。
// 只产出资源与预制体；脚本由 UIScriptGenerator 单独触发（窗口上的第二个按钮）。

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace Psd2UI
{
    [Serializable]
    public class IrStroke
    {
        public float size;
        public int[] color;
    }

    [Serializable]
    public class IrText
    {
        public string content;
        public float size;
        public int[] color;
        public int caps;
        public int tracking;
        public string align;
        public IrStroke stroke;
    }

    [Serializable]
    public class IrSlider
    {
        public float value;
        public string track;
        public string fill;
        public string handle;
    }

    [Serializable]
    public class IrNode
    {
        public string name;
        public string role;
        public int[] rect;
        public string image;
        public IrText text;
        public IrSlider slider;
        public IrNode[] children;
        public string[] baked;
        public bool hidden;
        public string objPrefab;   // role == "obj" 时：要找的子预制体名（含 _obj 后缀）
    }

    [Serializable]
    public class IrImage
    {
        public string key;
        public string png;
        public string reuse;
        public string reuseHow;   // exact / near / manual / ai / same-run / confident / same-art / 9slice / solid
        public int hamming;
        // 九宫格复用的边框（像素），顺序同 Unity spriteBorder：left, bottom, right, top。
        // 只有 reuseHow == "9slice" 才有，其它档为 null。
        public int[] border;
        public int w;
        public int h;
        public string alias;      // 同一个 PSD 里这张图已经导过一份，直接用那一张
        public string baseName;   // 落地文件名主干，由 python 算好（多 prefab 时带 prefab 短名）
    }

    [Serializable]
    public class IrTodo
    {
        public string type;
        public string name;
        public string target;
        public string why;
    }

    /// <summary>一个 prefab = PSD 顶层的一个 e_xxx_ui 组。</summary>
    [Serializable]
    public class IrPrefab
    {
        public string name;      // 输出 prefab 名：e_xxx_ui 去掉 e_ → xxx_ui
        public string source;    // PSD 里的组名，出问题时好对着找
        public int[] rootRect;
        public IrNode tree;
    }

    [Serializable]
    public class IrDoc
    {
        public string psd;
        public string module;
        public string pngSubdir;
        public int[] canvas;
        public IrImage[] images;
        public IrTodo[] todos;
        public IrPrefab[] prefabs;

        // 旧版 ir.json 只有单棵树，读老文件时兜底
        public string prefabName;
        public int[] rootRect;
        public IrNode tree;
    }

    public class BuildResult
    {
        public string prefabPath;                                     // 第一个（单 prefab 时就是它）
        public readonly List<string> prefabPaths = new List<string>(); // 这次生成的全部预制体
        public int nodes;                                             // 所有预制体的节点合计
        public int spritesNew;
        public int spritesReused;
        public readonly List<string> warnings = new List<string>();
        public readonly List<string> errors = new List<string>();      // 会让结果不对的问题（缺 obj 预制体等）
        public readonly List<string> spritesCreated = new List<string>(); // 本次真正写进 Assets 的图，供撤销用
    }

    /// <summary>上一次①执行的产物清单，撤销按钮就按这个回退。</summary>
    [Serializable]
    public class BuildManifest
    {
        public int v = 2;                    // 2 = 多预制体；1/0 = 老的单预制体格式
        public string time;
        public string spriteDir;
        public string[] spritesCreated;
        public string[] objPrefabs;          // 关联进来的子预制体，只记录，撤销时不动

        public string[] prefabPaths;
        public bool[] prefabExistedFlags;
        public string[] prefabBackupFiles;

        // ---- 老格式（v1）字段，读旧清单时兜底 ----
        public string prefabPath;
        public bool prefabExisted;
        public string prefabBackup;
    }

    public static class Psd2UIBuilder
    {
        const string DEFAULT_FONT = "Assets/GameRes/fonts/tmp/default/default.asset";

        static IrDoc _doc;
        static Dictionary<string, IrImage> _images;
        static TMP_FontAsset _font;
        static BuildResult _result;
        static Type _clickEventType;
        static Type _resContainerType;
        static string _spriteSubdir;
        static readonly List<string> _objPrefabs = new List<string>();
        static readonly List<bool> _prefabExisted = new List<bool>();
        static readonly List<string> _prefabBackups = new List<string>();

        /// <summary>
        /// 路径是不是在工程 Assets 下。图片要靠 AssetDatabase 导入成 sprite，
        /// Assets 外面的东西 Unity 根本看不见 —— 与其等 File.Copy 完再报「找不到 sprite」，
        /// 不如开跑前就说清楚。
        /// </summary>
        static bool IsUnderAssets(string p)
        {
            if (string.IsNullOrEmpty(p)) return false;
            string s = p.Replace('\\', '/').TrimEnd('/');
            if (s == "Assets" || s.StartsWith("Assets/")) return true;
            string root;
            try { root = Path.GetDirectoryName(Application.dataPath).Replace('\\', '/'); }
            catch (Exception) { return false; }
            string full;
            try { full = Path.GetFullPath(p).Replace('\\', '/').TrimEnd('/'); }
            catch (Exception) { return false; }
            return full == root + "/Assets" || full.StartsWith(root + "/Assets/");
        }

        /// <summary>
        /// 从 ir.json 生成预制体。一个 PSD 可以有多个 e_xxx_ui 顶层组，
        /// 每个组出一份 prefab，所以这里返回的是一批。
        /// force=false 时任一目标已存在就抛异常（一个都不建，避免只建了一半）。
        /// sliderAsUnitySlider=true 时合成 Unity Slider（可拖动），否则合成 RESlider（只显示）。
        /// </summary>
        public static BuildResult Build(string irPath, string prefabDir, string spriteSubdir,
                                        bool force, bool sliderAsUnitySlider)
        {
            _result = new BuildResult();
            _fontTagChecked = false;
            _fontTagOk = true;
            _objPrefabs.Clear();
            _prefabExisted.Clear();
            _prefabBackups.Clear();

            _doc = JsonUtility.FromJson<IrDoc>(File.ReadAllText(irPath, Encoding.UTF8));
            if (_doc == null) throw new Exception("ir.json 解析失败：" + irPath);
            if (_doc.canvas == null || _doc.canvas.Length < 2)
                throw new Exception("ir.json 缺 canvas");

            var prefabs = CollectPrefabs(_doc);
            if (prefabs.Count == 0)
                throw new Exception("ir.json 里没有可生成的预制体（prefabs 和 tree 都是空的）");

            _images = new Dictionary<string, IrImage>();
            _fullRectDone.Clear();
            if (_doc.images != null)
                foreach (var im in _doc.images)
                    if (im != null && !string.IsNullOrEmpty(im.key)) _images[im.key] = im;

            _font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(DEFAULT_FONT);
            if (_font == null) _result.warnings.Add("找不到默认 TMP 字体：" + DEFAULT_FONT);

            _clickEventType = FindType("UIClickEvent");
            if (_clickEventType == null) _result.warnings.Add("找不到 UIClickEvent，_btn 只会挂 Image");

            _resContainerType = FindType("UIResContainer");

            if (_doc.todos != null)
                foreach (var t in _doc.todos)
                    if (t != null && !string.IsNullOrEmpty(t.why))
                        _result.warnings.Add("[PSD] " + t.type + " " + (t.target ?? t.name ?? "") + "：" + t.why);

            if (!IsUnderAssets(spriteSubdir) || !IsUnderAssets(prefabDir))
                throw new Exception("图集目录和 Prefab 目录都必须在 Assets/ 下（Assets 外面 Unity 导入不了）："
                                    + spriteSubdir + " / " + prefabDir);

            Directory.CreateDirectory(prefabDir);
            Directory.CreateDirectory(spriteSubdir);
            _spriteSubdir = spriteSubdir.Replace('\\', '/').TrimEnd('/');
            AssetDatabase.Refresh();   // 目录可能是刚建的，得让 AssetDatabase 先认到

            // 目标先全部体检一遍：只要有一个已存在又没勾覆盖，就一个都不建，
            // 别出现「前两个建好了、第三个报错」这种半成品状态。
            var plan = new List<KeyValuePair<IrPrefab, string>>();
            foreach (var p in prefabs)
            {
                string path = prefabDir.Replace('\\', '/').TrimEnd('/') + "/" + p.name + ".prefab";
                if (File.Exists(path) && !force)
                    throw new Exception("目标预制体已存在（勾选“覆盖已有”再生成）：" + path);
                plan.Add(new KeyValuePair<IrPrefab, string>(p, path));
            }

            int swept = SweepLegacyBackups(prefabDir);
            if (swept > 0)
                _result.warnings.Add(string.Format("清掉了 {0} 个老版本留在目录里的 .bak_ 预制体", swept));

            // 覆盖前统一备份（备份在工程外，Assets 里不留垃圾）
            foreach (var kv in plan)
            {
                bool existed = File.Exists(kv.Value);
                _prefabExisted.Add(existed);
                _prefabBackups.Add(existed ? BackupPrefab(kv.Value) : null);
            }

            // 1) 先把图片落地、导好设置，再搭层级 —— 避免边搭边触发重导入
            PrepareImages();

            // 2) 逐个组搭层级
            int[] canvasRect = { 0, 0, _doc.canvas[0], _doc.canvas[1] };
            var saved = new List<GameObject>();
            foreach (var kv in plan)
            {
                var prefab = BuildOne(kv.Key, kv.Value, canvasRect, sliderAsUnitySlider);
                if (prefab != null) saved.Add(prefab);
                _result.prefabPaths.Add(kv.Value);
                _result.nodes += CountNodes(kv.Key.tree);
                if (string.IsNullOrEmpty(_result.prefabPath)) _result.prefabPath = kv.Value;
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            // Canvas.overrideSorting 在“场景对象 → prefab”这一步会被 Unity 复位，存完再补一次
            bool fixedAny = false;
            foreach (var prefab in saved)
            {
                var savedCanvas = prefab.GetComponent<Canvas>();
                if (savedCanvas == null || savedCanvas.overrideSorting) continue;
                var so = new SerializedObject(savedCanvas);
                var p = so.FindProperty("m_OverrideSorting");
                if (p != null) { p.boolValue = true; so.ApplyModifiedPropertiesWithoutUndo(); fixedAny = true; }
            }
            if (fixedAny) AssetDatabase.SaveAssets();

            WriteManifest();
            return _result;
        }

        /// <summary>ir.json 的 prefabs 优先；老文件只有单棵 tree，包一层当唯一一个。</summary>
        static List<IrPrefab> CollectPrefabs(IrDoc doc)
        {
            var list = new List<IrPrefab>();
            if (doc.prefabs != null)
                foreach (var p in doc.prefabs)
                    if (p != null && p.tree != null && !string.IsNullOrEmpty(p.name))
                        list.Add(p);
            if (list.Count == 0 && doc.tree != null)
            {
                list.Add(new IrPrefab
                {
                    name = string.IsNullOrEmpty(doc.prefabName) ? "untitled_ui" : doc.prefabName,
                    source = null,
                    rootRect = doc.rootRect,
                    tree = doc.tree,
                });
            }
            return list;
        }

        static GameObject BuildOne(IrPrefab p, string prefabPath, int[] canvasRect, bool sliderAsUnitySlider)
        {
            var root = new GameObject(p.name, typeof(RectTransform));
            var rootRt = root.GetComponent<RectTransform>();
            rootRt.anchorMin = Vector2.zero;
            rootRt.anchorMax = Vector2.one;
            rootRt.offsetMin = Vector2.zero;
            rootRt.offsetMax = Vector2.zero;
            rootRt.pivot = new Vector2(0.5f, 0.5f);
            rootRt.localScale = Vector3.one;

            SetupRootCanvas(root);
            CreateNode(p.tree, root.transform, canvasRect, sliderAsUnitySlider);

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            UnityEngine.Object.DestroyImmediate(root);
            if (prefab == null) throw new Exception("保存 prefab 失败：" + prefabPath);
            return prefab;
        }

        // ------------------------------------------------------------ 备份 / 清单 / 撤销

        public const string MANIFEST_NAME = "last_build.json";

        /// <summary>Psd2UIWork 目录（工程根下，不在 Assets 里）。</summary>
        public static string WorkDir
        {
            get
            {
                var d = new DirectoryInfo(Application.dataPath);
                return Path.Combine(d.Parent.FullName, "Psd2UIWork");
            }
        }

        static string BackupPrefab(string prefabPath)
        {
            string dir = Path.Combine(WorkDir, "backup");
            Directory.CreateDirectory(dir);
            string dst = Path.Combine(dir,
                Path.GetFileName(prefabPath) + "." + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".bak");
            File.Copy(prefabPath, dst, true);
            return dst;
        }

        /// <summary>清掉老版本写在 Assets 里的 .bak_ 文件（含 .meta）。</summary>
        public static int SweepLegacyBackups(string prefabDir)
        {
            if (string.IsNullOrEmpty(prefabDir) || !Directory.Exists(prefabDir)) return 0;
            int n = 0;
            foreach (var f in Directory.GetFiles(prefabDir, "*.prefab.bak_*"))
            {
                string p = f.Replace('\\', '/');
                AssetDatabase.DeleteAsset(p);
                if (File.Exists(f)) File.Delete(f);          // DeleteAsset 没认出来的兜底
                if (File.Exists(f + ".meta")) File.Delete(f + ".meta");
                n++;
            }
            if (n > 0) AssetDatabase.Refresh();
            return n;
        }

        static void WriteManifest()
        {
            try
            {
                var m = new BuildManifest
                {
                    v = 2,
                    time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    spriteDir = _spriteSubdir,
                    spritesCreated = _result.spritesCreated.ToArray(),
                    objPrefabs = _objPrefabs.ToArray(),
                    prefabPaths = _result.prefabPaths.ToArray(),
                    prefabExistedFlags = _prefabExisted.ToArray(),
                    prefabBackupFiles = _prefabBackups.ToArray(),
                };
                Directory.CreateDirectory(WorkDir);
                File.WriteAllText(Path.Combine(WorkDir, MANIFEST_NAME),
                                  JsonUtility.ToJson(m, true), new UTF8Encoding(false));
            }
            catch (Exception e)
            {
                _result.warnings.Add("写 " + MANIFEST_NAME + " 失败（撤销按钮会不可用）：" + e.Message);
            }
        }

        // ------------------------------------------------------------ 根节点

        static void SetupRootCanvas(GameObject root)
        {
            var canvas = root.AddComponent<Canvas>();
            // 与工程里现有 UI prefab 一致：WorldSpace + 覆盖排序 + TMP 需要的额外通道
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.overrideSorting = true;
            canvas.additionalShaderChannels = AdditionalCanvasShaderChannels.TexCoord1
                                            | AdditionalCanvasShaderChannels.Normal
                                            | AdditionalCanvasShaderChannels.Tangent;
            root.AddComponent<CanvasRenderer>();
            root.AddComponent<GraphicRaycaster>();

            if (_resContainerType != null) root.AddComponent(_resContainerType);
            else _result.warnings.Add("找不到 UIResContainer，根节点没有资源容器");

            // 不挂 Animator：PSD 生成的 prefab 只负责静态层级。
            // 以前这里会按 guid 给每个 prefab 根节点挂同一个公共 Controller（setting_ui 的），
            // 结果是所有界面都带着别人的状态机，运行时自己的开场动画反而被它抢。
            // 真需要动画，在 Unity 里手动加，或者走 UIPanel 自己的机制。
        }

        // ------------------------------------------------------------ 图片

        static void PrepareImages()
        {
            var pending = new List<KeyValuePair<string, IrImage>>();
            foreach (var kv in _images)
            {
                var info = kv.Value;
                if (!string.IsNullOrEmpty(info.reuse)) continue;      // 复用工程已有图，不落地
                if (!string.IsNullOrEmpty(info.alias)) continue;      // 同批重复，指到另一张，不落地
                if (string.IsNullOrEmpty(info.png) || !File.Exists(info.png)) continue;
                pending.Add(kv);
            }
            if (pending.Count == 0) return;

            var imported = new List<string>();
            var used = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            string modulePrefix = string.IsNullOrEmpty(_doc.module) ? "" : _doc.module + "_";
            foreach (var kv in pending)
            {
                var info = kv.Value;
                // 文件名主干优先用 python 算好的：一个 PSD 出多个 prefab 时它带上了
                // prefab 短名，否则两个组里的 e_bg_img 会撞成 _2 / _3，每次跑还不一样。
                string assetName = !string.IsNullOrEmpty(info.baseName)
                    ? SanitizeName(info.baseName)
                    : SanitizeName(modulePrefix + StripEntityPrefix(NodeNameOfImageKey(kv.Key)));
                string dst = _spriteSubdir + "/" + assetName + ".png";
                // 目标文件已存在且内容不同 —— 绝不覆盖别人的图，换个名
                if (File.Exists(dst) && !SameBytes(dst, info.png))
                {
                    int n = 2;
                    string alt;
                    do { alt = assetName + "_" + n++; dst = _spriteSubdir + "/" + alt + ".png"; }
                    while (File.Exists(dst));
                    _result.warnings.Add("同名但内容不同，另存为 " + alt + ".png");
                    assetName = alt;
                }
                else if (used.Contains(assetName))
                {
                    string alt = assetName + "_" + kv.Key.Substring(0, 3);
                    used.Add(alt);
                    assetName = alt;
                    dst = _spriteSubdir + "/" + assetName + ".png";
                }
                used.Add(assetName);
                File.Copy(info.png, dst, true);
                imported.Add(dst);
                _result.spritesCreated.Add(dst);   // 撤销时按这个清单删
                info.png = dst;   // 之后按资产路径加载
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            foreach (var dst in imported)
            {
                var ti = AssetImporter.GetAtPath(dst) as TextureImporter;
                if (ti == null) continue;
                ti.textureType = TextureImporterType.Sprite;
                ti.spriteImportMode = SpriteImportMode.Single;
                ti.alphaIsTransparency = true;
                ti.mipmapEnabled = false;
                ti.wrapMode = TextureWrapMode.Clamp;
                ti.filterMode = FilterMode.Bilinear;
                ti.maxTextureSize = 4096;
                // FullRect：别让 Unity 把网格收紧到不透明像素。
                // 默认 Tight 会把透明边从 mesh 里切掉，Image 一旦设成 Sliced/Tiled/Filled
                // 就必须是 FullRect，而且透明边本来就是设计稿的一部分（阴影/描边/留白）。
                var tis = new TextureImporterSettings();
                ti.ReadTextureSettings(tis);
                tis.spriteMeshType = SpriteMeshType.FullRect;
                ti.SetTextureSettings(tis);
                ti.SaveAndReimport();
            }
            _result.spritesNew = imported.Count;
        }

        // 复用到的老图（工程里本来就有的、或者之前生成的）导入设置可能还是 Tight。
        // Tight 会把透明边从 mesh 里收掉，Sliced/Tiled 还必须要 FullRect —— 统一刷成 FullRect。
        static readonly HashSet<string> _fullRectDone = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        static void EnsureFullRect(string assetPath)
        {
            if (string.IsNullOrEmpty(assetPath) || !assetPath.StartsWith("Assets/")) return;
            if (!_fullRectDone.Add(assetPath)) return;      // 一次构建里同一张图只处理一次
            var ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (ti == null) return;
            var tis = new TextureImporterSettings();
            ti.ReadTextureSettings(tis);
            if (tis.spriteMeshType == SpriteMeshType.FullRect) return;
            tis.spriteMeshType = SpriteMeshType.FullRect;
            ti.SetTextureSettings(tis);
            ti.SaveAndReimport();
        }

        // 九宫格复用时记下每个 image key 的 border，AddImage 那边要靠它决定用不用 Sliced。
        static readonly Dictionary<string, Vector4> _sliceBorders = new Dictionary<string, Vector4>();

        /// <summary>
        /// 九宫格复用：给复用的那张图写 spriteBorder。
        /// Sliced 必须配 FullRect，一起设掉，避免多 reimport 一次。
        /// 返回写进去的 border（left, bottom, right, top），不成立返回 null。
        /// </summary>
        static Vector4? EnsureSpriteBorder(string assetPath, int[] border)
        {
            if (border == null || border.Length != 4) return null;
            if (string.IsNullOrEmpty(assetPath) || !assetPath.StartsWith("Assets/")) return null;
            var ti = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (ti == null) return null;

            var want = new Vector4(border[0], border[1], border[2], border[3]);
            var tis = new TextureImporterSettings();
            ti.ReadTextureSettings(tis);
            bool needMesh = tis.spriteMeshType != SpriteMeshType.FullRect;
            if (ti.spriteBorder == want && !needMesh) return want;

            ti.spriteBorder = want;
            if (needMesh)
            {
                tis.spriteMeshType = SpriteMeshType.FullRect;
                ti.SetTextureSettings(tis);
            }
            ti.SaveAndReimport();
            return want;
        }

        static string NodeNameOfImageKey(string key)
        {
            // key 形如 "007_e_sound_bg_img"，取编号后面那段
            int i = key.IndexOf('_');
            if (i > 0 && i + 1 < key.Length)
            {
                string rest = key.Substring(i + 1);
                if (!string.IsNullOrEmpty(rest)) return rest;
            }
            return key;
        }

        static Sprite ResolveSprite(string key)
        {
            return ResolveSprite(key, 0);
        }

        static Sprite ResolveSprite(string key, int depth)
        {
            if (string.IsNullOrEmpty(key) || !_images.ContainsKey(key)) return null;
            if (depth > 8) { _result.warnings.Add("图片 alias 链条过长：" + key); return null; }
            var info = _images[key];

            // 同一个 PSD 里同一张图出现多次：指到先导出的那一张
            if (!string.IsNullOrEmpty(info.alias))
            {
                var target = ResolveSprite(info.alias, depth + 1);
                if (target != null)
                {
                    _result.spritesReused++;
                    // border 记在目标 key 上，alias 过来的这张要跟着走，否则 AddImage 拿不到
                    Vector4 ab;
                    if (_sliceBorders.TryGetValue(info.alias, out ab)) _sliceBorders[key] = ab;
                    return target;
                }
                _result.warnings.Add("同批重复但找不到源图：" + NodeNameOfImageKey(key) + " → " + info.alias);
            }

            // 工程里已有同内容图片 → 直接复用
            if (!string.IsNullOrEmpty(info.reuse))
            {
                var exist = AssetDatabase.LoadAssetAtPath<Sprite>(info.reuse);
                if (exist != null)
                {
                    _result.spritesReused++;
                    if (info.reuseHow == "near")
                        _result.warnings.Add(string.Format(
                            "感知匹配复用（汉明 {0}）：{1} → {2}，觉得不对就改 reuse_map.json",
                            info.hamming, NodeNameOfImageKey(key), info.reuse));
                    else if (info.reuseHow == "manual")
                        _result.warnings.Add("人工指定复用：" + NodeNameOfImageKey(key) + " → " + info.reuse);
                    else if (info.reuseHow == "ai")
                        _result.warnings.Add("AI 判定复用：" + NodeNameOfImageKey(key) + " → " + info.reuse);
                    else if (info.reuseHow == "same-art")
                        _result.warnings.Add(string.Format(
                            "同款不同渲染复用（形状近似，汉明 {0}）：{1} → {2}；" +
                            "两边尺寸可能不一样，图会被拉伸到节点大小，觉得不对就改 reuse_map.json",
                            info.hamming, NodeNameOfImageKey(key), info.reuse));
                    else if (info.reuseHow == "solid")
                        _result.warnings.Add(string.Format(
                            "纯色复用：{0} → {1}；两张都是整张纯色，拉伸到节点大小（{2}x{3}）后逐像素恒等，" +
                            "所以不用导新图。底板尺寸和节点不一致属正常",
                            NodeNameOfImageKey(key), info.reuse, info.w, info.h));
                    else if (info.reuseHow == "9slice")
                    {
                        var b = EnsureSpriteBorder(info.reuse, info.border);
                        if (b.HasValue) _sliceBorders[key] = b.Value;
                        else _result.warnings.Add("九宫格复用但写 border 失败（图片可能被删或不是 Sprite）："
                                                   + NodeNameOfImageKey(key) + " → " + info.reuse);
                        _result.warnings.Add(string.Format(
                            "九宫格复用：{0} → {1}，上下边 {2}/{3} px 不拉伸、只拉中间；" +
                            "这张图被写入了 spriteBorder，别的界面若也用它请确认没有在用 Tiled",
                            NodeNameOfImageKey(key), info.reuse, info.border != null && info.border.Length == 4 ? info.border[3] : 0,
                            info.border != null && info.border.Length == 4 ? info.border[1] : 0));
                    }
                    EnsureFullRect(info.reuse);
                    return exist;
                }
                _result.warnings.Add("标记复用但加载不到：" + info.reuse);
            }

            if (string.IsNullOrEmpty(info.png))
            {
                _result.warnings.Add("图片没落地：" + key);
                return null;
            }
            if (!info.png.Replace('\\', '/').StartsWith("Assets/") && !File.Exists(info.png))
            {
                _result.warnings.Add("图片没落地：" + key);
                return null;
            }

            var sp = AssetDatabase.LoadAssetAtPath<Sprite>(info.png);
            if (sp == null) _result.warnings.Add("导入后不是 Sprite：" + info.png);
            else EnsureFullRect(info.png);
            return sp;
        }

        // ------------------------------------------------------------ 节点

        static int CountNodes(IrNode n)
        {
            int c = 1;
            if (n.children != null) foreach (var ch in n.children) c += CountNodes(ch);
            return c;
        }

        static GameObject CreateNode(IrNode node, Transform parent, int[] parentRect, bool sliderAsUnitySlider)
        {
            // e_xxx_obj：整棵子树不归本工具管，直接换成「子预制体实例」挂上来
            if (node.role == "obj")
                return CreateObjNode(node, parent, parentRect);

            var go = new GameObject(node.name, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            ApplyRect(rt, node.rect, parentRect);

            switch (node.role)
            {
                case "image":
                    AddImage(go, node, false);
                    break;
                case "btn":
                    AddImage(go, node, true);
                    if (_clickEventType != null) go.AddComponent(_clickEventType);
                    break;
                case "text":
                    AddText(go, node);
                    break;
                case "group":
                    // 纯分组节点：只留 RectTransform，不挂 CanvasGroup（和现有 prefab 一致）
                    break;
            }

            if (node.children != null)
                foreach (var ch in node.children)
                    CreateNode(ch, go.transform, node.rect, sliderAsUnitySlider);

            if (node.role == "slider")
            {
                if (sliderAsUnitySlider) BuildUnitySlider(go, node);
                else BuildRESlider(go, node);
            }
            // PSD 里关掉的眼睛 = prefab 里不激活
            if (node.hidden) go.SetActive(false);
            return go;
        }

        // ------------------------------------------------------------ 外链子预制体（e_xxx_obj）

        const string OBJ_SEARCH_ROOT = "Assets/GameRes/prefabs/ui";

        /// <summary>
        /// e_xxx_obj → 去 Assets/GameRes/prefabs/ui/ 下找同名子预制体，实例化成嵌套预制体。
        /// 实例根节点改名成 e_xxx_obj（和工程里 e_bottom_pages_obj 那些老 prefab 一致），
        /// UIScriptGenerator 就是靠这个「e_ 开头 + _obj 结尾」认节点、生成 UIObject 的。
        /// 子树在 PSD 侧就已经整棵跳过了，这里不会再往下建任何东西。
        /// </summary>
        static GameObject CreateObjNode(IrNode node, Transform parent, int[] parentRect)
        {
            string want = string.IsNullOrEmpty(node.objPrefab) ? node.name : node.objPrefab;
            var asset = FindObjPrefab(want);
            if (asset == null)
            {
                string msg = "找不到 " + want + ".prefab（在 " + OBJ_SEARCH_ROOT + "/ 下按文件名找过 "
                             + want + ".prefab 和 " + StripEntityPrefix(want) + ".prefab）";
                _result.errors.Add(msg);
                Debug.LogError("[Psd2UI] " + msg);

                // 留个空壳，节点名和位置还在，回头补预制体不影响别的节点
                var empty = new GameObject(node.name, typeof(RectTransform));
                empty.transform.SetParent(parent, false);
                ApplyRect(empty.GetComponent<RectTransform>(), node.rect, parentRect);
                if (node.hidden) empty.SetActive(false);
                return empty;
            }

            var inst = (GameObject)PrefabUtility.InstantiatePrefab(asset);
            inst.transform.SetParent(parent, false);
            inst.name = node.name;                    // 对实例是一次 name override
            var rt = inst.GetComponent<RectTransform>();
            if (rt != null) ApplyRect(rt, node.rect, parentRect);
            else _result.warnings.Add(want + ".prefab 根节点不是 UI（没有 RectTransform），位置没摆");
            if (node.hidden) inst.SetActive(false);
            _objPrefabs.Add(AssetDatabase.GetAssetPath(asset));
            return inst;
        }

        static GameObject FindObjPrefab(string name)
        {
            if (string.IsNullOrEmpty(name)) return null;
            var hits = new List<string>();
            // 先按 PSD 里的原样找（e_xxx_obj），再按工程惯例去掉 e_ 找（xxx_obj）
            foreach (var cand in new[] { name, StripEntityPrefix(name) })
            {
                if (string.IsNullOrEmpty(cand)) continue;
                foreach (var guid in AssetDatabase.FindAssets(cand + " t:Prefab", new[] { OBJ_SEARCH_ROOT }))
                {
                    string p = AssetDatabase.GUIDToAssetPath(guid);
                    if (!p.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase)) continue;
                    // FindAssets 是模糊匹配，名字必须完全一致才算
                    if (Path.GetFileNameWithoutExtension(p) != cand) continue;
                    if (!hits.Contains(p)) hits.Add(p);
                }
                if (hits.Count > 0) break;
            }
            if (hits.Count == 0) return null;
            if (hits.Count > 1)
                _result.warnings.Add("同名子预制体有 " + hits.Count + " 个，先用 " + hits[0]);
            return AssetDatabase.LoadAssetAtPath<GameObject>(hits[0]);
        }

        static void ApplyRect(RectTransform rt, int[] r, int[] parentRect)
        {
            if (r == null || r.Length < 4) { _result.warnings.Add("节点矩形缺失"); return; }
            float cx = r[0] + r[2] * 0.5f;
            float cy = r[1] + r[3] * 0.5f;
            float pcx = parentRect[0] + parentRect[2] * 0.5f;
            float pcy = parentRect[1] + parentRect[3] * 0.5f;
            rt.anchorMin = new Vector2(0.5f, 0.5f);
            rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.sizeDelta = new Vector2(r[2], r[3]);
            // PSD 的 y 向下，Unity 的 y 向上
            rt.anchoredPosition = new Vector2(cx - pcx, pcy - cy);
        }

        static void AddImage(GameObject go, IrNode node, bool clickable)
        {
            var img = go.AddComponent<Image>();
            img.raycastTarget = clickable;
            var sprite = ResolveSprite(node.image);
            if (sprite != null)
            {
                img.sprite = sprite;
                Vector4 b;
                if (_sliceBorders.TryGetValue(node.image, out b))
                {
                    // 同一个底板的不同高度版本：上下边原样、中间拉伸。
                    //
                    // UGUI 的算法（Image.cs）：
                    //   multipliedPixelsPerUnit = (sprite.pixelsPerUnit / canvas.referencePixelsPerUnit)
                    //                            * pixelsPerUnitMultiplier
                    //   实际边框 = spriteBorder / multipliedPixelsPerUnit
                    // 要让 border 按**像素**生效，就得让 multipliedPixelsPerUnit == 1，即
                    //   multiplier = canvas.referencePixelsPerUnit / sprite.pixelsPerUnit
                    // 两边默认都是 100，所以 multiplier 通常正好是 1。
                    //
                    // 注意别只写 1/sprite.pixelsPerUnit —— 漏掉 canvas 那一项会得到 0.01，
                    // 130px 的上下边会被放大成 13000 个单位，整张图直接拉不开。
                    img.type = Image.Type.Sliced;
                    var cv = img.canvas;
                    float refPpu = cv != null && cv.referencePixelsPerUnit > 0f
                        ? cv.referencePixelsPerUnit : 100f;
                    float spritePpu = sprite.pixelsPerUnit > 0f ? sprite.pixelsPerUnit : 100f;
                    img.pixelsPerUnitMultiplier = refPpu / spritePpu;
                }
                else
                {
                    img.type = Image.Type.Simple;
                }
                img.preserveAspect = false;
            }
            else
            {
                img.color = new Color(1, 1, 1, 0);
                _result.warnings.Add("缺图：" + node.name);
            }
        }

        // 工程里的 TMP 统一打 FontText 标签：语言切换时 TmpTools.DealLanguageTmp
        // 就是靠这个 tag 找到所有文字节点换字体的，漏了会切语言不生效。
        const string FONT_TAG = "FontText";

        static bool _fontTagOk = true;
        static bool _fontTagChecked;

        static void ApplyFontTag(GameObject go)
        {
            if (!_fontTagChecked)
            {
                _fontTagChecked = true;
                bool exists = false;
                foreach (var t in UnityEditorInternal.InternalEditorUtility.tags)
                    if (t == FONT_TAG) { exists = true; break; }
                if (!exists)
                {
                    _fontTagOk = false;
                    _result.warnings.Add("工程里没有 FontText 这个 Tag，文字节点没打标签" +
                                         "（Project Settings → Tags and Layers 加一个即可）");
                }
            }
            if (_fontTagOk) go.tag = FONT_TAG;
        }

        static void AddText(GameObject go, IrNode node)
        {
            ApplyFontTag(go);

            var t = node.text ?? new IrText();
            var tmp = go.AddComponent<TextMeshProUGUI>();
            tmp.text = t.content ?? "";
            tmp.fontSize = t.size > 0 ? t.size : 30f;
            if (t.color != null && t.color.Length >= 3)
                tmp.color = new Color32((byte)t.color[0], (byte)t.color[1], (byte)t.color[2], 255);
            tmp.raycastTarget = false;
            tmp.enableWordWrapping = false;
            tmp.overflowMode = TextOverflowModes.Overflow;
            if (_font != null) tmp.font = _font;
            tmp.characterSpacing = t.tracking / 10f;
            tmp.alignment = t.align == "left" ? TextAlignmentOptions.Left
                          : t.align == "right" ? TextAlignmentOptions.Right
                          : TextAlignmentOptions.Center;
            if (t.caps == 2) tmp.fontStyle |= FontStyles.UpperCase;
            else if (t.caps == 1) tmp.fontStyle |= FontStyles.SmallCaps;
            if (t.stroke != null && t.stroke.color != null && t.stroke.color.Length >= 3)
            {
                // 没字体时 tmp.font 是空的，TMP 内部会拿 null 材质去 new Material 直接抛异常，
                // 半路炸掉会留下一个残缺的 prefab —— 描边宁可不做。
                if (tmp.font != null)
                {
                    tmp.outlineWidth = Mathf.Clamp(t.stroke.size / 8f, 0f, 0.5f);
                    tmp.outlineColor = new Color32((byte)t.stroke.color[0], (byte)t.stroke.color[1],
                                                   (byte)t.stroke.color[2], 255);
                }
                else
                {
                    _result.warnings.Add("没有 TMP 字体，跳过描边：" + node.name);
                }
            }
        }

        // ------------------------------------------------------------ Slider

        /// <summary>
        /// 合成 Unity Slider。Fill / Handle 各套一层 Area，这样 Unity 的 UpdateVisuals
        /// 只会改 anchor，不会把填充图拉成整条滑轨的高度。
        /// 节点名去掉 e_ 前缀（sound_slider），与工程里现有滑条命名一致，也避开脚本生成器
        /// 把 _slider 当 RESlider 处理的分支。
        /// </summary>
        static void BuildUnitySlider(GameObject go, IrNode node)
        {
            var s = node.slider ?? new IrSlider();
            RectTransform fill = null, handle = null;
            foreach (Transform c in go.transform)
            {
                if (c.name == s.fill) fill = c as RectTransform;
                else if (c.name == s.handle) handle = c as RectTransform;
            }
            if (fill == null || handle == null)
            {
                _result.warnings.Add("Slider 子层缺失（需要 " + s.fill + " / " + s.handle + "）：" + node.name);
                return;
            }

            go.name = StripEntityPrefix(node.name);

            // Fill Area：上下各内缩 (滑轨高 - 填充高)/2，填充图才不会被拉成滑轨那么高
            float trackH = node.rect != null && node.rect.Length >= 4 ? node.rect[3] : 0f;
            float fillH = fill.sizeDelta.y;
            float inset = Mathf.Max(0f, (trackH - fillH) * 0.5f);
            var fillArea = NewArea("Fill Area", go.transform, 0f, inset);
            fill.SetParent(fillArea, false);
            fill.anchorMin = Vector2.zero;
            fill.anchorMax = Vector2.one;
            fill.pivot = new Vector2(0f, 0.5f);
            fill.offsetMin = Vector2.zero;
            fill.offsetMax = Vector2.zero;

            // Handle Slide Area：整条滑轨，滑块按 value 在 x 上滑动
            var handleArea = NewArea("Handle Slide Area", go.transform, 0f, 0f);
            float hw = handle.sizeDelta.x, hh = handle.sizeDelta.y;
            handle.SetParent(handleArea, false);
            handle.anchorMin = new Vector2(0f, 0.5f);
            handle.anchorMax = new Vector2(0f, 0.5f);
            handle.pivot = new Vector2(0.5f, 0.5f);
            handle.sizeDelta = new Vector2(hw, hh);
            handle.anchoredPosition = Vector2.zero;

            var slider = go.AddComponent<Slider>();
            slider.fillRect = fill;
            slider.handleRect = handle;
            slider.targetGraphic = null;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f;
            slider.maxValue = 100f;
            slider.wholeNumbers = false;
            float v = Mathf.Clamp01(s.value);
            slider.value = Mathf.Round(v * 100f);
            // fill/handle 的 anchor 由 Slider 的 DrivenRectTransformTracker 管，序列化里看着是 0 属正常，
            // 进 Prefab 模式 / 运行时 OnEnable 会重新算。handle 的纵向是拉伸锚点，
            // 所以 sizeDelta.y 要减掉容器高度，最终高度才是 PSD 里的 hh。
            handle.sizeDelta = new Vector2(hw, hh - trackH);
        }

        static RectTransform NewArea(string name, Transform parent, float insetX, float insetY)
        {
            var go = new GameObject(name, typeof(RectTransform));
            var rt = go.GetComponent<RectTransform>();
            rt.SetParent(parent, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.offsetMin = new Vector2(insetX, insetY);
            rt.offsetMax = new Vector2(-insetX, -insetY);
            return rt;
        }

        /// <summary>
        /// 合成 RESlider（工程里 _slider 的既有写法，脚本生成器认这个类型）。
        /// 用 progress 图当填充图，track/handle 保留成普通 Image。
        /// </summary>
        static void BuildRESlider(GameObject go, IrNode node)
        {
            var s = node.slider ?? new IrSlider();
            var t = FindType("RESlider");
            if (t == null)
            {
                _result.warnings.Add("找不到 RESlider，跳过：" + node.name);
                return;
            }
            var comp = go.AddComponent(t);
            var spriteKey = (node.children ?? new IrNode[0])
                .FirstOrDefault(c => c.name == s.fill)?.image;
            var sprite = ResolveSprite(spriteKey);

            var so = new SerializedObject(comp);
            var pSprite = so.FindProperty("mSprite");
            if (pSprite != null) pSprite.objectReferenceValue = sprite;
            var pDir = so.FindProperty("mFillDirection");
            if (pDir != null) pDir.intValue = 0;      // Right
            var pVal = so.FindProperty("mValue");
            if (pVal != null) pVal.floatValue = Mathf.Clamp01(s.value);
            so.ApplyModifiedPropertiesWithoutUndo();
        }

        static string StripEntityPrefix(string name)
        {
            return name.StartsWith("e_") ? name.Substring(2) : name;
        }

        // ------------------------------------------------------------ 杂项

        static string SanitizeName(string name)
        {
            var sb = new StringBuilder();
            foreach (var ch in name)
                sb.Append(char.IsLetterOrDigit(ch) || ch == '_' ? ch : '_');
            return sb.ToString();
        }

        static bool SameBytes(string a, string b)
        {
            try
            {
                var fa = new FileInfo(a);
                var fb = new FileInfo(b);
                if (fa.Length != fb.Length) return false;
                byte[] ba = File.ReadAllBytes(a), bb = File.ReadAllBytes(b);
                for (int i = 0; i < ba.Length; i++)
                    if (ba[i] != bb[i]) return false;
                return true;
            }
            catch { return false; }
        }

        static Type FindType(string shortName)
        {
            foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
            {
                Type t = null;
                try { t = asm.GetTypes().FirstOrDefault(x => x.Name == shortName); }
                catch (ReflectionTypeLoadException) { }
                catch (Exception) { }
                if (t != null) return t;
            }
            return null;
        }
    }
}
