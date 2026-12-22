using System.Collections.Generic;
using UnityEngine;

namespace Slot.Game
{
    /// <summary>
    /// 真机启动兜底诊断：启动阶段（直到主界面 GamemainUI 打开前）若出现异常/错误，
    /// 直接在屏幕上显示错误信息，避免真机只看到黑屏无从定位。进入主界面后自动销毁。
    /// 仅在非编辑器构建中由 AppMain.Awake 创建。
    /// </summary>
    public class StartupErrorReporter : MonoBehaviour
    {
        private const int MaxMessages = 8;

        private readonly List<string> messages = new List<string>(MaxMessages);
        private bool completed;

        public static void Install()
        {
            if (FindObjectOfType<StartupErrorReporter>() != null) return;
            var go = new GameObject("StartupErrorReporter");
            DontDestroyOnLoad(go);
            go.AddComponent<StartupErrorReporter>();
        }

        public static void Complete()
        {
            var reporter = FindObjectOfType<StartupErrorReporter>();
            if (reporter != null)
            {
                reporter.completed = true;
                Destroy(reporter.gameObject);
            }
        }

        private void Awake()
        {
            Application.logMessageReceived += OnLog;
        }

        private void OnDestroy()
        {
            Application.logMessageReceived -= OnLog;
        }

        private void OnLog(string condition, string stackTrace, LogType type)
        {
            if (completed) return;
            if (type != LogType.Exception && type != LogType.Error) return;
            if (messages.Count >= MaxMessages) return;
            messages.Add($"[{type}] {condition}");
        }

        private void OnGUI()
        {
            if (messages.Count == 0) return;
            int fontSize = Mathf.Max(14, Mathf.RoundToInt(Screen.height * 0.024f));
            var area = new Rect(0, 0, Screen.width, Screen.height);
            GUI.color = new Color(0f, 0f, 0f, 0.88f);
            GUI.DrawTexture(area, Texture2D.whiteTexture);
            GUI.color = Color.white;

            var style = new GUIStyle(GUI.skin.label)
            {
                fontSize = fontSize,
                wordWrap = true,
                alignment = TextAnchor.UpperLeft,
            };
            style.normal.textColor = Color.white;

            float pad = Screen.width * 0.04f;
            float y = Screen.height * 0.04f;
            float w = Screen.width - pad * 2f;
            float titleH = GUI.skin.label.CalcHeight(new GUIContent("X"), w) + fontSize * 2.2f;
            GUI.Label(new Rect(pad, y, w, titleH), "BeeWord startup error:", style);
            y += titleH;

            foreach (var msg in messages)
            {
                float h = style.CalcHeight(new GUIContent(msg), w);
                GUI.Label(new Rect(pad, y, w, h), msg, style);
                y += h + fontSize * 0.6f;
                if (y > Screen.height - fontSize * 2f) break;
            }
        }
    }
}
