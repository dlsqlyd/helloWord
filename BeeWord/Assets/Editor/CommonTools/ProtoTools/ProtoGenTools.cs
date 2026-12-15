using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;

namespace Slot.Editor
{
    public static class ProtoGenTools
    {
        private static List<List<PbInfo>> allInfos;

        public class PbInfo
        {
            public int reqId;
            public int rspId;
            public string req;
            public string rsp;
        }

        public static void GenPB()
        {
            GenMsgIdProto();
            Proto2CS();
            GenMsgTypeDict();

            AssetDatabase.Refresh();
        }

        private static void GenMsgIdProto()
        {
            string rootDir = Environment.CurrentDirectory;
            string msgIdPath = Path.Combine(rootDir, "Proto", "qd_pb", "msg_id.proto");
            var fileNames = GetAllPbFileNames();
            if (fileNames.Contains("msg_id.proto"))
            {
                fileNames.Remove("msg_id.proto");
                File.Delete(msgIdPath);
            }

            allInfos = new List<List<PbInfo>>();
            foreach (var fileName in fileNames)
            {
                var infos = new List<PbInfo>();
                allInfos.Add(infos);
                var path = Path.Combine(rootDir, "Proto", "qd_pb", fileName);
                var reader = new StreamReader(new FileStream(path, FileMode.Open));
                string lineStr;
                int index = -1;
                while ((lineStr = reader.ReadLine()) != null)
                {
                    string noEmptyLine = Regex.Replace(lineStr, @"\s", "");

                    if (lineStr == "")
                    {
                        continue;
                    }

                    if (noEmptyLine.Contains("grp:") && noEmptyLine.Contains("cmd:"))
                    {
                        int grp = GetGrp(noEmptyLine);
                        int cmd = GetCmd(noEmptyLine);
                        var info = new PbInfo();
                        info.reqId = grp * 100000 + cmd * 10 + 0;
                        info.rspId = grp * 100000 + cmd * 10 + 1;
                        infos.Add(info);
                        index++;
                        continue;
                    }

                    if (index < 0)
                    {
                        continue;
                    }

                    if (noEmptyLine.Contains("messageReq"))
                    {
                        var req = noEmptyLine.Remove(0, 7).Replace("{", "");
                        infos[index].req = req;
                        continue;
                    }

                    if (noEmptyLine.Contains("messageRsp"))
                    {
                        var rsp = noEmptyLine.Remove(0, 7).Replace("{", "");
                        infos[index].rsp = rsp;
                        continue;
                    }
                }
                reader.Close();
            }

            var sw = new StreamWriter(msgIdPath, false);
            sw.WriteLine("syntax = \"proto3\";");
            sw.WriteLine("package Qd.Proto;");
            sw.WriteLine("");
            sw.WriteLine("enum ReqGameMsg");
            sw.WriteLine("{");
            sw.WriteLine("    NoneReq = 0;");
            foreach (var infos in allInfos)
            {
                foreach (var info in infos)
                {
                    var reqId = info.reqId;
                    var req = info.req;
                    if (string.IsNullOrEmpty(req))
                    {
                        continue;
                    }
                    sw.WriteLine("    " + req + " = " + reqId + ";");
                }
            }
            sw.WriteLine("}");

            sw.WriteLine("");
            sw.WriteLine("enum RspGameMsg");
            sw.WriteLine("{");
            sw.WriteLine("    NoneRsp = 0;");
            foreach (var infos in allInfos)
            {
                foreach (var info in infos)
                {
                    var rspId = info.rspId;
                    var rsp = info.rsp;
                    if (string.IsNullOrEmpty(rsp))
                    {
                        continue;
                    }
                    sw.WriteLine("    " + rsp + " = " + rspId + ";");
                }
            }
            sw.WriteLine("}");
            sw.Close();
            sw.Dispose();
        }

        private static void Proto2CS()
        {
            string rootDir = Environment.CurrentDirectory;
            string protoDir = Path.Combine(rootDir, "Proto", "qd_pb/");
            //string protoc = Path.Combine(rootDir, "Proto", "protoc");
#if UNITY_STANDALONE_WIN
            string protoc = Path.Combine(rootDir, "Proto", "protoc_win");
#else
            string protoc = Path.Combine(rootDir, "Proto", "protoc");
#endif
            string csPath = Path.Combine(rootDir, "Assets", "Scripts", "Proto/");
            var fileNames = GetAllPbFileNames();
            foreach (var fName in fileNames)
            {
                string argument = $"--csharp_out=\"{csPath}\" --proto_path=\"{protoDir}\" \"{fName}\"";
                EditorHelper.RunCommond(protoc, argument);
            }
        }

        private static List<string> GetAllPbFileNames()
        {
            string rootDir = Environment.CurrentDirectory;
            string protoDir = Path.Combine(rootDir, "Proto", "qd_pb/");
            var dirInfo = new DirectoryInfo(protoDir);
            var fileNames = new List<string>();
            foreach (var fileInfo in dirInfo.GetFiles("*.proto"))
            {
                fileNames.Add(fileInfo.Name);
            }
            return fileNames;
        }

        private static int GetGrp(string str)
        {
            var index = str.IndexOf("grp:");
            string result = "";
            bool appendFlag = false;
            for (int i = index; i < str.Length; i++)
            {
                if (char.IsNumber(str[i]))
                {
                    result += str[i];
                    appendFlag = true;
                }
                else
                {
                    if (appendFlag)
                    {
                        break;
                    }
                }
            }
            return int.Parse(result);
        }

        private static int GetCmd(string str)
        {
            var index = str.IndexOf("cmd:");
            string result = "";
            bool appendFlag = false;
            for (int i = index; i < str.Length; i++)
            {
                if (char.IsNumber(str[i]))
                {
                    result += str[i];
                    appendFlag = true;
                }
                else
                {
                    if (appendFlag)
                    {
                        break;
                    }
                }
            }
            return int.Parse(result);
        }

        private static void GenMsgTypeDict()
        {
            string rootDir = Environment.CurrentDirectory;
            string csPath = Path.Combine(rootDir, "Assets", "Scripts", "Proto", "MsgType.cs");
            if (File.Exists(csPath))
            {
                File.Delete(csPath);
            }

            var sw = new StreamWriter(csPath, false);
            sw.WriteLine("using System;");
            sw.WriteLine("using System.Collections.Generic;");
            sw.WriteLine("");
            sw.WriteLine("namespace Qd.Proto");
            sw.WriteLine("{");
            sw.WriteLine("    public static class MsgType");
            sw.WriteLine("    {");
            sw.WriteLine("        public static Dictionary<int, Type> ReqGameMsgDict = new Dictionary<int, Type>");
            sw.WriteLine("        {");


            foreach (var infos in allInfos)
            {
                foreach (var info in infos)
                {
                    var reqId = info.reqId;
                    var req = info.req;
                    if (string.IsNullOrEmpty(req))
                    {
                        continue;
                    }
                    sw.WriteLine("            {(int)ReqGameMsg." + req + ", typeof(" + req + ")},");
                }
            }

            sw.WriteLine("        };");
            sw.WriteLine("");

            sw.WriteLine("        public static Dictionary<int, Type> RspGameMsgDict = new Dictionary<int, Type>");
            sw.WriteLine("        {");

            foreach (var infos in allInfos)
            {
                foreach (var info in infos)
                {
                    var rspId = info.rspId;
                    var rsp = info.rsp;
                    if (string.IsNullOrEmpty(rsp))
                    {
                        continue;
                    }
                    sw.WriteLine("            {(int)RspGameMsg." + rsp + ", typeof(" + rsp + ")},");
                }
            }

            sw.WriteLine("        };");
            sw.WriteLine("    }");
            sw.WriteLine("}");
            sw.Close();
            sw.Dispose();
        }
    }
}