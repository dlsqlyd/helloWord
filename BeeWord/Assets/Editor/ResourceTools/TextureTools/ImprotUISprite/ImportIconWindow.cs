using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.IO;

namespace Slot.Editor
{
    public class ImportIconWindow : ImportUIWindowBase
    {
        protected override string savePathKey { get { return "ImportIconWindow.savePathKey"; } }
        protected override string unityResPath { get { return "Assets/GameRes/icons"; } }

        public static void OpenWindow()
        {
            var window = (ImportIconWindow)GetWindowWithRect(typeof(ImportIconWindow),
                new Rect(Screen.width / 2, Screen.height / 2, 900, 900));
            window.Show();
        }
    }
}
