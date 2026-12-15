// 批处理入口，供命令行验证用：
//   Unity -batchmode -quit -projectPath <proj> -executeMethod Psd2UI.Psd2UIBatch.Build \
//         -psd2ui <psd> <spriteDir> <prefabDir> <module> [force] [reslider]
// 只做“生成资源与预制体”，不碰脚本。
// 预制体名不在这里传：PSD 里每个 e_xxx_ui 顶层组各出一个 xxx_ui。

using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Psd2UI
{
    public static class Psd2UIBatch
    {
        public static void Build()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-psd2ui");
            if (i < 0 || i + 4 >= args.Length)
            {
                Debug.LogError("[PSD2UI] 参数不足：-psd2ui <psd> <spriteDir> <prefabDir> <module> [force] [reslider]");
                EditorApplication.Exit(2);
                return;
            }

            string psd = args[i + 1];
            string spriteDir = args[i + 2];
            string prefabDir = args[i + 3];
            string module = args[i + 4];
            bool force = Array.IndexOf(args, "force") > i;
            bool reslider = Array.IndexOf(args, "reslider") > i;

            try
            {
                string root = new DirectoryInfo(Application.dataPath).Parent.FullName;
                string work = Path.Combine(root, "Psd2UIWork");
                string irPath = Path.Combine(work, "ir.json");
                if (!File.Exists(irPath))
                    throw new Exception("找不到 ir.json：" + irPath);

                var r = Psd2UIBuilder.Build(irPath, prefabDir, spriteDir, force, !reslider);
                Debug.Log(string.Format("[PSD2UI] OK prefabs={0} nodes={1} new={2} reused={3}",
                    r.prefabPaths.Count, r.nodes, r.spritesNew, r.spritesReused));
                foreach (var p in r.prefabPaths) Debug.Log("[PSD2UI]   prefab " + p);
                foreach (var e in r.errors) Debug.LogError("[PSD2UI] " + e);
                foreach (var w in r.warnings) Debug.LogWarning("[PSD2UI] " + w);
                AssetDatabase.SaveAssets();
                EditorApplication.Exit(0);
            }
            catch (Exception e)
            {
                Debug.LogError("[PSD2UI] FAIL " + e);
                EditorApplication.Exit(1);
            }
        }
        public static void Undo()
        {
            try
            {
                string s = Psd2UIUndo.UndoLast();
                Debug.Log("[PSD2UI] UNDO OK " + s);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                EditorApplication.Exit(0);
            }
            catch (Exception e)
            {
                Debug.LogError("[PSD2UI] UNDO FAIL " + e);
                EditorApplication.Exit(1);
            }
        }

        public static void GenScripts()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-psd2ui-gen");
            if (i < 0 || i + 1 >= args.Length)
            {
                Debug.LogError("[PSD2UI] 参数不足：-psd2ui-gen <prefab 资产路径>");
                EditorApplication.Exit(2);
                return;
            }
            string prefabPath = args[i + 1];
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            if (prefab == null)
            {
                Debug.LogError("[PSD2UI] 找不到 prefab：" + prefabPath);
                EditorApplication.Exit(3);
                return;
            }
            try
            {
                Selection.activeObject = prefab;
                Selection.activeGameObject = prefab;
                UIScriptGenerator.UIScriptGenerator.CreateScript(false);
                Debug.Log("[PSD2UI] 脚本生成完成：" + prefabPath);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();
                EditorApplication.Exit(0);
            }
            catch (Exception e)
            {
                Debug.LogError("[PSD2UI] 脚本生成失败 " + e);
                EditorApplication.Exit(1);
            }
        }
        /// <summary>
        /// 自检：走一遍“① 生成资源与预制体”按钮的完整链路（含调 python），
        /// 再开一次窗口确认 OnEnable 不炸。用来验窗口那条路径和命令行那条是否一致。
        /// </summary>
        public static void SelfTest()
        {
            var args = Environment.GetCommandLineArgs();
            int i = Array.IndexOf(args, "-psd2ui-selftest");
            if (i < 0 || i + 4 >= args.Length)
            {
                Debug.LogError("[PSD2UI] 参数不足：-psd2ui-selftest <psd> <spriteDir> <prefabDir> <module> [force]");
                EditorApplication.Exit(2);
                return;
            }
            string psd = args[i + 1];
            string spriteDir = args[i + 2];
            string prefabDir = args[i + 3];
            string module = args[i + 4];
            bool force = Array.IndexOf(args, "force") > i;

            string root = new DirectoryInfo(Application.dataPath).Parent.FullName;
            string work = Path.Combine(root, "Psd2UIWork");
            string irPath = Path.Combine(work, "ir.json");

            try
            {
                // 1) 窗口能不能开（OnEnable 里的 EditorPrefs / 路径默认值）
                var win = EditorWindow.GetWindow<Psd2UIWindow>("PSD → UI");
                Debug.Log("[PSD2UI] window ok: " + (win != null));
                win.Close();

                // 2) python 检测
                string python = Psd2UIPython.Resolve();
                if (!Psd2UIPython.Check(python, out string ver))
                    throw new Exception("python 不可用：" + python + " / " + ver);
                Debug.Log("[PSD2UI] python " + python + " -> " + ver);

                // 3) 走按钮 1 的同一条命令
                string script = Path.Combine(root, "Tools/Psd2UI/build_ir.py");
                string cmdArgs = Psd2UIPython.BuildIrArgs(script, psd, root, module, work, spriteDir);
                int code = Psd2UIPython.Run(python, cmdArgs, root, out string stdout, out string stderr);
                foreach (var line in stdout.Split('\n'))
                    if (!string.IsNullOrWhiteSpace(line)) Debug.Log("[PSD2UI][py] " + line.TrimEnd());
                if (!string.IsNullOrWhiteSpace(stderr))
                    foreach (var line in stderr.Split('\n'))
                        if (!string.IsNullOrWhiteSpace(line)) Debug.LogError("[PSD2UI][py] " + line.TrimEnd());
                if (code != 0) throw new Exception("build_ir.py 退出码 " + code);
                if (!File.Exists(irPath)) throw new Exception("没生成 ir.json");

                // 4) 搭预制体
                var r = Psd2UIBuilder.Build(irPath, prefabDir, spriteDir, force, true);
                Debug.Log(string.Format("[PSD2UI] SELFTEST OK prefabs={0} nodes={1} new={2} reused={3}",
                    r.prefabPaths.Count, r.nodes, r.spritesNew, r.spritesReused));
                foreach (var p in r.prefabPaths) Debug.Log("[PSD2UI]   prefab " + p);
                AssetDatabase.SaveAssets();
                EditorApplication.Exit(0);
            }
            catch (Exception e)
            {
                Debug.LogError("[PSD2UI] SELFTEST FAIL " + e);
                EditorApplication.Exit(1);
            }
        }
    }
}
