using System.Threading;
using UnityEditor;
using UnityEngine;

namespace Slot.Editor
{
    public static partial class REMenu
    {
        [MenuItem("RE工具/生成pb", priority = 1)]
        private static void GenPB()
        {
            ProtoGenTools.GenPB();
        }

        [MenuItem("RE工具/导表", priority = 201)]
        private static void ExprotExcelForDesign()
        {
            // ExportExcelTools 依赖已删除的 Config/Proto/Data，整体注解
            // ExportExcelTools.Execute();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Thread.Sleep(2000);
        }

         [MenuItem("RE工具/生成代码模块", priority = 301)]
        private static void ExprotMVCScripts()
        {
            GenerateMVCWindow.OpenWindow();
        }

        [MenuItem("RE工具/清除本地PlayerPrefs", priority = 401)]
        private static void ClearLocalPlayerPrefs()
        {
            UnityEngine.PlayerPrefs.DeleteAll();
        }

        /// <summary>
        /// 复制选中游戏对象的完整Hierarchy路径到剪贴板
        /// </summary>
        [MenuItem("GameObject/复制节点路径", false, 20)]
        static void CopyHierarchyPath()
        {
            // 检查是否有选中的对象
            if (Selection.activeGameObject == null)
            {
                Debug.LogWarning("请先选中一个游戏对象！");
                return;
            }

            Transform selectedTransform = Selection.activeTransform;
            string fullPath = GetFullHierarchyPath(selectedTransform);
            TextEditor textEditor = new TextEditor();
            textEditor.text = fullPath;
            textEditor.SelectAll();
            textEditor.Copy();

            Debug.Log($"已复制路径到剪贴板: {fullPath}");
        }

        [MenuItem("GameObject/复制节点路径", true)]
        static bool ValidateCopyHierarchyPath()
        {
            return Selection.activeGameObject != null;
        }

        private static string GetFullHierarchyPath(Transform transform)
        {
            if (transform == null)
                return string.Empty;
            if (transform.parent != null)
            {
                return $"{GetFullHierarchyPath(transform.parent)}/{transform.name}";
            }
            else
            {
                return transform.name;
            }
        }
    }
}