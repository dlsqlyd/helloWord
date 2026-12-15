using System;
using System.Threading.Tasks;
using UnityEngine;

namespace MessagePack
{
    public static class MessagePackGenUtility
    {
        /// <summary>
        /// 相对于Application.DataPath的路径
        /// </summary>
        /// <param name="inputFolder">输入路径，例如：Scripts/Config/csharp</param>
        /// <param name="output">输出路径，例如：Scripts/Config/MessagePackGen/DHMessagePackFormatter.cs</param>
        /// <param name="outputNameSpace">生成代码的命名空间，例如：DH.MsgPack</param>
        /// <returns>false：返回失败，true：返回成功</returns>
        public static async Task<bool> GenMessagePackResolverAndFormatter(string inputFolder, string output,
            string outputNameSpace)
        {
            
            string commnadLineArguments = $"-i {inputFolder} -o {output} -n {outputNameSpace}";
            string infoTag = "[dhinfo][bpcBuild]";
            bool isSuccess = true;
#if UNITY_EDITOR

            try
            {
                var isInstalledMpc = await MessagePack.Unity.Editor.MessagePackWindow.HaveMpcExe();
                if (!isInstalledMpc)
                {
                    Debug.LogError($"{infoTag} Tools/MessagePackTools/mpc.exe can't found.");
                    return false;
                }
                
                Debug.Log($"{commnadLineArguments}");
                isSuccess = await MessagePack.Unity.Editor.MessagePackWindow.ExeMpcExe(commnadLineArguments);
            }
            catch (Exception e)
            {
                Debug.LogError($"{infoTag} {e.Message}");
                isSuccess = false;
            }
#endif

            return isSuccess;
        }
    }
}