using System.Collections.Generic;
using UnityEditor;

namespace DH.Asset
{
    public static class DirectoryUtils
    {
        /// <summary>
        /// 获取第 depth 层的子目录
        /// </summary>
        /// <param name="assetPath">相对assets的路径</param>
        /// <param name="depth">层级</param>
        /// <param name="subFolderQueue"></param>
        /// <returns></returns>
        public static Queue<string> GetSubDirectories(string assetPath, int depth,
            Queue<string> subFolderQueue = null)
        {
            if (subFolderQueue == null)
            {
                subFolderQueue = new Queue<string>();
            }

            if (AssetDatabase.IsValidFolder(assetPath))
            {
                subFolderQueue.Enqueue(assetPath);
                var tmpSubFolderList = new List<string>();

                while (depth > 0)
                {
                    tmpSubFolderList.Clear();

                    while (subFolderQueue.Count > 0)
                    {
                        var subFoldPath = AssetDatabase.GetSubFolders(subFolderQueue.Dequeue());
                        tmpSubFolderList.AddRange(subFoldPath);
                    }

                    --depth;

                    foreach (var folderPath in tmpSubFolderList)
                    {
                        subFolderQueue.Enqueue(folderPath);
                    }
                }
            }

            return subFolderQueue;
        }
    }
}