// 撤销上一次「① 生成资源与预制体」的产物。
// 依据是 Psd2UIWork/last_build.json：
//   - 这次新写进 Assets 的图 → 删掉（连同 .meta）
//   - 预制体：覆盖前就有 → 用工程外的备份盖回去；本来没有 → 直接删掉
// 只回退最近一次，回退完就把清单删了，避免连点两次把更早的东西也删了。

using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace Psd2UI
{
    public static class Psd2UIUndo
    {
        public static string ManifestPath
        {
            get { return Path.Combine(Psd2UIBuilder.WorkDir, Psd2UIBuilder.MANIFEST_NAME); }
        }

        public static bool HasManifest { get { return File.Exists(ManifestPath); } }

        public static BuildManifest Load()
        {
            if (!HasManifest) return null;
            try
            {
                var m = JsonUtility.FromJson<BuildManifest>(File.ReadAllText(ManifestPath, Encoding.UTF8));
                return m;
            }
            catch (Exception e)
            {
                throw new Exception("读 " + Psd2UIBuilder.MANIFEST_NAME + " 失败：" + e.Message);
            }
        }

        /// <summary>把清单里的预制体摊平成三条并行列表（新版数组 / 旧版单条都吃）。</summary>
        static void CollectPrefabs(BuildManifest m, List<string> paths,
                                   List<bool> existed, List<string> backups)
        {
            if (m.prefabPaths != null && m.prefabPaths.Length > 0)
            {
                for (int i = 0; i < m.prefabPaths.Length; i++)
                {
                    if (string.IsNullOrEmpty(m.prefabPaths[i])) continue;
                    paths.Add(m.prefabPaths[i]);
                    existed.Add(m.prefabExistedFlags != null
                                && i < m.prefabExistedFlags.Length
                                && m.prefabExistedFlags[i]);
                    backups.Add(m.prefabBackupFiles != null && i < m.prefabBackupFiles.Length
                                ? m.prefabBackupFiles[i] : null);
                }
                return;
            }
            // 老清单（v1）：只有一个预制体
            if (!string.IsNullOrEmpty(m.prefabPath))
            {
                paths.Add(m.prefabPath);
                existed.Add(m.prefabExisted);
                backups.Add(m.prefabBackup);
            }
        }

        /// <summary>
        /// 清单里记录的预制体路径。窗口的「② 生成脚本」靠它兜底：
        /// 关窗口 / 重启 Unity 之后内存里那份 BuildResult 就没了，但清单还在。
        /// 读不出来就返回空列表，不抛。
        /// </summary>
        public static List<string> PrefabPaths()
        {
            var paths = new List<string>();
            try
            {
                var m = Load();
                if (m == null) return paths;
                CollectPrefabs(m, paths, new List<bool>(), new List<string>());
            }
            catch (Exception) { }
            return paths;
        }

        /// <summary>给窗口用的一句话预览：要回退什么。</summary>
        public static string Describe()
        {
            BuildManifest m;
            try { m = Load(); }
            catch (Exception e) { return "清单读不出来：" + e.Message; }
            if (m == null) return "没有可回退的记录（先点①生成一次）";

            var paths = new List<string>();
            var existed = new List<bool>();
            var backups = new List<string>();
            CollectPrefabs(m, paths, existed, backups);

            int n = m.spritesCreated == null ? 0 : m.spritesCreated.Length;
            if (paths.Count == 0)
                return string.Format("{0} 那次：新图 {1} 张（清单里没有预制体路径）", m.time, n);
            if (paths.Count == 1)
                return string.Format("{0} 那次：新图 {1} 张，预制体 {2}",
                    m.time, n, existed[0] ? "恢复成覆盖前的版本" : "是新建的，会删掉");

            int restore = 0;
            foreach (var e in existed) if (e) restore++;
            return string.Format("{0} 那次：新图 {1} 张，预制体 {2} 个（{3} 个恢复成覆盖前，{4} 个删掉）",
                m.time, n, paths.Count, restore, paths.Count - restore);
        }

        /// <summary>执行回退，返回摘要。没有记录时抛异常。</summary>
        public static string UndoLast()
        {
            var m = Load();
            if (m == null)
                throw new Exception("找不到 " + Psd2UIBuilder.MANIFEST_NAME + "，没有可回退的记录");

            var notes = new List<string>();
            int imgDel = 0, imgMiss = 0;

            // 1) 这次新导的图
            if (m.spritesCreated != null)
            {
                foreach (var p in m.spritesCreated)
                {
                    if (string.IsNullOrEmpty(p)) continue;
                    if (AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(p) != null)
                    {
                        if (AssetDatabase.DeleteAsset(p)) imgDel++;
                        else notes.Add("删不掉：" + p);
                    }
                    else if (File.Exists(p))
                    {
                        File.Delete(p);
                        if (File.Exists(p + ".meta")) File.Delete(p + ".meta");
                        imgDel++;
                    }
                    else imgMiss++;
                }
            }

            // 2) 预制体（一个 PSD 可能出了好几个）
            var paths = new List<string>();
            var existed = new List<bool>();
            var backups = new List<string>();
            CollectPrefabs(m, paths, existed, backups);

            int restored = 0, deleted = 0, kept = 0;
            for (int i = 0; i < paths.Count; i++)
            {
                string path = paths[i];
                if (existed[i])
                {
                    if (!string.IsNullOrEmpty(backups[i]) && File.Exists(backups[i]))
                    {
                        File.Copy(backups[i], path, true);
                        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                        restored++;
                    }
                    else
                    {
                        kept++;
                        notes.Add("找不到备份（" + backups[i] + "），没动：" + path);
                    }
                }
                else if (AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(path) != null)
                {
                    AssetDatabase.DeleteAsset(path);
                    deleted++;
                }
                else
                {
                    kept++;
                    notes.Add("预制体已经不在了：" + path);
                }
            }

            AssetDatabase.Refresh();

            // 3) 清掉清单和这次用的备份，避免重复回退
            try
            {
                if (File.Exists(ManifestPath)) File.Delete(ManifestPath);
                foreach (var b in backups)
                    if (!string.IsNullOrEmpty(b) && File.Exists(b)) File.Delete(b);
            }
            catch (Exception e) { notes.Add("清清单失败：" + e.Message); }

            var sb = new StringBuilder();
            sb.AppendFormat("回退完成：删图 {0} 张", imgDel);
            if (imgMiss > 0) sb.AppendFormat("（{0} 张已不在）", imgMiss);
            if (paths.Count == 0) sb.Append("；清单里没有预制体路径，跳过");
            else
            {
                sb.AppendFormat("；预制体 {0} 个", paths.Count);
                if (restored > 0) sb.AppendFormat("，恢复 {0} 个", restored);
                if (deleted > 0) sb.AppendFormat("，删掉新建的 {0} 个", deleted);
                if (kept > 0) sb.AppendFormat("，{0} 个没动", kept);
            }
            if (m.objPrefabs != null && m.objPrefabs.Length > 0)
                sb.AppendFormat("；关联的 {0} 个子预制体本身没动", m.objPrefabs.Length);
            foreach (var n in notes) sb.Append("\n  · ").Append(n);
            return sb.ToString();
        }
    }
}
