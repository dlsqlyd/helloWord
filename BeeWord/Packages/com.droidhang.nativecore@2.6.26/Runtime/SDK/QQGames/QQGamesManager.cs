#if !UNITY_WEBGL
using System;
using System.Diagnostics;
using System.IO;
using System.Text.RegularExpressions;
using DH.NativeCore.MonoSingleton;
using DH.QQGames.Manager.Channel;
using DHFramework;


namespace DH.QQGames.Manager
{
    public class QQGamesManager : MonoSingleton<QQGamesManager>
    {
        internal class ParamCommand
        {
            /// <summary>
            /// 命令名称
            /// </summary>
            public string cmd;

            /// <summary>
            /// 传递的参数
            /// </summary>
            public string param;
        }

        internal class ExtentionParamCommand
        {
            /// <summary>
            /// 命令名称
            /// </summary>
            public string cmd;

            /// <summary>
            /// 传递的参数
            /// </summary>
            public string param;

            /// <summary>
            /// 打开的窗口标题
            /// </summary>
            public string caption;

            /// <summary>
            /// 窗口宽度
            /// </summary>
            public int width;

            /// <summary>
            /// 窗口高度
            /// </summary>
            public int height;

            /// <summary>
            /// 窗口链接
            /// </summary>
            public string url;
        }

        /// <summary>
        /// OpenId
        /// </summary>
        [NonSerialized] public string Id;

        /// <summary>
        /// OpenKey 支付参数
        /// </summary>
        [NonSerialized] public string Key;

        /// <summary>
        /// PFKey
        /// </summary>
        [NonSerialized] public string Pfkey;

        /// <summary>
        /// 端口号
        /// </summary>
        [NonSerialized] public int Port;

        /// <summary>
        /// 应用ID
        /// </summary>
        [NonSerialized] public int AppId;

        /// <summary>
        /// 项目组代号
        /// </summary>
        [NonSerialized] public string GameCode;

        /// <summary>
        /// 游戏ID
        /// </summary>
        [NonSerialized] public int GameId;

        [NonSerialized] public QQGamesChannel QQGamesChannel;
        [NonSerialized] public string CommandLine;
        [NonSerialized] public string[] CommandLineArgs;

        private bool initialized = false;

        /// <summary>
        /// web页面关闭回调
        /// </summary>
        private const string webCloseCmd = "web_close";

        internal void Initialization()
        {
            if (initialized)
            {
                DHLog.Debug($"[{nameof(QQGamesManager)}] {nameof(Initialization)} initialized...");
                return;
            }

            DHLog.Debug($"[{nameof(QQGamesManager)}] {nameof(Initialization)} Initialization...");
            CreateCmd();
            if (string.IsNullOrEmpty(Id) || Port == 0)
            {
                return;
            }

            if (QQGamesChannel != null)
            {
                return;
            }

            QQGamesChannel = new QQGamesChannel();
            QQGamesChannel.Initialization(Port, Id);
            initialized = true;
        }

        protected override void Init()
        {
        }

        private void Update()
        {
            QQGamesChannel?.Update();
        }

        private void CreateCmd()
        {
            CommandLine = Environment.CommandLine;
            CommandLineArgs = Environment.GetCommandLineArgs();
            DHLog.Debug($"CommandLine->{CommandLine}");
            if (string.IsNullOrEmpty(CommandLine))
            {
                throw new Exception("CommandLine is null");
            }

            for (int i = 0; i < CommandLineArgs.Length; i++)
            {
                if (CommandLineArgs[i].Contains("port"))
                {
                    string tmpStr = Regex.Replace(CommandLineArgs[i], @"[^0-9]+", "");
                    int.TryParse(tmpStr, out Port);
                    DHLog.Debug($"[{nameof(QQGamesManager)}] CreateCmd tmpStr->{tmpStr},port->{Port}");
                }

                if (CommandLineArgs[i].Contains("id="))
                {
                    Id = Regex.Replace(CommandLineArgs[i], "id=", "");
                    DHLog.Debug($"[{nameof(QQGamesManager)}] CreateCmd id->{Id}");
                }

                if (CommandLineArgs[i].StartsWith("key="))
                {
                    Key = Regex.Replace(CommandLineArgs[i], "key=", "");
                    DHLog.Debug($"[{nameof(QQGamesManager)}] CreateCmd key->{Key}");
                }

                if (CommandLineArgs[i].Contains("pfkey="))
                {
                    Pfkey = Regex.Replace(CommandLineArgs[i], "pfkey=", "");
                    DHLog.Debug($"[{nameof(QQGamesManager)}] CreateCmd pfkey->{Pfkey}");
                }
            }
        }

        /// <summary>
        /// 拉起游戏进程
        /// </summary>
        internal void StartProcess(string exeName)
        {
            string cmdLine = string.Empty;
            for (int i = 0; i < CommandLineArgs.Length; i++)
            {
                cmdLine += $"{CommandLineArgs[i]} ";
            }

            string exepath = Path.Combine(Environment.CurrentDirectory, $"{exeName}.exe");
            Process.Start(exepath, @cmdLine);
        }

        protected override void Release()
        {
            //退出游戏发送消息给大厅
            QQGamesChannel?.SendMessage("{'cmd':'game_exit'}", null, null);
            QQGamesChannel?.Release();
            QQGamesChannel = null;
            initialized = false;
        }

        /// <summary>
        /// 通过游戏大厅打开页面
        /// </summary>
        /// <param name="cmd">命令字如支付为pay，详细需参考游戏大厅文档进行接入</param>
        /// <param name="param">命令参数，详细需参考游戏大厅文档进行接入</param>
        /// <param name="callbackCmd">回调命令字</param>
        /// <param name="callback">回调</param>
        internal void SendCommand(string cmd, string param, string callbackCmd, Action<string> callback)
        {
            var paramEncoded = Uri.EscapeDataString(param);
            ParamCommand command = new ParamCommand()
            {
                cmd = cmd,
                param = paramEncoded,
            };
            QQGamesChannel?.SendMessage(DHUtility.Json.ToJson(command), callbackCmd, callback);
        }

        /// <summary>
        /// 通过QQ大厅打开一个web窗口
        /// </summary>
        /// <param name="url">窗口链接</param>
        /// <param name="caption">窗口标题</param>
        /// <param name="param">命令参数，详细需参考游戏大厅文档进行接入</param>
        /// <param name="callback">窗口关闭回调</param>
        /// <param name="width">窗口宽度</param>
        /// <param name="height">窗口高度</param>
        public void OpenWindow(string url, string caption, string param, Action<string> callback, int width = 800,
            int height = 600)
        {
            DHLog.Debug(
                $"[{nameof(QQGamesManager)}] {nameof(OpenWindow)} url->{url},caption->{caption},width->{width},height->{height}");
            var paramEncoded = Uri.EscapeDataString(param);
            ExtentionParamCommand command = new ExtentionParamCommand()
            {
                cmd = "open_web",
                param = paramEncoded,
                url = url,
                caption = caption,
                width = width,
                height = height
            };
            QQGamesChannel?.SendMessage(DHUtility.Json.ToJson(command), webCloseCmd, callback);
        }
    }
}
#endif