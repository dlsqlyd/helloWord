#if false  // [disabled] Config/Proto/Data 已删除，导表工具注解
using System.IO;
using UnityEngine;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using BGame.Battle;
using MessagePack;

namespace Slot.Editor
{
    public static class ExportExcelTools
    {
        private static string path = Application.dataPath + "/../Tools/Xlsx";
        private static string winFilePath = $"{path}/exporter_windows.exe";
        private static string macFilePath = $"{path}/exporter";
        private static string winJson2BsonPath = $"{path}/json2bson_win.exe";
        private static string macJson2BsonPath = $"{path}/json2bson";

        private static string csPath = Application.dataPath + "/Scripts/Config/csharp/*";
        private static string genPath = Application.dataPath + "/Scripts/Config/Gen/*";
        private static string jsonPath = Application.dataPath + "/Scripts/Config/json/*";
        private static string bsonPath = Application.dataPath + "/Scripts/Config/bson/*";
        private static string binaryPath = Application.dataPath + "/Scripts/Config/msgpack/*";

        // 当前项目不需要加载的配置
        private static List<string> notLoadConfigFileNames = new List<string>()
        {
            "Equipment",
            "EquipmentRandomAttr",
            "Enhancement",
            "Talent",
            "DailyTask",
            "Task",
            "Mounts",
            "MountsGrade",
            "MountsLevel",
            "Partner",
            "PartnerBook",
            "PartnerCollection",
            "PartnerStarRaise",
            "PartnerSummon",
            "PartnerTalent",
            "PartnerTranscend",
            "PartnerUpgrade",
            "RuinBoss",
            "RuinBossMonster",
            "TopArenaRewardBattle",
            "TopArenaRewardDaily",
            "TopArenaRewardSeason",
            "TopArenaValueK",
            "TopArenaValueN",
        };

        public static void Execute()
        {
#if UNITY_EDITOR_OSX
            PrepareConfigs();
            EditorHelper.RunCommond("rm", $"-rf {csPath} {genPath} {jsonPath} {bsonPath} {binaryPath}");
#elif UNITY_EDITOR_WIN
            //csPath = csPath.Remove(csPath.Length - 2, 2);
            //genPath = csPath.Remove(genPath.Length - 2, 2);
            //jsonPath = csPath.Remove(jsonPath.Length - 2, 2);
            //bsonPath = csPath.Remove(bsonPath.Length - 2, 2);
            //binaryPath = csPath.Remove(binaryPath.Length - 2, 2);
            //if (Directory.Exists(csPath)) Directory.Delete(csPath, true);
            //if (Directory.Exists(genPath)) Directory.Delete(genPath, true);
            //if (Directory.Exists(jsonPath)) Directory.Delete(jsonPath, true);
            //if (Directory.Exists(bsonPath)) Directory.Delete(bsonPath, true);
            //if (Directory.Exists(binaryPath)) Directory.Delete(binaryPath, true);

#else
            Thread.Sleep(2000);
            DeleteDirAll(bsonPath);
            DeleteDirAll(jsonPath);
            DeleteDirAll(binaryPath);
            DeleteDirAll(csPath);
            DeleteDirAll(genPath);  
            Thread.Sleep(2000);
#endif

#if UNITY_EDITOR_OSX
            EditorHelper.RunCommond(macFilePath, null, path,
                infoMsg => { if (infoMsg != null) Debug.Log(infoMsg); },
                errorMsg => { if (errorMsg != null) Debug.LogError(errorMsg); });
// #if !WECHAT_MINI
//             EditorHelper.RunCommond(macJson2BsonPath, $"-d {jsonPath} -o {bsonPath}", path);
// #endif
#else
            EditorHelper.RunCommond(winFilePath, null, path);
            // #if !WECHAT_MINI
            //             EditorHelper.RunCommond(winJson2BsonPath, $"-d {jsonPath} -o {bsonPath}", path);
            // #endif
#endif
            GenGlobalLanguageId();
            GenConstId();
            GenConfigCenter();
            // #if UNITY_WEBGL && WECHAT_MINI
            MessagePackGenUtility.GenMessagePackResolverAndFormatter("Scripts/Config/csharp", "Scripts/Config/MessagePackGen/DHMessagePackFormatter.cs", "Slot.MsgPack");
            int logicVersion = 0,logicHash = 0,tatbleVersion = 0,tableHash = 0;
            GenBattleTableVersion(ref tatbleVersion,ref tableHash);  
            GenBattleLogicVersion(ref logicVersion,ref logicHash);
            GenBattleVersion(logicVersion,logicHash,tatbleVersion,tableHash);
            Thread.Sleep(2000);
            // #endif
        }
        
        private static void GenBattleVersion(int logicVersion, int logicHash, int tatbleVersion ,int tableHash)
        {
            Debug.Log($"===战斗生成信息 代码版本:{logicVersion},代码哈希:{logicHash},战斗配置表版本:{tatbleVersion},战斗配置表哈希:{tableHash}==="); 
            //生成table信息
            string checkTablesStr = "";
            BattleVersion version = new BattleVersion();
            var tables = version.CheckTables; 
            for (int i = 0; i < tables.Count; i++)
                checkTablesStr += $"\"{tables[i]}\","; 
            //生成代码
            string logicVersionPath = Application.dataPath+"/Scripts/Config";
            var sw = new StreamWriter($"{logicVersionPath}/BattleVersion.cs", false); 
            sw.WriteLine("//通过配置表自动生成。");
            sw.WriteLine("using System.Collections.Generic;");
            sw.WriteLine("public class BattleVersion");
            sw.WriteLine("{");
            sw.WriteLine("  //战斗逻辑版本信息");
            sw.WriteLine($"  public static int LOGIC_VERSION = {logicVersion};");
            sw.WriteLine("  //上次逻辑版本的hashCode");
            sw.WriteLine($"  public int LogicHash = {logicHash};");
            sw.WriteLine("  //战斗版本信息");
            sw.WriteLine($"  public static int TABLE_VERSION = {tatbleVersion};");
            sw.WriteLine($"  //上次的配置Hash");
            sw.WriteLine($"  public int TableHash = {tableHash};");
            sw.WriteLine("  //需要检测hash的配置文件");
            sw.WriteLine("  public List<string>CheckTables = new List<string>(){"+checkTablesStr+"};");
            sw.WriteLine("}");
            sw.Close();
            sw.Dispose(); 
            Debug.Log($"===战斗逻辑版本生成结束==="); 
        }

        
        /// <summary>
        /// 维护战斗配逻辑的版本(在战斗的时候对比双方逻辑版本)。
        /// </summary>
        private static void GenBattleLogicVersion(ref int logicVersion,ref int logicHash)
        { 
            BattleVersion version = new BattleVersion();
            string filePaths = $"{Application.dataPath}/Scripts/Game/Battle/Logic/";
            string[] files = Directory.GetFiles(filePaths, "*.cs", SearchOption.AllDirectories);
            string md5s = "";
            for(int i=0;i<files.Length;i++)
            {
                string filePath = files[i]; 
                string md5 = MD5Tool.GetFileMD5(filePath);
                md5s+=md5; 
            } 
            logicHash = MD5Tool.GetStringToHash(md5s);
            logicVersion = BattleVersion.LOGIC_VERSION;
            if(version.LogicHash != logicHash)
                logicVersion += 1;  
        }

        /// <summary>
        /// 维护战斗配置表的版本(在战斗的时候对比双方配置版本)。
        /// </summary>
        private static void GenBattleTableVersion(ref int tatbleVersion,ref int tableHash)
        {  
            BattleVersion version = new BattleVersion();
            var tables = version.CheckTables;  
            string excelFolder = $"{Application.dataPath}/Scripts/Config/json"; 
            string md5s = "";
            for (int i = 0; i < tables.Count; i++)
            {
                string tableName = tables[i];
                string path = $"{excelFolder}/{tableName}";
                Debug.Log("path:"+path);
                string jsonData = File.ReadAllText(path);
                Debug.Log("jsonData:"+jsonData); 
                string md5 = MD5Tool.GetFileMD5New(path); 
                Debug.Log("jsonMD5:"+md5);
                md5s+=md5;
            } 
            tableHash = MD5Tool.GetStringToHash(md5s);
            tatbleVersion = BattleVersion.TABLE_VERSION;
            //哈希变化版本+1
            if(version.TableHash != tableHash)
                tatbleVersion += 1;  
        }


        public static void PrepareConfigs()
        {
            string python_file = Application.dataPath + "/../Tools/Xlsx/excel_i18n.py";
            CommandUtil.RunNormalCommand("python", python_file, path);
        }

        public static void GenGlobalLanguageId()
        {
            string rootDir = Environment.CurrentDirectory;

            var list = new List<string>();
            var nameList = new List<string>();
            var cnPath = Path.Combine(rootDir, "Assets", "Scripts", "Config", "json", "strings", "cn", "GlobalLanguage.json");
            if (!File.Exists(cnPath))
            {
                return;
            }

            var reader = new StreamReader(new FileStream(cnPath, FileMode.Open));
            string lineStr;
            while ((lineStr = reader.ReadLine()) != null)
            {
                string noEmptyLine = Regex.Replace(lineStr, @"\s", "");
                if (noEmptyLine.StartsWith("\"id\":\""))
                {
                    list.Add(noEmptyLine.Replace("\"id\":\"", "").Replace("\",", ""));
                }
                if (noEmptyLine.StartsWith("\"name\":\""))
                {
                    nameList.Add(noEmptyLine.Replace("\"name\":\"", "").Replace("\"", ""));
                }
            }

            string csPath = Path.Combine(rootDir, "Assets", "Scripts", "Config", "GlobalLanguageId.cs");
            if (File.Exists(csPath))
            {
                File.Delete(csPath);
            }


            var sw = new StreamWriter(csPath, false);
            sw.WriteLine("/// <summary>");
            sw.WriteLine("/// 通过Global表自动生成");
            sw.WriteLine("/// 不要手动修改");
            sw.WriteLine("/// </summary>");
            sw.WriteLine("");
            sw.WriteLine("namespace Slot.Config");
            sw.WriteLine("{");
            sw.WriteLine("    public class GlobalLanguageId");
            sw.WriteLine("    {");

            for (int i = 0; i < list.Count; i++)
            {
                sw.WriteLine($"       public const string {list[i]} = \"{list[i]}\"; //{nameList[i]}");
            }

            sw.WriteLine("    }");
            sw.WriteLine("}");
            sw.Close();
            sw.Dispose();
        }

        public static void GenConstId()
        {
            string rootDir = Environment.CurrentDirectory;

            var list = new List<string>();
            var path = Path.Combine(rootDir, "Assets", "Scripts", "Config", "json", "Const.json");
            if (!File.Exists(path))
            {
                return;
            }

            var reader = new StreamReader(new FileStream(path, FileMode.Open));
            string lineStr;
            string idStr = string.Empty;
            while ((lineStr = reader.ReadLine()) != null)
            {
                string noEmptyLine = Regex.Replace(lineStr, @"\s", "");
                if (noEmptyLine.StartsWith(@"""id"":"))
                {
                    idStr = noEmptyLine.Substring(5, noEmptyLine.Length - 6);
                    continue;
                }

                if (idStr != string.Empty)
                {
                    int idx = noEmptyLine.IndexOf(":") + 2;
                    list.Add(String.Format("\t\t{0} = {1},", noEmptyLine.Substring(idx, noEmptyLine.Length - idx - 2), idStr));
                    idStr = string.Empty;
                }
            }

            string csPath = Path.Combine(rootDir, "Assets", "Scripts", "Config", "ConstId.cs");
            if (File.Exists(csPath))
            {
                File.Delete(csPath);
            }


            var sw = new StreamWriter(csPath, false);
            sw.WriteLine("/// <summary>");
            sw.WriteLine("/// 通过Global表自动生成");
            sw.WriteLine("/// 不要手动修改");
            sw.WriteLine("/// </summary>");
            sw.WriteLine("");
            sw.WriteLine("namespace Slot.Config");
            sw.WriteLine("{");
            sw.WriteLine("    public enum ConstCfgId");
            sw.WriteLine("    {");

            foreach (var item in list)
            {
                sw.WriteLine(item);
            }

            sw.WriteLine("    }");
            sw.WriteLine("}");
            sw.Close();
            sw.Dispose();
        }

        public static void GenConfigCenter()
        {
            string rootDir = Environment.CurrentDirectory;
            var fileNames = new List<string>();

            string cfgDir = Path.Combine(rootDir, "Assets", "Scripts", "Config", "json");
            var dirInfo = new DirectoryInfo(cfgDir);
            foreach (var fileInfo in dirInfo.GetFiles("*.json"))
            {
                string name = Path.GetFileNameWithoutExtension(fileInfo.Name);
                fileNames.Add(name);
            }

            string lanCfgDir = Path.Combine(rootDir, "Assets", "Scripts", "Config", "json", "strings", "cn/");
            var lanDirInfo = new DirectoryInfo(lanCfgDir);
            foreach (var fileInfo in lanDirInfo.GetFiles("*.json"))
            {
                string name = Path.GetFileNameWithoutExtension(fileInfo.Name);
                fileNames.Add(name);
            }

            string cfgPath = Path.Combine(rootDir, "Assets", "Scripts", "Config", "ConfigCenter.cs");
            if (File.Exists(cfgPath))
            {
                File.Delete(cfgPath);
            }

            var sw = new StreamWriter(cfgPath, false);
            sw.WriteLine("/// <summary>");
            sw.WriteLine("/// 通过配置表自动生成");
            sw.WriteLine("/// 不要手动修改");
            sw.WriteLine("/// </summary>");
            sw.WriteLine("");
            sw.WriteLine("using System;");
            sw.WriteLine("using System.Collections.Generic;");
            sw.WriteLine("using DH.Config;");
            sw.WriteLine("");

            sw.WriteLine("namespace Slot.Config");
            sw.WriteLine("{");
            sw.WriteLine("    public static class ConfigCenter");
            sw.WriteLine("    {");
            sw.WriteLine($"        public static List<ICfgCollectionBase> Configs = new List<ICfgCollectionBase>();");
            sw.WriteLine("");
            foreach (var fileName in fileNames)
            {
                sw.WriteLine($"        public static {fileName}CfgCollection {fileName}CfgColl;");
            }

            sw.WriteLine("");

            sw.WriteLine("        public static void InitConfigs(Action finishCallback)");
            sw.WriteLine("        {");

            foreach (var fileName in fileNames)
            {
                bool notLoadCfg = notLoadConfigFileNames.Contains(fileName);
                if (notLoadCfg) continue;

                sw.WriteLine($"            {fileName}CfgColl = new {fileName}CfgCollection();");
                sw.WriteLine($"            Configs.Add({fileName}CfgColl);");
                sw.WriteLine("");
            }

            sw.WriteLine("            LoadAllConfigTable(finishCallback);");
            sw.WriteLine("        }");
            sw.WriteLine("");

            sw.WriteLine("        public static void Clear()");
            sw.WriteLine("        {");

            foreach (var fileName in fileNames)
            {
                sw.WriteLine($"            {fileName}CfgColl = null;");
            }

            sw.WriteLine("");
            sw.WriteLine("            Configs.Clear();");
            sw.WriteLine("        }");
            sw.WriteLine("");

            sw.WriteLine("        public static string GetGlobalString(string id, params object[] par)");
            sw.WriteLine("        {");
            sw.WriteLine("            if (GlobalLanguageCfgColl == null)");
            sw.WriteLine("                return id;");
            sw.WriteLine("            var cfg = GlobalLanguageCfgColl.GetDataById(id);");
            sw.WriteLine("            if (cfg == null)");
            sw.WriteLine("                return id;");
            sw.WriteLine("            string output = cfg.Name;");
            sw.WriteLine("            if (par == null || par.Length == 0)");
            sw.WriteLine("            {");
            sw.WriteLine("                return output;");
            sw.WriteLine("            }");
            sw.WriteLine("            else");
            sw.WriteLine("            {");
            sw.WriteLine("                return string.Format(output, par);");
            sw.WriteLine("            }");
            sw.WriteLine("        }");
            sw.WriteLine("");

            sw.WriteLine("        #region Wechat load config");

            sw.WriteLine("        private static void LoadAllConfigTable(Action callback)");
            sw.WriteLine("        {");
            sw.WriteLine("#if !UNITY_EDITOR && UNITY_WEBGL");
            sw.WriteLine("            LoadAllConfigTableAsyncWrap(callback);");
            sw.WriteLine("#else");
            sw.WriteLine("            callback?.Invoke();");
            sw.WriteLine("#endif");
            sw.WriteLine("        }");
            sw.WriteLine("");

            sw.WriteLine("        private static void LoadAllConfigTableAsyncWrap(Action callback)");
            sw.WriteLine("        {");
            sw.WriteLine("            int cout = 1;");
            sw.WriteLine("            int asyncCount = Configs.Count;");
            sw.WriteLine("            foreach (var table in Configs)");
            sw.WriteLine("            {");
            sw.WriteLine("                cout++;");

            sw.WriteLine("                table.LoadAsyncWithCallback(() =>");
            sw.WriteLine("                {");
            sw.WriteLine("                    asyncCount--;");
            sw.WriteLine("                    if(asyncCount == 0)");
            sw.WriteLine("                        callback?.Invoke();");
            sw.WriteLine("                });");
            sw.WriteLine("            }");
            sw.WriteLine("        }");
            sw.WriteLine("");

            sw.WriteLine("        #endregion");

            sw.WriteLine("    }");
            sw.WriteLine("}");
            sw.Close();
            sw.Dispose();
        }
    }
}
#endif  // [disabled]
