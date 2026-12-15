using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.IO;

namespace Slot.Editor
{
    public class ImportImgWindow : ImportUIWindowBase
    {
        protected override string savePathKey { get { return "ImportImgWindow.savePathKey"; } }
        protected override string unityResPath { get { return "Assets/GameRes/imgs"; } }

        public static void OpenWindow()
        {
            var window = (ImportImgWindow)GetWindowWithRect(typeof(ImportImgWindow),
                new Rect(Screen.width / 2, Screen.height / 2, 900, 900));
            window.Show();
        }
    }
}
