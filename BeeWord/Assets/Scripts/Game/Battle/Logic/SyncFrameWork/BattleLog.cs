using System;
using System.Diagnostics;
#if !SERVERMODE
    using BGame.Battle.Log;
using Slot.Data;
using Slot.Game;
using UnityEngine;
using UnityEngine.Rendering;
#endif

/*
后续需要重定向追加到本地txt文件
*/
namespace BGame.Battle
{
    public static class BattleLog
    {
        // [Conditional("DEBUG")]
        public static void Log(bool condition, string color, string text, params object[] par)
        {
#if !SERVERMODE
            if (condition)
            {
                UnityEngine.Debug.Log(GetColorOutput(color, text, par));
            }
#else
            Serilog.Log.Information($"{text}");
#endif
        }

        // [Conditional("DEBUG")]
        public static void WriteToFile(string text)
        {
#if !SERVERMODE
            LogFileModule.WriteToFile(text);
#endif
        }

//         [Conditional("DEBUG")]
//         public static void WriteToFile(TestUnit data, string fileName)
//         {
// #if !SERVERMODE
//             LogFileModule.WriteToFile(data, fileName);
// #endif
//         }

        public static LocalTempMsgData ReadLocalMsgFile(string fileName)
        {
#if !SERVERMODE
            return LogFileModule.ReadLocalMsgFile(fileName);
#endif
            return new LocalTempMsgData();
        }

        // [Conditional("DEBUG")]
        public static void Log(string color, string text, params object[] par)
        {
// #if !SERVERMODE
//             UnityEngine.Debug.Log(GetColorOutput(color, text, par));
// #else
//             Serilog.Log.Information($"{text}");
// #endif
        }

        // [Conditional("DEBUG")]
        public static void Log(string text, params object[] par)
        {
            if(!BattleConst.BATTLE_DEBUG)
                return;
#if !SERVERMODE
            EntityWorld world = BattleDataManager.Instance.GetWorld();
            if (world != null && world.Sim.SimBattleMode == BattleMode.PilingBattle)
                return;
            UnityEngine.Debug.Log(GetOutput(text, par));
#else
            Serilog.Log.Information($"{text}");
#endif
        }

        // [Conditional("DEBUG")]
        public static void LogWarning(string text, params object[] par)
        {
            if(!BattleConst.BATTLE_DEBUG)
                return;
#if !SERVERMODE
            UnityEngine.Debug.LogWarning(GetOutput(text, par));
#else
            Serilog.Log.Information($"{text}");
#endif
        }

        // [Conditional("DEBUG")]
        public static void LogColor(Color color,string text, params object[] par)
        {
            if(!BattleConst.BATTLE_DEBUG)
                return;
#if !SERVERMODE
            string dataStr = GetColorOutput("#"+ColorUtility.ToHtmlStringRGBA(color),text, par); 
            UnityEngine.Debug.Log($"{dataStr}");
#else
            Serilog.Log.Information($"{text}");
#endif
        }

        // [Conditional("DEBUG")]
        public static void LogError(string text, params object[] par)
        {
            if (!BattleConst.BATTLE_DEBUG)
                return;
#if !SERVERMODE
            UnityEngine.Debug.LogError(GetOutput(text, par));
#else
            Serilog.Log.Information($"{text}");
#endif
        }

        public static bool LogAssert(bool val, string text, params object[] par)
        {
#if !SERVERMODE
            if (!val)
            {
                UnityEngine.Debug.LogError(GetOutput(text, par));
            }
#else
            Serilog.Log.Information($"{text}");
#endif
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