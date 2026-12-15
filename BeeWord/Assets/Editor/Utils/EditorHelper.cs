using UnityEngine;
using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

namespace Slot.Editor
{
    public static class EditorHelper
    {
        public static void RunCommond(string fileName, string args, string workingDir = null, Action<string> outCallback = null, Action<string> errorCallback = null)
        {
            var p = new System.Diagnostics.Process();
            var psi = new System.Diagnostics.ProcessStartInfo();
            psi.FileName = fileName;
            psi.Arguments = args;
            if (workingDir != null)
            {
                psi.WorkingDirectory = workingDir;
            }
            psi.UseShellExecute = false;        // 是否使用操作系统shell启动
            psi.RedirectStandardInput = true;   // 接受来自调用程序的输入信息
            psi.RedirectStandardOutput = true;  // 由调用程序获取输出信息
            psi.RedirectStandardError = true;   // 重定向标准错误输出
            psi.CreateNoWindow = true;          // 不显示程序窗口
            p.StartInfo = psi;
            p.Start();

            string outputData = string.Empty;
            string errorData = string.Empty;
            p.BeginOutputReadLine();
            p.BeginErrorReadLine();
            p.OutputDataReceived += (sender, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    Debug.Log(e.Data);
                    outCallback?.Invoke(e.Data);
                }
            };
            p.ErrorDataReceived += (sender, e) =>
            {
                if (!string.IsNullOrEmpty(e.Data))
                {
                    Debug.LogError(e.Data);
                    errorCallback?.Invoke(e.Data);
                }
            };
            p.WaitForExit();
            p.Close();
        }

        public static void GetTransformPath(Transform trans, Transform parentTrans, ref string path)
        {
            if (path == "")
            {
                path = trans.name;
            }
            else
            {
                path = trans.name + "/" + path;
            }
            if (trans.parent && trans != parentTrans)
            {
                GetTransformPath(trans.parent, parentTrans, ref path);
            }
        }

        public static void EnsureDirection(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }

        public static string GetFileMD5(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return string.Empty;
            }
            var content = File.ReadAllBytes(filePath);
            return GetFileMD5(content);
        }

        public static string GetFileMD5(byte[] content)
        {
            var md5StringBuilder = new StringBuilder();
            var md5 = System.Security.Cryptography.MD5.Create();
            var md5Bytes = md5.ComputeHash(content);
            for (var m = 0; m < md5Bytes.Length; m++)
            {
                md5StringBuilder.Append(md5Bytes[m].ToString("x2"));
            }

            var s = md5StringBuilder.ToString();
            md5StringBuilder.Remove(0, md5StringBuilder.Length);
            return s;
        }

        public static List<string> GetAssetPathsWithSuffix(string path, string suffix)
        {
            var result = new List<string>();
            var fileInfos = new List<FileInfo>();
            GetFilesWithSuffix(path, suffix, ref fileInfos);

            for (var i = 0; i < fileInfos.Count; i++)
            {
                var resourcePath = "Assets" + fileInfos[i].FullName.Replace("\\", "/").Remove(0, Application.dataPath.Length);
                resourcePath = resourcePath.Replace('\\', '/');
                result.Add(resourcePath);
            }

            return result;
        }

        public static void GetFilesWithSuffix(string path, string suffix, ref List<FileInfo> resultFiles)
        {
            try
            {
                var dirs = Directory.GetDirectories(path);
                var dirInfo = new DirectoryInfo(path);
                var files = dirInfo.GetFiles();
                if (files.Length != 0)
                {
                    foreach (var file in files)
                        if (suffix.ToLower().IndexOf(file.Extension.ToLower(), StringComparison.Ordinal) >= 0)
                            resultFiles.Add(file);
                }
                if (dirs.Length != 0)
                {
                    foreach (string dir in dirs)
                        GetFilesWithSuffix(dir, suffix, ref resultFiles);
                }
            }
            catch (Exception ex)
            {
                Debug.LogError(ex.ToString());
                throw ex;
            }
        }
    }
}