using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace DH.Asset.Editor
{
    public class ProtoLuaApiGenerator
    {
        [MenuItem("XLua/生成Proto注解")]
        public static void Generate()
        {
            string protoFilePath = Path.Combine(Path.GetFullPath("."), "Tools/proto");
            string exportPath =  Application.dataPath + "/Gen/LuaScript/Proto/";
            
            AssetDatabase.StartAssetEditing();
            try
            {
                if (Directory.Exists(exportPath))
                {
                    Directory.Delete(exportPath,true);
                }

                var generator = new ProtoBufToLua();
                generator.Generate(protoFilePath, exportPath);
            }
            finally
            {
                AssetDatabase.StopAssetEditing();
                AssetDatabase.Refresh();
            }     
        }
        
        class ProtoBufToLua
        {
            private string exportPath = null;
            private List<EnumStruct> EnumList { get; set; }
            private List<MessageStruct> MessageList { get; set; }
            private List<string> FilePath { get; set; } //所有的.proto文件的路径

            public ProtoBufToLua()
            {
                EnumList = new List<EnumStruct>();
                MessageList = new List<MessageStruct>();
                FilePath = new List<string>();
            }

            public void Generate(string rootPath,string exportPath)
            {
                InitPath(rootPath,exportPath);
                GenApi();
                WriteAllEnum();
                WriteAllMessage();
            }

            private void InitPath(string rootPath,string exportPath)
            {
                //获得父路径下所有的文件夹名
                var filePaths = Directory.GetFiles(rootPath, "*.proto", SearchOption.AllDirectories);
                FilePath.AddRange(filePaths);
                this.exportPath = exportPath;
                //创建导出的文件的地址
                if (!Directory.Exists(exportPath))
                {
                    Directory.CreateDirectory(exportPath);
                }
            }

            private void GenApi()
            {
                foreach (string path in this.FilePath)
                {
                    Debug.Log("读取文件--->" + path);
                    var lines = File.ReadAllLines(path);
                    ReadProto(lines);
                }
            }

            private void ReadProto(string[] file)
            {
                for (long i = 0; i < file.Length; ++i)
                {
                    string line = file[i];
                    if (line == "")
                        continue;

                    if (line.Contains("import") || line.Contains("package com.gy.server.packet;")
                                                || line.Contains("option java_package") ||
                                                line.Contains("option java_outer_classname ")
                                                || line.Contains("=") || line.Contains("//"))
                        continue;

                    if (LuaGeneratorTools.StringIsStruct(line))
                        GetStructLines(i, file);
                }
            }

            /// <summary>
            /// 获得一个结构体再文件中的所有的行数
            /// </summary>
            /// <param name="startIndex">结构体起始的行数</param>
            /// <param name="files">结构体所在文件的所有内容</param>
            /// <returns>返回这个结构截止下标</returns>
            private long GetStructLines(long startIndex, string[] files)
            {
                List<string> lins = new List<string>();
                lins.Add(files[startIndex++]); //后置++，添加第一行进列表后下标自动+1

                for (long i = startIndex; i < files.Length; ++i)
                {
                    string data = files[i];
                    if (LuaGeneratorTools.StringIsStruct(data))
                    {
                        i = GetStructLines(i, files); //获取到一个新的消息的所有行,嵌套的消息
                    }
                    else if (data.Contains("}")) //当前结构体的结尾,在这里将获取到的结构添加
                    {
                        lins.Add(data);
                        DistinguishStruct(lins, i > 0 ? files[i - 1] : string.Empty);
                        return i;
                    }
                    else
                        lins.Add(data);
                }

                return startIndex;
            }

            /// <summary>
            /// 区分结构，将结构添加进数据中
            /// </summary>
            /// <param name="file">结构的所有字符串</param>
            /// <param name="comments">结构的注释</param>
            private void DistinguishStruct(List<string> file, string comments)
            {
                if (file.Count == 0)
                    return;
                var title = file[0];

                if (StructIsAdd(title) || title.Contains("="))
                    return;

                if (title.Contains(MessageStruct.type))
                {
                    Debug.Log("读取到" + MessageStruct.type + "--->" + LuaGeneratorTools.GetClassName(title));
                    var data = new MessageStruct(file, comments);
                    this.MessageList.Add(data);
                }

                if (title.Contains(EnumStruct.type))
                {
                    Console.WriteLine("读取到" + EnumStruct.type + "--->" + LuaGeneratorTools.GetClassName(title));
                    var data = new EnumStruct(file, comments);
                    this.EnumList.Add(data);
                }
            }

            private bool StructIsAdd(string title)
            {
                var className = LuaGeneratorTools.GetClassName(title);
                foreach (var data in this.MessageList)
                {
                    if (data.name == className)
                        return true;
                }

                foreach (var data in this.EnumList)
                {
                    if (data.name == className)
                        return true;
                }

                return false;
            }

            /// <summary>
            /// 将读取到的结构体写到同一个文件中
            /// </summary>
            private void WriteAllEnum()
            {
                string typeName = "MessageEnum";
                string fileName = this.exportPath + "/" + typeName + ".lua";
                List<string> files = new List<string>();
                files.Add($"local {typeName} = " + "{}");
                for (int i = 0; i < this.EnumList.Count; ++i)
                {
                    var enumData = this.EnumList[i];
                    Console.WriteLine("写入结构体--->" + enumData.name);

                    string className = string.Empty;
                    className = "---@class " + enumData.name + " " +
                                (string.IsNullOrEmpty(enumData.comments) ? " " : enumData.comments);
                    files.Add(className);

                    files.Add(typeName + "." + enumData.name + " = {");

                    for (int j = 0; j < enumData.fields.Count; ++j)
                        files.Add(enumData.fields[j]);

                    files.Add("}");
                }
                files.Add($"return {typeName}");
                Debug.Log("正在写文件MessageEnum");
                File.WriteAllLines(fileName, files.ToArray());
                Debug.Log("枚举类型处理完毕");
            }

            /// <summary>
            /// 将读取到的message写到同一个文件中
            /// </summary>
            private void WriteAllMessage()
            {
                string typeName = "Message";
                string fileName = this.exportPath + "/" + typeName + ".lua";

                List<string> files = new List<string>();

                for (int i = 0; i < this.MessageList.Count; ++i)
                {
                    var messageData = this.MessageList[i];

                    Console.WriteLine("写入消息--->" + messageData.name);

                    string className = string.Empty;
                    className = "---@class " + messageData.name + " : ObservableObject";
                    files.Add(className);

                    for (int j = 0; j < messageData.fields.Count; ++j)
                        files.Add(string.Format("---@field {0} {1}{2} {3}",
                            messageData.fields[j].name,
                            messageData.fields[j].type,
                            messageData.fields[j].isArry ? "[]" : "",
                            messageData.fields[j].comments));
                    files.Add("");
                }

                Debug.Log("正在写文件MessageEnum");
                File.WriteAllLines(fileName, files.ToArray());
                Debug.Log("消息类型处理完毕");
            }
        }
    }
}