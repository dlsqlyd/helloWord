// 调 python 的小工具，窗口和批处理共用一份，避免两条路径行为不一致。

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text;

namespace Psd2UI
{
    public static class Psd2UIPython
    {
        /// <summary>依赖清单，报错时直接指给用户看。</summary>
        public const string REQUIREMENTS = "Tools/Psd2UI/requirements.txt";

        /// <summary>
        /// 找一个能跑、并且装了 psd-tools 的 python。
        ///
        /// 注意：**不要在这里写死某台机器的绝对路径**。这个文件是要进 git 的，
        /// 写死 `~/.workbuddy-ai/.../python` 之类只有作者本机存在，同事拉下来就是死的。
        /// 探测顺序：环境变量 PSD2UI_PYTHON → PATH 里的 python3/python → 常见安装位置。
        /// </summary>
        public static string Resolve()
        {
            string env = Environment.GetEnvironmentVariable("PSD2UI_PYTHON");
            if (LooksUsable(env)) return env;

            var cands = Candidates();
            foreach (var c in cands) if (Check(c, out _)) return c;   // 依赖齐全的优先
            foreach (var c in cands) if (CanRun(c)) return c;         // 至少能跑，让「检测」去报缺什么
            return cands[0];
        }

        static List<string> Candidates()
        {
            var list = new List<string>();
#if UNITY_EDITOR_WIN
            // 工程内 venv 优先：仓库里约定放 Tools/Psd2UI/.venv（已 gitignore），
            // 每人自己建一份，互不干扰，也不依赖系统 python 装了什么。
            list.Add(Path.Combine(ProjectRoot(), @"Tools\Psd2UI\.venv\Scripts\python.exe"));
            list.Add("python");
            list.Add("py");
            list.Add(@"C:\Python312\python.exe");
            list.Add(@"C:\Python311\python.exe");
#else
            list.Add(Path.Combine(ProjectRoot(), "Tools/Psd2UI/.venv/bin/python"));
            list.Add("python3");
            list.Add("/usr/bin/python3");
            list.Add("/usr/local/bin/python3");
            list.Add("/opt/homebrew/bin/python3");
#endif
            return list;
        }

        static string ProjectRoot()
        {
            var d = new DirectoryInfo(UnityEngine.Application.dataPath);
            return d.Parent != null ? d.Parent.FullName : d.FullName;
        }

        /// <summary>带路径的判断文件在不在；裸命令名（python3）交给系统解析，一律当可用。</summary>
        public static bool LooksUsable(string python)
        {
            if (string.IsNullOrWhiteSpace(python)) return false;
            bool hasSep = python.IndexOf('/') >= 0 || python.IndexOf('\\') >= 0;
            return hasSep ? File.Exists(python) : true;
        }

        static bool CanRun(string python)
        {
            try
            {
                return Run(python, "-c \"print(1)\"", null, out _, out _) == 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// 探一下 python 和三个依赖。成功时 version 形如 "3.13.12 / psd-tools 1.27.0"；
        /// 失败时 version 是给人看的诊断（缺哪个包、该敲哪条命令）。
        /// </summary>
        public static bool Check(string python, out string version)
        {
            version = null;
            if (string.IsNullOrWhiteSpace(python))
            {
                version = "没填 python 路径";
                return false;
            }

            const string probe =
                "-c \"import sys,importlib.util as u;miss=[m for m in ('psd_tools','numpy','PIL') " +
                "if u.find_spec(m) is None];print(sys.version.split()[0]);print('|'.join(miss))\"";
            try
            {
                int code = Run(python, probe, null, out string stdout, out string stderr);
                if (code != 0)
                {
                    version = "这个 python 跑不起来：" + FirstLine(stderr) + "（" + python + "）";
                    return false;
                }
                string[] lines = (stdout ?? "").Trim().Split('\n');
                string pyver = lines.Length > 0 ? lines[0].Trim() : "?";
                string miss = lines.Length > 1 ? lines[1].Trim() : "";
                if (!string.IsNullOrEmpty(miss))
                {
                    version = "python " + pyver + " 缺包：" + miss.Replace("|", "、")
                              + " → 执行  pip3 install -r " + REQUIREMENTS;
                    return false;
                }

                // 依赖齐了，再问一下 psd-tools 版本，方便排查
                Run(python, "-c \"import psd_tools;print(psd_tools.__version__)\"", null,
                    out string pv, out _);
                version = pyver + " / psd-tools " + (pv ?? "").Trim();
                return true;
            }
            catch (Exception e)
            {
                version = "找不到可执行的 python：" + python + "（" + e.Message + "）";
                return false;
            }
        }

        static string FirstLine(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            int i = s.IndexOf('\n');
            return (i < 0 ? s : s.Substring(0, i)).Trim();
        }

        public static int Run(string exe, string args, string cwd, out string stdout, out string stderr)
        {
            var psi = new ProcessStartInfo
            {
                FileName = exe,
                Arguments = args,
                UseShellExecute = false,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                CreateNoWindow = true,
                StandardOutputEncoding = Encoding.UTF8,
                StandardErrorEncoding = Encoding.UTF8,
            };
            if (!string.IsNullOrEmpty(cwd)) psi.WorkingDirectory = cwd;

            using (var p = Process.Start(psi))
            {
                var sbOut = new StringBuilder();
                var sbErr = new StringBuilder();
                p.OutputDataReceived += (s, e) => { if (e.Data != null) sbOut.AppendLine(e.Data); };
                p.ErrorDataReceived += (s, e) => { if (e.Data != null) sbErr.AppendLine(e.Data); };
                p.BeginOutputReadLine();
                p.BeginErrorReadLine();
                p.WaitForExit();
                stdout = sbOut.ToString();
                stderr = sbErr.ToString();
                return p.ExitCode;
            }
        }

        /// <summary>拼 build_ir.py 的命令行，窗口和自检走同一份，别各写一套。</summary>
        public static string BuildIrArgs(string script, string psd, string project, string module,
                                         string work, string pngSubdir, string extra = null)
        {
            // prefab 名不从这里传：一个 PSD 可能有多个 e_xxx_ui 组，
            // 名字由各组自己的层名决定（e_xxx_ui → xxx_ui）。
            string s = string.Format(
                "-u \"{0}\" --psd \"{1}\" --project \"{2}\" --module \"{3}\" --work \"{4}\" --png-subdir \"{5}\"",
                script, psd, project, module, work, pngSubdir);
            if (!string.IsNullOrEmpty(extra)) s += " " + extra;
            return s;
        }
    }
}
