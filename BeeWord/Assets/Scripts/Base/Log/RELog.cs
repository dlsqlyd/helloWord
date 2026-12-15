using System;
using System.Diagnostics;

namespace SP.Base
{
    public static class RELog
    {
        [Conditional("DEBUG")]
        public static void Log(bool condition, string color, string text, params object[] par)
        {
            if (condition)
            {
                UnityEngine.Debug.Log(GetColorOutput(color, text, par));
            }
        }

        [Conditional("DEBUG")]
        public static void Log(string color, string text, params object[] par)
        {
            UnityEngine.Debug.Log(GetColorOutput(color, text, par));
        }

        [Conditional("DEBUG")]
        public static void Log(string text, params object[] par)
        {
            UnityEngine.Debug.Log(GetOutput(text, par));
        }

        [Conditional("DEBUG")]
        public static void LogWarning(string text, params object[] par)
        {
            UnityEngine.Debug.LogWarning(GetOutput(text, par));
        }

        public static void LogError(string text, params object[] par)
        {
            UnityEngine.Debug.LogError(GetOutput(text, par));
        }

        public static bool LogAssert(bool val, string text, params object[] par)
        {
            if (!val)
            {
                UnityEngine.Debug.LogError(GetOutput(text, par));
            }
            return !val;
        }

        private static string GetOutput(string s, params object[] par)
        {
            string output;
            if (par == null || par.Length == 0)
            {
                output = s;
            }
            else
            {
                output = string.Format(s, par);
            }

            return "[" + GetTime() + "]" + " : " + output;
        }

        private static string GetColorOutput(string color, string s, params object[] par)
        {
            string output;
            if (par == null || par.Length == 0)
            {
                output = s;
            }
            else
            {
                output = string.Format(s, par);
            }

            return "<color=" + color + ">" + "[" + GetTime() + "]" + " : " + output + "</color>";
        }

        private static string GetTime()
        {
            return DateTime.Now.ToShortTimeString();
        }
    }
}