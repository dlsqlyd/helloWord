using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using SP.Framework;
using UnityEditor;
using UnityEngine;

namespace UIScriptGenerator
{
    public class UIScriptGenerator
    {
        enum UIBaseType
        {
            BaseUI,
            PopUpUI,
            Image,
            UIClickEvent,
            TextMeshProUGUI,
            Text,
            REScrollRectBase,
            GameObject,
            UIObject,
            BaseCell,
            UIState,
            RESlider,
            CircleImage,
            RectTransform,
            ScrollRect,
            UIEffect,
            ActivityUIObj,
            Toggle,
            ImageEx,
            TMP_InputField,
        }

        [MenuItem("Assets/创建预制体脚本", true)]
        private static bool JudgePrefab()
        {
            if (!PrefabUtility.IsPartOfPrefabAsset(Selection.activeObject))
                return false;
            if (!Selection.activeObject.name.EndsWith("_ui") && !Selection.activeObject.name.EndsWith("_obj"))
                return false;
            return true;
        }

        [MenuItem("Assets/创建预制体脚本", false)]
        public static void CreateScript()
        {
            CreateScript(false);
        }

        [MenuItem("Assets/创建Pop弹窗队列预制体脚本", true)]
        private static bool JudgePrefab1()
        {
            if (!PrefabUtility.IsPartOfPrefabAsset(Selection.activeObject))
                return false;
            if (!Selection.activeObject.name.EndsWith("_ui") && !Selection.activeObject.name.EndsWith("_obj"))
                return false;
            return true;
        }

        [MenuItem("Assets/创建Pop弹窗队列预制体脚本", false)]
        private static void CreateScriptPop()
        {
            UIScriptGenerator.CreateScript(true);
        }

        public static void CreateScript(bool isPop)
        {
            if (!PrefabUtil.Read(Selection.activeGameObject))
            {
                Debug.LogError("[UIScriptGenerator] 已中止：prefab 读取失败，没有生成任何脚本。具体原因见上一条日志。");
                return;
            }
            TotalInfo info = new TotalInfo();
            FillInfo(info);
            if (isPop)
                info.type = UIBaseType.PopUpUI;
            if (!JudgeDuplicateName(info))
            {
                Debug.LogError("[UIScriptGenerator] 已中止：节点会生成重复的类型名，没有生成任何脚本。");
                return;
            }
            if (!CreateUIBaseScript(info))
            {
                Debug.LogError("[UIScriptGenerator] 已中止：生成 Base 脚本失败，没有写出脚本文件。具体原因见上一条日志。");
                return;
            }
            CreateUIDerivedScript(info);
            CreateObjDerivedScript(info);
            CreateCellDerivedScript(info);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            ModifyUIPrefab(info);
            ModifyObjPrefab(info);
            ModifyCellPrefab(info);
            PrefabUtil.Write();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static string RegularName(string name)
        {
            StringBuilder sb = new StringBuilder();
            bool temp = false;
            foreach (var item in name)
            {
                if (item == '_')
                {
                    temp = true;
                    continue;
                }

                if (temp)
                {
                    sb.Append(char.ToUpper(item));
                    temp = false;
                }
                else
                {
                    sb.Append(item);
                }
            }

            return sb.ToString();
        }

        private static string Camel(string name) //小驼峰命名
        {
            var str = RegularName(name);
            str = str.Substring(0, 1).ToLower() + str.Substring(1);
            str = str.Replace("Ui", "UI");
            return str;
        }

        private static string UpperCamel(string name) //大驼峰命名
        {
            var str = RegularName(name);
            str = str.Substring(0, 1).ToUpper() + str.Substring(1);
            str = str.Replace("Ui", "UI");
            return str;
        }

        private static void FillInfo(TotalInfo info)
        {
            info.root = Selection.activeGameObject;
            // 根节点名也 trim：老 prefab 里可能残留尾部空格，会让 _ui / _obj 判断失配，
            // 结果是 folder 为空、路径拼成 /Scripts/Game//xxx，看着像生成成功其实全错位。
            string rootName = info.root.name.TrimEnd();
            string folder = string.Empty;
            if (rootName.EndsWith("_ui"))
            {
                info.type = UIBaseType.BaseUI;
                folder = "UI";
            }
            else if (rootName.EndsWith("_obj"))
            {
                info.type = UIBaseType.UIObject;
                folder = "Obj";
            }

            info.Folder.Name = UpperCamel(rootName).Replace(folder, "");
            info.Folder.Path = $"{Application.dataPath}/Scripts/Game/{info.PrefixFolderName}/{info.Folder.Name}";
            info.Folder.PathWithoutPrefix = info.Folder.Path.Substring(info.Folder.Path.IndexOf("Assets", StringComparison.Ordinal));

            info.UIBaseFile.Name = $"{UpperCamel(rootName)}Base";
            info.UIBaseFile.Path = $"{info.Folder.Path}/{folder}/{info.UIBaseFile.Name}.cs";
            info.UIBaseFile.PathWithoutPrefix = $"{info.Folder.PathWithoutPrefix}/{folder}/{info.UIBaseFile.Name}.cs";

            info.UIDerivedFile.Name = $"{UpperCamel(rootName)}";
            info.UIDerivedFile.Path = $"{info.Folder.Path}/{folder}/{info.UIDerivedFile.Name}.cs";
            info.UIDerivedFile.PathWithoutPrefix = $"{info.Folder.PathWithoutPrefix}/{folder}/{info.UIDerivedFile.Name}.cs";

            info.UIBaseScript.root = info.root;
            info.UIBaseScript.rootPath = "root";

            FillObj("root", info.root);
            FillCell("root", info.root);

            void FillObj(string path, GameObject root)
            {
                path += $"/{root.name}";

                if (root.name.TrimEnd().StartsWith("e_") && root.name.TrimEnd().EndsWith("_obj"))
                {
                    var nameStr = root.name.TrimEnd().Substring(2);
                    var fileInfo = info.GetObjFileInfo(root);
                    fileInfo.Name = $"{info.UIDerivedFile.Name}{UpperCamel(nameStr)}";
                    fileInfo.Path = $"{info.Folder.Path}/Obj/{fileInfo.Name}.cs";
                    fileInfo.PathWithoutPrefix = $"{info.Folder.PathWithoutPrefix}/Obj/{fileInfo.Name}.cs";
                    var scriptInfo = info.GetObjBaseScript(root);
                    scriptInfo.root = root;
                    scriptInfo.rootPath = path;
                }

                for (int i = 0; i < root.transform.childCount; i++)
                {
                    FillObj(path, root.transform.GetChild(i).gameObject);
                }
            }

            void FillCell(string path, GameObject root)
            {
                path += $"/{root.name}";

                if (root.name.TrimEnd().StartsWith("e_") && root.name.TrimEnd().EndsWith("_cell"))
                {
                    var nameStr = root.name.TrimEnd().Substring(2);
                    var fileInfo = info.GetCellFileInfo(root);
                    fileInfo.Name = $"{info.UIDerivedFile.Name}{UpperCamel(nameStr)}";
                    fileInfo.Path = $"{info.Folder.Path}/Cell/{fileInfo.Name}.cs";
                    fileInfo.PathWithoutPrefix = $"{info.Folder.PathWithoutPrefix}/Cell/{fileInfo.Name}.cs";
                    var scriptInfo = info.GetCellBaseScript(root);
                    scriptInfo.root = root;
                    scriptInfo.rootPath = path;
                }

                for (int i = 0; i < root.transform.childCount; i++)
                {
                    FillCell(path, root.transform.GetChild(i).gameObject);
                }
            }
        }

        private static bool JudgeDuplicateName(TotalInfo info)
        {
            List<PathInfo> list = new List<PathInfo>();
            list.AddRange(info.UIObjFile.Values);
            for (int i = 0; i < list.Count - 1; i++)
            {
                for (int j = i + 1; j < list.Count - 1; j++)
                {
                    if (list[i].Name.Equals(list[j].Name))
                    {
                        Debug.LogError($"{info.UIObjFile.ElementAt(i).Key.name}会生成重复的类型");
                        return false;
                    }
                }
            }

            list.Clear();
            list.AddRange(info.UICellFile.Values);
            for (int i = 0; i < list.Count; i++)
            {
                for (int j = i + 1; j < list.Count; j++)
                {
                    if (list[i].Name.Equals(list[j].Name))
                    {
                        Debug.LogError($"{info.UICellFile.ElementAt(i).Key.name}会生成重复的类型");
                        return false;
                    }
                }
            }

            return true;
        }

        private static bool CreateUIBaseScript(TotalInfo info)
        {
            if (!Directory.Exists(info.UIBaseFile.Directory))
            {
                Directory.CreateDirectory(info.UIBaseFile.Directory);
            }

            foreach (var item in info.ObjBaseScript)
            {
                if (!CreateKeyCode(item.Value))
                    return false;
            }

            foreach (var item in info.CellBaseScript)
            {
                if (!CreateKeyCode(item.Value))
                    return false;
            }

            if (!CreateKeyCode(info.UIBaseScript))
                return false;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine(@"//自动生成Base脚本");
            sb.AppendLine("using UnityEngine;");
            sb.AppendLine("using UnityEngine.UI;");
            sb.AppendLine("using SP.Framework;");
            sb.AppendLine("using TMPro;");
            sb.AppendLine("namespace Slot.Game");
            sb.AppendLine("{");
            sb.AppendLine($"\tpublic class {info.UIBaseFile.Name} : {info.type.ToString()}");
            sb.AppendLine("\t{");
            sb.AppendLine(info.UIBaseScript.content.ToString());
            sb.AppendLine("\t}");

            foreach (var item in info.ObjBaseScript)
            {
                var objBase = item.Value;
                sb.AppendLine($"\tpublic class {info.GetObjFileInfo(objBase.root).Name}Base : {UIBaseType.UIObject.ToString()}");
                sb.AppendLine("\t{");
                sb.AppendLine(objBase.content.ToString());
                sb.AppendLine("\t}");
            }

            foreach (var item in info.CellBaseScript)
            {
                var objBase = item.Value;
                sb.AppendLine($"\tpublic class {info.GetCellFileInfo(objBase.root).Name}Base : {UIBaseType.BaseCell.ToString()}");
                sb.AppendLine("\t{");
                sb.AppendLine(objBase.content.ToString());
                sb.AppendLine("\t}");
            }

            sb.AppendLine("}");

            File.WriteAllText(info.UIBaseFile.Path, sb.ToString());
            return true;
        }

        private static void CreateUIDerivedScript(TotalInfo info)
        {
            if (File.Exists(info.UIDerivedFile.Path))
                return;

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("using UnityEngine;");
            sb.AppendLine("using UnityEngine.UI;");
            sb.AppendLine("using SP.Framework;");
            sb.AppendLine("using TMPro;");
            sb.AppendLine("namespace Slot.Game");
            sb.AppendLine("{");
            sb.AppendLine($"\tpublic class {info.UIDerivedFile.Name} : {info.UIBaseFile.Name}");
            sb.AppendLine("\t{");
            sb.AppendLine("\t}");
            sb.AppendLine("}");
            File.WriteAllText(info.UIDerivedFile.Path, sb.ToString());
        }

        private static void CreateObjDerivedScript(TotalInfo info)
        {
            foreach (var item in info.UIObjFile)
            {
                if (File.Exists(item.Value.Path))
                    continue;
                if (!Directory.Exists(item.Value.Directory))
                {
                    Directory.CreateDirectory(item.Value.Directory);
                }

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("using UnityEngine;");
                sb.AppendLine("using UnityEngine.UI;");
                sb.AppendLine("using SP.Framework;");
                sb.AppendLine("using TMPro;");
                sb.AppendLine("namespace Slot.Game");
                sb.AppendLine("{");
                sb.AppendLine($"\tpublic class {item.Value.Name} : {item.Value.Name}Base");
                sb.AppendLine("\t{");
                sb.AppendLine("\t}");
                sb.AppendLine("}");
                File.WriteAllText(item.Value.Path, sb.ToString());
            }
        }

        private static void CreateCellDerivedScript(TotalInfo info)
        {
            foreach (var item in info.UICellFile)
            {
                if (File.Exists(item.Value.Path))
                    continue;
                if (!Directory.Exists(item.Value.Directory))
                {
                    Directory.CreateDirectory(item.Value.Directory);
                }

                StringBuilder sb = new StringBuilder();
                sb.AppendLine("using UnityEngine;");
                sb.AppendLine("using UnityEngine.UI;");
                sb.AppendLine("using SP.Framework;");
                sb.AppendLine("using TMPro;");
                sb.AppendLine("namespace Slot.Game");
                sb.AppendLine("{");
                sb.AppendLine($"\tpublic class {item.Value.Name} : {item.Value.Name}Base");
                sb.AppendLine("\t{");
                sb.AppendLine("\t}");
                sb.AppendLine("}");
                File.WriteAllText(item.Value.Path, sb.ToString());
            }
        }

        private static void ModifyUIPrefab(TotalInfo info)
        {
            string guid = AssetDatabase.AssetPathToGUID(info.UIDerivedFile.PathWithoutPrefix);
            string parentLocalId = GlobalObjectId.GetGlobalObjectIdSlow(info.root).targetObjectId.ToString();
            if (info.type == UIBaseType.BaseUI)
                PrefabUtil.AddScript(guid, PrefabUtil.GetScriptLocalId(info.root, typeof(BaseUI)), parentLocalId, info.UIBaseScript.localIdDic);
            else if (info.type == UIBaseType.UIObject)
                PrefabUtil.AddScript(guid, PrefabUtil.GetScriptLocalId(info.root, typeof(UIObject)), parentLocalId, info.UIBaseScript.localIdDic);
        }

        private static void ModifyObjPrefab(TotalInfo info)
        {
            foreach (var item in info.UIObjFile)
            {
                string guid = AssetDatabase.AssetPathToGUID(item.Value.PathWithoutPrefix);
                string parentLocalId = GlobalObjectId.GetGlobalObjectIdSlow(item.Key).targetObjectId.ToString();
                PrefabUtil.AddScript(guid, PrefabUtil.GetScriptLocalId(item.Key, typeof(UIObject)), parentLocalId, info.ObjBaseScript[item.Key].localIdDic);
            }
        }

        private static void ModifyCellPrefab(TotalInfo info)
        {
            foreach (var item in info.UICellFile)
            {
                string guid = AssetDatabase.AssetPathToGUID(item.Value.PathWithoutPrefix);
                string parentLocalId = GlobalObjectId.GetGlobalObjectIdSlow(item.Key).targetObjectId.ToString();
                PrefabUtil.AddScript(guid, PrefabUtil.GetScriptLocalId(item.Key, typeof(BaseCell)), parentLocalId, info.CellBaseScript[item.Key].localIdDic);
            }
        }

        /// <summary>
        /// 生成变量名和额外代码
        /// </summary>
        /// <param name="info"></param>
        private static bool CreateKeyCode(ScriptInfo info)
        {
            for (int i = 0; i < info.root.transform.childCount; i++)
            {
                if (!CreateValueCode(info.rootPath, info.root.transform.GetChild(i).gameObject, info))
                    return false;
            }

            CreateExtraCode(info);
            return true;
        }

        /// <summary>
        /// 生成变量名
        /// </summary>
        /// <param name="path"></param>
        /// <param name="root"></param>
        /// <param name="info"></param>
        /// <returns></returns>
        private static bool CreateValueCode(string path, GameObject root, ScriptInfo info)
        {
            if (PrefabUtility.IsAnyPrefabInstanceRoot(root))
            {
                return true;
            }

            path += $"/{root.name}";

            // 尾部空格会让后缀判断失配（"txt " 不等于 "txt"），
            // PSD 工具侧现在会清理，但老 prefab 里可能还残留，这里再兜一次。
            //
            // rawName 必须一直留着：nameStr 往下会被 Camel() 吃掉下划线
            // （e_optional_go → e_optionalGo），再拿它取后缀就会得到 "optionalGo"，
            // 于是每个带下划线的节点都被判成「命名格式错误」。
            string rawName = root.name.TrimEnd();
            string nameStr = rawName;
            string pathStr = path.Substring(0, path.LastIndexOf('/') + 1);
            bool childCreateCode = true;
            if (rawName.StartsWith("e_"))
            {
                var num = info.RepeatNameCheck.Get(rawName, pathStr);
                if (num == -1)
                {
                    Debug.LogError($"{pathStr}有相同名称的节点{rawName}");
                    return false;
                }

                nameStr = rawName.Substring(2);
                nameStr = num == 0 ? Camel(nameStr) : Camel(nameStr + num);
                nameStr = "e_" + nameStr;
                var idx = rawName.LastIndexOf("_", StringComparison.Ordinal);
                var end = rawName.Substring(idx + 1);
                UIBaseType type;
                switch (end)
                {
                    case "txt":
                        type = UIBaseType.TextMeshProUGUI;
                        if (!AddField(info, nameStr, root, type, path)) return false;
                        break;
                    case "text":
                        type = UIBaseType.Text;
                        if (!AddField(info, nameStr, root, type, path)) return false;
                        break;
                    case "img":
                        type = UIBaseType.Image;
                        if (!AddField(info, nameStr, root, type, path)) return false;
                        break;
                    case "btn":
                        type = UIBaseType.UIClickEvent;
                        if (!AddField(info, nameStr, root, type, path)) return false;
                        break;
                    case "go":
                        type = UIBaseType.GameObject;
                        info.localIdDic.Add(nameStr, GlobalObjectId.GetGlobalObjectIdSlow(root).targetObjectId.ToString());
                        break;
                    case "obj":
                        type = UIBaseType.UIObject;
                        info.localIdDic.Add(nameStr, PrefabUtil.GetScriptLocalId(root, typeof(UIObject)));
                        childCreateCode = false;
                        break;
                    case "scroll":
                        type = UIBaseType.REScrollRectBase;
                        if (!AddField(info, nameStr, root, type, path)) return false;
                        break;
                    case "cell":
                        type = UIBaseType.BaseCell;
                        info.localIdDic.Add(nameStr, PrefabUtil.GetScriptLocalId(root, typeof(BaseCell)));
                        childCreateCode = false;
                        break;
                    case "state":
                        type = UIBaseType.UIState;
                        if (!AddField(info, nameStr, root, type, path)) return false;
                        break;
                    case "slider":
                        type = UIBaseType.RESlider;
                        if (!AddField(info, nameStr, root, type, path)) return false;
                        break;
                    case "cimg":
                        type = UIBaseType.CircleImage;
                        if (!AddField(info, nameStr, root, type, path)) return false;
                        break;
                    case "uscroll":
                        type = UIBaseType.ScrollRect;
                        if (!AddField(info, nameStr, root, type, path)) return false;
                        break;
                    case "rtf":
                        type = UIBaseType.RectTransform;
                        if (!AddField(info, nameStr, root, type, path)) return false;
                        break;
                    case "effect":
                        type = UIBaseType.UIEffect;
                        if (!AddField(info, nameStr, root, type, path)) return false;
                        break;
                    case "utog":
                        type = UIBaseType.Toggle;
                        if (!AddField(info, nameStr, root, type, path)) return false;
                        break;
                    case "eximg":
                        type = UIBaseType.ImageEx;
                        if (!AddField(info, nameStr, root, type, path)) return false;
                        break;
                    case "input":
                        type = UIBaseType.TMP_InputField;
                        if (!AddField(info, nameStr, root, type, path)) return false;
                        break;
                    default:
                        Debug.LogError(
                            $"[UIScriptGenerator] 命名格式错误：{path}\n"
                            + $"节点「{root.name}」的后缀「_{end}」不是支持的类型。\n"
                            + "支持的后缀：txt / text / img / btn / go / obj / scroll / cell / state / "
                            + "slider / cimg / uscroll / rtf / effect / utog / eximg / input");
                        return false;
                }

                info.content.AppendLine($"\t\tpublic {type.ToString()} {nameStr}; //{path}");
                if (type == UIBaseType.UIClickEvent)
                {
                    info.btnList.Add(nameStr);
                }

                if (type == UIBaseType.REScrollRectBase)
                {
                    info.scrollList.Add(nameStr);
                }

                if (type == UIBaseType.TMP_InputField)
                {
                    info.unityInputFieldList.Add(nameStr);
                }

                if (nameStr == "e_safeGo")
                {
                    info.SafeGo = true;
                }
            }

            if (childCreateCode)
            {
                for (int i = 0; i < root.transform.childCount; i++)
                {
                    if (!CreateValueCode(path, root.transform.GetChild(i).gameObject, info))
                        return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 把节点上的组件登记成脚本字段。
        /// 组件缺失是最常见的静默失败源：GetGlobalObjectIdSlow(null) 不会抛异常，
        /// 只会写出一个 fileID 0 的坏引用 —— prefab 看着是生成了，运行时字段全是空。
        /// 所以这里必须显式报错并中止，别让它悄悄产出一个坏 prefab。
        /// </summary>
        private static bool AddField(ScriptInfo info, string nameStr, GameObject root, UIBaseType type, string path)
        {
            var comp = root.GetComponent(type.ToString());
            if (comp == null)
            {
                Debug.LogError(
                    $"[UIScriptGenerator] 节点缺组件：{path}\n"
                    + $"「{root.name}」的后缀要求这个物体上挂 {type} 组件，但没找到。"
                    + "先在 prefab 里把组件补上，再重新生成脚本。");
                return false;
            }

            info.localIdDic.Add(nameStr, GlobalObjectId.GetGlobalObjectIdSlow(comp).targetObjectId.ToString());
            return true;
        }

        /// <summary>
        /// 生成额外代码（Init、Btn监听）
        /// </summary>
        /// <returns></returns>
        private static bool CreateExtraCode(ScriptInfo info)
        {
            if (info.isOverride)
                info.content.AppendLine("\t\tpublic override void Init()");
            else
                info.content.AppendLine("\t\tpublic virtual void Init()");
            info.content.AppendLine("\t\t{");
            foreach (var item in info.btnList)
            {
                info.content.AppendLine($"\t\t\t{item}.AddClickListener(On{UpperCamel(item.Substring(2))});");
            }

            foreach (var item in info.scrollList)
            {
                info.content.AppendLine($"\t\t\t{item}.SetOnInstantiateCellAction(On{UpperCamel(item.Substring(2))}Init);");
                info.content.AppendLine($"\t\t\t{item}.SetRefreshAction(On{UpperCamel(item.Substring(2))}Refresh);");
            }

            foreach (var item in info.unityInputFieldList)
            {
                info.content.AppendLine($"\t\t\t{item}.onEndEdit.AddListener(On{UpperCamel(item.Substring(2))});");
            }

            if (info.SafeGo)
            {
                info.content.AppendLine("\t\t\tvar pos = e_safeGo.transform.localPosition;");
                info.content.AppendLine("\t\t\te_safeGo.transform.localPosition = new Vector3(pos.x, pos.y - GameUtils.GetSafeHeight(), pos.z);");
            }

            info.content.AppendLine("\t\t}");

            foreach (var item in info.btnList)
            {
                info.content.AppendLine($"\t\tprotected virtual void On{UpperCamel(item.Substring(2))}()");
                info.content.AppendLine("\t\t{");
                info.content.AppendLine("\t\t}");
            }

            foreach (var item in info.scrollList)
            {
                info.content.AppendLine($"\t\tprotected virtual void On{UpperCamel(item.Substring(2))}Init(BaseCell baseCell)");
                info.content.AppendLine("\t\t{");
                info.content.AppendLine("\t\t}");
                info.content.AppendLine($"\t\tprotected virtual void On{UpperCamel(item.Substring(2))}Refresh(int idx, BaseCell baseCell)");
                info.content.AppendLine("\t\t{");
                info.content.AppendLine("\t\t}");
            }

            foreach (var item in info.unityInputFieldList)
            {
                info.content.AppendLine($"\t\tprotected virtual void On{UpperCamel(item.Substring(2))}(string value)");
                info.content.AppendLine("\t\t{");
                info.content.AppendLine("\t\t}");
            }

            if (info.isOverride)
                info.content.AppendLine("\t\tpublic override void Refresh()");
            else
                info.content.AppendLine("\t\tpublic virtual void Refresh()");
            info.content.AppendLine("\t\t{");
            info.content.AppendLine("\t\t}");
            return true;
        }


        class TotalInfo
        {
            public GameObject root;
            public UIBaseType type;
            public PathInfo Folder = new PathInfo();
            public PathInfo UIBaseFile = new PathInfo();
            public PathInfo UIDerivedFile = new PathInfo();
            public Dictionary<GameObject, PathInfo> UIObjFile = new Dictionary<GameObject, PathInfo>();
            public Dictionary<GameObject, PathInfo> UICellFile = new Dictionary<GameObject, PathInfo>();

            public string PrefixFolderName //得到前缀名，如main_ui 输入Main，用于创建总文件夹
            {
                get
                {
                    var str = root.name.Substring(0, root.name.IndexOf('_'));
                    return char.ToUpper(str[0]) + str.Substring(1);
                }
            }

            public PathInfo GetObjFileInfo(GameObject go)
            {
                if (UIObjFile.TryGetValue(go, out PathInfo value))
                {
                    return value;
                }

                value = new PathInfo();

                if (PrefabUtility.IsPartOfPrefabInstance(go))
                {
                    return value;
                }

                UIObjFile.Add(go, value);
                return value;
            }

            public PathInfo GetCellFileInfo(GameObject go)
            {
                if (UICellFile.TryGetValue(go, out PathInfo value))
                {
                    return value;
                }

                value = new PathInfo();

                if (PrefabUtility.IsPartOfPrefabInstance(go))
                {
                    return value;
                }

                UICellFile.Add(go, value);
                return value;
            }

            public ScriptInfo UIBaseScript = new ScriptInfo(true);
            public Dictionary<GameObject, ScriptInfo> ObjBaseScript = new Dictionary<GameObject, ScriptInfo>();
            public Dictionary<GameObject, ScriptInfo> CellBaseScript = new Dictionary<GameObject, ScriptInfo>();

            public ScriptInfo GetObjBaseScript(GameObject go)
            {
                if (ObjBaseScript.TryGetValue(go, out ScriptInfo value))
                {
                    return value;
                }

                value = new ScriptInfo(true);

                if (PrefabUtility.IsPartOfPrefabInstance(go))
                {
                    return value;
                }

                ObjBaseScript.Add(go, value);
                return value;
            }

            public ScriptInfo GetCellBaseScript(GameObject go)
            {
                if (CellBaseScript.TryGetValue(go, out ScriptInfo value))
                {
                    return value;
                }

                value = new ScriptInfo(false);

                if (PrefabUtility.IsPartOfPrefabInstance(go))
                {
                    return value;
                }

                CellBaseScript.Add(go, value);
                return value;
            }
        }

        class PathInfo
        {
            public string Name { get; set; }
            public string Path { get; set; }
            public string PathWithoutPrefix { get; set; } //去掉Assets前面的路径
            public string Directory => System.IO.Path.GetDirectoryName(Path);

            public override string ToString()
            {
                return $"Name: {Name}, Path: {Path}, PathWithoutPrefix: {PathWithoutPrefix}";
            }
        }

        class ScriptInfo
        {
            public GameObject root;
            public string rootPath; //root的路径
            public StringBuilder content = new StringBuilder(); //总的文本
            public List<string> btnList = new List<string>(); //按钮的字段
            public List<string> scrollList = new List<string>(); //Scroll的字段
            public List<string> unityInputFieldList = new List<string>(); // Unity InputField(TMP)的字段
            public Dictionary<string, string> localIdDic = new Dictionary<string, string>(); //字段的LocalId
            public RepeatNameCheck RepeatNameCheck = new RepeatNameCheck(); //检查是否在同一路径重名
            public bool isOverride;
            public bool SafeGo; //在init里面写入safego刘海屏代码

            public ScriptInfo(bool isOverride)
            {
                this.isOverride = isOverride;
            }
        }

        class RepeatNameCheck //查找重复命名
        {
            Dictionary<string, List<string>> name = new Dictionary<string, List<string>>();

            public int Get(string nameStr, string pathStr)
            {
                name.TryGetValue(nameStr, out List<string> value);
                if (value == null)
                {
                    name.Add(nameStr, new List<string> { pathStr });
                    return 0;
                }
                else
                {
                    if (value.Contains(pathStr))
                        return -1;
                    else
                    {
                        value.Add(pathStr);
                        return value.Count - 1;
                    }
                }
            }
        }
    }
}