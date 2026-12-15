using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.U2D;
using UnityEngine;
using UnityEngine.U2D;

namespace Slot.Editor
{
    /// <summary>
    /// V1 图集打包数据落盘试验工具 验证 PackAtlases 加标脏保存能否把 m_PackedSpriteNamesToIndex 写回资产
    /// </summary>
    public static class SpriteAtlasRepackTool
    {
        private const string NamesBlockPattern = @"m_PackedSpriteNamesToIndex:([\s\S]*?)\n  m_"; // 从资产文本里截出名字表块的正则
        private const string NameItemPattern = @"^[ \t]*-[ \t]+(\S+)"; // 名字表块里单条名字行的正则
        private const int DiffPreviewLimit = 8; // 差异明细最多打印的条数

        [MenuItem("资源工具/贴图/重打包选中图集并保存", priority = 203)]
        private static void RepackSelected()
        {
            // DeepAssets 递归展开选中文件夹 用集合去重避免父子文件夹或图集混选时重复打包
            var atlases = new HashSet<SpriteAtlas>(Selection.GetFiltered<SpriteAtlas>(SelectionMode.Assets | SelectionMode.DeepAssets));
            if (atlases.Count == 0)
            {
                Debug.LogError("[图集重打包] 请在 Project 窗口选中图集或包含图集的文件夹后重试");
                return;
            }

            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogError("[图集重打包] 请先退出 Play 模式再执行");
                return;
            }

            var completedCount = 0;
            foreach (var atlas in atlases)
            {
                if (atlas == null)
                {
                    Debug.LogError("[图集重打包] 选中的图集已失效 跳过该资产");
                    continue;
                }

                try
                {
                    // 每个图集独立打包和保存 一个失败不影响其余选中资产
                    RepackAtlas(atlas);
                    completedCount++;
                }
                catch (System.Exception exception)
                {
                    Debug.LogError($"[图集重打包] {AssetDatabase.GetAssetPath(atlas)} 处理失败\n{exception}", atlas);
                }
            }

            Debug.Log($"[图集重打包] 处理完成 共找到 {atlases.Count} 个图集 已完成 {completedCount} 个 失败 {atlases.Count - completedCount} 个");
        }

        private static void RepackAtlas(SpriteAtlas atlas)
        {
            var assetPath = AssetDatabase.GetAssetPath(atlas);
            var expected = CollectPackableSpriteNames(atlas);
            var diskBefore = ReadPackedNamesFromDisk(assetPath);
            var probeName = expected.Count > 0 ? expected[0] : string.Empty;
            var memoryBefore = !string.IsNullOrEmpty(probeName) && atlas.GetSprite(probeName) != null;

            Debug.Log($"[图集重打包] {assetPath}\n" +
                      $"  打包前 磁盘名字表 {diskBefore.Count} 项 / Packables 目录 {expected.Count} 项\n" +
                      $"  打包前 目录有但名字表没有 {DescribeDiff(expected, diskBefore)}\n" +
                      $"  打包前 内存探测 {probeName} {(memoryBefore ? "命中" : "未命中")}");

            // 逐个打包选中的图集 避免刷新全工程图集产生无关 diff
            // 第三个参数是 canCancel 与是否落盘无关 落盘靠后面的 SetDirty 加保存
            SpriteAtlasUtility.PackAtlases(new[] { atlas }, EditorUserBuildSettings.activeBuildTarget, false);

            var memoryAfter = !string.IsNullOrEmpty(probeName) && atlas.GetSprite(probeName) != null;

            // 先标脏再只保存这一个资产 避免 SaveAssets 把其他未完成的改动一起写盘
            EditorUtility.SetDirty(atlas);
            AssetDatabase.SaveAssetIfDirty(atlas);

            var diskAfter = ReadPackedNamesFromDisk(assetPath);
            var landed = diskAfter.Count > diskBefore.Count;

            Debug.Log($"[图集重打包] 打包后\n" +
                      $"  内存探测 {probeName} {(memoryAfter ? "命中" : "未命中")}\n" +
                      $"  磁盘名字表 {diskBefore.Count} 项 -> {diskAfter.Count} 项 / Packables 目录 {expected.Count} 项\n" +
                      $"  {(landed ? "落盘成功 请用 git diff 复核 .spriteatlas 后提交" : "已执行保存 名字表数量未增加 请用 git diff 复核图集内容")}");
        }

        /// <summary>
        /// 收集图集 Packables 里所有 png 的名字 作为名字表应有的内容
        /// </summary>
        private static List<string> CollectPackableSpriteNames(SpriteAtlas atlas)
        {
            var names = new List<string>();
            foreach (var packable in SpriteAtlasExtensions.GetPackables(atlas))
            {
                var path = AssetDatabase.GetAssetPath(packable);
                if (AssetDatabase.IsValidFolder(path))
                {
                    foreach (var file in Directory.GetFiles(path, "*.png", SearchOption.AllDirectories))
                    {
                        AddName(names, Path.GetFileNameWithoutExtension(file));
                    }
                }
                else if (path.EndsWith(".png"))
                {
                    AddName(names, Path.GetFileNameWithoutExtension(path));
                }
            }

            names.Sort();
            return names;
        }

        private static void AddName(List<string> names, string name)
        {
            if (!names.Contains(name))
            {
                names.Add(name);
            }
        }

        /// <summary>
        /// 直接读磁盘上的 .spriteatlas 文本 绕过 Unity 内存态才能判断是否真的写回文件
        /// </summary>
        private static List<string> ReadPackedNamesFromDisk(string assetPath)
        {
            var names = new List<string>();
            var fullPath = Path.GetFullPath(assetPath);
            if (!File.Exists(fullPath))
            {
                return names;
            }

            var block = Regex.Match(File.ReadAllText(fullPath), NamesBlockPattern);
            if (!block.Success)
            {
                return names;
            }

            foreach (Match item in Regex.Matches(block.Groups[1].Value, NameItemPattern, RegexOptions.Multiline))
            {
                names.Add(item.Groups[1].Value);
            }

            return names;
        }

        private static string DescribeDiff(List<string> expected, List<string> actual)
        {
            var missing = new List<string>();
            foreach (var name in expected)
            {
                if (!actual.Contains(name))
                {
                    missing.Add(name);
                }
            }

            if (missing.Count == 0)
            {
                return "无";
            }

            var preview = string.Join(", ", missing.GetRange(0, Mathf.Min(DiffPreviewLimit, missing.Count)));
            return missing.Count > DiffPreviewLimit ? $"{preview} ... 共 {missing.Count} 项" : $"{preview} 共 {missing.Count} 项";
        }
    }
}
