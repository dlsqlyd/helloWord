using System.Collections.Generic;
using DHFramework;
using UnityEngine.AddressableAssets;

namespace DH.Asset
{
    public class VirtualFileSystem
    {
        public enum SearchOption
        {
            // Include only the current directory in the search operation
            TopDirectoryOnly,
 
            // Include the current directory and all the sub-directories
            // underneath it including reparse points in the search operation. 
            // This will traverse reparse points (i.e, mounted points and symbolic links)
            // recursively. If the directory structure searched contains a loop
            // because of hard links, the search operation will go on for ever. 
            AllDirectories,
        }

        /// <summary>
        /// 获取指定Address下的所有资源地址
        /// </summary>
        /// <param name="path"></param>
        /// <param name="option"></param>
        /// <returns>Json类型为 List<string></returns>
        public static string GetFiles(string path, SearchOption option = SearchOption.AllDirectories)
        {
            var locators = Addressables.ResourceLocators;
            var resourceManager = Addressables.ResourceManager;
            List<string> results = new List<string>();
            foreach (var item in locators)
            {
                foreach (var key in item.Keys)
                {
                    var address = key.ToString();
                    // 确认地址是否符合
                    if (!address.StartsWith(path))
                    {
                        continue;
                    }

                    if (option == SearchOption.AllDirectories)
                    {
                        results.Add(address);
                    }
                    else
                    {
                        var processedId = address.Replace(path, string.Empty);
                        // 忽略包含子目录的情况
                        if (processedId.Contains("/"))
                        {
                            continue;
                        }
                        
                        results.Add(address);
                    }
                }
            }

            return DHUtility.Json.ToJson(results);
        }
    }
}