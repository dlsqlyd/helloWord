using System;
using System.Collections;
using System.Collections.Generic;

#if DH_DEBUG
using DH.UNet.Utility;
#endif

using UnityEditor;
using UnityEngine;

namespace DHEditor.DHLogin
{
    public class UNetEditor : EditorWindow
    {

        [MenuItem("Tools/DHU3DCore/UNet")]
        public static void ShowUNetWindow()
        {
            EditorWindow unetWindow = EditorWindow.GetWindow(typeof(UNetEditor), true);
            unetWindow.Show();
        }

        private void OnGUI()
        {
#if DH_DEBUG
            foreach (var sessionPair in UNetStatistics.CurrentSessionIds)
            {
                GUILayout.BeginVertical();

                GUILayout.Label($"{sessionPair.Key}_________________", EditorStyles.boldLabel);

                GUILayout.BeginHorizontal();
                GUILayout.Label($"Current Session : {sessionPair.Value.CurrentSessionId}", EditorStyles.boldLabel);
                GUILayout.Label($"Old Session : {sessionPair.Value.OldSessionId}", EditorStyles.boldLabel);
                GUILayout.EndHorizontal();

                GUILayout.Space(5);

                GUILayout.BeginHorizontal();
                GUILayout.Label($"Receive Data Seq : {sessionPair.Value.CurrentReceiveDataSeq}",
                    EditorStyles.boldLabel);
                GUILayout.Label($"Send Data Seq : {sessionPair.Value.CurrentSendDataSeq}", EditorStyles.boldLabel);
                GUILayout.EndHorizontal();

                GUILayout.Space(5);

                GUILayout.Label($"Network Control", EditorStyles.boldLabel);
                GUILayout.BeginHorizontal();
                sessionPair.Value.EnableSendData =
                    GUILayout.Toggle(sessionPair.Value.EnableSendData, "Enable Send Data");
                sessionPair.Value.EnableReceiveData =
                    GUILayout.Toggle(sessionPair.Value.EnableReceiveData, "Enable Receive Data");
                GUILayout.EndHorizontal();

                GUILayout.EndVertical();

                GUILayout.Space(10);
            }
#else
        GUILayout.Label($"需要启动开发者模式!!!", EditorStyles.boldLabel);
#endif

        }
    }
}