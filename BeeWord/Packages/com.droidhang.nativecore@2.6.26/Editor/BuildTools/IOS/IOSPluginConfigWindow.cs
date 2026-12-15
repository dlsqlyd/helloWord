using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Networking;

namespace DHEditor.Toolset
{
    public static class JsonHelper
    {
        public static T[] FromJson<T>(string json)
        {
            Wrapper<T> wrapper = JsonUtility.FromJson<Wrapper<T>>(json);
            return wrapper.Items;
        }

        public static string ToJson<T>(T[] array)
        {
            Wrapper<T> wrapper = new Wrapper<T>();
            wrapper.Items = array;
            return JsonUtility.ToJson(wrapper);
        }

        public static string ToJson<T>(T[] array, bool prettyPrint)
        {
            Wrapper<T> wrapper = new Wrapper<T>();
            wrapper.Items = array;
            return JsonUtility.ToJson(wrapper, prettyPrint);
        }

        [Serializable]
        private class Wrapper<T>
        {
            public T[] Items;
        }
    }

    public class IOSPluginConfigWindow : EditorWindow
    {
        [Serializable]
        public class PluginConfigItem
        {
            public string name;
            public string path;
            public string id;
            public string type;
            public string mode;
            public string[] versionList;
        }

        private static readonly int Width = 760;
        private static readonly int Height = 600;

        private static readonly int DHSpecProjectId = 951;
        private static readonly int USDK_IOS_ModulesProjectId = 959;
        private static readonly string GitlabApiUrl = "https://git.dhgames.cn/api/v4/";
        private static readonly string SDKPath = "USDK_IOS";
        private static readonly string AppflyerAdapter = nameof(AppflyerAdapter);

        private static readonly string[] BasePluginDependency =
        {
            "DHBaseLoginAdapter",
            "DHThirdEventBasePlugin",
            "DroidHangCommon",
            "DroidHangSocialKit",
        };

        private GUIStyle headerStyle;
        private GUIStyle textStyle;
        private GUIStyle boldTextStyle;
        private GUIStyle popupStyle;
        private readonly GUILayoutOption buttonWidth = GUILayout.Width(90);


        private List<PluginConfigItem> configItems;

        [MenuItem("Tools/DHU3DCore/Ios Plugin Config")]
        public static void ShowIOSPluginConfigWindow()
        {
            GetWindowWithRect(typeof(IOSPluginConfigWindow), new Rect(0, 0, Width, Height), false,
                "iOS Plugin Config Window");
        }

        void Awake()
        {
            headerStyle = new GUIStyle(EditorStyles.label)
            {
                fontStyle = FontStyle.Bold,
                fontSize = 14,
                fixedHeight = 20,
                stretchWidth = true,
                fixedWidth = Width / 4 + 5,
                clipping = TextClipping.Overflow,
                alignment = TextAnchor.MiddleLeft
            };
            textStyle = new GUIStyle(EditorStyles.label)
            {
                fontStyle = FontStyle.Normal,
                alignment = TextAnchor.MiddleLeft
            };
            popupStyle = new GUIStyle(EditorStyles.popup)
            {
                fontStyle = FontStyle.Normal,
                alignment = TextAnchor.MiddleLeft,
            };
            boldTextStyle = new GUIStyle(EditorStyles.label)
            {
                fontStyle = FontStyle.Bold
            };
            CancelDownload();
        }

        private void OnEnable()
        {
            this.StartCoroutine(RequestGitlabPlugins());
        }

        private void CancelDownload()
        {
            this.StopAllCoroutines();
        }

        private IEnumerator RequestGitlabPlugins()
        {
            var url = string.Format(
                $"{GitlabApiUrl}projects/{USDK_IOS_ModulesProjectId}/repository/tree?path={SDKPath}");
            var request = UnityWebRequest.Get(url);
            yield return request.SendWebRequest();
            if (request.isHttpError || request.isNetworkError)
            {
                Debug.LogError("Load plugins list failed");
                request.Dispose();
                yield break;
            }

            var data = "{\"Items\":" + request.downloadHandler.text + "}";
            configItems = new List<PluginConfigItem>();
            try
            {
                PluginConfigItem[] configItemDeseirialized = JsonHelper.FromJson<PluginConfigItem>(data);
                foreach (var item in configItemDeseirialized)
                {
                    if (BasePluginDependency.Contains(item.name))
                    {
                        continue;
                    }

                    if (item.type != "tree")
                    {
                        continue;
                    }

                    if (item.name == AppflyerAdapter)
                    {
                        item.name = "AppFlyerAdapter";
                    }

                    configItems.Add(item);
                }
            }
            catch (Exception e)
            {
                Debug.LogError(e);
                throw;
            }

            request.Dispose();

            foreach (var item in configItems)
            {
                // request version data
                url = string.Format(
                    $"{GitlabApiUrl}projects/{DHSpecProjectId}/repository/tree?path=Specs%2F{item.name}");
                request = UnityWebRequest.Get(url);
                yield return request.SendWebRequest();
                if (request.isHttpError || request.isNetworkError)
                {
                    Debug.LogError("Load plugins list failed");
                    request.Dispose();
                    yield break;
                }

                PluginConfigItem[] versionConfigItem;
                data = "{\"Items\":" + request.downloadHandler.text + "}";
                try
                {
                    versionConfigItem = JsonHelper.FromJson<PluginConfigItem>(data);
                }
                catch (Exception e)
                {
                    Debug.LogError(e);
                    throw;
                }

                var versionList = new List<string>();
                foreach (var version in versionConfigItem)
                {
                    if (item.type != "tree")
                    {
                        continue;
                    }

                    versionList.Add(version.name);
                }

                item.versionList = versionList.ToArray();
                request.Dispose();
            }
        }

        private void OnGUI()
        {
            DrawAdaptersHeader();
            DrawPlugins();
        }

        private void DrawAdaptersHeader()
        {
            using (new EditorGUILayout.HorizontalScope(GUILayout.ExpandWidth(false)))
            {
                EditorGUILayout.LabelField("Plugins", headerStyle);
                EditorGUILayout.LabelField("Current Version", headerStyle);
                EditorGUILayout.LabelField("Valid Version", headerStyle);
                GUILayout.Space(30);
                EditorGUILayout.LabelField("Action", headerStyle);
            }
        }

        private void DrawPlugins()
        {
            if (configItems == null)
            {
                return;
            }

            EditorGUILayout.BeginVertical();

            foreach (var item in configItems)
            {
                using (new EditorGUILayout.HorizontalScope(GUILayout.ExpandWidth(false)))
                {
                    EditorGUILayout.LabelField(item.name, textStyle);
                    EditorGUILayout.LabelField(item.name, textStyle);

                    // wait version data download success
                    if (item.versionList?.Length > 0)
                    {
                        EditorGUILayout.Popup(0, item.versionList, popupStyle,buttonWidth);
                    }
                    
                    GUILayout.Space(140);

                    var btn = GUILayout.Button(new GUIContent
                        {
                            text = "Update",
                        }
                        , buttonWidth);
                    GUILayout.Space(50);
                }
            }

            EditorGUILayout.EndVertical();
        }
    }
}