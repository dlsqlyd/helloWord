using System.Collections.Generic;
using BGame.Battle;
using dnlib.DotNet;
using Slot.Game;
using SP.Base;
using SP.Framework;
using UnityEditor;
using UnityEngine;
#if UNITY_EDITOR
public class BattleUniTest
{   
    [MenuItem("RE工具/单元测试/战斗单元测试/打开主角面板 _F6")]
    private static void OpenHeroAttri()
    { 
        // BattleAttriTool 依赖已删除的 Config/Proto/Data，整体注解
        // BattleAttriTool.OpenWindow();
    }
    [MenuItem("RE工具/单元测试/暂停&继续&长按有惊喜 _F5")]
    private static void PauseAndContinue()
    {
        EditorApplication.isPaused = !EditorApplication.isPaused;
    }
}
#endif