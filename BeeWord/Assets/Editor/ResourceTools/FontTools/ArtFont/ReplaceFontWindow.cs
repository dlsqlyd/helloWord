using System;
using UnityEditor;
using UnityEngine;
using TMPro;

namespace Slot.Editor
{
    public class ReplaceFontWindow : EditorWindow
    {
        private string fileName = "LuaFile";
        public Action<TMP_FontAsset, Material> OnConfirm;    
        public TMP_FontAsset tmpFontAsset;  
        public Material noUnderLineMat;    
        void OnGUI()
        {
            GUILayout.Space(10);
            tmpFontAsset = (TMP_FontAsset)EditorGUILayout.ObjectField("Font Asset", tmpFontAsset, typeof(TMP_FontAsset),false);
            GUILayout.Space(10);
            noUnderLineMat = (Material)EditorGUILayout.ObjectField("under line materail", noUnderLineMat, typeof(Material),false);
            GUILayout.Space(10);
            if (GUILayout.Button("确认"))
            {
                OnConfirm?.Invoke(tmpFontAsset, noUnderLineMat);
                this.Close();
            }
        }
    }
}