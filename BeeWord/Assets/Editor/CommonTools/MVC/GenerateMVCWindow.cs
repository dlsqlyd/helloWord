using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.IO;

namespace Slot.Editor
{
    public class GenerateMVCWindow : EditorWindow
    {
        private List<MVCData> mvcDatas = new List<MVCData>();
        private Vector2 texScrollPos = new Vector2();

        public static void OpenWindow()
        {
            var window = (GenerateMVCWindow)EditorWindow.GetWindow(typeof(GenerateMVCWindow));
            window.titleContent = new GUIContent("代码模块化生产");
        }

        private void Awake() 
        {    
            ReadLogicPB();
        }

        void OnGUI()
        {
            GUILayout.Space(10);
            DrawCellSelectGUI();
            
        }

        private void DrawCellSelectGUI()
        {
            
            if (mvcDatas != null)
            {
                texScrollPos = EditorGUILayout.BeginScrollView(texScrollPos, GUILayout.Width(450), GUILayout.Height(400));
                for (int i = 0; i < mvcDatas.Count; i++)
                {
                    EditorGUILayout.BeginHorizontal();
                    CreateCell(mvcDatas[i]);
                    EditorGUILayout.EndHorizontal();
                }

                EditorGUILayout.EndScrollView();
            }
            if (GUILayout.Button("生成代码"))
            {
                GenerateMVC();
            }
        }

        private void CreateCell(MVCData data)
        {
            GUILayout.Label(data.ShowName, GUILayout.Width(250));
            GUILayout.Label("新增", GUILayout.Width(60));
            var isSelect = GUILayout.Toggle(data.IsSelect, "");
            data.IsSelect = isSelect;
        }

        private void ReadLogicPB()
        {
            var file = Application.dataPath + "/../Proto/qd_pb/logic.proto";
            var allLine = File.ReadAllLines(file);
            List<string> modelLines = new List<string>();
            bool isBegin = false;
            foreach (var textLine in allLine)
            {

                if (textLine.StartsWith("//model begin=="))
                {
                    isBegin = true;
                }
                else if(textLine.StartsWith("//model end==")) 
                {
                    if (isBegin)
                        ParseLogicPB(modelLines);
                    modelLines.Clear();
                    isBegin = false;
                }
                if (isBegin)
                    modelLines.Add(textLine);
            }
        }

        private void ParseLogicPB(List<string> lines)
        {
            if (lines.Count <= 0)
            {
                Debug.LogError("ParseLogicPB lines is null");
                return;
            }

            string[] keys = lines[0].Split('|');
            if (keys.Length <  4)
            {
                // Debug.LogError("ParseLogicPB no showname or no modelname");
               return;
            }
            MVCData mvcData = new MVCData(keys[1], keys[2]);
            mvcData.TextLines = new string[lines.Count];
            lines.CopyTo(mvcData.TextLines);
            mvcDatas.Add(mvcData);
        }




        private void GenerateMVC()
        {
            foreach(MVCData data in mvcDatas)
            {
                if (data.IsSelect)
                {
                    DoMVCData(data);
                    bool isCanCreate = GenerateDataHub(data);
                    if (isCanCreate)
                    {
                        GenerateController(data);
                        GenerateUIView(data);
                    }
                }
            }
        }

        /// <summary>
        /// 二次处理proto文本
        /// </summary>
        /// <param name="data"></param>
        private void DoMVCData(MVCData data)
        {
            foreach(string line in data.TextLines)
            {
                if (line.StartsWith("message Rsp"))
                {
                    string rspName = line.Replace("message", "").Replace("{", "").Trim();
                    data.RspList.Add(rspName);
                }
            }
        }

        private void GenerateController(MVCData data)
        {
            string ctrlName = data.ModelName + "Controller.cs";
            string directory = Application.dataPath + "/Scripts/Game/" +  data.ModelName + "/Controller/";
            if (Directory.Exists(directory))
            {
                Debug.Log("生成" + ctrlName + "失败。 已经存在目录：" + directory);
                return;
            }
            Directory.CreateDirectory(directory);
            string content = File.ReadAllText(Application.dataPath + "/Editor/CommonTools/MVC/Temple/XXXXController.cs");
            content = content.Replace("XXXX", data.ModelName);
            content = content.Replace("++++", data.ModelName.ToLower());
            content = GenerateControllerMethod(data, content);
            File.WriteAllText(directory + ctrlName, content);
            Debug.Log("生成" + ctrlName + "成功");
        }

        private string GenerateControllerMethod(MVCData data, string content)
        {
            string methodstr = "";
            string methodTemple = File.ReadAllText(Application.dataPath + "/Editor/CommonTools/MVC/Temple/ReqMethodTemple.text");
            string reqName = "";
            List<string> paramsLines = new List<string>();
            bool isBengin = false;
            foreach(string line in data.TextLines)
            {
                if (line.StartsWith("message Req"))
                {
                    isBengin = true;
                    reqName = line.Replace("message", "").Replace("{", "").Trim();
                }
                else if(line.StartsWith("}"))
                {
                    methodstr += _GenerateControllerMethod(reqName, paramsLines, (string)methodTemple.Clone()) + "\n";
                    paramsLines.Clear();
                    isBengin = false;
                }
                else if (isBengin)
                {
                    paramsLines.Add(line);
                }
            }
            content = content.Replace("// TODO Method", methodstr);
            return content;
        }

        private string _GenerateControllerMethod(string reqName, List<string> paramLines, string temple)
        {
            if (reqName == "" || paramLines.Count <= 0)
            {
                return "";
            }
            temple = temple.Replace("xxxx", reqName);
            temple = temple.Replace("++++", reqName.Replace("Req", ""));
            string param1 = "";
            string param2 = "";
            foreach(string line in paramLines)
            {
                string[] keys = line.Trim().Split(' ');
                if (keys.Length <  4)
                {
                    continue;
                }
                int isRepeat = 0;
                string typeName = "";
                string valueName = "";
                if (keys[0] == "repeated" || keys[0] == "map")
                {
                    if (keys[0] == "repeated")
                        isRepeat = 1;
                    else
                        isRepeat = 2;
                    typeName = keys[1];
                    valueName = keys[2];
                }
                else
                {
                    isRepeat = 0;
                    typeName = keys[0];
                    valueName = keys[1];
                }
                if (isRepeat == 1)
                {
                    switch(typeName)
                    {
                        case "int32":
                            param1 += string.Format("List<int> {0}s, ", valueName);
                            break;
                        case "int64":
                            param1 += string.Format("List<long> {0}s, ", valueName);
                            break;
                        case "bool":
                            param1 += string.Format("List<bool> {0}s, ", valueName);
                            break;
                        default:
                            param1 += string.Format("List<{0}> {1}s, ", typeName, valueName);
                            break;
                    }
                    param2 += string.Format("            data.{0}.AddRange({1}s);\n", FirstCharToUpper(valueName), valueName);
                }
                else if(isRepeat == 2)
                {
                    //目前还没有出现请求 带map数据结构
                }
                else
                {
                    switch(typeName)
                    {
                        case "int32":
                            param1 += string.Format("int {0}, ", valueName);
                            break;
                        case "int64":
                            param1 += string.Format("long {0}, ", valueName);
                            break;
                        case "bool":
                            param1 += string.Format("bool {0}, ", valueName);
                            break;
                        default:
                            param1 += string.Format("{0} {1}, ", typeName, valueName);
                            break;
                    }
                    param2 += string.Format("            data.{0} = {1};\n", FirstCharToUpper(valueName), valueName);
                }

            }
            if (param1.Length > 2)
                param1 = param1.Substring(0, param1.Length - 2);
            temple = temple.Replace("param1", param1);
            temple = temple.Replace("param2", param2);
            return temple;
        }

        private bool GenerateDataHub(MVCData data)
        {
            string hubName = data.ModelName + "DataHub.cs";
            string directory = Application.dataPath + "/Scripts/Data/" +  data.ModelName + "/";

            if (Directory.Exists(directory))
            {
                Debug.Log("生成" + hubName + "失败。 已经存在目录：" + directory);
                return false;
            }
            Directory.CreateDirectory(directory);

            string content = File.ReadAllText(Application.dataPath + "/Editor/CommonTools/MVC/Temple/XXXXDataHub.cs");
            content = content.Replace("XXXX", data.ModelName);
            string addlistStr = "";
            string removelistStr = "";
            string methodStr = "";
            foreach(string repName in data.RspList)
            {
                string simpleName = repName.Replace("Rsp", "");
                addlistStr += string.Format("DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.{0}, Handle{1});\n            ", repName, simpleName);
                removelistStr += string.Format("DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.{0}, Handle{1});\n            ", repName, simpleName);
                methodStr += string.Format("private void Handle{0}(IMessage message)\n", simpleName);
                methodStr += "        {\n";
                methodStr += string.Format("            var data = message as {0};\n", repName);
                methodStr += "            if (data.Status == 0)\n";
                methodStr += "            {\n";
                methodStr += "            }\n";
                methodStr += "        }\n\n        ";
            }
            content = content.Replace("// TODO AddListene", addlistStr);
            content = content.Replace("// TODO RemoveListener", removelistStr);
            content = content.Replace("// TODO Method", methodStr);
            File.WriteAllText(directory + hubName, content);
            Debug.Log("生成" + hubName + "成功");
            return true;
        }

        private void GenerateUIView(MVCData data)
        {
            string ctrlName = data.ModelName + "UI.cs";
            string directory = Application.dataPath + "/Scripts/Game/" +  data.ModelName + "/UI/";
            if (Directory.Exists(directory))
            {
                Debug.Log("生成" + ctrlName + "失败。 已经存在目录：" + directory);
                return;
            }
            Directory.CreateDirectory(directory);
            string content = File.ReadAllText(Application.dataPath + "/Editor/CommonTools/MVC/Temple/XXXXUI.cs");
            content = content.Replace("XXXX", data.ModelName);
            File.WriteAllText(directory + ctrlName, content);
            Debug.Log("生成" + ctrlName + "成功");
        }

        public string FirstCharToUpper(string str)
        {
            if (str == null)
                return "";
            if (str.Length > 1)
                return char.ToUpper(str[0]) + str.Substring(1);
            return str.ToUpper();
        }
    }


    public class MVCData
    {
        public string ShowName = "";
        public string ModelName = "";

        public bool IsSelect = false;
       
        public List<string> ReqList = new List<string>();

        public List<string> RspList = new List<string>();

        public string[] TextLines;

        public MVCData(string showName, string modelName)
        {
            ShowName = showName;
            ModelName = modelName;
        }
    }
}
