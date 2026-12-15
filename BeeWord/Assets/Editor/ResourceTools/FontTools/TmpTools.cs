using UnityEngine;
using UnityEditor;
using TMPro;
using System.IO;
using System.Linq;

namespace Slot.Editor
{
    public static class TmpTools
    {
        public static void DealLanguageTmp()
        {
            var prefabs = EditorHelper.GetAssetPathsWithSuffix("Assets/GameRes/prefabs/ui", ".prefab");
            foreach (var path in prefabs)
            {
                var prefabObj = PrefabUtility.LoadPrefabContents(path);
                if (!prefabObj)
                {
                    Debug.LogWarning($"continue null {path}");
                    continue;
                }

                var tmps = prefabObj.GetComponentsInChildren<TextMeshProUGUI>(true);
                if (tmps == null || tmps.Length == 0)
                {
                    PrefabUtility.UnloadPrefabContents(prefabObj);
                    continue;
                }

                bool dirty = false;

                foreach (var tmp in tmps)
                {
                    // if (tmp.gameObject.tag == "FontTitle")
                    // {
                    //     if (tmp.gameObject.TryGetComponent(typeof(Slot.Game.UITitleObject), out Component component))
                    //     {
                    //         dirty = true;
                    //         tmp.gameObject.AddComponent<Slot.Game.UITitleObject>();
                    //     }
                    // }
                    // else if (tmp.gameObject.tag == "BattleFx")
                    // {
                    // }
                    // else 
                    if (tmp.gameObject.tag != "FontText")
                    {
                        dirty = true;
                        tmp.gameObject.tag = "FontText";
                    }
                   
                }

                if (dirty)
                {
                    Debug.Log($"DealLanguageTmp {path}");
                    PrefabUtility.SaveAsPrefabAsset(prefabObj, path);
                }


                PrefabUtility.UnloadPrefabContents(prefabObj);
            }
            Debug.Log($"search prefabs count {prefabs.Count}");
        }

        public static void ReplaceTmpDefaultFont()
        {
            ReplaceFontWindow window = ScriptableObject.CreateInstance<ReplaceFontWindow>();
            window.name = "替换TMP字体";
            window.position = new Rect(Screen.width/2, Screen.height / 2, 450, 150);
            window.Show();
            window.OnConfirm = (tmpFontAsset, noUnderLineMat) =>
            {
               _ReplaceTmpDefaultFont(tmpFontAsset, noUnderLineMat);
            };
        }

        private static void _ReplaceTmpDefaultFont(TMP_FontAsset tmpFontAsset, Material noUnderLineMat)
        {
            var prefabs = EditorHelper.GetAssetPathsWithSuffix("Assets/GameRes/prefabs/ui", ".prefab");
            foreach (var path in prefabs)
            {
                // if (!path.Equals("Assets/GameRes/prefabs/ui/mail/mail_ui.prefab"))
                //     continue;
                var prefabObj = PrefabUtility.LoadPrefabContents(path);
                if (!prefabObj)
                {
                    Debug.LogWarning($"continue null {path}");
                    continue;
                }

                var tmps = prefabObj.GetComponentsInChildren<TextMeshProUGUI>(true);
                if (tmps == null || tmps.Length == 0)
                {
                    PrefabUtility.UnloadPrefabContents(prefabObj);
                    continue;
                }

                bool dirty = false;

                foreach (var tmp in tmps)
                {
                    if (tmp.gameObject.tag == "FontText")
                    {
                        dirty = true;
                        bool isNoUnder = false;
                        if (tmp.fontSharedMaterial != null)
                            isNoUnder = tmp.fontSharedMaterial.name.Contains("no_underlay");
                        tmp.font = tmpFontAsset;
                        if (isNoUnder)
                        {
                            tmp.fontSharedMaterial = noUnderLineMat;
                        }
                    }
                }

                if (dirty)
                {
                    Debug.Log($"DealLanguageTmp {path}");
                    PrefabUtility.SaveAsPrefabAsset(prefabObj, path);
                }


                PrefabUtility.UnloadPrefabContents(prefabObj);
            }
            Debug.Log($"search prefabs count {prefabs.Count}");
        }

        /// <summary>
        /// 收集每个多语言的文本集合（除了英语）， 用于生成tmp静态字体使用
        /// 规则：遍历对应语种下的多语言json表，逐行读取： 读取关键“id” 和 “}” 之间的行，并取“：”后面的部分
        /// </summary>
        public static void GenerateStaticText()
        {
            string[] lans = {"cn", "ja", "ko", "zh"};//, "th", "pt", "es"};
            string lanJsonPath = "Assets/Scripts/Config/json/strings/";
            string lanFontPath = "Assets/GameRes/localization/";
            string special = "`-=[/];',.\\~!@#$%^&*()_+{}|:\"<>?、。·ˉˇ¨〃—～‖…‘’“”〔〕〈 〉《》「」『』〖〗【】±×÷∧∨∑∏∪∩∈√⊥ ∥ ∠⌒⊙∫∮ ≡≌≈∽∝≠≮≯≤≥∞∶";
            var completeCount = 0f;
            foreach (string lan in lans)
            {
                completeCount++;
                EditorUtility.DisplayProgressBar("收集多语言文本", $"Language：{lan}", completeCount / lans.Length);
                
                string dir = string.Format("{0}{1}/", lanJsonPath, lan);
                var files = Directory.GetFiles(dir, "*.json", SearchOption.AllDirectories);
                string totleStr = "";
                foreach (var file in files)
                {
                    totleStr += ReadStrFormFile(file);
                }
                string lanFile = string.Format("{0}{1}/fonts/lan.txt", lanFontPath, lan);
                var finalStr = special + StrCutRepeat(lan.Equals("th") ? totleStr : totleStr.Replace("ไทย", ""));
                File.WriteAllText(lanFile, finalStr);
                Debug.Log(string.Format("收集多语言{0}成功, 输出目录{1}", lan, lanFile));
                
                // var fontPath = $"{lanFontPath}{lan}/fonts/text.asset";
                // var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(fontPath);
                // if (font != null)
                // {
                //     // ClearFontAssetData()会重置字体的FaceInfo数据
                //     var faceInfo = font.faceInfo;
                //     font.ClearFontAssetData();
                //     font.atlasPopulationMode = AtlasPopulationMode.Dynamic;
                //     var success = font.TryAddCharacters(finalStr);
                //     font.atlasPopulationMode = AtlasPopulationMode.Static;
                //     font.faceInfo = faceInfo;

                //     if (!success)
                //     {
                //         Debug.LogError($"[TmpTool] refresh TMP_FontAsset fail. path: {fontPath}");
                //         break;
                //     }
                //     AssetDatabase.SaveAssets();
                //     AssetDatabase.Refresh();
                // }
            }
            EditorUtility.ClearProgressBar();
        }

        private static string ReadStrFormFile(string fileParh)
        {
            var allLine = File.ReadAllLines(fileParh);
            string totleStr = "";
            bool beginFind = false;
            foreach (string templine in allLine)
            {
                string line = templine.Trim().Replace("\t", "").Replace("\"", "");
                // string[] keys = line.Split(':');
                // if (keys.Length >= 2 && keys[0].Equals("id"))
                // {
                //     beginFind = true;
                //     continue;
                // }
                // if (line.Equals("},") || line.Equals("}"))
                // {
                //     beginFind = false;
                //     continue;
                // }
                // if (beginFind)
                // {
                //     // Debug.Log(string.Format("收集多语言{0}成功, 输出目录{1}", keys[0], keys[1]));
                //     if (keys.Length >= 2)
                //         totleStr += StrCutRepeat(keys[1]);
                //     else
                //     {
                //         Debug.LogError($"ReadStrFormFile {keys[0]} size  < 2");
                //     }
                // }
                 totleStr += StrCutRepeat(line);
            }
            return StrCutRepeat(totleStr);
        }

        private static string StrCutRepeat(string oriStr)
        {
            return string.Join("", oriStr.ToArray().Distinct().ToArray()).Replace("\n", "").Replace(" ", "");
        }


        //暂时先放这里
        public static void RefreshECSComponent()
        {
            string scriptPath = "Assets/Scripts/Game/Battle/SyncGameLogic/Components";
            var scriptTemps = EditorHelper.GetAssetPathsWithSuffix(scriptPath, ".cs");
            string publicStr = "";
            string elseStr = "";
            string caseStr = "";
            int caseIndex = 8;
            scriptTemps.Add("Assets/Scripts/Game/Battle/SyncGameClient/Components/PrefabComponent.cs");
            foreach (var path in scriptTemps)
            {
                string fileName = Path.GetFileNameWithoutExtension(path);
                if (fileName == "AutoIdSingletonComponent" || fileName == "LineUpSingletonComponent" || fileName == "MonsterGenerateSingletonComponent")
                    continue;
                publicStr = publicStr + string.Format("        public {0} {1};\n", fileName, fileName);
                elseStr = elseStr + string.Format("                else if (baseComp is {0})\n                    {1} = baseComp as {2};\n", fileName, fileName, fileName);
                if (fileName != "CampComponent" && fileName != "AttrComponent" && fileName != "MoveComponent" && fileName != "CollisionComponent" 
                    && fileName != "SkillComponent" && fileName != "BuffComponent" && fileName != "StatusComponent" && fileName != "PrefabComponent")
                {
                    caseStr = caseStr + string.Format("                case \"{0}\":\n                    index = {1};\n                    break;\n", fileName, caseIndex);
                    caseIndex++;
                }
            }
            //file1
            string tempPath = "Assets/Editor/ResourceTools/EntityAutoBase.Temp.cs";
            string CSPath = "Assets/Scripts/Game/Battle/SyncFrameWork/ECS/EntityAutoBase.cs";
            var allLine = File.ReadAllLines(tempPath);
            string totleStr = "";
            foreach (string templine in allLine)
            {
                if (templine.Trim() == "int flag1;")
                    totleStr = totleStr + publicStr;
                else if (templine.Trim() == "int flag2;")
                    totleStr = totleStr + elseStr;
                else
                    totleStr = totleStr + templine + "\n";
            }
            totleStr.Replace("EntityBaseTemp", "EntityBase");
            File.WriteAllText(CSPath, totleStr);
            //file2
            tempPath = "Assets/Editor/ResourceTools/ComponentTypeBase.Temp.cs";
            CSPath = "Assets/Scripts/Game/Battle/SyncFrameWork/ECS/ComponentTypeBase.cs";
            allLine = File.ReadAllLines(tempPath);
            totleStr = "";
            foreach (string templine in allLine)
            {
                if (templine.Trim() == "return 0;")
                    totleStr = totleStr + string.Format("            return {0};\n", caseIndex);
                else if (templine.Trim() == "//casetemp:")
                    totleStr = totleStr + caseStr;
                else
                    totleStr = totleStr + templine + "\n";
            }
            File.WriteAllText(CSPath, totleStr);
        }
    }
}