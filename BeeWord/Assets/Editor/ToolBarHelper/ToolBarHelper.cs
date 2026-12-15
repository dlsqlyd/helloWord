using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace ToolBarHelper
{
    public class ToolBarHelper
    {
        private static bool realtimeRefresh;
        private static string refreshKey = "Toolbar_RealtimeRefresh";
        private static ScriptableObject CurrentToolbar;
        private static BindingFlags BindingAttr = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;
        private static Type ToolbarType = typeof(Editor).Assembly.GetType("UnityEditor.Toolbar");
        private static Type GUIViewType = typeof(Editor).Assembly.GetType("UnityEditor.GUIView");
        private static Type IWindowBackendType = typeof(Editor).Assembly.GetType("UnityEditor.IWindowBackend");
        private static PropertyInfo IWindowBackendType_windowBackend = GUIViewType.GetProperty("windowBackend", BindingAttr);
        private static PropertyInfo IWindowBackendType_visualTree = IWindowBackendType.GetProperty("visualTree", BindingAttr);
        private static FieldInfo IMGUIContainerType_onGUIHandler = typeof(IMGUIContainer).GetField("m_OnGUIHandler", BindingAttr);

        [InitializeOnLoadMethod]
        static void ToolBarExecute()
        {
            realtimeRefresh = PlayerPrefs.GetInt(refreshKey, 1) == 1;
            if (!realtimeRefresh)
            {
                EditorApplication.UnlockReloadAssemblies();
                EditorApplication.LockReloadAssemblies();
            }

            EditorApplication.delayCall += delegate
            {
                if (CurrentToolbar == null)
                {
                    var toolbars = Resources.FindObjectsOfTypeAll(ToolbarType);
                    CurrentToolbar = toolbars.Length > 0 ? (ScriptableObject)toolbars[0] : null;
                    if (CurrentToolbar != null)
                    {
                        var windowBackend = IWindowBackendType_windowBackend.GetValue(CurrentToolbar);
                        var visualTree = (VisualElement)IWindowBackendType_visualTree.GetValue(windowBackend, null);
                        var container = (IMGUIContainer)visualTree[0];
                        var handler = (Action)IMGUIContainerType_onGUIHandler.GetValue(container);
                        handler -= OnGUI;
                        handler += OnGUI;
                        IMGUIContainerType_onGUIHandler.SetValue(container, handler);
                    }
                }
            };
        }

        private static void OnGUI()
        {
            if (Application.isPlaying)
            {
                return;
            }

            Rect rect;
            rect = new Rect(450, 3, 100, 24);
            bool realtimeRefreshTemp = realtimeRefresh;
            realtimeRefresh = GUI.Toggle(rect, realtimeRefresh, "自动编译");
            if (realtimeRefreshTemp == realtimeRefresh)
            {
                return;
            }

            PlayerPrefs.SetInt(refreshKey, realtimeRefresh ? 1 : 0);
            Refresh(realtimeRefresh);
        }

        private static void Refresh(bool isRefresh) 
        {
            if (!isRefresh)
            {
                EditorApplication.LockReloadAssemblies();
                Debug.LogError("取消自动编译");
            }
            else
            {
                EditorApplication.UnlockReloadAssemblies();
                Debug.LogError("加载自动编译");
            }
        }
    }
}